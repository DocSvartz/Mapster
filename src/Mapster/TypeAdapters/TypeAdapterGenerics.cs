using Mapster.TypeAdapterConfigs;
using System;
using System.Linq.Expressions;

namespace Mapster
{
    public static class FrozenTypeAdapter<TSource, TDestination>
    {
        public static Func<TSource, TDestination> Map = FrozenGlobalConfig.Snapshot.GetMapFunction<TSource,TDestination>();
        public static Func<TSource, TDestination, TDestination> MapToTarget = FrozenGlobalConfig.Snapshot.GetMapToTargetFunction<TSource, TDestination>();
    }

    public static class FrozenTypeAdapterProjection<TSource, TDestination>
    {
        public static MethodCallExpression Projection = FrozenGlobalConfig.Snapshot.GetProjectionCallExpression(typeof(TSource),typeof(TDestination));
    }
}
