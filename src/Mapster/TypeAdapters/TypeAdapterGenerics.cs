using Mapster.TypeAdapterConfigs;
using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;

namespace Mapster
{
    public static class FrozenTypeAdapterMap<TSource, TDestination>
    {
        public static Func<TSource, TDestination> Map = FrozenGlobalConfig.Snapshot?.GetMapFunction<TSource,TDestination>()!;
    }

    public static class FrozenTypeAdapterMapToTarget<TSource, TDestination>
    {
        public static Func<TSource, TDestination, TDestination> MapToTarget = FrozenGlobalConfig.Snapshot?.GetMapToTargetFunction<TSource, TDestination>()!;
    }

    public static class FrozenTypeAdapterProjection<TSource, TDestination>
    {
        public static MethodCallExpression Projection = FrozenGlobalConfig.Snapshot?.GetProjectionCallExpression(typeof(TSource),typeof(TDestination))!;
    }

    public static class FrozenDynamicHelper<TDestination>
    {
        private static readonly ConcurrentDictionary<Type, Func<object, TDestination>> _cache = new();

        public static TDestination Map<TSource> (TSource source)
        {
            return FrozenTypeAdapterMap<TSource, TDestination>.Map(source);
        }

        public static TDestination Map(object source) =>
        _cache.GetOrAdd(
            source.GetType(),
            static t =>
            {
                var param = MapsterGlobalConfig.GetParamForType(typeof(object)).Source;

                var mapMethod = typeof(FrozenDynamicHelper<TDestination>)
                    .GetMethods(BindingFlags.Public | BindingFlags.Static)
                    .Single(m => m.IsGenericMethodDefinition && m.Name == nameof(Map))
                    .MakeGenericMethod(t);

                return Expression.Lambda<Func<object, TDestination>>(
                        Expression.Call(mapMethod, Expression.Convert(param, t)),
                        param)
                    .Compile();
            })
        (source);


    }
}
