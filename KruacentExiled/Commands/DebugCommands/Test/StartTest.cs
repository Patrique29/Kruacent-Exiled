using CommandSystem;
using KE.Utils.API.Commands;
using KE.Utils.API.Features;
using KruacentExiled.CustomRoles.API.Features;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace KruacentExiled.Commands.DebugCommands.Test
{
    [CommandHandler(typeof(GameConsoleCommandHandler))]
    internal class StartTest : KECommand
    {
        public override string Command => "StartTest";

        public override string[] Aliases => new string[] { "st" };

        public override string Description => "Start all tests";

        public override string[] Usage => new string[] { "<Unit,InGame,Both>" };

        public const string Both = "BOTH";

        public override bool ExecuteCommand(ArraySegment<string> arguments, ICommandSender sender, out string response)
        {
            string arg = string.Empty;

            if (arguments.Count >= 1)
            {
                arg = arguments.At(0);
            }

            switch (arg)
            {
                case "UNIT":
                case "U":
                    MainPlugin.TestHandler.StartUnitTest();
                    break;
                case "INGAME":
                case "IG":
                    MainPlugin.TestHandler.StartInGameTest();
                    break;
                case "BOTH": 
                case "B":
                default:
                    MainPlugin.TestHandler.Start();
                    break;

            }
            response = "ok";
            return true;


        }
    }
}
