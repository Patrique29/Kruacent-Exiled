using Exiled.API.Extensions;
using Exiled.API.Features;
using InventorySystem.Items.Firearms.Modules.Scp127;
using PlayerRoles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KruacentExiled
{
    /// <summary>
    /// Handle the fake invisibility (fake set role as spectator)
    /// </summary>
    public class FakeInvisibilityHandler
    {
        private List<Player> _playerInvisible = new List<Player>();


        public IReadOnlyCollection<Player> PlayerInvisible => _playerInvisible;

        /// <summary>
        /// Make a player invisible
        /// </summary>
        /// <param name="player"></param>
        public void MakeInvisible(Player player)
        {
            if (!PlayerInvisible.Contains(player))
            {
                player.ChangeAppearance(PlayerRoles.RoleTypeId.Spectator, true);
                _playerInvisible.Add(player);
            }            
        }

        /// <summary>
        /// Remove the invisible and set the player to its true role
        /// </summary>
        /// <param name="player"></param>
        public void RemoveInvisible(Player player)
        {
            byte unitId = 0;
            if (player.Role.Base is HumanRole human)
            {
                human.UnitNameId = unitId;
            }
            RemoveInvisibleWithRole(player,player.Role.Type, unitId);
        }

        /// <summary>
        /// Remove the invisible and set the player to an other role appearance
        /// </summary>
        /// <param name="player"></param>
        public void RemoveInvisibleWithRole(Player player,RoleTypeId role,byte unitId)
        {
            if (PlayerInvisible.Contains(player))
            {
                player.ChangeAppearance(role, true,unitId);
                _playerInvisible.Remove(player);
            }
        }

        public void RemoveAll()
        {
            foreach(Player player in PlayerInvisible)
            {
                if (player.IsConnected)
                {
                    RemoveInvisible(player);
                }
                else
                {
                    _playerInvisible.Remove(player);
                }
            }
        }








    }
}
