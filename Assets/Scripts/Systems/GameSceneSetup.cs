using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using Unity.AI.Navigation;
using ConquerOnline.Core;
using ConquerOnline.Data;
using ConquerOnline.Player;
using ConquerOnline.Combat;
using ConquerOnline.Items;
using ConquerOnline.Enemies;
using ConquerOnline.UI;

namespace ConquerOnline.Systems
{
    /// <summary>
    /// Sets up the entire 3D game scene programmatically.
    /// Creates terrain, player, enemies, NavMesh, UI, and all required systems.
    /// </summary>
    public class GameSceneSetup : MonoBehaviour
    {
        [Header("Class Data")]
        [SerializeField] private ClassData[] classDataArray;

        [Header("Enemy Data")]
        [SerializeField] private EnemyData wolfData;
        [SerializeField] private EnemyData apeData;
        [SerializeField] private EnemyData eagleData;

        [Header("Item Data")]
        [SerializeField] private ItemData healthPotionData;
        [SerializeField] private ItemData manaPotionData;
        [SerializeField] private ItemData silverCoinData;


        [Header("Spawn Settings")]
        [SerializeField] private int maxSpawnEnemy = 100;


        private void Start()
        {
            SetupScene();
        }

        private void SetupScene()
        {
            // 1. Create 3D world
            CreateWorld();

            // 2. Bake NavMesh at runtime
            BakeNavMesh();

            // 3. Create player
            CreatePlayer();

            // 4. Create enemy spawners
            CreateEnemySpawners();

            // 5. Create HUD
            CreateHUD();

            // 6. Setup camera
            SetupCamera();

            // 7. Setup systems
            SetupSystems();

            // 8. Lighting
            SetupLighting();
        }

        private void CreateWorld()
        {
            // === GROUND: Grid cinza chumbo estilo dev/prototype ===
            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Ground";
            ground.transform.position = Vector3.zero;
            ground.transform.localScale = new Vector3(15, 1, 15); // 150x150 units

            var groundRenderer = ground.GetComponent<Renderer>();
            groundRenderer.material = CreateGridMaterial();

            // Mark ground as navigation static for NavMesh
            ground.isStatic = true;

            // === DECORATIONS ===
            CreateTrees();
            CreateRocks();
            CreateBuildings();

            // === BOUNDARIES (invisible walls) ===
            CreateBoundaries();
        }

        /// <summary>
        /// Creates a dark gray grid material programmatically (prototype/dev style).
        /// </summary>
        private Material CreateGridMaterial()
        {
            // Generate grid texture
            int texSize = 256;
            int gridSize = 32; // cells
            Texture2D gridTex = new Texture2D(texSize, texSize, TextureFormat.RGBA32, true);
            Color bgColor = new Color(0.22f, 0.22f, 0.25f); // Dark gray (chumbo)
            Color lineColor = new Color(0.35f, 0.35f, 0.38f); // Lighter gray lines
            int cellSize = texSize / gridSize;

            for (int y = 0; y < texSize; y++)
            {
                for (int x = 0; x < texSize; x++)
                {
                    bool isLine = (x % cellSize == 0) || (y % cellSize == 0);
                    gridTex.SetPixel(x, y, isLine ? lineColor : bgColor);
                }
            }

            gridTex.Apply();
            gridTex.filterMode = FilterMode.Point;
            gridTex.wrapMode = TextureWrapMode.Repeat;

            // Create material
            Material mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            if (mat.shader == null || mat.shader.name == "Hidden/InternalErrorShader")
            {
                // Fallback to standard if URP shader not found
                mat = new Material(Shader.Find("Standard"));
            }

            mat.mainTexture = gridTex;
            mat.mainTextureScale = new Vector2(15, 15); // Tile the texture across the plane
            mat.color = Color.white;
            mat.SetFloat("_Smoothness", 0.2f);

            return mat;
        }

