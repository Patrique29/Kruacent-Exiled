using Exiled.API.Features;
using Exiled.API.Features.Pools;
using KruacentExiled.Test.Attributes;
using MEC;
using Mirror;
using NetworkManagerUtils.Dummies;
using PlayerRoles.Ragdolls;
using ServerAchievementFramework.API.Feature;
using System.Collections.Generic;
using UnityEngine;

namespace KruacentExiled.Test.Tests.InGameTests
{
    [TestClass]
    public class BlitzNeckTests
    {
        private Achievement achievement;
        private Npc scp;
        private List<Npc> otherPlayers;
        [Setup]
        public void Setup()
        {
            otherPlayers = ListPool<Npc>.Pool.Get();
            achievement = Achievement.Get("BlitzNeck", "kruacent_exiled");
            scp = Npc.Spawn("Scp", PlayerRoles.RoleTypeId.Scp173);
        }

        [InGameTest]
        public IEnumerator<float> Kill5In10Seconds_ReturnTrue()
        {
            yield return Timing.WaitForSeconds(1);
            Vector3 oldPosition = scp.Position + Vector3.up;
            scp.TryMoveRelative(Vector3.back, .5f);
            
            yield return Timing.WaitForSeconds(1);

            int numberNpc = 5;
            CreateNpc(numberNpc, oldPosition);

            yield return Timing.WaitForSeconds(2);

            List<DummyAction> actions = DummyActionCollector.ServerGetActions(scp.ReferenceHub);


            //from CommandSystem.Commands.RemoteAdmin.Dummies.ActionDummyCommand
            bool flag = false;
            string module = "Scp173SnapAbility";
            string action = "Shoot->Click";
            
            foreach (DummyAction item2 in actions)
            {
                string text3 = item2.Name.Replace(' ', '_');
                if (item2.Action == null)
                {
                    flag = text3 == module;
                }
                else if (flag && text3 == action)
                {

                    for (int i = 0; i < numberNpc; i++)
                    {
                        item2.Action();
                        yield return Timing.WaitForSeconds(.1f);
                    }

                }
            }

            
            yield return Timing.WaitForSeconds(.5f);

            bool result = achievement.HasUnlockedIt(scp);
            Assert.IsTrue(result, "should have unlocked it");
        }

        [InGameTest]
        public IEnumerator<float> Kill5In25Seconds_ReturnTrue()
        {
            yield return Timing.WaitForSeconds(1);
            Vector3 oldPosition = scp.Position + Vector3.up;
            scp.TryMoveRelative(Vector3.back, .5f);

            yield return Timing.WaitForSeconds(1);

            int numberNpc = 5;
            CreateNpc(numberNpc, oldPosition);

            yield return Timing.WaitForSeconds(2);

            List<DummyAction> actions = DummyActionCollector.ServerGetActions(scp.ReferenceHub);


            //from CommandSystem.Commands.RemoteAdmin.Dummies.ActionDummyCommand
            bool flag = false;
            string module = "Scp173SnapAbility";
            string action = "Shoot->Click";

            foreach (DummyAction item2 in actions)
            {
                string text3 = item2.Name.Replace(' ', '_');
                if (item2.Action == null)
                {
                    flag = text3 == module;
                }
                else if (flag && text3 == action)
                {

                    for (int i = 0; i < numberNpc-1; i++)
                    {
                        item2.Action();
                        yield return Timing.WaitForSeconds(.1f);
                    }
                    yield return Timing.WaitForSeconds(25f);
                    item2.Action();
                }
            }


            yield return Timing.WaitForSeconds(.5f);

            bool result = achievement.HasUnlockedIt(scp);
            Assert.IsFalse(result, "shouldn't have unlocked it");
        }



        private void CreateNpc(int count, Vector3 position)
        {
            for (int i = 0; i < count; i++)
            {
                otherPlayers.Add(Npc.Spawn("Player " + i, PlayerRoles.RoleTypeId.Scientist, position));
            }
        }
        [OnEnd]
        public void OnEnd()
        {
            scp.Destroy();
            foreach (Npc player in otherPlayers)
            {
                player.Destroy();
            }
            BasicRagdoll[] ragdolls = UnityEngine.Object.FindObjectsByType<BasicRagdoll>(FindObjectsSortMode.None);
            
            foreach(BasicRagdoll ragdoll in ragdolls)
            {
                NetworkServer.Destroy(ragdoll.gameObject);
            }


            achievement = null;
            scp = null;
            ListPool<Npc>.Pool.Return(otherPlayers);
        }

    }
}
