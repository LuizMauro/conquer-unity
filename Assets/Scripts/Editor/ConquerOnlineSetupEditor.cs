#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using ConquerOnline.Data;

namespace ConquerOnline.EditorTools
{
    /// <summary>
    /// Editor utility to automatically set up the Conquer Online MVP project.
    /// Creates ScriptableObjects, scenes, and configures everything.
    /// </summary>
    public class ConquerOnlineSetupEditor : EditorWindow
    {
        [MenuItem("Conquer Online/Setup MVP Project")]
        public static void ShowWindow()
        {
            GetWindow<ConquerOnlineSetupEditor>("CO2 Setup");
        }

        [MenuItem("Conquer Online/Create All ScriptableObjects")]
        public static void CreateAllScriptableObjects()
        {
            CreateFolders();
            CreateSkillData();
            CreateClassData();
            CreateEnemyData();
            CreateItemData();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[Conquer Online] All ScriptableObjects created successfully!");
        }

        [MenuItem("Conquer Online/Create Scenes")]
        public static void CreateScenes()
        {
            CreateBootScene();
            CreateMenuScene();
            CreateGameScene();
            Debug.Log("[Conquer Online] All scenes created! Add them to Build Settings.");
        }

        private void OnGUI()
        {
            GUILayout.Label("Conquer Online 2.0 - MVP Setup", EditorStyles.boldLabel);
            GUILayout.Space(10);

            GUILayout.Label("Este assistente configura todo o projeto automaticamente.", EditorStyles.wordWrappedLabel);
            GUILayout.Space(20);

            if (GUILayout.Button("1. Criar Pastas e ScriptableObjects", GUILayout.Height(30)))
            {
                CreateAllScriptableObjects();
            }

            GUILayout.Space(10);

            if (GUILayout.Button("2. Criar Cenas (Boot, Menu, Game)", GUILayout.Height(30)))
            {
                CreateScenes();
            }

            GUILayout.Space(10);

            if (GUILayout.Button("3. Configurar Tags", GUILayout.Height(30)))
            {
                SetupTags();
            }

            GUILayout.Space(20);
            GUILayout.Label("Apos executar os 3 passos:", EditorStyles.boldLabel);
            GUILayout.Label("- Adicione as cenas ao Build Settings (File > Build Settings)");
            GUILayout.Label("- Ordem: BootScene, MenuScene, GameScene");
            GUILayout.Label("- Pressione Play na BootScene para testar!");
        }

        private static void CreateFolders()
        {
            CreateFolderIfNotExists("Assets/ScriptableObjects");
            CreateFolderIfNotExists("Assets/ScriptableObjects/Classes");
            CreateFolderIfNotExists("Assets/ScriptableObjects/Skills");
            CreateFolderIfNotExists("Assets/ScriptableObjects/Enemies");
            CreateFolderIfNotExists("Assets/ScriptableObjects/Items");
            CreateFolderIfNotExists("Assets/Prefabs");
            CreateFolderIfNotExists("Assets/Prefabs/Projectiles");
        }

        private static void CreateFolderIfNotExists(string path)
        {
            if (!AssetDatabase.IsValidFolder(path))
            {
                string parent = System.IO.Path.GetDirectoryName(path).Replace("\\", "/");
                string folder = System.IO.Path.GetFileName(path);
                AssetDatabase.CreateFolder(parent, folder);
            }
        }