        private void CreateTrees()
        {
            Vector3[] treePositions = {
                new Vector3(-15, 0, 12), new Vector3(-12, 0, 18), new Vector3(8, 0, 15),
                new Vector3(18, 0, 8), new Vector3(-18, 0, -5), new Vector3(12, 0, -12),
                new Vector3(-8, 0, -18), new Vector3(20, 0, 18), new Vector3(-20, 0, 15),
                new Vector3(5, 0, -20), new Vector3(-15, 0, -15), new Vector3(22, 0, -5)
            };

            var treeParent = new GameObject("Trees");

            foreach (var pos in treePositions)
            {
                CreateTree(pos, treeParent.transform);
            }
        }

        private void CreateTree(Vector3 position, Transform parent)
        {
            var tree = new GameObject("Tree");
            tree.transform.position = position;
            tree.transform.SetParent(parent);
            tree.isStatic = true;

            // Trunk (cylinder)
            var trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            trunk.name = "Trunk";
            trunk.transform.SetParent(tree.transform);
            trunk.transform.localPosition = new Vector3(0, 1.5f, 0);
            trunk.transform.localScale = new Vector3(0.4f, 1.5f, 0.4f);
            trunk.GetComponent<Renderer>().material.color = new Color(0.4f, 0.25f, 0.1f);
            trunk.isStatic = true;

            // Canopy (sphere)
            var canopy = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            canopy.name = "Canopy";
            canopy.transform.SetParent(tree.transform);
            canopy.transform.localPosition = new Vector3(0, 3.5f, 0);
            canopy.transform.localScale = new Vector3(3f, 3f, 3f);
            canopy.GetComponent<Renderer>().material.color = new Color(0.15f, 0.5f + Random.Range(0f, 0.15f), 0.1f);
            canopy.isStatic = true;

            // Collider on trunk for NavMesh obstacle
            // The primitive already has a collider
        }

        private void CreateRocks()
        {
            Vector3[] rockPositions = {
                new Vector3(-5, 0, 6), new Vector3(4, 0, -8), new Vector3(14, 0, 3),
                new Vector3(-4, 0, 14), new Vector3(10, 0, -16), new Vector3(-20, 0, -10)
            };

            var rockParent = new GameObject("Rocks");

            foreach (var pos in rockPositions)
            {
                var rock = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                rock.name = "Rock";
                rock.transform.position = pos + Vector3.up * 0.3f;
                rock.transform.localScale = new Vector3(
                    Random.Range(1f, 2f),
                    Random.Range(0.5f, 1f),
                    Random.Range(1f, 2f)
                );
                rock.transform.SetParent(rockParent.transform);
                rock.GetComponent<Renderer>().material.color = new Color(
                    Random.Range(0.4f, 0.6f),
                    Random.Range(0.4f, 0.55f),
                    Random.Range(0.4f, 0.5f)
                );
                rock.isStatic = true;
            }
        }

        private void CreateBuildings()
        {
            // Simple Chinese-style building placeholder (cubes)
            var buildingParent = new GameObject("Buildings");

            // Main building (pagoda style)
            CreatePagoda(new Vector3(0, 0, 25), buildingParent.transform);
            CreatePagoda(new Vector3(-25, 0, 0), buildingParent.transform);
        }

        private void CreatePagoda(Vector3 position, Transform parent)
        {
            var pagoda = new GameObject("Pagoda");
            pagoda.transform.position = position;
            pagoda.transform.SetParent(parent);
            pagoda.isStatic = true;

            // Base
            var baseObj = GameObject.CreatePrimitive(PrimitiveType.Cube);
            baseObj.transform.SetParent(pagoda.transform);
            baseObj.transform.localPosition = new Vector3(0, 1.5f, 0);
            baseObj.transform.localScale = new Vector3(5, 3, 5);
            baseObj.GetComponent<Renderer>().material.color = new Color(0.7f, 0.5f, 0.3f);
            baseObj.isStatic = true;

            // Roof (flattened cube, angled)
            var roof = GameObject.CreatePrimitive(PrimitiveType.Cube);
            roof.transform.SetParent(pagoda.transform);
            roof.transform.localPosition = new Vector3(0, 3.5f, 0);
            roof.transform.localScale = new Vector3(6, 0.5f, 6);
            roof.GetComponent<Renderer>().material.color = new Color(0.7f, 0.15f, 0.1f); // Red roof
            roof.isStatic = true;

            // Second floor
            var floor2 = GameObject.CreatePrimitive(PrimitiveType.Cube);
            floor2.transform.SetParent(pagoda.transform);
            floor2.transform.localPosition = new Vector3(0, 5f, 0);
            floor2.transform.localScale = new Vector3(3.5f, 2.5f, 3.5f);
            floor2.GetComponent<Renderer>().material.color = new Color(0.7f, 0.5f, 0.3f);
            floor2.isStatic = true;

            // Top roof
            var topRoof = GameObject.CreatePrimitive(PrimitiveType.Cube);
            topRoof.transform.SetParent(pagoda.transform);
            topRoof.transform.localPosition = new Vector3(0, 6.8f, 0);
            topRoof.transform.localScale = new Vector3(4.5f, 0.4f, 4.5f);
            topRoof.GetComponent<Renderer>().material.color = new Color(0.7f, 0.15f, 0.1f);
            topRoof.isStatic = true;
        }

