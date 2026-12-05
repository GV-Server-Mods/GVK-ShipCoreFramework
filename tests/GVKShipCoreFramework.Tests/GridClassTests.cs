using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using SETestKit.Testing;

// Runbook E5 (hub #835, #644), read from the content pack's XML: the Ship Core Framework runs in the engine, but
// the GVK tools it limits (GVK_ToolCore_Tools) do not load there as a second mod, so `/core limits` on a grid with
// them cannot be run. These tests check the same rules in the files the framework reads.
namespace GVKShipCoreFramework.Tests
{
    public class GridClassTests
    {
        record Limit(string Name, int Max, bool Critical, string[] Groups);
        record Core(string Subtype, string Name, Limit[] Limits);

        static readonly string[] Welders = { "GVK_LargeShipWelder", "GVK_LargeShipWelderReskin", "GVK_SmallShipWelder", "GVK_SmallShipWelderReskin" };
        static readonly string[] Grinders = { "GVK_LargeShipGrinder", "GVK_LargeShipGrinderReskin", "GVK_SmallShipGrinder", "GVK_SmallShipGrinderReskin" };
        static readonly string[] Drills = { "GVK_LargeBlockDrill", "GVK_LargeBlockDrillReskin", "GVK_SmallBlockDrill", "GVK_SmallBlockDrillReskin", "GVK_LargePrototechDrill" };
        const string SalvageTurret = "GVK_LargeSalvageBeamTurret";

        static string Data(string name) => ModPaths.Content("Data", name);

        // group name -> subtype -> count weight, for the ConveyorSorter tools (the GVK ones)
        static readonly Dictionary<string, Dictionary<string, double>> Groups = LoadGroups();

        static Dictionary<string, Dictionary<string, double>> LoadGroups()
        {
            var result = new Dictionary<string, Dictionary<string, double>>();
            foreach (var group in XDocument.Load(Data("ShipCoreConfig_Groups.xml")).Root.Elements("BlockGroup"))
            {
                var members = new Dictionary<string, double>();
                foreach (var type in group.Elements("BlockTypes").Where(t => (string)t.Element("TypeId") == "ConveyorSorter"))
                    members[(string)type.Element("SubtypeId")] = (double)type.Element("CountWeight");
                result[(string)group.Element("Name")] = members;
            }
            return result;
        }

        static Core Load(string file)
        {
            var root = XDocument.Load(Data(file)).Root;
            var limits = root.Elements("BlockLimits").Select(l => new Limit(
                (string)l.Element("Name"),
                (int)l.Element("MaxCount"),
                (bool?)l.Element("IsCriticalLimit") ?? false,
                l.Elements("BlockGroups").Select(g => (string)g).ToArray())).ToArray();
            return new Core((string)root.Element("SubtypeId"), (string)root.Element("UniqueName"), limits);
        }

        static Core Light => Load("LargeBlockBeacon_core.xml");
        static Core Medium => Load("LargeBlockBeacon_MediumCore_core.xml");
        static Core Heavy => Load("LargeBlockBeacon_HeavyCore_core.xml");
        static Core Support => Load("LargeBlockBeacon_SupportCore_core.xml");
        static Core Fortress => Load("LargeBlockBeacon_Fortress_core.xml");
        static Core Small => Load("SmallBlockBeacon_core.xml");
        static Core LargeScrap => Load("LargeBlockBeacon_Scrap_core.xml");
        static Core SmallScrap => Load("SmallBlockBeacon_Scrap_core.xml");
        static Core Shield => Load("LargeBlockBeacon_ShieldCore_core.xml");
        static Core Pipeline => Load("LargeBlockBeacon_Pipeline_core.xml");
        static Core NoCore => Load("ShipCoreConfig_No_Core.xml");

        static bool InGroup(string group, string subtype) => Groups.TryGetValue(group, out var m) && m.ContainsKey(subtype);

        static IEnumerable<Limit> LimitsOn(Core core, string subtype) =>
            core.Limits.Where(l => l.Groups.Any(g => InGroup(g, subtype)));

        static bool Blocked(Core core, string subtype) => LimitsOn(core, subtype).Any(l => l.Max == 0);

        static Limit UtilityPoints(Core core) => core.Limits.Single(l => l.Name == "UP Utility Points");

        public static IEnumerable<object[]> LargeCores() =>
            new[] { "Light", "Medium", "Heavy", "Support", "Fortress" }.Select(n => new object[] { n });

