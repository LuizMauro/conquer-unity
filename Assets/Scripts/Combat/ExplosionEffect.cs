using UnityEngine;

namespace ConquerOnline.Combat
{
    /// <summary>
    /// Visual explosion effect that grows then fades out.
    /// </summary>
    public class ExplosionEffect : MonoBehaviour
    {
        private float _maxScale = 5f;
        private float _duration = 0.5f;
        private float _timer = 0f;
        private Renderer _renderer;
        private Color _startColor;

        public void Initialize(float maxScale, float duration = 0.5f)
        {
            _maxScale = maxScale;
            _duration = duration;
            _renderer = GetComponent<Renderer>();
            if (_renderer != null)
                _startColor = _renderer.material.color;
        }

        private void Update()
        {
            _timer += Time.deltaTime;
            float t = _timer / _duration;

            // Scale up quickly
            float scaleT = Mathf.Min(1f, t * 2f);
            transform.localScale = Vector3.one * Mathf.Lerp(0f, _maxScale, scaleT);

            // Fade out
            if (_renderer != null)
            {
                Color c = _startColor;
                c.a = _startColor.a * (1f - t);
                _renderer.material.color = c;
            }

            if (t >= 1f)
            {
                Destroy(gameObject);
            }
        }
    }
}