        private void CreateBoundaries()
        {
            float size = 73f; // Match the larger 150x150 map
            float height = 5f;

            CreateWall("WallNorth", new Vector3(0, height / 2, size), new Vector3(size * 2, height, 1));
            CreateWall("WallSouth", new Vector3(0, height / 2, -size), new Vector3(size * 2, height, 1));
            CreateWall("WallEast", new Vector3(size, height / 2, 0), new Vector3(1, height, size * 2));
            CreateWall("WallWest", new Vector3(-size, height / 2, 0), new Vector3(1, height, size * 2));
        }

        private void CreateWall(string name, Vector3 position, Vector3 scale)
        {
            var wall = new GameObject(name);
            wall.transform.position = position;
            var col = wall.AddComponent<BoxCollider>();
            col.size = scale;
            wall.isStatic = true;
        }

        private void BakeNavMesh()
        {
            // Create a dedicated GameObject for NavMeshSurface that collects everything in the scene
            var surfaceGO = new GameObject("NavMeshSurface");
            var surface = surfaceGO.AddComponent<NavMeshSurface>();
            surface.collectObjects = CollectObjects.All;
            surface.useGeometry = NavMeshCollectGeometry.PhysicsColliders;
            surface.layerMask = ~0; // All layers
            surface.BuildNavMesh();

            Debug.Log("[GameSceneSetup] NavMesh bakeada com sucesso.");
        }

        private void CreatePlayer()
        {
            int classIndex = GameManager.Instance?.SelectedClassIndex ?? 0;
            ClassData selectedClass = null;

            if (classDataArray != null && classIndex < classDataArray.Length)
            {
                selectedClass = classDataArray[classIndex];
            }

            // Create player as capsule
            var playerGO = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            playerGO.name = "Player";
            playerGO.tag = "Player";
            playerGO.transform.position = new Vector3(0, 1f, 0);

            // Use IgnoreRaycast layer so the player's own collider doesn't block movement raycasts
            playerGO.layer = LayerMask.NameToLayer("Ignore Raycast");

            // Color based on class
            Color playerColor = selectedClass != null ? selectedClass.classColor : Color.cyan;
            playerGO.GetComponent<Renderer>().material.color = playerColor;

            // Remove default capsule collider and add a better one
            var defaultCol = playerGO.GetComponent<CapsuleCollider>();
            if (defaultCol != null)
            {
                defaultCol.height = 2f;
                defaultCol.radius = 0.4f;
                defaultCol.center = Vector3.zero;
            }

            // Add trigger collider for item pickup
            var triggerCol = playerGO.AddComponent<SphereCollider>();
            triggerCol.isTrigger = true;
            triggerCol.radius = 1.2f;

            // NavMeshAgent
            var agent = playerGO.AddComponent<NavMeshAgent>();
            agent.speed = selectedClass != null ? selectedClass.baseMoveSpeed : 5f;
            agent.angularSpeed = 720f;
            agent.acceleration = 20f;
            agent.stoppingDistance = 0.2f;
            agent.radius = 0.4f;
            agent.height = 2f;

            // Player components - add SkillManager BEFORE PlayerController so it's available in Start
            var stats = playerGO.AddComponent<PlayerStats>();
            var skillManager = playerGO.AddComponent<SkillManager>();
            var controller = playerGO.AddComponent<PlayerController>();

            // Initialize
            if (selectedClass != null)
            {
                stats.Initialize(selectedClass);
                skillManager.InitializeSkills(selectedClass);
            }

            // Warp player onto NavMesh to ensure it's connected
            NavMeshHit navHit;
            if (NavMesh.SamplePosition(playerGO.transform.position, out navHit, 5f, NavMesh.AllAreas))
            {
                agent.Warp(navHit.position);
            }
            else
            {
                Debug.LogWarning("[GameSceneSetup] Nao foi possivel posicionar o Player na NavMesh!");
            }

            // Set inventory reference
            InventoryManager.Instance?.SetPlayerStats(stats);

            // Add a small indicator above player head
            CreatePlayerIndicator(playerGO.transform);
        }

