using CommandSystem;
using Exiled.API.Extensions;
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
using static HarmonyLib.Code;

namespace KruacentExiled.Commands
{
    [CommandHandler(typeof(RemoteAdminCommandHandler))]
    internal class SetInvisible : KECommand
    {
        public override string Command => "SetInvisible";

        public override string[] Aliases => new string[0];

        public override string Description => "set invis like chaos theory woaw";

        public override string[] Usage => new string[0];




        private FakeInvisibilityHandler FakeInvisibilityHandler => MainPlugin.FakeInvisibilityHandler;

        public override bool ExecuteCommand(ArraySegment<string> arguments, ICommandSender sender, out string response)
        {


            if (!Player.TryGet(sender, out Player playerSender))
            {
                response = "no player";
                return false;
            }

            List<ReferenceHub> list = RAUtils.ProcessPlayerIdOrNamesList(arguments, 0, out var _);
            if (list == null || list.Count == 0)
            {
                response = "Couldn't find any player(s) using the specified arguments.";
                return false;
            }


            foreach(ReferenceHub hub in list)
            {
                if(Player.TryGet(hub,out Player player))
                {
                    if (!FakeInvisibilityHandler.PlayerInvisible.Contains(player))
                    {
                        FakeInvisibilityHandler.MakeInvisible(player);
                        KELog.Debug("set invisible");
                    }
                    else
                    {
                        FakeInvisibilityHandler.RemoveInvisible(player);
                        KELog.Debug("set visible");
                    }
                }
            }


            NorthwoodLib.Pools.ListPool<ReferenceHub>.Shared.Return(list);

            response = "ok";
            return true;


        }
    }

}
