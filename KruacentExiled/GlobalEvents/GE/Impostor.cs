using Player = Exiled.API.Features.Player;
using System.Collections.Generic;
using MEC;
using System.Linq;
using Exiled.API.Extensions;
using Exiled.API.Features;
using GlobalEventFramework.API.Interfaces;
using GlobalEventFramework.API.Enums;
using GlobalEventFramework.API.Features;
using PlayerRoles;

namespace KruacentExiled.GlobalEvents.GE
{
    public class Impostor : GlobalEvent, IAsyncStart
    {

        public const string GlobalEventName = "Impostor";
        public override string Name { get; set; } = GlobalEventName;
        public override string Description { get; } = "Ne vous fiez pas aux apparences !";
        public override string[] AltDescription => new string[]
        {
            "sussy"
        };
        public override int DefaultWeightedChance { get; } = 2;

        public override ImpactLevel ImpactLevel => ImpactLevel.High;

        public IEnumerator<float> Start()
        {
            _originalNicknames = new List<string>();
            _originalRoles = new List<RoleTypeId>();
            while (!Round.IsEnded)
            {
                yield return Timing.WaitForSeconds(UnityEngine.Random.Range(180, 300));

                ChangingHumanApparence();
                ChangingSCPApparence();
            }
        }

        public override void Init()
        {
            _currentFakeRole = new Dictionary<Player, RoleTypeId>();
            base.Init();
        }
        public override void Destroy()
        {
            _currentFakeRole.Clear();
            _currentFakeRole = null;
            base.Destroy();
        }


        
        /// <summary>
        /// Return the current appearance role of the player
        /// </summary>
        /// <param name="player"></param>
        /// <returns>return <see cref="RoleTypeId.None"/> when the player is not found</returns>
        public static RoleTypeId GetFakeRole(Player player)
        {
            _currentFakeRole.TryGetValue(player, out RoleTypeId result);
            return result;
        }

        private List<string> _originalNicknames;
        private List<RoleTypeId> _originalRoles;

        private static Dictionary<Player, RoleTypeId> _currentFakeRole = null;

        private void ChangingHumanApparence()
        {
            // Liste des joueurs vivants
            List<Player> playerInServer = Player.List.Where(p => !p.IsNPC && p.IsAlive && !p.IsScp).ToList();

            if (playerInServer.Count < 2)
            {
                Log.Warn("Pas assez de joueurs vivants pour effectuer un échange !");
                return;
            }

            // Debug : afficher la liste initiale des joueurs avec leurs rôles
            Log.Debug("===== Liste des joueurs avant permutation =====");

            playerInServer.ForEach(p => Log.Debug($"{p.Nickname} ({p.Role})"));

            // Mélanger la liste des joueurs
            playerInServer.ShuffleList();

            // Copier les données actuelles des joueurs

            _originalNicknames.Clear();
            _originalRoles.Clear();

            foreach (Player player in Player.Enumerable)
            {
                _originalNicknames.Add(player.Nickname);
                _originalRoles.Add(player.Role.Type);
            }
            RoleTypeId nextRole;
            Player currentPlayer;
            _currentFakeRole.Clear();

            // Permutation circulaire des rôles et pseudonymes
            for (int i = 0; i < playerInServer.Count; i++)
            {
                int nextIndex = (i + 1) % playerInServer.Count;
                currentPlayer = playerInServer[i];

                nextRole = _originalRoles[nextIndex];
                currentPlayer.ChangeAppearance(nextRole);
                _currentFakeRole.Add(currentPlayer,nextRole);

                playerInServer[i].DisplayNickname = _originalNicknames[nextIndex];
            }

            // Debug : afficher les correspondances après permutation
            Log.Debug("===== Correspondances après permutation =====");
            for (int i = 0; i < playerInServer.Count; i++)
            {
                int nextIndex = (i + 1) % playerInServer.Count;
                Log.Debug($"{_originalNicknames[i]} ({_originalRoles[i]}) -> {_originalNicknames[nextIndex]} ({_originalRoles[nextIndex]})");
            }
        }

        private void ChangingSCPApparence()
        {
            Player randomHumanPlayer = Player.List.Where(p => !p.IsNPC && p.IsAlive && !p.IsScp).ToList().GetRandomValue();

            Player randomScpPlayer = Player.List.Where(p => !p.IsNPC && p.IsAlive && p.IsScp).ToList().GetRandomValue();

            randomScpPlayer.ChangeAppearance(randomHumanPlayer.Role);
        }
    }
}