        private void CreatePlayerIndicator(Transform parent)
        {
            // Small sphere above head as "name plate" indicator
            var indicator = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            indicator.name = "Indicator";
            indicator.transform.SetParent(parent);
            indicator.transform.localPosition = new Vector3(0, 1.5f, 0);
            indicator.transform.localScale = Vector3.one * 0.2f;
            indicator.GetComponent<Renderer>().material.color = Color.green;
            indicator.GetComponent<Renderer>().material.SetFloat("_Glossiness", 1f);

            // Remove collider from indicator
            var col = indicator.GetComponent<Collider>();
            if (col != null) Destroy(col);
        }

        private void CreateEnemySpawners()
        {
            if (wolfData != null)
            {
                CreateSpawner("WolfSpawner", new Vector3(12, 0, 8), wolfData, maxSpawnEnemy, 12f);
                CreateSpawner("WolfSpawner2", new Vector3(-10, 0, -8), wolfData, maxSpawnEnemy, 12f);
            }

            if (apeData != null)
            {
                CreateSpawner("ApeSpawner", new Vector3(-18, 0, 12), apeData, maxSpawnEnemy, 10f);
            }

            if (eagleData != null)
            {
                CreateSpawner("EagleSpawner", new Vector3(18, 0, -15), eagleData, maxSpawnEnemy, 8f);
            }

            // Fallback placeholder enemies
            if (wolfData == null && apeData == null && eagleData == null)
            {
                CreatePlaceholderEnemies();
            }
        }

