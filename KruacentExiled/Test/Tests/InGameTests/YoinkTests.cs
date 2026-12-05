using Exiled.API.Features;
using KruacentExiled.CustomRoles.API.Features;
using KruacentExiled.CustomRoles.CR.CustomSCPs;
using KruacentExiled.CustomRoles.CR.Human;
using KruacentExiled.Map.Others.BlackoutNDoor;
using KruacentExiled.Test.Attributes;
using MEC;
using ServerAchievementFramework.API.Feature;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KruacentExiled.Test.Tests.InGameTests
{
    [TestClass]
    public class YoinkTests
    {

        private Npc player;
        private Npc scp;
        private Achievement achievement;
        private KEAbilities ability;




        [Setup]
        public void Setup()
        {

            achievement = Achievement.Get("TheKingOfSkill", "kruacent_exiled");
            ability = KEAbilities.Get("Thief");


            player = Npc.Spawn("Player", PlayerRoles.RoleTypeId.ClassD);
            scp = Npc.Spawn("SCP");

            achievement = Achievement.Get("Yoink", "kruacent_exiled");

            Respawn.PauseWaves();
        }





        [InGameTest]
        public IEnumerator<float> Steal035_ReturnTrue()
        {

            yield return Timing.WaitForSeconds(1);
            KECustomRole.Get<SCP035>().AddRole(scp);
            KECustomRole.Get<MaladroitVoleur>().AddRole(player);
            yield return Timing.WaitForSeconds(1);
            player.Teleport(scp);
            ability.AddAbility(player);
            yield return Timing.WaitForSeconds(1);
            ability.UseAbility(player);
            yield return Timing.WaitForSeconds(2);
            bool result = achievement.HasUnlockedIt(player);

            Assert.IsTrue(result, "should have unlocked it");
        }

        [InGameTest]
        public IEnumerator<float> StealTutorial_ReturnFalse()
        {

            yield return Timing.WaitForSeconds(1);
            scp.Role.Set(PlayerRoles.RoleTypeId.Tutorial);
            KECustomRole.Get<MaladroitVoleur>().AddRole(player);
            yield return Timing.WaitForSeconds(1);
            player.Teleport(scp);
            ability.AddAbility(player);
            yield return Timing.WaitForSeconds(1);
            ability.UseAbility(player);
            yield return Timing.WaitForSeconds(2);
            bool result = achievement.HasUnlockedIt(player);

            Assert.IsFalse(result, "shouldn't have unlocked it");
        }
        [InGameTest]
        public IEnumerator<float> StealHuman_ReturnFalse()
        {

            yield return Timing.WaitForSeconds(1);
            scp.Role.Set(PlayerRoles.RoleTypeId.ChaosConscript);
            KECustomRole.Get<MaladroitVoleur>().AddRole(player);
            yield return Timing.WaitForSeconds(1);
            player.Teleport(scp);
            ability.AddAbility(player);
            yield return Timing.WaitForSeconds(1);
            ability.UseAbility(player);
            yield return Timing.WaitForSeconds(2);
            bool result = achievement.HasUnlockedIt(player);

            Assert.IsFalse(result, "shouldn't have unlocked it");
        }








    }
}
