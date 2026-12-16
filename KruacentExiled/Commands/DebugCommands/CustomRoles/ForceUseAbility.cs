using CommandSystem;
using CustomPlayerEffects;
using Exiled.API.Features;
using KE.Utils.API.Commands;
using KE.Utils.API.Features;
using KruacentExiled.CustomRoles.API.Features;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utils;

namespace KruacentExiled.Commands.DebugCommands.CustomRoles
{
    [CommandHandler(typeof(RemoteAdminCommandHandler))]
    internal class ForceUseAbility : KECommand
    {
        public override string Command => "ForceUseAbility";

        public override string[] Aliases => new string[0];

        public override string Description => "force use an ability";

        public override string[] Usage => new string[0];


        public override bool ExecuteCommand(ArraySegment<string> arguments, ICommandSender sender, out string response)
        {

            List<ReferenceHub> list = RAUtils.ProcessPlayerIdOrNamesList(arguments, 0, out var _);
            if (list == null || list.Count == 0)
            {
                response = "Couldn't find any player(s) using the specified arguments.";
                return false;
            }


            foreach (ReferenceHub hub in list)
            {
                if (Player.TryGet(hub, out Player player))
                {
                    KEAbilities.UseSelected(player);
                }
            }




            response = "ok";
            return true;
        }
    }

}