        private static void CreateSkillData()
        {
            // Superman (Warrior)
            var superman = ScriptableObject.CreateInstance<SkillData>();
            superman.skillName = "Superman";
            superman.description = "Entra em estado de furia, aumentando ATK em 50% por 8 segundos.";
            superman.skillType = SkillType.SelfBuff;
            superman.targetType = SkillTargetType.Self;
            superman.cooldown = 15f;
            superman.manaCost = 15;
            superman.duration = 8f;
            superman.attackBuffMultiplier = 1.5f;
            superman.unlockLevel = 1;
            superman.skillColor = new Color(1f, 0.84f, 0f);
            AssetDatabase.CreateAsset(superman, "Assets/ScriptableObjects/Skills/SupermanSkill.asset");

            // Whirlwind (Warrior)
            var whirlwind = ScriptableObject.CreateInstance<SkillData>();
            whirlwind.skillName = "Whirlwind";
            whirlwind.description = "Gira com a espada causando dano em area ao redor.";
            whirlwind.skillType = SkillType.AreaOfEffect;
            whirlwind.targetType = SkillTargetType.Self;
            whirlwind.cooldown = 12f;
            whirlwind.manaCost = 20;
            whirlwind.damageMultiplier = 1.2f;
            whirlwind.areaRadius = 2.5f;
            whirlwind.unlockLevel = 10;
            whirlwind.skillColor = new Color(0.8f, 0.8f, 0.8f);
            AssetDatabase.CreateAsset(whirlwind, "Assets/ScriptableObjects/Skills/WhirlwindSkill.asset");

            // Scatter (Archer)
            var scatter = ScriptableObject.CreateInstance<SkillData>();
            scatter.skillName = "Scatter";
            scatter.description = "Dispara 1 flecha para cada inimigo proximo (raio de 6 unidades).";
            scatter.skillType = SkillType.MultiProjectile;
            scatter.targetType = SkillTargetType.AllEnemiesInRange;
            scatter.cooldown = 0.5f;
            scatter.manaCost = 0;
            scatter.damageMultiplier = 0.8f;
            scatter.range = 10f;
            scatter.unlockLevel = 1;
            scatter.skillColor = new Color(0.3f, 0.9f, 0.3f);
            AssetDatabase.CreateAsset(scatter, "Assets/ScriptableObjects/Skills/ScatterSkill.asset");

            // Piercing Arrow (Archer)
            var piercing = ScriptableObject.CreateInstance<SkillData>();
            piercing.skillName = "Piercing Arrow";
            piercing.description = "Flecha perfurante que atravessa todos os inimigos em linha reta.";
            piercing.skillType = SkillType.PiercingLine;
            piercing.targetType = SkillTargetType.Enemy;
            piercing.cooldown = 10f;
            piercing.manaCost = 18;
            piercing.damageMultiplier = 1.3f;
            piercing.range = 10f;
            piercing.unlockLevel = 10;
            piercing.skillColor = new Color(0.5f, 1f, 0.5f);
            AssetDatabase.CreateAsset(piercing, "Assets/ScriptableObjects/Skills/PiercingArrowSkill.asset");

            // Fire Meteor (Taoist)
            var fireMeteor = ScriptableObject.CreateInstance<SkillData>();
            fireMeteor.skillName = "Fire Meteor";
            fireMeteor.description = "Invoca um meteoro que cai na posicao do mouse, causando dano em area.";
            fireMeteor.skillType = SkillType.AreaOfEffect;
            fireMeteor.targetType = SkillTargetType.Ground;
            fireMeteor.cooldown = 10f;
            fireMeteor.manaCost = 25;
            fireMeteor.damageMultiplier = 1.5f;
            fireMeteor.areaRadius = 3f;
            fireMeteor.unlockLevel = 1;
            fireMeteor.skillColor = new Color(1f, 0.3f, 0f);
            AssetDatabase.CreateAsset(fireMeteor, "Assets/ScriptableObjects/Skills/FireMeteorSkill.asset");

            // Healing Wave (Taoist)
            var healingWave = ScriptableObject.CreateInstance<SkillData>();
            healingWave.skillName = "Healing Wave";
            healingWave.description = "Cura o jogador em 40% da vida maxima.";
            healingWave.skillType = SkillType.Heal;
            healingWave.targetType = SkillTargetType.Self;
            healingWave.cooldown = 20f;
            healingWave.manaCost = 30;
            healingWave.damageMultiplier = 0.4f; // Used as heal percentage
            healingWave.unlockLevel = 10;
            healingWave.skillColor = new Color(0.3f, 0.6f, 1f);
            AssetDatabase.CreateAsset(healingWave, "Assets/ScriptableObjects/Skills/HealingWaveSkill.asset");
        }

