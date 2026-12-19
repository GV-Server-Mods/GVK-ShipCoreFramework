using System.Collections.Generic;
using System.Xml.Linq;
using SETestKit.Testing;

namespace GVKShipCoreFramework.Tests
{
    public class FactionCeilingTests
    {
        static string Data(string name) => ModPaths.Content("Data", name);

        static XElement LoadRoot(string file) => XDocument.Load(Data(file)).Root;

        public static IEnumerable<object[]> CappedCores() => new[]
        {
            new object[] { "LargeBlockBeacon_HeavyCore_core.xml", 4 },
            new object[] { "LargeBlockBeacon_SupportCore_core.xml", 2 },
            new object[] { "LargeBlockBeacon_Fortress_core.xml", 2 },
            new object[] { "LargeBlockBeacon_ShieldCore_core.xml", 2 },
            new object[] { "LargeBlockBeacon_Pipeline_core.xml", 6 },
        };

        public static IEnumerable<object[]> UncappedPlayerCores() => new[]
        {
            new object[] { "LargeBlockBeacon_core.xml" },
            new object[] { "SmallBlockBeacon_core.xml" },
            new object[] { "LargeBlockBeacon_MediumCore_core.xml" },
            new object[] { "LargeBlockBeacon_Scrap_core.xml" },
            new object[] { "SmallBlockBeacon_Scrap_core.xml" },
        };

        public static IEnumerable<object[]> NpcAndNoCoreFiles() => new[]
        {
            new object[] { "LargeBlockBeacon_NPC_core.xml" },
            new object[] { "SmallBlockBeacon_NPC_core.xml" },
            new object[] { "LargeBlockBeacon_NPCNoConceal_core.xml" },
            new object[] { "SmallBlockBeacon_NPCNoConceal_core.xml" },
            new object[] { "DisposableNpcBeaconLarge_core.xml" },
            new object[] { "DisposableNpcBeaconSmall_core.xml" },
            new object[] { "ShipCoreConfig_No_Core.xml" },
        };

        [Theory]
        [MemberData(nameof(CappedCores))]
        public void Capped_player_cores_carry_their_per_faction_ceilings(string file, int expectedMaxPerFaction)
        {
            var root = LoadRoot(file);
            Assert.Equal(expectedMaxPerFaction, (int)root.Element("MaxPerFaction"));
            Assert.Equal(-1, (int)root.Element("MaxPerPlayer"));
            Assert.Equal(-1, (int)root.Element("FactionPlayersNeededPerCore"));
        }

        [Theory]
        [MemberData(nameof(UncappedPlayerCores))]
        public void Uncapped_player_cores_leave_max_per_faction_at_minus_one(string file)
        {
            var root = LoadRoot(file);
            Assert.Equal(-1, (int)root.Element("MaxPerFaction"));
            Assert.Equal(-1, (int)root.Element("MaxPerPlayer"));
            Assert.Equal(-1, (int)root.Element("FactionPlayersNeededPerCore"));
        }

        [Theory]
        [MemberData(nameof(NpcAndNoCoreFiles))]
        public void Npc_cores_and_no_core_leave_max_per_faction_uncapped(string file)
        {
            var root = LoadRoot(file);
            Assert.Equal(-1, (int)root.Element("MaxPerFaction"));
        }
    }
}
