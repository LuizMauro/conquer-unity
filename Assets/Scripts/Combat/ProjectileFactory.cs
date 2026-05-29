using UnityEngine;

namespace ConquerOnline.Combat
{
    /// <summary>
    /// Creates projectile GameObjects at runtime without requiring prefabs.
    /// Used as fallback when SkillData.projectilePrefab is null.
    /// </summary>
    public static class ProjectileFactory
    {
        /// <summary>
        /// Spawn a simple arrow-like projectile flying from origin towards a target.
        /// </summary>
        public static GameObject SpawnArrow(Vector3 origin, Transform target, int damage, GameObject owner, Color color)
        {
            var go = CreateArrowVisual(origin, color);
            go.name = "Arrow";

            // Add Rigidbody and Projectile component
            var rb = go.AddComponent<Rigidbody>();
            rb.useGravity = false;
            rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

            var col = go.GetComponent<Collider>();
            if (col != null) col.isTrigger = true;

            var proj = go.AddComponent<Projectile>();
            proj.Initialize(target, damage, owner);

            return go;
        }

        /// <summary>
        /// Spawn a projectile flying in a direction (no homing).
        /// </summary>
        public static GameObject SpawnDirectional(Vector3 origin, Vector3 targetPosition, int damage, GameObject owner, Color color)
        {
            var go = CreateArrowVisual(origin, color);
            go.name = "Projectile";

            var rb = go.AddComponent<Rigidbody>();
            rb.useGravity = false;
            rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

            var col = go.GetComponent<Collider>();
            if (col != null) col.isTrigger = true;

            var proj = go.AddComponent<Projectile>();
            proj.InitializeDirection(targetPosition, damage, owner);

            return go;
        }

        /// <summary>
        /// Spawn a piercing projectile.
        /// </summary>
        public static GameObject SpawnPiercing(Vector3 origin, Vector3 direction, int damage, float maxDistance, GameObject owner, Color color)
        {
            var go = CreateArrowVisual(origin, color);
            go.name = "PiercingProjectile";
            go.transform.localScale = new Vector3(0.2f, 0.2f, 1.2f); // longer arrow

            var rb = go.AddComponent<Rigidbody>();
            rb.useGravity = false;
            rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

            var col = go.GetComponent<Collider>();
            if (col != null) col.isTrigger = true;

            var proj = go.AddComponent<Projectile>();
            proj.InitializePiercing(direction, damage, maxDistance, owner);

            return go;
        }

        /// <summary>
        /// Spawn a meteor falling from above onto a target position.
        /// </summary>
        public static GameObject SpawnMeteor(Vector3 targetPosition, Color color)
        {
            // Spawn high above target
            Vector3 spawnPos = targetPosition + Vector3.up * 15f;

            var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            go.name = "Meteor";
            go.transform.position = spawnPos;
            go.transform.localScale = Vector3.one * 1.2f;

            var renderer = go.GetComponent<Renderer>();
            renderer.material.color = color;

            // Glow effect via emission
            renderer.material.EnableKeyword("_EMISSION");
            renderer.material.SetColor("_EmissionColor", color * 2f);

            // Make collider trigger so it doesn't block
            var col = go.GetComponent<Collider>();
            if (col != null) col.isTrigger = true;

            // Add falling behavior
            var faller = go.AddComponent<MeteorFall>();
            faller.Initialize(targetPosition);

            // Trail effect
            var trail = go.AddComponent<TrailRenderer>();
            trail.time = 0.3f;
            trail.startWidth = 0.8f;
            trail.endWidth = 0.1f;
            trail.material = renderer.material;
            trail.startColor = color;
            trail.endColor = new Color(color.r, color.g, color.b, 0f);

            return go;
        }

        /// <summary>
        /// Create the visual portion of an arrow (cube stretched into arrow shape).
        /// </summary>
        private static GameObject CreateArrowVisual(Vector3 origin, Color color)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.transform.position = origin;
            go.transform.localScale = new Vector3(0.15f, 0.15f, 0.8f); // elongated

            var renderer = go.GetComponent<Renderer>();
            renderer.material.color = color;

            // Glow
            renderer.material.EnableKeyword("_EMISSION");
            renderer.material.SetColor("_EmissionColor", color * 1.5f);

            // Use IgnoreRaycast layer so projectiles don't block click raycasts
            go.layer = LayerMask.NameToLayer("Ignore Raycast");

            return go;
        }
    }

    /// <summary>
    /// Makes a meteor fall vertically and spawn an explosion on impact.
    /// </summary>
    public class MeteorFall : MonoBehaviour
    {
        private Vector3 _targetPos;
        private float _fallSpeed = 25f;
        private bool _initialized = false;

        public void Initialize(Vector3 targetPos)
        {
            _targetPos = targetPos;
            _initialized = true;
            // Auto-cleanup after 3 seconds in case something goes wrong
            Destroy(gameObject, 3f);
        }

        private void Update()
        {
            if (!_initialized) return;

            // Fall straight down towards target
            transform.position = Vector3.MoveTowards(transform.position, _targetPos, _fallSpeed * Time.deltaTime);
            transform.Rotate(Vector3.up, 360f * Time.deltaTime);

            if (Vector3.Distance(transform.position, _targetPos) < 0.3f)
            {
                Destroy(gameObject);
            }
        }
    }
}
