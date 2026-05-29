using UnityEngine;

namespace ConquerOnline.Systems
{
    /// <summary>
    /// Visual feedback light that appears at click location and fades out.
    /// Ported from old project's LuzClick.
    /// </summary>
    public class ClickLight : MonoBehaviour
    {
        public float duration = 0.5f;
        public float maxIntensity = 2f;

        private Light _light;
        private float _timer;

        private void Start()
        {
            _light = GetComponent<Light>();
            _timer = duration;
        }

        private void Update()
        {
            _timer -= Time.deltaTime;
            if (_light != null)
                _light.intensity = Mathf.Lerp(0f, maxIntensity, _timer / duration);

            if (_timer <= 0f)
                Destroy(gameObject);
        }

        /// <summary>
        /// Spawn a click light at the given position with specified color.
        /// </summary>
        public static void Spawn(Vector3 position, Color color)
        {
            var go = new GameObject("ClickLight");
            go.transform.position = position + Vector3.up * 0.1f;

            var light = go.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = color;
            light.intensity = 2f;
            light.range = 3f;

            go.AddComponent<ClickLight>();
        }
    }
}
