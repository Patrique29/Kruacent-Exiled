using Exiled.API.Features;
using KruacentExiled.Map.Others.BlackoutNDoor;
using KruacentExiled.Test.Attributes;
using MEC;
using ServerAchievementFramework.API.Feature;
using System;
using System.Collections.Generic;
using System.Linq;

namespace KruacentExiled.Test.Tests.InGameTests
{
    [TestClass]
    public class TheKingOfSkillTests
    {
        private Npc player;
        private Npc otherPlayer;
        private Npc scp;
        private DoorStuck doorStuck;
        private Room roomEndRoom;
        private Room roomSurface;
        private Achievement achievement;


        public const float TimeAfterEndMapEvent = 2;

        [Setup]
        public void Setup()
        {
            roomEndRoom = Room.Get(Exiled.API.Enums.RoomType.LczCafe);
            roomSurface = Room.Get(Exiled.API.Enums.RoomType.Surface);
            achievement = Achievement.Get("TheKingOfSkill", "kruacent_exiled");
            doorStuck = new DoorStuck();
            player = Npc.Spawn("Player", PlayerRoles.RoleTypeId.ClassD);
            otherPlayer = Npc.Spawn("OtherPlayer", PlayerRoles.RoleTypeId.ClassD);
            scp = Npc.Spawn("SCP", PlayerRoles.RoleTypeId.Scp173);

            Respawn.PauseWaves();
        }

        [InGameTest]
        public IEnumerator<float> BothInValidRoom_ReturnTrue()
        {
            yield return Timing.WaitForSeconds(5);
            

            player.Teleport(roomEndRoom.Position + UnityEngine.Vector3.up);
            scp.Teleport(roomEndRoom.Position + UnityEngine.Vector3.up);
            yield return Timing.WaitForSeconds(1);
            doorStuck.StartWithCustomLock(roomEndRoom.Zone, -1, false);

            yield return Timing.WaitForSeconds(doorStuck.Duration+ TimeAfterEndMapEvent);

            bool result = achievement.HasUnlockedIt(player);

            Assert.IsTrue(result, "should have unlocked it");
        }


        [InGameTest]
        public IEnumerator<float> BothInDifferentRoom_ReturnFalse()
        {
            yield return Timing.WaitForSeconds(5);


            player.Teleport(roomEndRoom.Position + UnityEngine.Vector3.up);
            scp.Teleport(roomSurface.Position + UnityEngine.Vector3.up);

            yield return Timing.WaitForSeconds(1);

            doorStuck.StartWithCustomLock(roomEndRoom.Zone, -1, false);

            yield return Timing.WaitForSeconds(doorStuck.Duration + TimeAfterEndMapEvent);

            bool result = achievement.HasUnlockedIt(player);

            Assert.IsFalse(result, "shouldn't have unlocked it");
        }


        [InGameTest]
        public IEnumerator<float> SameRoomHumanDie_ReturnFalse()
        {
            yield return Timing.WaitForSeconds(5);


            player.Teleport(roomEndRoom.Position + UnityEngine.Vector3.up);
            scp.Teleport(roomEndRoom.Position + UnityEngine.Vector3.up);

            yield return Timing.WaitForSeconds(1);
            

            doorStuck.StartWithCustomLock(roomEndRoom.Zone, -1, false);

            yield return Timing.WaitForSeconds(5);

            player.Vaporize();

            yield return Timing.WaitForSeconds(doorStuck.Duration + TimeAfterEndMapEvent);

            bool result = achievement.HasUnlockedIt(player);

            Assert.IsFalse(result, "shouldn't have unlocked it");
        }


        [InGameTest]
        public IEnumerator<float> MultipleHuman_ReturnFalse()
        {
            yield return Timing.WaitForSeconds(5);


            player.Teleport(roomEndRoom.Position + UnityEngine.Vector3.up);
            otherPlayer.Teleport(roomEndRoom.Position + UnityEngine.Vector3.up);
            scp.Teleport(roomEndRoom.Position + UnityEngine.Vector3.up);

            yield return Timing.WaitForSeconds(1);


            doorStuck.StartWithCustomLock(roomEndRoom.Zone, -1, false);


            yield return Timing.WaitForSeconds(doorStuck.Duration + TimeAfterEndMapEvent);

            bool result = achievement.HasUnlockedIt(player);

            Assert.IsFalse(result, "shouldn't have unlocked it");
        }

        [InGameTest]
        public IEnumerator<float> InStartOutEnd_ReturnFalse()
        {
            yield return Timing.WaitForSeconds(5);


            player.Teleport(roomEndRoom.Position + UnityEngine.Vector3.up);
            scp.Teleport(roomEndRoom.Position + UnityEngine.Vector3.up);

            yield return Timing.WaitForSeconds(1);


            doorStuck.StartWithCustomLock(roomEndRoom.Zone, -1, false);


            yield return Timing.WaitForSeconds(5);

            player.Teleport(roomSurface.Position + UnityEngine.Vector3.up);

            yield return Timing.WaitForSeconds(doorStuck.Duration + TimeAfterEndMapEvent);

            bool result = achievement.HasUnlockedIt(player);

            Assert.IsFalse(result, "shouldn't have unlocked it");
        }

        [InGameTest]
        public IEnumerator<float> NormalSCP106_ReturnFalse()
        {
            scp.Role.Set(PlayerRoles.RoleTypeId.Scp106);

            yield return Timing.WaitForSeconds(5);


            player.Teleport(roomEndRoom.Position + UnityEngine.Vector3.up);
            scp.Teleport(roomEndRoom.Position + UnityEngine.Vector3.up);

            yield return Timing.WaitForSeconds(1);

            doorStuck.StartWithCustomLock(roomEndRoom.Zone, -1, false);


            yield return Timing.WaitForSeconds(5);

            player.Teleport(roomSurface.Position + UnityEngine.Vector3.up);

            yield return Timing.WaitForSeconds(doorStuck.Duration + TimeAfterEndMapEvent);

            bool result = achievement.HasUnlockedIt(player);

            Assert.IsFalse(result, "shouldn't have unlocked it");
        }


        [OnEnd]
        public void OnEnd()
        {
            player.Destroy();
            scp.Destroy();
            otherPlayer.Destroy();

            doorStuck = null;
            roomEndRoom = null;
            roomSurface = null;
            achievement = null;
            player = null;
            scp = null;
            otherPlayer = null;
        }
    }
}
