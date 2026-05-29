using UnityEngine;

namespace ConquerOnline.UI
{
    /// <summary>
    /// Controls the minimap camera that follows the player from above.
    /// 3D version - top-down orthographic view.
    /// </summary>
    public class MinimapCamera : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private float height = 40f;
        [SerializeField] private float orthoSize = 20f;

        private Transform _target;
        private Camera _camera;

        private void Awake()
        {
            _camera = GetComponent<Camera>();
            if (_camera == null)
                _camera = gameObject.AddComponent<Camera>();

            _camera.orthographic = true;
            _camera.orthographicSize = orthoSize;
            _camera.clearFlags = CameraClearFlags.SolidColor;
            _camera.backgroundColor = new Color(0.1f, 0.1f, 0.15f, 1f);

            // Look straight down
            transform.eulerAngles = new Vector3(90, 0, 0);

            if (_camera.targetTexture == null)
            {
                RenderTexture rt = new RenderTexture(256, 256, 16);
                rt.name = "MinimapRT";
                _camera.targetTexture = rt;
            }
        }

        private void LateUpdate()
        {
            if (_target == null)
            {
                var player = GameObject.FindGameObjectWithTag("Player");
                if (player != null)
                    _target = player.transform;
                return;
            }

            transform.position = new Vector3(_target.position.x, height, _target.position.z);
        }

        public RenderTexture GetRenderTexture()
        {
            return _camera?.targetTexture;
        }
    }
}