        static Core ByName(string name) => name switch
        {
            "Light" => Light, "Medium" => Medium, "Heavy" => Heavy, "Support" => Support, "Fortress" => Fortress,
            _ => throw new System.ArgumentException(name)
        };

        [Fact]
        public void The_tools_are_in_the_groups_with_their_weights()
        {
            foreach (var welder in Welders) { Assert.Equal(1.0, Groups["H Welders"][welder]); Assert.Equal(2.0, Groups["UP Welders"][welder]); }
            foreach (var grinder in Grinders) Assert.Equal(1.0, Groups["H/UP Grinders"][grinder]);
            foreach (var drill in Drills) Assert.Equal(drill == "GVK_LargePrototechDrill" ? 3.0 : 1.0, Groups["H/UP Drills"][drill]);
            Assert.Equal(1.0, Groups["H Salvage Turrets"][SalvageTurret]);
        }

        [Theory]
        [MemberData(nameof(LargeCores))]
        public void Every_tool_counts_toward_utility_points_and_its_own_cap_on_the_player_grid_classes(string coreName)
        {
            var core = ByName(coreName);
            var up = UtilityPoints(core);
            Assert.True(up.Max > 0);
            foreach (var tool in Welders.Concat(Grinders).Concat(Drills))
            {
                var limits = LimitsOn(core, tool).ToArray();
                Assert.Contains(limits, l => l.Name == up.Name);
                Assert.True(limits.Length >= 2, tool + " counts toward Utility Points only, with no cap of its own on " + core.Name);
                Assert.DoesNotContain(limits, l => l.Max == 0);
            }
        }

        [Fact]
        public void The_utility_point_budgets_are_the_documented_ones()
        {
            Assert.Equal(40, UtilityPoints(Light).Max);
            Assert.Equal(60, UtilityPoints(Medium).Max);
            Assert.Equal(80, UtilityPoints(Heavy).Max);
            Assert.Equal(50, UtilityPoints(Support).Max);
            Assert.Equal(120, UtilityPoints(Fortress).Max);
        }

        [Fact]
        public void The_small_core_counts_grinders_and_drills_and_blocks_welders()
        {
            var up = UtilityPoints(Small);
            foreach (var tool in Grinders.Concat(Drills)) { Assert.Contains(LimitsOn(Small, tool), l => l.Name == up.Name); Assert.False(Blocked(Small, tool)); }
            foreach (var welder in Welders) Assert.True(Blocked(Small, welder), welder);
        }

        [Fact]
        public void Every_tool_is_blocked_on_the_scrap_and_shield_cores_and_with_no_core()
        {
            foreach (var core in new[] { LargeScrap, SmallScrap, Shield, NoCore })
                foreach (var tool in Welders.Concat(Grinders).Concat(Drills).Append(SalvageTurret))
                    Assert.True(Blocked(core, tool), tool + " is not blocked on " + core.Name);
        }

        [Fact]
        public void On_the_pipeline_core_welders_grinders_and_salvage_turrets_are_blocked_and_drills_are_allowed_two()
        {
            foreach (var tool in Welders.Concat(Grinders).Append(SalvageTurret))
                Assert.True(Blocked(Pipeline, tool), tool + " is not blocked on Pipeline Core");

            // Drills are what the pipeline core is for: not blocked, capped at 2 and counted in its 10 utility points.
            foreach (var drill in Drills)
            {
                Assert.False(Blocked(Pipeline, drill), drill);
                Assert.Contains(LimitsOn(Pipeline, drill), l => l.Name == "UP Utility Points");
                Assert.Contains(LimitsOn(Pipeline, drill), l => l.Name == "H Drills" && l.Max == 2);
            }
            Assert.Equal(10, UtilityPoints(Pipeline).Max);
        }

        [Fact]
        public void The_salvage_turret_is_allowed_four_on_support_and_fortress_cores_and_none_elsewhere()
        {
            foreach (var core in new[] { Support, Fortress })
            {
                var cap = LimitsOn(core, SalvageTurret).Single(l => l.Name == "H Salvage Turrets");
                Assert.Equal(4, cap.Max);
                Assert.False(Blocked(core, SalvageTurret));
                Assert.Contains(LimitsOn(core, SalvageTurret), l => l.Name == "UP Utility Points");
            }

            foreach (var core in new[] { Light, Medium, Heavy, Small })
            {
                Assert.True(Blocked(core, SalvageTurret), core.Name);
                Assert.DoesNotContain(LimitsOn(core, SalvageTurret), l => l.Max > 0);
            }
        }
    }
}
