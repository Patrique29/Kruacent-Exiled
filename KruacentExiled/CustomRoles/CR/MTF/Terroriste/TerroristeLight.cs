using Exiled.API.Extensions;
using Exiled.API.Features;
using Exiled.API.Features.Toys;
using KruacentExiled.CustomRoles.API.Core;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using Light = Exiled.API.Features.Toys.Light;

namespace KruacentExiled.CustomRoles.CR.MTF.Terroriste
{
    public class TerroristeLight : BackLight
    {
        protected override Color32 LightColor => Color.red;
    }
}
