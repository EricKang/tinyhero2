using UnityEngine;

namespace Highlands
{
    [ExecuteInEditMode]

    public class WindSettings : MonoBehaviour
    {
        //Wind variables
        [Header("Wind Settings")] public bool enableWind = true;
        [Range(0.0F, 5.0F)] public float force = 1.0f;
        [Range(0.0F, 5.0F)] public float speed = 1.0f;
        [Range(0.0F, 5.0F)] public float wavesScale = 1.0f;

        void Update()
        {
            //"Enable Wind" toggle
            if (enableWind == true) Shader.EnableKeyword("_RAYGlobalEnableWind");
            else Shader.DisableKeyword("_RAYGlobalEnableWind");

            //Set wind settings
            Shader.SetGlobalFloat("RAYGlobalWindForce", force);
            Shader.SetGlobalFloat("RAYGlobalWindSpeed", speed);
            Shader.SetGlobalFloat("RAYGlobalWavesScale", wavesScale);
        }
    }
}
