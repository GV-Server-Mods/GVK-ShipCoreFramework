using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using SETestKit.Testing;

namespace GVKShipCoreFramework.Tests
{
    public class CoreGroupsTests
    {
        record GroupEntry(string TypeId, string SubtypeId, double Weight);

        static string Data(string name) => ModPaths.Content("Data", name);

        static List<GroupEntry> GroupEntries(string groupName)
        {
            var group = XDocument.Load(Data("ShipCoreConfig_Groups.xml")).Root
                .Elements("BlockGroup")
                .Single(g => (string)g.Element("Name") == groupName);

            return group.Elements("BlockTypes")
                .Select(t => new GroupEntry(
                    (string)t.Element("TypeId"),
                    (string)t.Element("SubtypeId"),
                    (double)t.Element("CountWeight")))
                .ToList();
        }

        [Fact]
        public void Prototech_drill_comes_before_the_drill_wildcard_with_weight_3()
        {
            var drills = GroupEntries("H/UP Drills");
            // Ship Core matches the first entry in a group, so the specific drill must precede Drill/any.
            var prototechIndex = drills.FindIndex(e => e.TypeId == "Drill" && e.SubtypeId == "LargeBlockPrototechDrill");
            var wildcardIndex = drills.FindIndex(e => e.TypeId == "Drill" && e.SubtypeId == "any");

            Assert.True(prototechIndex >= 0, "LargeBlockPrototechDrill missing from H/UP Drills");
            Assert.True(wildcardIndex >= 0, "Drill/any missing from H/UP Drills");
            Assert.True(prototechIndex < wildcardIndex, "LargeBlockPrototechDrill must appear before Drill/any");
            Assert.Equal(3.0, drills[prototechIndex].Weight);
            Assert.Equal(1.0, drills[wildcardIndex].Weight);
        }

        [Fact]
        public void Warheads_group_lists_the_four_conveyor_sorter_warheads_and_no_dead_warhead_types()
        {
            var warheads = GroupEntries("H Warheads");

            Assert.DoesNotContain(warheads, e => e.TypeId == "Warhead");
            Assert.Contains(warheads, e => e.TypeId == "ConveyorSorter" && e.SubtypeId == "SmallWarhead" && e.Weight == 0.5);
            Assert.Contains(warheads, e => e.TypeId == "ConveyorSorter" && e.SubtypeId == "LargeWarhead" && e.Weight == 1.0);
            Assert.Contains(warheads, e => e.TypeId == "ConveyorSorter" && e.SubtypeId == "SmallExplosiveBarrel" && e.Weight == 0.5);
            Assert.Contains(warheads, e => e.TypeId == "ConveyorSorter" && e.SubtypeId == "LargeExplosiveBarrel" && e.Weight == 1.0);
        }

        [Fact]
        public void Relic_weapons_group_drops_the_dead_launcher_railguns_and_keeps_the_sorter_ones()
        {
            var relics = GroupEntries("H Relic Weapons");

            Assert.DoesNotContain(relics, e => e.TypeId == "SmallMissileLauncherReload" && e.SubtypeId == "SmallRailgun");
            Assert.DoesNotContain(relics, e => e.TypeId == "SmallMissileLauncherReload" && e.SubtypeId == "LargeRailgun");
            Assert.Contains(relics, e => e.TypeId == "ConveyorSorter" && e.SubtypeId == "SmallRailgun" && e.Weight == 1.0);
            Assert.Contains(relics, e => e.TypeId == "ConveyorSorter" && e.SubtypeId == "LargeRailgun" && e.Weight == 1.0);
        }

        [Fact]
        public void Small_grid_atmospheric_thrusters_are_in_mp_thrusters()
        {
            var thrusters = GroupEntries("MP Thrusters");

            Assert.Contains(thrusters, e => e.TypeId == "Thrust" && e.SubtypeId == "SmallBlockSmallAtmosphericThrust" && e.Weight == 1.0);
            Assert.Contains(thrusters, e => e.TypeId == "Thrust" && e.SubtypeId == "SmallBlockLargeAtmosphericThrust" && e.Weight == 3.0);
        }

        [Fact]
        public void Small_grid_reloadable_launcher_is_in_up_and_h_weapons()
        {
            var upWeapons = GroupEntries("UP Weapons");
            var hWeapons = GroupEntries("H Weapons");

            Assert.Contains(upWeapons, e => e.TypeId == "SmallMissileLauncherReload" && e.SubtypeId == "Missiles_Rockets_SGReloadableLauncher" && e.Weight == 2.0);
            Assert.Contains(hWeapons, e => e.TypeId == "SmallMissileLauncherReload" && e.SubtypeId == "Missiles_Rockets_SGReloadableLauncher" && e.Weight == 1.0);
        }

        [Fact]
        public void Fortress_caps_prototech_h2_engine_and_gas_generator_at_one_each()
        {
            var h2Group = GroupEntries("H Fortress H2 Engine");
            var gasGroup = GroupEntries("H Fortress Gas Generator");

            Assert.Contains(h2Group, e => e.TypeId == "HydrogenEngine" && e.SubtypeId == "LargePrototechReactor" && e.Weight == 1.0);
            Assert.Contains(gasGroup, e => e.TypeId == "OxygenGenerator" && e.SubtypeId == "LargeBlockPrototechOxygenGenerator" && e.Weight == 1.0);

            var fortress = XDocument.Load(Data("LargeBlockBeacon_Fortress_core.xml")).Root;
            var limits = fortress.Elements("BlockLimits").ToDictionary(l => (string)l.Element("Name"));

            Assert.True(limits.ContainsKey("H Fortress H2 Engine"));
            Assert.Equal(1, (int)limits["H Fortress H2 Engine"].Element("MaxCount"));
            Assert.Equal("ShutOff", (string)limits["H Fortress H2 Engine"].Element("PunishmentType"));
            Assert.Equal(new[] { "H Fortress H2 Engine" }, limits["H Fortress H2 Engine"].Elements("BlockGroups").Select(g => (string)g).ToArray());

            Assert.True(limits.ContainsKey("H Fortress Gas Generator"));
            Assert.Equal(1, (int)limits["H Fortress Gas Generator"].Element("MaxCount"));
            Assert.Equal("ShutOff", (string)limits["H Fortress Gas Generator"].Element("PunishmentType"));
            Assert.Equal(new[] { "H Fortress Gas Generator" }, limits["H Fortress Gas Generator"].Elements("BlockGroups").Select(g => (string)g).ToArray());
        }
    }
}
