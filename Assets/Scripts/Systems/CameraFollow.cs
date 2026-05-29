using UnityEngine;

namespace ConquerOnline.Systems
{
    /// <summary>
    /// Conquer Online style camera: isometric angle, scroll zoom, smooth follow with map bounds.
    /// Ported from old project's CameraConquer.
    /// </summary>
    public class CameraFollow : MonoBehaviour
    {
        [Header("Target")]
        [SerializeField] private Transform target;

        [Header("Camera Angle")]
        [SerializeField] private float angleX = 55f;
        [SerializeField] private float distance = 15f;
        [SerializeField] private float minDistance = 5f;
        [SerializeField] private float maxDistance = 25f;

        [Header("Smoothing")]
        [SerializeField] private float smoothness = 5f;
        [SerializeField] private float zoomSpeed = 10f;

        [Header("Map Bounds (auto-detected from Ground)")]
        [SerializeField] private GameObject mapObject;
        [SerializeField] private float boundsMargin = 3f;

        private float _baseHeight;
        private Vector2 _minBoundsXZ;
        private Vector2 _maxBoundsXZ;
        private bool _hasBounds = false;

        private void Start()
        {
            if (target != null)
                _baseHeight = target.position.y;

            // Auto-detect map bounds from the Ground GameObject
            if (mapObject == null)
            {
                mapObject = GameObject.Find("Ground");
            }

            CalculateMapBounds();
        }

        private void CalculateMapBounds()
        {
            if (mapObject == null) return;

            var renderer = mapObject.GetComponent<Renderer>();
            if (renderer == null) return;

            Vector3 center = renderer.bounds.center;
            Vector3 extents = renderer.bounds.extents;

            _minBoundsXZ = new Vector2(center.x - extents.x + boundsMargin, center.z - extents.z + boundsMargin);
            _maxBoundsXZ = new Vector2(center.x + extents.x - boundsMargin, center.z + extents.z - boundsMargin);
            _hasBounds = true;
        }

        private void LateUpdate()
        {
            if (target == null)
            {
                var player = GameObject.FindGameObjectWithTag("Player");
                if (player != null)
                {
                    target = player.transform;
                    _baseHeight = target.position.y;
                }
                return;
            }

            // Mouse scroll zoom
            float scroll = Input.GetAxis("Mouse ScrollWheel");
            distance -= scroll * zoomSpeed;
            distance = Mathf.Clamp(distance, minDistance, maxDistance);

            // Calculate position with isometric angle
            Quaternion rotation = Quaternion.Euler(angleX, 0f, 0f);
            Vector3 offset = rotation * new Vector3(0f, 0f, -distance);

            // Target ground position with bounds clamp
            Vector3 targetGround = new Vector3(target.position.x, _baseHeight, target.position.z);

            if (_hasBounds)
            {
                targetGround.x = Mathf.Clamp(targetGround.x, _minBoundsXZ.x, _maxBoundsXZ.x);
                targetGround.z = Mathf.Clamp(targetGround.z, _minBoundsXZ.y, _maxBoundsXZ.y);
            }

            Vector3 desiredPosition = targetGround + offset;

            // Smooth follow
            transform.position = Vector3.Lerp(transform.position, desiredPosition, smoothness * Time.deltaTime);
            transform.rotation = rotation;
        }

        public void SetTarget(Transform newTarget)
        {
            target = newTarget;
            if (target != null)
                _baseHeight = target.position.y;
        }
    }
}
