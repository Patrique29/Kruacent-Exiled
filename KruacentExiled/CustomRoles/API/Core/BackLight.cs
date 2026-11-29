using Exiled.API.Features.Toys;
using UnityEngine;
using Light = Exiled.API.Features.Toys.Light;


namespace KruacentExiled.CustomRoles.API.Core
{
    public abstract class BackLight : MonoBehaviour
    {
        private ReferenceHub _hub;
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
        protected virtual float Intensity { get; } = 2;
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