        private static void CreateClassData()
        {
            // Load skills
            var superman = AssetDatabase.LoadAssetAtPath<SkillData>("Assets/ScriptableObjects/Skills/SupermanSkill.asset");
            var whirlwind = AssetDatabase.LoadAssetAtPath<SkillData>("Assets/ScriptableObjects/Skills/WhirlwindSkill.asset");
            var scatter = AssetDatabase.LoadAssetAtPath<SkillData>("Assets/ScriptableObjects/Skills/ScatterSkill.asset");
            var piercing = AssetDatabase.LoadAssetAtPath<SkillData>("Assets/ScriptableObjects/Skills/PiercingArrowSkill.asset");
            var fireMeteor = AssetDatabase.LoadAssetAtPath<SkillData>("Assets/ScriptableObjects/Skills/FireMeteorSkill.asset");
            var healingWave = AssetDatabase.LoadAssetAtPath<SkillData>("Assets/ScriptableObjects/Skills/HealingWaveSkill.asset");

            // Warrior
            var warrior = ScriptableObject.CreateInstance<ClassData>();
            warrior.className = "Warrior";
            warrior.description = "Guerreiro focado em defesa e ataque corpo a corpo. Usa espada e escudo. Resistente e poderoso em combate proximo.";
            warrior.classColor = new Color(1f, 0.78f, 0.2f); // Gold
            warrior.baseHP = 150;
            warrior.baseMP = 30;
            warrior.baseATK = 15;
            warrior.baseDEF = 10;
            warrior.baseMoveSpeed = 4.5f;
            warrior.attackRange = 1.5f;
            warrior.attackSpeed = 1.2f;
            warrior.hpPerLevel = 25;
            warrior.mpPerLevel = 5;
            warrior.atkPerLevel = 4;
            warrior.defPerLevel = 3;
            warrior.combatType = CombatType.Melee;
            warrior.skills = new SkillData[] { superman, whirlwind };
            AssetDatabase.CreateAsset(warrior, "Assets/ScriptableObjects/Classes/WarriorData.asset");

            // Archer
            var archer = ScriptableObject.CreateInstance<ClassData>();
            archer.className = "Archer";
            archer.description = "Arqueiro agil com ataques a distancia. Alta velocidade e dano, mas baixa defesa. Especialista em eliminar grupos.";
            archer.classColor = new Color(0.2f, 0.8f, 0.2f); // Green
            archer.baseHP = 80;
            archer.baseMP = 50;
            archer.baseATK = 12;
            archer.baseDEF = 5;
            archer.baseMoveSpeed = 6f;
            archer.attackRange = 6f;
            archer.attackSpeed = 1.5f;
            archer.hpPerLevel = 15;
            archer.mpPerLevel = 10;
            archer.atkPerLevel = 3;
            archer.defPerLevel = 1;
            archer.combatType = CombatType.Ranged;
            archer.skills = new SkillData[] { scatter, piercing };
            AssetDatabase.CreateAsset(archer, "Assets/ScriptableObjects/Classes/ArcherData.asset");

            // Taoist
            var taoist = ScriptableObject.CreateInstance<ClassData>();
            taoist.className = "Taoist";
            taoist.description = "Mago elemental com magias devastadoras de fogo e cura. Alto dano em area, mas fragil em combate corpo a corpo.";
            taoist.classColor = new Color(0.8f, 0.2f, 0.2f); // Red
            taoist.baseHP = 90;
            taoist.baseMP = 100;
            taoist.baseATK = 8;
            taoist.baseDEF = 6;
            taoist.baseMoveSpeed = 4.5f;
            taoist.attackRange = 7f;
            taoist.attackSpeed = 0.8f;
            taoist.hpPerLevel = 15;
            taoist.mpPerLevel = 20;
            taoist.atkPerLevel = 5;
            taoist.defPerLevel = 2;
            taoist.combatType = CombatType.Magic;
            taoist.skills = new SkillData[] { fireMeteor, healingWave };
            AssetDatabase.CreateAsset(taoist, "Assets/ScriptableObjects/Classes/TaoistData.asset");
        }

