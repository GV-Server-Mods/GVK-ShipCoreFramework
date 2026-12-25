using System;
using System.Collections.Generic;
using Sandbox.ModAPI;
using VRage.Game.Components;
using VRage.Game.ModAPI;

namespace GVKShipCoreTests
{
    // Test only: setk's own "faction join" moves the host, and a dedicated server has no host player.
    [MySessionComponentDescriptor(MyUpdateOrder.NoUpdate)]
    public class FactionCommands : SETestKit.ModCommands
    {
        protected override void Register()
        {
            On("joinfaction", "joinfaction <client|client2> <TAG>", "puts a joined player in a faction, as accepting their request does", words =>
            {
                int number = words[0] == "client" ? 1 : int.Parse(words[0].Substring("client".Length));
                ulong steamId = MyAPIGateway.Multiplayer.ServerId + (ulong)number;
                var players = new List<IMyPlayer>();
                MyAPIGateway.Players.GetPlayers(players, p => p.SteamUserId == steamId);
                if (players.Count == 0)
                    throw new Exception(words[0] + " has not joined");
                IMyFaction faction = MyAPIGateway.Session.Factions.TryGetFactionByTag(words[1]);
                if (faction == null)
                    throw new Exception("no faction " + words[1]);
                MyAPIGateway.Session.Factions.AddPlayerToFaction(players[0].IdentityId, faction.FactionId);
                return null;
            });
        }
    }
}
