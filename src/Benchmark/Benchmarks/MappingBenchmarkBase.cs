using BenchmarkDotNet.Attributes;

namespace Mapster.Benchmark.Benchmarks
{
    public abstract class MappingBenchmarkBase
    {
        public IEnumerable<int> MapOperationValues => new[] { 1_000_000 };

        [ParamsSource(nameof(MapOperationValues))]
        public int MapOperations { get; set; }
    }
}