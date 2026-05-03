using UnityEngine;

namespace PS2DC
{
    /// <summary>
    /// シーンに何も置かれていなくても、起動時に自動でプレイヤー・カメラ・街・ライトを生成する。
    /// シーンファイルを最小に保ちつつ、Unityで開いて Play すれば即座にダーククロニクル風の街が現れる。
    /// </summary>
    public static class Bootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Init()
        {
            if (GameObject.Find("__PS2DC_World") != null) return;

            var world = new GameObject("__PS2DC_World");

            var townGo = new GameObject("Town");
            townGo.transform.SetParent(world.transform);
            townGo.AddComponent<TownGenerator>();

            var sun = new GameObject("Sun");
            sun.transform.SetParent(world.transform);
            sun.transform.rotation = Quaternion.Euler(38f, -40f, 0f);
            var light = sun.AddComponent<Light>();
            light.type = LightType.Directional;
            light.color = new Color(1.0f, 0.92f, 0.78f);
            light.intensity = 1.05f;
            light.shadows = LightShadows.Soft;
            sun.AddComponent<DayNightCycle>();

            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
            RenderSettings.ambientSkyColor    = new Color(0.45f, 0.55f, 0.70f);
            RenderSettings.ambientEquatorColor = new Color(0.55f, 0.50f, 0.42f);
            RenderSettings.ambientGroundColor  = new Color(0.20f, 0.18f, 0.16f);
            RenderSettings.fog = true;
            RenderSettings.fogColor = new Color(0.78f, 0.72f, 0.62f);
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogStartDistance = 25f;
            RenderSettings.fogEndDistance = 95f;

            var player = new GameObject("Player");
            player.transform.SetParent(world.transform);
            player.transform.position = new Vector3(0f, 1.0f, -8f);
            player.AddComponent<PlayerController>();

            var camRoot = new GameObject("CameraRig");
            camRoot.transform.SetParent(world.transform);
            var camGo = new GameObject("MainCamera");
            camGo.tag = "MainCamera";
            camGo.transform.SetParent(camRoot.transform);
            var cam = camGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.78f, 0.72f, 0.62f);
            cam.fieldOfView = 55f;
            cam.nearClipPlane = 0.1f;
            cam.farClipPlane = 200f;
            camGo.AddComponent<AudioListener>();
            var follow = camGo.AddComponent<ThirdPersonCamera>();
            follow.target = player.transform;
            camGo.AddComponent<PS2RetroEffect>();
        }
    }
}
