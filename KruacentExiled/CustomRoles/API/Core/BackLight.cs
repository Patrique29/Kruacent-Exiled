using Exiled.API.Features;
using UnityEngine;
using Light = Exiled.API.Features.Toys.Light;


namespace KruacentExiled.CustomRoles.API.Core
{

    /// <summary>
    /// Shows a blinking light behind a <see cref="Player"/>
    /// </summary>
    public abstract class BackLight : MonoBehaviour
    {
        /// <summary>
        /// The player with the light
        /// </summary>
        private ReferenceHub _hub;
        /// <summary>
        /// The blinking light
        /// </summary>
        private Light light;

        private void Start()
        {
            _hub = ReferenceHub.GetHub(gameObject);
            CreateLight();
        }

        private void CreateLight()
        {
            light = Light.Create(null, null, null, false);
            light.Transform.parent = _hub.transform;
            light.Transform.localPosition = Vector3.down / 3f + Vector3.back / 4f;


            light.Color = Color.red;
            light.LightType = LightType.Spot;
            light.Intensity = Intensity;
            light.Transform.localRotation = Quaternion.LookRotation(-_hub.transform.forward);
            light.SpotAngle = 111;
            light.MovementSmoothing = 0;
            light.Spawn();
        }


        private void OnDestroy()
        {
            light.Destroy();
        }



        private int timer = 0;
        /// <summary>
        /// Time in tick when the light toggle
        /// </summary>
        public virtual int TimeBetweenToggle { get; set; } = 100;
        /// <summary>
        /// Intensity of the light
        /// </summary>
        protected virtual float Intensity { get; } = 2;
        /// <summary>
        /// Color of the light
        /// </summary>
        protected virtual Color32 LightColor { get; }

        public void Update()
        {

            if (timer >= TimeBetweenToggle)
            {
                ToggleLight();
                timer = 0;
            }
            timer++;
        }

        /// <summary>
        /// Toggle the light between off and on
        /// </summary>
        public void ToggleLight()
        {
            if (light.Intensity == 0)
            {
                light.Intensity = Intensity;
            }
            else
            {
                light.Intensity = 0;
            }
        }
    }
}