        private static void CreateEnemyData()
        {
            // Load item data for drops
            var hpPotion = AssetDatabase.LoadAssetAtPath<ItemData>("Assets/ScriptableObjects/Items/HealthPotion.asset");
            var mpPotion = AssetDatabase.LoadAssetAtPath<ItemData>("Assets/ScriptableObjects/Items/ManaPotion.asset");
            var silver = AssetDatabase.LoadAssetAtPath<ItemData>("Assets/ScriptableObjects/Items/SilverCoin.asset");

            // Wolf
            var wolf = ScriptableObject.CreateInstance<EnemyData>();
            wolf.enemyName = "Lobo Selvagem";
            wolf.maxHP = 40;
            wolf.attack = 6;
            wolf.defense = 2;
            wolf.moveSpeed = 3.5f;
            wolf.attackRange = 1.5f;
            wolf.attackSpeed = 0.8f;
            wolf.behavior = EnemyBehavior.Patrol;
            wolf.detectionRange = 6f;
            wolf.patrolRadius = 4f;
            wolf.chaseRange = 10f;
            wolf.experienceReward = 15;
            wolf.spriteColor = new Color(0.6f, 0.4f, 0.2f);
            wolf.dropTable = new DropEntry[]
            {
                new DropEntry { item = hpPotion, dropChance = 0.3f, minQuantity = 1, maxQuantity = 1 },
                new DropEntry { item = silver, dropChance = 0.5f, minQuantity = 1, maxQuantity = 1 }
            };
            AssetDatabase.CreateAsset(wolf, "Assets/ScriptableObjects/Enemies/WolfData.asset");

            // Ape
            var ape = ScriptableObject.CreateInstance<EnemyData>();
            ape.enemyName = "Macaco Furioso";
            ape.maxHP = 70;
            ape.attack = 10;
            ape.defense = 4;
            ape.moveSpeed = 4f;
            ape.attackRange = 2f;
            ape.attackSpeed = 1f;
            ape.behavior = EnemyBehavior.Aggressive;
            ape.detectionRange = 8f;
            ape.patrolRadius = 5f;
            ape.chaseRange = 12f;
            ape.experienceReward = 30;
            ape.spriteColor = new Color(0.5f, 0.3f, 0.5f);
            ape.dropTable = new DropEntry[]
            {
                new DropEntry { item = hpPotion, dropChance = 0.4f, minQuantity = 1, maxQuantity = 2 },
                new DropEntry { item = mpPotion, dropChance = 0.3f, minQuantity = 1, maxQuantity = 1 },
                new DropEntry { item = silver, dropChance = 0.6f, minQuantity = 1, maxQuantity = 1 }
            };
            AssetDatabase.CreateAsset(ape, "Assets/ScriptableObjects/Enemies/ApeData.asset");

            // Eagle
            var eagle = ScriptableObject.CreateInstance<EnemyData>();
            eagle.enemyName = "Aguia Imperial";
            eagle.maxHP = 55;
            eagle.attack = 14;
            eagle.defense = 3;
            eagle.moveSpeed = 5f;
            eagle.attackRange = 2.5f;
            eagle.attackSpeed = 1.2f;
            eagle.behavior = EnemyBehavior.Aggressive;
            eagle.detectionRange = 10f;
            eagle.patrolRadius = 6f;
            eagle.chaseRange = 14f;
            eagle.experienceReward = 40;
            eagle.spriteColor = new Color(0.7f, 0.6f, 0.2f);
            eagle.dropTable = new DropEntry[]
            {
                new DropEntry { item = mpPotion, dropChance = 0.4f, minQuantity = 1, maxQuantity = 2 },
                new DropEntry { item = silver, dropChance = 0.7f, minQuantity = 1, maxQuantity = 1 }
            };
            AssetDatabase.CreateAsset(eagle, "Assets/ScriptableObjects/Enemies/EagleData.asset");
        }

