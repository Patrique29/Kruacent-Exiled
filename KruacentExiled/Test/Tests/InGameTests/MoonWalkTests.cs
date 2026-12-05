using Exiled.API.Features;
using Exiled.API.Features.Items;
using Exiled.API.Features.Pools;
using KruacentExiled.CustomItems.API.Features;
using KruacentExiled.CustomItems.Items;
using KruacentExiled.Map.Others.BlackoutNDoor;
using KruacentExiled.Test.Attributes;
using MEC;
using ServerAchievementFramework.API.Feature;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace KruacentExiled.Test.Tests.InGameTests
{
    [TestClass]
    public class MoonWalkTests
    {

        private Npc thrower;
        private LowGravityGrenade grenade;
        private List<Npc> otherPlayers;
        private Achievement achievement;
        private Room room;
        [Setup]
        public void Setup()
        {
            otherPlayers = ListPool<Npc>.Pool.Get();
            thrower = Npc.Spawn("Thrower", PlayerRoles.RoleTypeId.ClassD);
            grenade = KECustomItem.Get<LowGravityGrenade>();
            achievement = Achievement.Get("MoonWalk", "kruacent_exiled");
            room = Room.Get(Exiled.API.Enums.RoomType.LczCafe);
        }

        [InGameTest]
        public IEnumerator<float> Solo_ReturnTrue()
        {

            yield return Timing.WaitForSeconds(1);
            grenade.Give(thrower);
            thrower.TryLookAtDirection(Vector3.down);
            thrower.Teleport(room.Position + UnityEngine.Vector3.up);

            yield return Timing.WaitForSeconds(1);

            thrower.ThrowItem(thrower.Items.First() as Throwable,false);

            yield return Timing.WaitForSeconds(5);

            bool result = achievement.HasUnlockedIt(thrower);

            Assert.IsTrue(result, "should have unlocked it");
        }

        [InGameTest]
        public IEnumerator<float> Multiple_ReturnTrue()
        {

            yield return Timing.WaitForSeconds(1);
            grenade.Give(thrower);
            thrower.TryLookAtDirection(Vector3.down);
            thrower.Teleport(room);

            CreateNpc(5,room);

            yield return Timing.WaitForSeconds(1);

            thrower.ThrowItem(thrower.Items.First() as Throwable, false);

            yield return Timing.WaitForSeconds(5);

            bool result = achievement.HasUnlockedIt(thrower);

            Assert.IsTrue(result, "should have unlocked it");
        }
        [InGameTest]
        public IEnumerator<float> ThrowerOnly_ReturnFalse()
        {

            yield return Timing.WaitForSeconds(1);
            grenade.Give(thrower);
            thrower.TryLookAtDirection(Vector3.down);

            CreateNpc(1, room);

            yield return Timing.WaitForSeconds(1);

            thrower.ThrowItem(thrower.Items.First() as Throwable, false);

            yield return Timing.WaitForSeconds(5);

            bool result = achievement.HasUnlockedIt(thrower);

            Assert.IsFalse(result, "shouldn't have unlocked it");
        }



        private void CreateNpc(int count,Room room)
        {
            for (int i = 0; i < count; i++)
            {
                otherPlayers.Add(Npc.Spawn("Player " + i, PlayerRoles.RoleTypeId.Scientist, room.Position + Vector3.up));
            }
        }

        [OnEnd]
        public void OnEnd()
        {
            thrower.Destroy();
            foreach(Npc player in otherPlayers)
            {
                player.Destroy();
            }

            achievement = null;
            thrower = null;
            ListPool<Npc>.Pool.Return(otherPlayers);
        }

    }
}
