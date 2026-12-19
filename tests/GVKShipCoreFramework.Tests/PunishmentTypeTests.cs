using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using SETestKit.Testing;

namespace GVKShipCoreFramework.Tests
{
    public class PunishmentTypeTests
    {
        static string Data(string name) => ModPaths.Content("Data", name);

        static XElement LoadRoot(string file) => XDocument.Load(Data(file)).Root;

        public static IEnumerable<object[]> AllPlayerCoreFiles() => new[]
        {
            new object[] { "LargeBlockBeacon_core.xml" },
            new object[] { "SmallBlockBeacon_core.xml" },
            new object[] { "LargeBlockBeacon_MediumCore_core.xml" },
            new object[] { "LargeBlockBeacon_HeavyCore_core.xml" },
            new object[] { "LargeBlockBeacon_SupportCore_core.xml" },
            new object[] { "LargeBlockBeacon_Fortress_core.xml" },
            new object[] { "LargeBlockBeacon_ShieldCore_core.xml" },
            new object[] { "LargeBlockBeacon_Pipeline_core.xml" },
            new object[] { "LargeBlockBeacon_Scrap_core.xml" },
            new object[] { "SmallBlockBeacon_Scrap_core.xml" },
        };

        public static IEnumerable<object[]> SplitWarheadCoreFiles() => new[]
        {
            new object[] { "LargeBlockBeacon_Pipeline_core.xml" },
            new object[] { "LargeBlockBeacon_ShieldCore_core.xml" },
            new object[] { "LargeBlockBeacon_Scrap_core.xml" },
            new object[] { "SmallBlockBeacon_Scrap_core.xml" },
        };

        public static IEnumerable<object[]> NpcCoreFiles() => new[]
        {
            new object[] { "LargeBlockBeacon_NPC_core.xml" },
            new object[] { "SmallBlockBeacon_NPC_core.xml" },
            new object[] { "LargeBlockBeacon_NPCNoConceal_core.xml" },
            new object[] { "SmallBlockBeacon_NPCNoConceal_core.xml" },
            new object[] { "DisposableNpcBeaconLarge_core.xml" },
            new object[] { "DisposableNpcBeaconSmall_core.xml" },
        };

        [Theory]
        [MemberData(nameof(AllPlayerCoreFiles))]
        public void Every_player_core_limit_uses_shutoff_except_warhead_limits_which_keep_damage(string file)
        {
            var limits = LoadRoot(file).Elements("BlockLimits").ToList();
            Assert.NotEmpty(limits);

            var warheadLimitCount = 0;
            var shutOffLimitCount = 0;

            foreach (var limit in limits)
            {
                var name = (string)limit.Element("Name");
                var groups = limit.Elements("BlockGroups").Select(g => (string)g).ToArray();
                var punishment = (string)limit.Element("PunishmentType");

                if (groups.Length == 1 && groups[0] == "H Warheads")
                {
                    warheadLimitCount++;
                    Assert.True(punishment == "Damage", $"{file} limit '{name}' must keep Damage for warheads, found '{punishment}'");
                }
                else
                {
                    shutOffLimitCount++;
                    Assert.True(punishment == "ShutOff", $"{file} limit '{name}' must use ShutOff, found '{punishment}'");
                }
            }

            Assert.Equal(1, warheadLimitCount);
            Assert.True(shutOffLimitCount > 0, $"{file} has no ShutOff limits");
        }

        [Theory]
        [MemberData(nameof(SplitWarheadCoreFiles))]
        public void Restricted_warhead_cores_split_warheads_out_of_restricted(string file)
        {
            var limits = LoadRoot(file).Elements("BlockLimits").ToDictionary(l => (string)l.Element("Name"));

            var restricted = limits["Restricted"];
            var restrictedGroups = restricted.Elements("BlockGroups").Select(g => (string)g).ToArray();
            Assert.DoesNotContain("H Warheads", restrictedGroups);
            Assert.Equal("ShutOff", (string)restricted.Element("PunishmentType"));

            Assert.True(limits.ContainsKey("Restricted Warheads"), $"{file} missing Restricted Warheads limit");
            var warheads = limits["Restricted Warheads"];
            Assert.Equal(new[] { "H Warheads" }, warheads.Elements("BlockGroups").Select(g => (string)g).ToArray());
            Assert.Equal(0, (int)warheads.Element("MaxCount"));
            Assert.Equal("Damage", (string)warheads.Element("PunishmentType"));
        }

        [Fact]
        public void No_core_keeps_damage_on_restricted_and_warheads()
        {
            var limits = LoadRoot("ShipCoreConfig_No_Core.xml").Elements("BlockLimits").ToDictionary(l => (string)l.Element("Name"));

            Assert.Equal("Damage", (string)limits["Restricted"].Element("PunishmentType"));
            Assert.Equal("Damage", (string)limits["H Warheads"].Element("PunishmentType"));
            Assert.Equal("ShutOff", (string)limits["Restricted Tools"].Element("PunishmentType"));
        }

        [Theory]
        [MemberData(nameof(NpcCoreFiles))]
        public void Npc_cores_have_no_block_limits(string file)
        {
            Assert.Empty(LoadRoot(file).Elements("BlockLimits"));
        }
    }
}