        private static void CreateItemData()
        {
            // Health Potion
            var hpPotion = ScriptableObject.CreateInstance<ItemData>();
            hpPotion.itemName = "Pocao de Vida";
            hpPotion.description = "Restaura 30% da vida maxima.";
            hpPotion.itemType = ItemType.HealthPotion;
            hpPotion.restorePercentage = 0.3f;
            hpPotion.itemColor = new Color(0.2f, 0.9f, 0.2f);
            AssetDatabase.CreateAsset(hpPotion, "Assets/ScriptableObjects/Items/HealthPotion.asset");

            // Mana Potion
            var mpPotion = ScriptableObject.CreateInstance<ItemData>();
            mpPotion.itemName = "Pocao de Mana";
            mpPotion.description = "Restaura 30% da mana maxima.";
            mpPotion.itemType = ItemType.ManaPotion;
            mpPotion.restorePercentage = 0.3f;
            mpPotion.itemColor = new Color(0.2f, 0.4f, 1f);
            AssetDatabase.CreateAsset(mpPotion, "Assets/ScriptableObjects/Items/ManaPotion.asset");

            // Silver Coin
            var silver = ScriptableObject.CreateInstance<ItemData>();
            silver.itemName = "Moeda de Prata";
            silver.description = "Moeda usada para comercio.";
            silver.itemType = ItemType.SilverCoin;
            silver.silverValue = 10;
            silver.itemColor = new Color(0.85f, 0.85f, 0.9f);
            AssetDatabase.CreateAsset(silver, "Assets/ScriptableObjects/Items/SilverCoin.asset");
        }

        private static void CreateBootScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // Camera
            var camGO = new GameObject("Main Camera");
            var cam = camGO.AddComponent<Camera>();
            cam.orthographic = true;
            cam.backgroundColor = Color.black;
            camGO.tag = "MainCamera";

            // Boot loader
            var bootGO = new GameObject("BootLoader");
            bootGO.AddComponent<Systems.BootLoader>();

            EditorSceneManager.SaveScene(scene, "Assets/Scenes/BootScene.unity");
        }

        private static void CreateMenuScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // Camera
            var camGO = new GameObject("Main Camera");
            var cam = camGO.AddComponent<Camera>();
            cam.orthographic = true;
            cam.backgroundColor = new Color(0.05f, 0.05f, 0.1f);
            camGO.tag = "MainCamera";

            // Menu UI
            var menuGO = new GameObject("MenuUI");
            var menuUI = menuGO.AddComponent<UI.MenuUI>();

            // Load class data
            var warrior = AssetDatabase.LoadAssetAtPath<ClassData>("Assets/ScriptableObjects/Classes/WarriorData.asset");
            var archer = AssetDatabase.LoadAssetAtPath<ClassData>("Assets/ScriptableObjects/Classes/ArcherData.asset");
            var taoist = AssetDatabase.LoadAssetAtPath<ClassData>("Assets/ScriptableObjects/Classes/TaoistData.asset");

            if (warrior != null && archer != null && taoist != null)
            {
                var field = typeof(UI.MenuUI).GetField("availableClasses",
                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                if (field != null)
                    field.SetValue(menuUI, new ClassData[] { warrior, archer, taoist });
            }

            EditorSceneManager.SaveScene(scene, "Assets/Scenes/MenuScene.unity");
        }

