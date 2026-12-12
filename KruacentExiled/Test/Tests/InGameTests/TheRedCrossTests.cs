using Exiled.API.Features;
using Exiled.API.Features.Items;
using KE.Utils.API.Features;
using KruacentExiled.CustomItems.API.Features;
using KruacentExiled.CustomItems.Items;
using KruacentExiled.Test.Attributes;
using MEC;
using ServerAchievementFramework.API.Feature;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static HarmonyLib.Code;


namespace KruacentExiled.Test.Tests.InGameTests
{
    [TestClass]
    public class TheRedCrossTests
    {

        private Npc player;
        private Npc scp;
        private Achievement achievement;
        private Defibrillator item;
        [Setup]
        public void Setup()
        {
            player = Npc.Spawn("Player", PlayerRoles.RoleTypeId.ClassD);
            scp = Npc.Spawn("SCP");
            achievement = Achievement.Get("TheRedCross", "kruacent_exiled");
            item = KECustomItem.Get<Defibrillator>();
        }



        [InGameTest]
        public IEnumerator<float> ReviveScp173_ReturnTrue()
        {
            yield return Timing.WaitForSeconds(1);
            scp.Role.Set(PlayerRoles.RoleTypeId.Scp173);
            yield return Timing.WaitForSeconds(1);
            player.Teleport(scp);
            item.Give(player);
            player.TryLookAtDirection(Vector3.down);
            yield return Timing.WaitForSeconds(1);

            scp.Kill(Exiled.API.Enums.DamageType.AK);

            yield return Timing.WaitForSeconds(.5f);
            player.CurrentItem = player.Items.First();

            yield return Timing.WaitForSeconds(.5f);
            (player.CurrentItem as Usable).Use();

            yield return Timing.WaitForSeconds(5);
            bool result = achievement.HasUnlockedIt(player);

            Assert.IsTrue(result, "should have unlocked it");
        }

        [InGameTest]
        public IEnumerator<float> ReviveHuman_ReturnFalse()
        {
            yield return Timing.WaitForSeconds(1);
            scp.Role.Set(PlayerRoles.RoleTypeId.ChaosConscript);
            yield return Timing.WaitForSeconds(1);
            player.Teleport(scp);
            item.Give(player);
            player.TryLookAtDirection(Vector3.down);
            yield return Timing.WaitForSeconds(1);

            scp.Kill(Exiled.API.Enums.DamageType.AK);

            yield return Timing.WaitForSeconds(.5f);
            KELog.Debug("count item=" + player.Items.Count);
            player.CurrentItem = player.Items.First();

            yield return Timing.WaitForSeconds(.5f);
            (player.CurrentItem as Usable).Use();

            yield return Timing.WaitForSeconds(5);
            bool result = achievement.HasUnlockedIt(player);

            Assert.IsFalse(result, "shouldn't have unlocked it");
        }





        [OnEnd]
        public void OnEnd()
        {
            player.Destroy();
            scp.Destroy();
        }


    }
}
