using Exiled.API.Features;
using Exiled.API.Features.Pools;
using Exiled.API.Features.Toys;
using Exiled.Events.EventArgs.Map;
using Exiled.Events.EventArgs.Player;
using KruacentExiled.CustomItems.API.Interface;
using MEC;
using PlayerRoles;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

namespace KruacentExiled.CustomItems.Items.ItemEffects
{
    public class HealZoneEffect : CustomItemEffect
    {
        private readonly float _maxHeal;
        private readonly float _time;
        private readonly float _cooldown;
        private readonly float _zoneSize;

        /// <summary>
        /// Creates a new instances of HealZoneEffect
        /// </summary>
        /// <param name="maxHeal">the max amout of heal per player</param>
        /// <param name="time">The time the zone is spawned in seconds</param>
        /// <param name="cooldown">The time between two 1 HP heal of a player in the zone</param>
        public HealZoneEffect(float maxHeal = 100, float timeSpawned = 20,float cooldown = .1f, float zoneSize = 5f)
        {
            _maxHeal = maxHeal;
            _time = timeSpawned;
            _cooldown = cooldown;
            _zoneSize = zoneSize;
        }


        public override void Effect(UsedItemEventArgs ev)
        {
            SetZone(ev.Player, ev.Player.Position);
        }
        public override void Effect(DroppingItemEventArgs ev)
        {
            SetZone(ev.Player, ev.Player.Position);
        }

        public override void Effect(ExplodingGrenadeEventArgs ev)
        {
            SetZone(ev.Player, ev.Position);
        }

        private void SetZone(Player player, Vector3 position)
        {
            Player playerThrowingGrenade = player;
            Vector3 healZonePosition = position;
            Primitive zone = Primitive.Create(PrimitiveType.Cylinder, healZonePosition, null, new Vector3(_zoneSize, 0.01f, _zoneSize), false);
            zone.Collidable = false;
            zone.Visible = true;
            zone.Spawn();

            zone.Color = Color.green;

            Timing.RunCoroutine(HealZoneHeal(zone.Position, playerThrowingGrenade, zone, _time));
        }

        private IEnumerator<float> HealZoneHeal(Vector3 wallPosition, Player playerThrowingGrenade,Primitive zone, float time)
        {
            Dictionary<Player, int> playerHealedAmounts = UnityEngine.Pool.DictionaryPool<Player, int>.Get();

            Team team = playerThrowingGrenade.Role.Team;
            try
            {
                while (time > 0)
                {
                    foreach (Player player in Player.Enumerable)
                    {
                        if (IsPointInZone(player.Position, wallPosition, _zoneSize))
                        {
                            if (team == player.Role.Team)
                            {
                                if (!playerHealedAmounts.ContainsKey(player))
                                {
                                    playerHealedAmounts[player] = 0;
                                }
                                if (playerHealedAmounts[player] <= _maxHeal)
                                {
                                    player.Heal(1);
                                    playerHealedAmounts[player] += 1;
                                }
                            }
                        }
                    }
                    time -= _cooldown;
                    yield return Timing.WaitForSeconds(_cooldown);
                }
            }
            finally
            {
                zone.Destroy();
                UnityEngine.Pool.DictionaryPool<Player, int>.Release(playerHealedAmounts);
            }
        }

        internal static bool IsPointInZone(Vector3 point, Vector3 zonePosition, float radius)
        {
            Vector3 offset = point - zonePosition;
            offset.y = 0;

            return offset.sqrMagnitude <= (radius * radius) / 4;
        }
    }
}
