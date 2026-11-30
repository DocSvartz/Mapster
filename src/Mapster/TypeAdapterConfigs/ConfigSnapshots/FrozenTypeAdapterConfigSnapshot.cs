using Mapster.Models;
using Mapster.TypeAdapterConfigs;
using Mapster.TypeAdapterConfigs.Builders;
using Mapster.TypeAdapterConfigs.ConfigSnapshots;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;

namespace Mapster
{
    public class FrozenTypeAdapterConfigSnapshot : BaseNotStrictConfigSnapshot
    {
        private static readonly Expression _self =
               Expression.Field(null, typeof(FrozenGlobalConfig).GetField(nameof(FrozenGlobalConfig.Snapshot))!);

        internal FrozenTypeAdapterConfigSnapshot(BuilderTypeAdapterConfig init) 
        {
            TemplateRules = MapsterGlobalConfig.RulesTemplate;
            Compiler = init.Compiler;
            BoolSettings = init.BoolSettings.ToImmutableDictionary();
            RuleMap = init.NewRuleMaps;
            DefaultSettingsRule = init.DefaultRule;
            AdapterRules = init.InsertAdapterRules;
            CustomSettingsRules = init.InsertCustomRules;
        }
        internal FrozenTypeAdapterConfigSnapshot(FrozenTypeAdapterConfigSnapshot old, BuilderTypeAdapterConfig patch) 
        {

        }

        protected override Expression CreateSelfExpression() => _self;

        protected override void InvalidateGenericCacheMapFunc(TypeTuple tuple)
        {
            var field = typeof(FrozenTypeAdapter<,>).MakeGenericType(tuple.Source, tuple.Destination).GetField("Map");
            field!.SetValue(null, _mapDict[tuple]);
        }

        private void InvalidateGenericCacheMapToTargetFunc(TypeTuple tuple)
        {
            var field = typeof(FrozenTypeAdapter<,>).MakeGenericType(tuple.Source, tuple.Destination).GetField("MapToTarget");
            field!.SetValue(null, _mapToTargetDict[tuple]);
        }

        protected override bool TryGetInvokeCacheDynamicMapFunc(Type destinationType, Expression p1, out Expression? invoker)
        {
            var dispatch = typeof(FrozenDynamicHelper<>).MakeGenericType(destinationType)
                                  .GetMethod(nameof(FrozenDynamicHelper<object>.Map),
                                    BindingFlags.Public | BindingFlags.Static, null,
                                    new[] { typeof(object) }, null)!;
            invoker = Expression.Call(dispatch, p1);

            return true;
        }

        protected override bool TryGetInvokeGenericCacheMapFunc(TypeTuple tuple, out Expression? invoker)
        {
            var field = typeof(FrozenTypeAdapter<,>).MakeGenericType(tuple.Source, tuple.Destination).GetField("Map");
            invoker = Expression.Field(null, field!);
            return true;
        }

        protected override bool TryGetInvokeGenericCacheMapToTargetFunc(TypeTuple tuple, out Expression? invoker)
        {
            var field = typeof(FrozenTypeAdapter<,>).MakeGenericType(tuple.Source, tuple.Destination).GetField("MapToTarget");
            invoker = Expression.Field(null, field!);

            return true;
        }



        #region Compile

        /// <summary>
        /// Validates and cache mapping instructions.
        /// </summary>
        /// <param name="failFast">A boolean parameter that determines whether exceptions should be thrown immediately when mapping errors occur or whether to collect and aggregate them. The default value is true.</param>
        /// <exception cref="AggregateException"></exception>
        public override void Compile(bool failFast = true)
        {
            var exceptions = new List<Exception>();
            var keys = RuleMap.Keys.ToList();

            foreach (var key in keys)
            {
                try
                {
                    if (key.Source == typeof(void))
                        continue;

                    if (key.Source.ContainsGenericParameters || key.Destination.ContainsGenericParameters)
                        continue;

                    _mapDict[key] = Compiler(CreateMapExpression(key, MapType.Map));
                    _mapToTargetDict[key] = Compiler(CreateMapExpression(key, MapType.MapToTarget));

                    InvalidateGenericCacheMapFunc(key);
                    InvalidateGenericCacheMapToTargetFunc(key);
                }
                catch (Exception ex)
                {
                    if (failFast)
                    {
                        throw;
                    }

                    exceptions.Add(ex);
                }
            }

            if (exceptions.Count > 0)
            {
                throw new AggregateException(exceptions);
            }
        }

        /// <summary>
        /// Validates and cache mapping instructions for queryable.
        /// </summary>
        public override void CompileProjection()
        {
            var keys = RuleMap.Keys.ToList();
            foreach (var key in keys)
            {
                _projectionDict[key] = CreateProjectionCallExpression(key);
            }
        }

        #endregion Compile
    }
}