        private static void CreateGameScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // Camera (3D perspective)
            var camGO = new GameObject("Main Camera");
            var cam = camGO.AddComponent<Camera>();
            cam.orthographic = false;
            cam.fieldOfView = 45f;
            cam.nearClipPlane = 0.3f;
            cam.farClipPlane = 200f;
            cam.backgroundColor = new Color(0.4f, 0.6f, 0.8f);
            camGO.transform.position = new Vector3(0, 12, -8);
            camGO.transform.eulerAngles = new Vector3(50, 0, 0);
            camGO.tag = "MainCamera";

            // Game Setup
            var setupGO = new GameObject("GameSetup");
            var setup = setupGO.AddComponent<Systems.GameSceneSetup>();

            // Load class data
            var warrior = AssetDatabase.LoadAssetAtPath<ClassData>("Assets/ScriptableObjects/Classes/WarriorData.asset");
            var archer = AssetDatabase.LoadAssetAtPath<ClassData>("Assets/ScriptableObjects/Classes/ArcherData.asset");
            var taoist = AssetDatabase.LoadAssetAtPath<ClassData>("Assets/ScriptableObjects/Classes/TaoistData.asset");

            if (warrior != null)
            {
                var field = typeof(Systems.GameSceneSetup).GetField("classDataArray",
                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                if (field != null)
                    field.SetValue(setup, new ClassData[] { warrior, archer, taoist });
            }

            // Load enemy data
            var wolfData = AssetDatabase.LoadAssetAtPath<EnemyData>("Assets/ScriptableObjects/Enemies/WolfData.asset");
            var apeData = AssetDatabase.LoadAssetAtPath<EnemyData>("Assets/ScriptableObjects/Enemies/ApeData.asset");
            var eagleData = AssetDatabase.LoadAssetAtPath<EnemyData>("Assets/ScriptableObjects/Enemies/EagleData.asset");

            if (wolfData != null)
            {
                var wf = typeof(Systems.GameSceneSetup).GetField("wolfData",
                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                if (wf != null) wf.SetValue(setup, wolfData);
            }
            if (apeData != null)
            {
                var af = typeof(Systems.GameSceneSetup).GetField("apeData",
                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                if (af != null) af.SetValue(setup, apeData);
            }
            if (eagleData != null)
            {
                var ef = typeof(Systems.GameSceneSetup).GetField("eagleData",
                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                if (ef != null) ef.SetValue(setup, eagleData);
            }

            // Inventory Manager
            var invGO = new GameObject("[InventoryManager]");
            invGO.AddComponent<Items.InventoryManager>();

            EditorSceneManager.SaveScene(scene, "Assets/Scenes/GameScene.unity");
        }

        private static void SetupTags()
        {
            // Tags are usually set via TagManager, but we'll just log instructions
            Debug.Log("[Conquer Online] Certifique-se de que as tags 'Player' e 'Enemy' existem em Edit > Project Settings > Tags and Layers");

            // Try to add tags programmatically
            SerializedObject tagManager = new SerializedObject(
                AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
            SerializedProperty tagsProp = tagManager.FindProperty("tags");

            AddTag(tagsProp, "Enemy");

            tagManager.ApplyModifiedProperties();
            Debug.Log("[Conquer Online] Tag 'Enemy' adicionada. Tag 'Player' ja existe por padrao.");
        }

        private static void AddTag(SerializedProperty tagsProp, string newTag)
        {
            for (int i = 0; i < tagsProp.arraySize; i++)
            {
                if (tagsProp.GetArrayElementAtIndex(i).stringValue == newTag)
                    return; // Already exists
            }

            tagsProp.InsertArrayElementAtIndex(tagsProp.arraySize);
            tagsProp.GetArrayElementAtIndex(tagsProp.arraySize - 1).stringValue = newTag;
        }
    }
}
#endif
