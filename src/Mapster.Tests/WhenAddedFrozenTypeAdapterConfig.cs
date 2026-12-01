using Mapster.Models;
using Mapster.TypeAdapterConfigs;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Shouldly;
using System.Collections.Generic;
using static Mapster.Tests.WhenAddedTypeAdapterConfigBuilders;


namespace Mapster.Tests
{
    [TestClass]
    public class WhenAddedFrozenTypeAdapterConfig
    {
        [TestCleanup]
        public void CleanUp()
        {
            var config = typeof(FrozenGlobalConfig).GetField(nameof(FrozenGlobalConfig.GlobalSettings));
            config!.SetValue(null, new FrozenTypeAdapterConfig());

            var snapshot = typeof(FrozenGlobalConfig).GetField(nameof(FrozenGlobalConfig.Snapshot));
            snapshot!.SetValue(null, null);
        }


        [TestMethod]
        public void GlobalFrozenConfigInit()
        {
            FrozenGlobalConfig.Init(out var snapshot, init =>
            {
                init.Compiler("add compiler", MapsterGlobalConfig.GlobalSettings.Compiler);
                init.NewConfig<ForBuilderSrc, ForBuilderDest>(s =>
                 {
                     s.Map(dest => dest.NameProxy, src => src.Name);
                     s.Map(dest => dest.AddressProxy, src => src.Address);
                 });
            });

            FrozenGlobalConfig.Snapshot.ShouldNotBeNull();

            object.ReferenceEquals(FrozenGlobalConfig.Snapshot, snapshot).ShouldBeTrue();
        }

        [TestMethod]
        public void GlobalFrozenConfig_ScanBuilderCreateConfig()
        {
            var applyBuilders = new List<IRegisterBuilder>()
            { new BuldConfigForBuilderSrc(), new BuldConfigForBuilderDest() };

            FrozenGlobalConfig.Apply(applyBuilders);

            FrozenGlobalConfig.Snapshot.ShouldSatisfyAllConditions(() =>
            {
                var snap = FrozenGlobalConfig.GetFrozenSnapshot;

                snap.RuleMap.Count.ShouldBe(2);

                snap.RuleMap.ContainsKey(TypeTuple.Create<ForBuilderSrc, ForBuilderDest>()).ShouldBeTrue();
                snap.RuleMap.ContainsKey(TypeTuple.Create<ForBuilderDest, ForBuilderSrc>()).ShouldBeTrue();

                var src = new ForBuilderSrc() { Name = "Hello", Address = "City 17" };
                var dest = new ForBuilderDest() { NameProxy = "Proxy", AddressProxy = "Proxy" };

                var result = src.Adapt<ForBuilderDest>(snap); //FrozenTypeAdapter<ForBuilderSrc, ForBuilderDest>.Map(src);
                var resultMapToTarget = src.Adapt(dest, snap);//FrozenTypeAdapter<ForBuilderSrc, ForBuilderDest>.MapToTarget(src,dest);

                result.NameProxy.ShouldBe(src.Name);
                result.AddressProxy.ShouldBe(src.Address);
                result.NameProxy.ShouldBe(resultMapToTarget.NameProxy);
                result.AddressProxy.ShouldBe(resultMapToTarget.AddressProxy);

            });
        }

        [TestMethod]
        public void GlobalFrozenConfigInvokerMapToTargetUsingGlobalCache()
        {
            FrozenGlobalConfig.Init(out var snap, init => {

                init.NewConfig<FrozenFoo, FrozenBar>(cfg => { });
            });

            var src = new FrozenFoo { A = 1, List = new List<int> { 1, 2, 3 } };
            var dest = new FrozenBar { A = 2, List = new() };

            //FrozenTypeAdapter<FrozenFoo, FrozenBar>.MapToTarget(src, dest);
            src.Adapt(dest, snap);

            dest.A.ShouldBe(1);
            dest.List.ShouldBe(new List<int> { 1, 2, 3 });
        }

        [TestMethod]
        public void CheckFrozenInvoke()
        {
            FrozenGlobalConfig.Init(out var snap, init => {

                init.NewConfig<Dictionary<string, object>, FrozenSimplePoco>(cfg => { });
            });


            var dictionaryData = new Dictionary<string, object>
                {
                    { "Int32", 32 },
                    { "Int64", 64 }
                };

            var poco = FrozenTypeAdapterMap<Dictionary<string, object>, FrozenSimplePoco>.Map(dictionaryData);

            var poco2 = FrozenTypeAdapterMap<Dictionary<string, object>, FrozenSimplePoco>.Map(dictionaryData);


            //  dictionaryData.Adapt<FrozenSimplePoco>();
            poco.Int32.ShouldBe(32);
            poco.Int64.ShouldBe(64L);
        }

    }


    public class FrozenSimplePoco
    {
        public int Int32 { get; set; }
        public long Int64 { get; set; }
    }

    public class FrozenFoo
    {
        public double A { get; set; }
        public List<int> List { get; set; }
    }

    public class FrozenBar
    {
        public double A { get; set; }
        public List<int> List { get; set; }
    }
}