        private void CreateSpawner(string name, Vector3 position, EnemyData data, int maxCount, float radius)
        {
            var spawnerGO = new GameObject(name);
            spawnerGO.transform.position = position;

            var spawner = spawnerGO.AddComponent<EnemySpawner>();

            var field = typeof(EnemySpawner).GetField("enemyData",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            if (field != null) field.SetValue(spawner, data);

            var maxField = typeof(EnemySpawner).GetField("maxEnemies",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            if (maxField != null) maxField.SetValue(spawner, maxCount);

            var radiusField = typeof(EnemySpawner).GetField("spawnRadius",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            if (radiusField != null) radiusField.SetValue(spawner, radius);
        }

        private void CreatePlaceholderEnemies()
        {
            Vector3[] positions = {
                new Vector3(8, 1, 5), new Vector3(10, 1, 9), new Vector3(-6, 1, 7),
                new Vector3(-12, 1, -5), new Vector3(5, 1, -10), new Vector3(15, 1, 3)
            };

            Color[] colors = {
                new Color(0.6f, 0.3f, 0.1f),
                new Color(0.6f, 0.3f, 0.1f),
                new Color(0.5f, 0.2f, 0.5f),
                new Color(0.5f, 0.2f, 0.5f),
                new Color(0.7f, 0.7f, 0.2f),
                new Color(0.7f, 0.7f, 0.2f)
            };

            string[] names = { "Lobo", "Lobo", "Macaco", "Macaco", "Aguia", "Aguia" };

            for (int i = 0; i < positions.Length; i++)
            {
                CreatePlaceholderEnemy(names[i], positions[i], colors[i], 30 + i * 10, 5 + i * 2, 15 + i * 5);
            }
        }

        private void CreatePlaceholderEnemy(string name, Vector3 position, Color color, int hp, int atk, int xpReward)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            go.name = name;
            go.transform.position = position;
            go.tag = "Enemy";
            go.transform.localScale = new Vector3(0.7f, 0.9f, 0.7f);

            go.GetComponent<Renderer>().material.color = color;

            // NavMeshAgent
            var agent = go.AddComponent<NavMeshAgent>();
            agent.speed = 3f;
            agent.angularSpeed = 360f;
            agent.radius = 0.35f;
            agent.height = 1.8f;

            var damageable = go.AddComponent<Damageable>();
            damageable.Initialize(hp);

            var ai = go.AddComponent<PlaceholderEnemyAI>();
            ai.Initialize(name, atk, xpReward, 3f, 8f);
        }

        private void CreateHUD()
        {
            var hudGO = new GameObject("HUD");
            hudGO.AddComponent<HUDController>();

            // Combat log
            var logGO = new GameObject("CombatLog");
            var logCanvas = logGO.AddComponent<Canvas>();
            logCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            logCanvas.sortingOrder = 99;

            var logScaler = logGO.AddComponent<CanvasScaler>();
            logScaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            logScaler.referenceResolution = new Vector2(1920, 1080);

            logGO.AddComponent<GraphicRaycaster>();

            // Log container
            var container = new GameObject("LogContainer");
            container.transform.SetParent(logGO.transform, false);
            var containerRect = container.AddComponent<RectTransform>();
            containerRect.anchorMin = new Vector2(1, 0);
            containerRect.anchorMax = new Vector2(1, 0);
            containerRect.pivot = new Vector2(1, 0);
            containerRect.anchoredPosition = new Vector2(-20, 60);
            containerRect.sizeDelta = new Vector2(350, 120);

            var vlg = container.AddComponent<VerticalLayoutGroup>();
            vlg.childAlignment = TextAnchor.LowerRight;
            vlg.spacing = 2;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            var combatLog = logGO.AddComponent<CombatLogUI>();
            var containerField = typeof(CombatLogUI).GetField("messageContainer",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            if (containerField != null) containerField.SetValue(combatLog, container.transform);
        }

        private void SetupCamera()
        {
            var mainCam = Camera.main;
            if (mainCam != null)
            {
                mainCam.orthographic = false;
                mainCam.fieldOfView = 45f;
                mainCam.nearClipPlane = 0.3f;
                mainCam.farClipPlane = 200f;
                mainCam.backgroundColor = new Color(0.15f, 0.15f, 0.18f); // Dark to match grid
                mainCam.transform.position = new Vector3(0, 12, -8);
                mainCam.transform.eulerAngles = new Vector3(55, 0, 0);

                var follow = mainCam.gameObject.AddComponent<CameraFollow>();

                // Wire up map reference for bounds calculation
                var ground = GameObject.Find("Ground");
                if (ground != null)
                {
                    var mapField = typeof(CameraFollow).GetField("mapObject",
                        System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                    if (mapField != null) mapField.SetValue(follow, ground);
                }
            }
        }

        private void SetupSystems()
        {
            var cursorGO = new GameObject("CursorManager");
            cursorGO.AddComponent<CursorManager>();

            var xpGO = new GameObject("ExperienceManager");
            xpGO.AddComponent<ExperienceManager>();

            var saveGO = new GameObject("SaveSystem");
            saveGO.AddComponent<SaveSystem>();
        }

        private void SetupLighting()
        {
            // Directional light (sun)
            var existingLight = FindObjectOfType<Light>();
            if (existingLight == null)
            {
                var lightGO = new GameObject("Directional Light");
                var light = lightGO.AddComponent<Light>();
                light.type = LightType.Directional;
                light.color = new Color(1f, 0.95f, 0.85f);
                light.intensity = 1.2f;
                light.shadows = LightShadows.Soft;
                lightGO.transform.eulerAngles = new Vector3(50, -30, 0);
            }

            // Ambient light
            RenderSettings.ambientLight = new Color(0.3f, 0.35f, 0.4f);
        }
    }
}
