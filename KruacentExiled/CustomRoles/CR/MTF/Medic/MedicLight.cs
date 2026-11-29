using Exiled.API.Features.Toys;
using KruacentExiled.CustomRoles.API.Core;
using UnityEngine;
using Light = Exiled.API.Features.Toys.Light;

namespace KruacentExiled.CustomRoles.CR.MTF.Medic
{
    public class MedicLight : BackLight
    {
        protected override Color32 LightColor => Color.green;
    }
}
