using UnityEngine;

namespace PS2DC
{
    /// <summary>
    /// 太陽光の角度・色をゆっくり変化させ、ダーククロニクル風の朝〜夕方の温かい色味を作る。
    /// </summary>
    public class DayNightCycle : MonoBehaviour
    {
        public float secondsPerDay = 480f;
        public float startHour = 9.5f;

        private Light _light;
        private float _hour;

        private void Awake()
        {
            _light = GetComponent<Light>();
            _hour = startHour;
        }

        private void Update()
        {
            _hour += (24f / secondsPerDay) * Time.deltaTime;
            if (_hour >= 24f) _hour -= 24f;

            // 太陽の角度（東→西）
            float sunAngle = (_hour / 24f) * 360f - 90f;
            transform.rotation = Quaternion.Euler(sunAngle, -40f, 0);

            // 色温度（朝/昼/夕で変化）
            Color warm   = new Color(1.00f, 0.78f, 0.55f);
            Color noon   = new Color(1.00f, 0.96f, 0.88f);
            Color sunset = new Color(1.00f, 0.62f, 0.40f);
            Color night  = new Color(0.30f, 0.38f, 0.55f);

            Color c;
            if (_hour < 6f || _hour > 20f) c = night;
            else if (_hour < 9f) c = Color.Lerp(warm, noon, (_hour - 6f) / 3f);
            else if (_hour < 16f) c = noon;
            else if (_hour < 19f) c = Color.Lerp(noon, sunset, (_hour - 16f) / 3f);
            else c = Color.Lerp(sunset, night, (_hour - 19f) / 1f);

            if (_light != null)
            {
                _light.color = c;
                _light.intensity = (_hour > 6f && _hour < 20f) ? 1.05f : 0.35f;
            }

            // フォグ色も時間に追従
            RenderSettings.fogColor = Color.Lerp(RenderSettings.fogColor, c * 0.85f, 2f * Time.deltaTime);
        }
    }
}
