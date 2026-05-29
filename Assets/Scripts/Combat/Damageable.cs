using UnityEngine;
using ConquerOnline.Core;

namespace ConquerOnline.Combat
{
    /// <summary>
    /// Component that makes a GameObject able to receive damage.
    /// 3D version using MeshRenderer for flash effect.
    /// </summary>
    public class Damageable : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private bool isEnemy = true;
        [SerializeField] private int maxHP = 100;

        public int CurrentHP { get; private set; }
        public int MaxHP => maxHP;
        public bool IsDead => CurrentHP <= 0;
        public bool IsEnemy => isEnemy;

        // Events
        public System.Action<int, int> OnHPChanged;
        public System.Action<GameObject> OnDeath;
        public System.Action<int> OnDamaged;

        private Renderer _renderer;
        private Color _originalColor;
        private MaterialPropertyBlock _propBlock;

        private void Awake()
        {
            CurrentHP = maxHP;
            _renderer = GetComponentInChildren<Renderer>();
            _propBlock = new MaterialPropertyBlock();

            if (_renderer != null)
                _originalColor = _renderer.material.color;
        }

        /// <summary>
        /// Initialize HP (used by EnemyAI to set from EnemyData).
        /// </summary>
        public void Initialize(int hp)
        {
            maxHP = hp;
            CurrentHP = hp;
            OnHPChanged?.Invoke(CurrentHP, maxHP);
        }

        /// <summary>
        /// Apply damage to this entity.
        /// </summary>
        public void TakeDamage(int damage, GameObject attacker = null)
        {
            if (IsDead) return;

            int actualDamage = Mathf.Max(1, damage);
            CurrentHP = Mathf.Max(0, CurrentHP - actualDamage);

            OnDamaged?.Invoke(actualDamage);
            OnHPChanged?.Invoke(CurrentHP, maxHP);

            // Flash red on hit
            if (_renderer != null)
                StartCoroutine(FlashDamage());

            // Spawn damage number
            SpawnDamageNumber(actualDamage);

            if (IsDead)
            {
                OnDeath?.Invoke(attacker);
            }
        }

        /// <summary>
        /// Heal this entity.
        /// </summary>
        public void Heal(int amount)
        {
            if (IsDead) return;
            CurrentHP = Mathf.Min(maxHP, CurrentHP + amount);
            OnHPChanged?.Invoke(CurrentHP, maxHP);
        }

        private System.Collections.IEnumerator FlashDamage()
        {
            if (_renderer == null) yield break;

            _renderer.material.color = Color.red;
            yield return new WaitForSeconds(0.1f);
            _renderer.material.color = _originalColor;
        }

        private void SpawnDamageNumber(int damage)
        {
            // Create floating 3D text
            var go = new GameObject("DamageNumber");
            go.transform.position = transform.position + Vector3.up * 2f;

            var textMesh = go.AddComponent<TextMesh>();
            textMesh.text = damage.ToString();
            textMesh.fontSize = 48;
            textMesh.characterSize = 0.1f;
            textMesh.alignment = TextAlignment.Center;
            textMesh.anchor = TextAnchor.MiddleCenter;
            textMesh.color = isEnemy ? Color.yellow : Color.red;

            // Face camera
            go.AddComponent<FaceCamera>();

            // Add floating animation
            var floater = go.AddComponent<DamageNumberFloat>();
            floater.Initialize();
        }
    }

    /// <summary>
    /// Makes a GameObject always face the camera (billboard effect).
    /// </summary>
    public class FaceCamera : MonoBehaviour
    {
        private void LateUpdate()
        {
            if (Camera.main != null)
            {
                transform.rotation = Camera.main.transform.rotation;
            }
        }
    }

    /// <summary>
    /// Simple floating animation for damage numbers.
    /// </summary>
    public class DamageNumberFloat : MonoBehaviour
    {
        private float _lifetime = 1.5f;
        private float _timer = 0f;
        private float _floatSpeed = 2f;
        private TextMesh _textMesh;

        public void Initialize()
        {
            _textMesh = GetComponent<TextMesh>();
        }

        private void Update()
        {
            _timer += Time.deltaTime;
            transform.position += Vector3.up * _floatSpeed * Time.deltaTime;

            if (_textMesh != null)
            {
                Color c = _textMesh.color;
                c.a = 1f - (_timer / _lifetime);
                _textMesh.color = c;
            }

            if (_timer >= _lifetime)
            {
                Destroy(gameObject);
            }
        }
    }
}
