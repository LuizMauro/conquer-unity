using UnityEngine;

namespace ConquerOnline.Combat
{
    /// <summary>
    /// Projectile behavior for arrows, fireballs, and other ranged attacks.
    /// 3D version using Rigidbody and OnTriggerEnter.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public class Projectile : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private float speed = 15f;
        [SerializeField] private float lifetime = 5f;
        [SerializeField] private bool destroyOnHit = true;
        [SerializeField] private GameObject hitEffectPrefab;

        private Transform _target;
        private Vector3 _direction;
        private int _damage;
        private GameObject _owner;
        private bool _isPiercing = false;
        private float _maxDistance = 20f;
        private Vector3 _startPosition;
        private Rigidbody _rb;

        private enum ProjectileMode { Homing, Directional, Piercing }
        private ProjectileMode _mode = ProjectileMode.Homing;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody>();
            _rb.useGravity = false;
            _rb.freezeRotation = true;
            _rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            _startPosition = transform.position;

            // Make sure collider is trigger
            var col = GetComponent<Collider>();
            if (col != null) col.isTrigger = true;
        }

        /// <summary>
        /// Initialize as homing projectile targeting a transform.
        /// </summary>
        public void Initialize(Transform target, int damage, GameObject owner)
        {
            _target = target;
            _damage = damage;
            _owner = owner;
            _mode = ProjectileMode.Homing;
            Destroy(gameObject, lifetime);
        }

        /// <summary>
        /// Initialize as directional projectile moving towards a position.
        /// </summary>
        public void InitializeDirection(Vector3 targetPosition, int damage, GameObject owner)
        {
            _direction = (targetPosition - transform.position).normalized;
            _damage = damage;
            _owner = owner;
            _mode = ProjectileMode.Directional;

            // Rotate to face direction
            if (_direction.magnitude > 0.01f)
                transform.rotation = Quaternion.LookRotation(_direction);

            Destroy(gameObject, lifetime);
        }

        /// <summary>
        /// Initialize as piercing projectile that passes through enemies.
        /// </summary>
        public void InitializePiercing(Vector3 direction, int damage, float maxDistance, GameObject owner)
        {
            _direction = direction.normalized;
            _damage = damage;
            _owner = owner;
            _maxDistance = maxDistance;
            _isPiercing = true;
            _mode = ProjectileMode.Piercing;
            destroyOnHit = false;

            if (_direction.magnitude > 0.01f)
                transform.rotation = Quaternion.LookRotation(_direction);

            Destroy(gameObject, lifetime);
        }

        private void FixedUpdate()
        {
            switch (_mode)
            {
                case ProjectileMode.Homing:
                    MoveHoming();
                    break;
                case ProjectileMode.Directional:
                case ProjectileMode.Piercing:
                    MoveDirectional();
                    break;
            }
        }

        private void MoveHoming()
        {
            if (_target == null)
            {
                Destroy(gameObject);
                return;
            }

            Vector3 targetPos = _target.position + Vector3.up; // Aim at center mass
            Vector3 direction = (targetPos - transform.position).normalized;
            _rb.linearVelocity = direction * speed;

            if (direction.magnitude > 0.01f)
                transform.rotation = Quaternion.LookRotation(direction);
        }

        private void MoveDirectional()
        {
            _rb.linearVelocity = _direction * speed;

            if (_isPiercing)
            {
                float traveled = Vector3.Distance(_startPosition, transform.position);
                if (traveled >= _maxDistance)
                {
                    Destroy(gameObject);
                }
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.gameObject == _owner) return;

            // Ignore other projectiles
            if (other.GetComponent<Projectile>() != null) return;

            var damageable = other.GetComponent<Damageable>();
            if (damageable != null && !damageable.IsDead && damageable.IsEnemy)
            {
                damageable.TakeDamage(_damage, _owner);

                if (hitEffectPrefab != null)
                {
                    var effect = Instantiate(hitEffectPrefab, transform.position, Quaternion.identity);
                    Destroy(effect, 1f);
                }

                if (destroyOnHit)
                {
                    Destroy(gameObject);
                }
            }
        }
    }
}
