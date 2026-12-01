#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using DuckOrDie.Core;
using DuckOrDie.Dungeon;
using DuckOrDie.Items;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace DuckOrDie.EditorTools
{
    /// <summary>
    /// Asistente de construcción del proyecto Duck Or Die.
    /// Genera capas, arte provisional, prefabs, salas, UI y la escena Main.
    /// Se puede ejecutar desde el menú "Duck Or Die" o en batch mode:
    /// Unity.exe -batchmode -nographics -projectPath ... -executeMethod DuckOrDie.EditorTools.DuckOrDieSetup.BuildAll
    /// (sin -quit: BuildAll sale por sí mismo cuando termina, incluso si
    /// necesita importar TMP Essentials de forma asíncrona).
    /// </summary>
    public static partial class DuckOrDieSetup
    {
        private const string Root = "Assets/_Project";
        private const string ArtDir = Root + "/Art/Generated";
        private const string PrefabDir = Root + "/Prefabs";
        private const string SceneDir = Root + "/Scenes";
        private const string ItemDir = Root + "/ScriptableObjects/Items";
        private const string ScenePath = SceneDir + "/Main.unity";
        private const string MaterialPath = ArtDir + "/SpriteUnlit.mat";

        // Índices fijos de capas: se crean en TagManager en este mismo orden.
        private const int PlayerLayer = 8;
        private const int EnemyLayer = 9;
        private const int PlayerProjectileLayer = 10;
        private const int EnemyProjectileLayer = 11;
        private const int ObstacleLayer = 12;
        private const int DoorLayer = 13;
        private const int PickupLayer = 14;

        private static Material _spriteMaterial;
        private static TMP_FontAsset _font;
        private static List<PassiveItemData> _treasureItems;

        private static Sprite _duck;
        private static Sprite _enemy;
        private static Sprite _boss;
        private static Sprite _tear;
        private static Sprite _bomb;
        private static Sprite _coin;
        private static Sprite _heartFull;
        private static Sprite _heartHalf;
        private static Sprite _heartEmpty;
        private static Sprite _key;
        private static Sprite _door;
        private static Sprite _floorTile;
        private static Sprite _wallTile;
        private static Sprite _bat;
        private static Sprite _pedestal;
        private static Sprite _itemSyringe;
        private static Sprite _itemWeight;
        private static Sprite _itemCoffee;
        private static Sprite _itemGlasses;
        private static Sprite _itemFeather;
        private static Sprite _explosion;
        private static Sprite _white;
        private static Sprite _minimapBoss;
        private static Sprite _minimapTreasure;
        private static Sprite _minimapStart;

        private static GameObject _tearPrefab;
        private static GameObject _enemyPrefab;
        private static GameObject _bossPrefab;
        private static GameObject _doorPrefab;
        private static GameObject _bombPrefab;
        private static GameObject _coinPrefab;
        private static GameObject _halfHeartPrefab;
        private static GameObject _fullHeartPrefab;
        private static GameObject _bombPickupPrefab;
        private static GameObject _keyPickupPrefab;
        private static GameObject _floatingTextPrefab;
        private static GameObject _pedestalPrefab;
        private static GameObject _batPrefab;
        private static GameObject _explosionPrefab;
        private static GameObject _hitEffectPrefab;
        private static GameObject _playerPrefab;
        private static Room _startRoomPrefab;
        private static Room _combatRoomPrefab;
        private static Room _treasureRoomPrefab;
        private static Room _shopRoomPrefab;
        private static Room _bossRoomPrefab;
        private static Image _heartUiPrefab;
        private static Image _minimapCellPrefab;

        private static GameObject[] _enemyPrefabs;
        private static GameObject[] _bossPrefabs;
        private static GameObject _enemyFlyPrefab;
        private static GameObject _enemyTearPrefab;
        private static GameObject _hatchPrefab;
        private static GameObject _sealedDoorPrefab;
        private static GameObject _rockPrefab;
        private static GameObject _poopPrefab;
        private static GameObject _torchPrefab;
        private static GameObject _shopItemPrefab;

        private static bool _buildInProgress;
        private static bool _tmpImportPending;
        private static double _tmpImportDeadline;
        private static bool _openSceneAfterBuild;

        [MenuItem("Duck Or Die/Construir juego completo", priority = 0)]
        public static void BuildAll()
        {
            BuildAll(openSceneAfterBuild: true);
        }

        /// <summary>
        /// Construcción completa. El modo desatendido la llama con
        /// <paramref name="openSceneAfterBuild"/> = false para no interrumpir
        /// la escena que el usuario tenga abierta.
        /// Si TMP Essentials no está importado, lanza la importación y
        /// continúa automáticamente cuando termina.
        /// </summary>
        public static void BuildAll(bool openSceneAfterBuild)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogError("[DuckOrDieSetup] Sal de Play Mode antes de generar el juego.");
                return;
            }

            if (_buildInProgress || _tmpImportPending)
                return;

            _openSceneAfterBuild = openSceneAfterBuild;
            _font = LoadFontSafe();

            if (_font == null && !AssetDatabase.IsValidFolder("Assets/TextMesh Pro"))
            {
                if (StartTmpEssentialsImport())
                    return;
            }

            BuildAllInternal();
        }

        private static void BuildAllInternal()
        {
            if (_buildInProgress)
                return;

            _buildInProgress = true;

            try
            {
                Debug.Log("=== DUCK OR DIE: construcción automática ===");

                EnsureFolders();
                CreateLayers();
                ConfigurePhysics2D();

                _font = LoadFontSafe();
                if (_font == null)
                    Debug.LogWarning("[DuckOrDieSetup] Sin fuente TMP: la UI de texto y el feedback de objetos quedarán vacíos. Importa TMP Essentials y vuelve a ejecutar la construcción.");

                CreateSpriteMaterial();
                CreateSprites();
                CharacterArtGenerator.GenerateAllCharacters();
                CreateItemAssets();
                CreatePrefabs();
                CreateScene();

                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();

                if (_openSceneAfterBuild && !Application.isBatchMode)
                {
                    // Acción lanzada desde el menú: dejamos la escena jugable
                    // abierta. Si la escena actual tiene cambios, Unity pregunta.
                    if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                        EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
                }

                Debug.Log("=== DUCK OR DIE: listo. Abre Assets/_Project/Scenes/Main.unity y pulsa Play. ===");
                ExitBatch(0);
            }
            catch (System.Exception ex)
            {
                Debug.LogError($"[DuckOrDieSetup] Error durante la construcción: {ex}");
                ExitBatch(1);
                throw;
            }
            finally
            {
                _buildInProgress = false;
            }
        }

        private static void ExitBatch(int exitCode)
        {
            if (Application.isBatchMode)
                EditorApplication.Exit(exitCode);
        }

        [MenuItem("Duck Or Die/Abrir escena Main", priority = 1)]
        private static void OpenMainScene()
        {
            if (!File.Exists(ScenePath))
            {
                Debug.LogWarning("[DuckOrDieSetup] Todavía no existe Main.unity. Ejecuta primero 'Construir juego completo'.");
                return;
            }

            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;

            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        }

        [MenuItem("Duck Or Die/1. Crear capas y tags", priority = 20)]
        private static void MenuCreateLayers()
        {
            CreateLayers();
            ConfigurePhysics2D();
            Debug.Log("[DuckOrDieSetup] Capas creadas/actualizadas.");
        }

        [MenuItem("Duck Or Die/2. Generar arte provisional", priority = 21)]
        private static void MenuCreateArt()
        {
            EnsureFolders();
            CreateSpriteMaterial();
            CreateSprites();
            CreateItemAssets();
            AssetDatabase.SaveAssets();
            Debug.Log("[DuckOrDieSetup] Arte generado en Assets/_Project/Art/Generated.");
        }

        [MenuItem("Duck Or Die/3. Crear prefabs y salas", priority = 22)]
        private static void MenuCreatePrefabs()
        {
            EnsureFolders();
            _font = LoadFontSafe();
            CreateSpriteMaterial();
            CreateSprites();
            CreateItemAssets();
            CreatePrefabs();
            AssetDatabase.SaveAssets();
            Debug.Log("[DuckOrDieSetup] Prefabs y salas generados.");
        }

        [MenuItem("Duck Or Die/4. Crear escena Main", priority = 23)]
        private static void MenuCreateScene()
        {
            EnsureFolders();
            _font = LoadFontSafe();
            CreateSpriteMaterial();
            CreateSprites();
            CreateItemAssets();
            CreatePrefabs();
            CreateScene();
            AssetDatabase.SaveAssets();
            Debug.Log("[DuckOrDieSetup] Escena Main creada.");
        }

        // ---------------- CARPETAS ----------------

        private static void EnsureFolders()
        {
            EnsureFolder(Root);
            EnsureFolder(ArtDir);
            EnsureFolder(PrefabDir);
            EnsureFolder(PrefabDir + "/UI");
            EnsureFolder(PrefabDir + "/Dungeon");
            EnsureFolder(SceneDir);
            EnsureFolder(ItemDir);
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path))
                return;

            string normalized = path.Replace("\\", "/");
            string parent = Path.GetDirectoryName(normalized)?.Replace("\\", "/");
            string name = Path.GetFileName(normalized);

            if (!string.IsNullOrEmpty(parent) && !AssetDatabase.IsValidFolder(parent))
                EnsureFolder(parent);

            AssetDatabase.CreateFolder(parent, name);
        }

        // ---------------- CAPAS ----------------

        private static void CreateLayers()
        {
            SerializedObject tagManager = new SerializedObject(
                AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
            SerializedProperty layers = tagManager.FindProperty("layers");

            if (layers == null)
            {
                Debug.LogError("[DuckOrDieSetup] No se encontró la lista de capas.");
                return;
            }

            SetLayer(layers, PlayerLayer, "Player");
            SetLayer(layers, EnemyLayer, "Enemy");
            SetLayer(layers, PlayerProjectileLayer, "PlayerProjectile");
            SetLayer(layers, EnemyProjectileLayer, "EnemyProjectile");
            SetLayer(layers, ObstacleLayer, "Obstacle");
            SetLayer(layers, DoorLayer, "Door");
            SetLayer(layers, PickupLayer, "Pickup");

            tagManager.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.SaveAssets();
        }

        private static void SetLayer(SerializedProperty layers, int index, string layerName)
        {
            if (index < 0 || index >= layers.arraySize)
                return;

            SerializedProperty layer = layers.GetArrayElementAtIndex(index);
            if (layer.stringValue != layerName)
                layer.stringValue = layerName;
        }

        /// <summary>
        /// El proyecto es top-down: la gravedad global debe ser cero para que
        /// ningún Rigidbody2D nuevo salga de la sala por accidente.
        /// </summary>
        private static void ConfigurePhysics2D()
        {
            Object[] settings = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/Physics2DSettings.asset");
            if (settings == null || settings.Length == 0)
            {
                Debug.LogWarning("[DuckOrDieSetup] No se encontró Physics2DSettings.asset.");
                return;
            }

            SerializedObject serializedSettings = new SerializedObject(settings[0]);

            SerializedProperty gravity = serializedSettings.FindProperty("m_Gravity");
            if (gravity != null)
                gravity.vector2Value = Vector2.zero;

            SerializedProperty hitTriggers = serializedSettings.FindProperty("m_QueriesHitTriggers");
            if (hitTriggers != null)
                hitTriggers.boolValue = true;

            serializedSettings.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(settings[0]);
            AssetDatabase.SaveAssets();
        }

        // ---------------- TMP ----------------

        private static bool StartTmpEssentialsImport()
        {
            string packagePath = GetTmpEssentialsPackagePath();

            if (string.IsNullOrEmpty(packagePath) || !File.Exists(packagePath))
            {
                Debug.LogWarning("[DuckOrDieSetup] No se encontró TMP Essential Resources; se construirá sin textos.");
                return false;
            }

            Debug.Log("[DuckOrDieSetup] Importando TMP Essentials...");
            _tmpImportPending = true;
            _tmpImportDeadline = EditorApplication.timeSinceStartup + 120.0;

            AssetDatabase.importPackageCompleted += OnTmpImportCompleted;
            AssetDatabase.importPackageFailed += OnTmpImportFailed;
            AssetDatabase.importPackageCancelled += OnTmpImportCancelled;
            EditorApplication.update += TmpImportWatchdog;

            try
            {
                // La API nueva (AssetPackage.Package.Import) no dispara los
                // callbacks importPackageCompleted de forma fiable en batch.
                // Usamos la API clásica, que sí permite continuar la build.
#pragma warning disable 0618
                AssetDatabase.ImportPackage(packagePath, false);
#pragma warning restore 0618
            }
            catch (System.Exception ex)
            {
                Debug.LogWarning($"[DuckOrDieSetup] No se pudo importar TMP Essentials: {ex.Message}");
                CleanupTmpImport();
                return false;
            }

            return true;
        }

        private static string GetTmpEssentialsPackagePath()
        {
            try
            {
                UnityEditor.PackageManager.PackageInfo info =
                    UnityEditor.PackageManager.PackageInfo.FindForAssetPath("Packages/com.unity.ugui");

                if (info != null)
                {
                    string path = Path.Combine(info.resolvedPath, "Package Resources", "TMP Essential Resources.unitypackage");
                    if (File.Exists(path))
                        return path;
                }
            }
            catch (System.Exception ex)
            {
                Debug.LogWarning($"[DuckOrDieSetup] No se pudo resolver el paquete TMP: {ex.Message}");
            }

            string packageCache = Path.Combine(Directory.GetCurrentDirectory(), "Library", "PackageCache");
            if (Directory.Exists(packageCache))
            {
                foreach (string folder in Directory.GetDirectories(packageCache, "com.unity.ugui@*"))
                {
                    string path = Path.Combine(folder, "Package Resources", "TMP Essential Resources.unitypackage");
                    if (File.Exists(path))
                        return path;
                }
            }

            return null;
        }

        private static void OnTmpImportCompleted(string packageName)
        {
            Debug.Log($"[DuckOrDieSetup] TMP Essentials importado ({packageName}).");
            CleanupTmpImport();
            AssetDatabase.Refresh();
            EditorApplication.delayCall += ContinueBuildAfterTmp;
        }

        private static void OnTmpImportFailed(string packageName, string errorMessage)
        {
            Debug.LogWarning($"[DuckOrDieSetup] La importación de TMP Essentials falló: {errorMessage}");
            CleanupTmpImport();
            AssetDatabase.Refresh();
            EditorApplication.delayCall += ContinueBuildAfterTmp;
        }

        private static void OnTmpImportCancelled(string packageName)
        {
            Debug.LogWarning("[DuckOrDieSetup] La importación de TMP Essentials se canceló.");
            CleanupTmpImport();
            EditorApplication.delayCall += ContinueBuildAfterTmp;
        }

        private static void TmpImportWatchdog()
        {
            if (!_tmpImportPending)
                return;

            if (EditorApplication.timeSinceStartup < _tmpImportDeadline)
                return;

            Debug.LogWarning("[DuckOrDieSetup] TMP Essentials tardó demasiado; se continúa sin textos.");
            CleanupTmpImport();
            EditorApplication.delayCall += ContinueBuildAfterTmp;
        }

        private static void CleanupTmpImport()
        {
            AssetDatabase.importPackageCompleted -= OnTmpImportCompleted;
            AssetDatabase.importPackageFailed -= OnTmpImportFailed;
            AssetDatabase.importPackageCancelled -= OnTmpImportCancelled;
            EditorApplication.update -= TmpImportWatchdog;
            _tmpImportPending = false;
        }

        private static void ContinueBuildAfterTmp()
        {
            _font = LoadFontSafe();
            BuildAllInternal();
        }

        private static TMP_FontAsset LoadFontSafe()
        {
            const string path = "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset";
            TMP_FontAsset font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(path);

            if (font == null)
                font = Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");

            if (font == null)
            {
                try
                {
                    if (TMP_Settings.instance != null)
                        font = TMP_Settings.defaultFontAsset;
                }
                catch (System.Exception ex)
                {
                    Debug.LogWarning($"[DuckOrDieSetup] TMP todavía no está listo: {ex.Message}");
                }
            }

            return font;
        }

        // ---------------- MATERIAL ----------------

        private static void CreateSpriteMaterial()
        {
            EnsureFolder(ArtDir);

            // El proyecto usa URP: preferimos su shader 2D para evitar materiales
            // incompatibles (magenta) al renderizar con el Renderer2D.
            Shader shader = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
            if (shader == null)
                shader = Shader.Find("Sprites/Default");

            if (shader == null)
            {
                Debug.LogWarning("[DuckOrDieSetup] No se encontró un shader de sprites; se usará el material por defecto.");
                return;
            }

            _spriteMaterial = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
            if (_spriteMaterial != null)
            {
                // Repara materiales creados por versiones anteriores del setup.
                if (_spriteMaterial.shader != shader)
                {
                    _spriteMaterial.shader = shader;
                    EditorUtility.SetDirty(_spriteMaterial);
                }

                return;
            }

            _spriteMaterial = new Material(shader) { name = "SpriteUnlit" };
            AssetDatabase.CreateAsset(_spriteMaterial, MaterialPath);
        }

        // ---------------- OBJETOS ----------------

        private static PassiveItemData CreateItem(
            string itemName,
            string description,
            StatModifier[] modifiers,
            int maxHealthBonus,
            Sprite icon,
            string pickupMessage,
            Color pickupColor)
        {
            string path = $"{ItemDir}/{itemName.Replace(" ", "")}.asset";
            PassiveItemData item = AssetDatabase.LoadAssetAtPath<PassiveItemData>(path);

            if (item == null)
            {
                item = ScriptableObject.CreateInstance<PassiveItemData>();
                AssetDatabase.CreateAsset(item, path);
            }

            item.itemName = itemName;
            item.description = description;
            item.modifiers = modifiers;
            item.maxHealthBonusHalfHearts = maxHealthBonus;
            item.healOnPickup = true;
            item.icon = icon;
            item.pickupMessage = pickupMessage;
            item.pickupTextColor = pickupColor;

            EditorUtility.SetDirty(item);
            _treasureItems.Add(item);
            return item;
        }

        private static void CreateItemAssets()
        {
            _treasureItems = new List<PassiveItemData>();

            CreateItem(
                "Pesas",
                "Golpes más contundentes.",
                new[] { new StatModifier(StatType.Damage, 1.5f) },
                0,
                _itemWeight,
                "¡Pesas! +1.5 de daño",
                new Color(1f, 0.7f, 0.25f));

            CreateItem(
                "Jeringuilla",
                "Piernas más rápidas.",
                new[] { new StatModifier(StatType.MoveSpeed, 0f, 20f) },
                0,
                _itemSyringe,
                "¡Jeringuilla! +20% velocidad",
                new Color(0.5f, 1f, 0.6f));

            CreateItem(
                "Café",
                "Disparas más rápido.",
                new[]
                {
                    new StatModifier(StatType.AttackSpeed, 0.5f),
                    new StatModifier(StatType.AttackSpeed, 0f, 10f)
                },
                0,
                _itemCoffee,
                "¡Café! + cadencia",
                new Color(0.95f, 0.75f, 0.5f));

            CreateItem(
                "Gafas",
                "Tus lágrimas llegan más lejos.",
                new[] { new StatModifier(StatType.TearRange, 2.5f) },
                0,
                _itemGlasses,
                "¡Gafas! +2.5 rango",
                new Color(0.6f, 0.85f, 1f));

            CreateItem(
                "Pluma",
                "Lágrimas más veloces.",
                new[] { new StatModifier(StatType.TearSpeed, 0f, 15f) },
                0,
                _itemFeather,
                "¡Pluma! +15% velocidad de lágrima",
                new Color(0.8f, 0.9f, 1f));

            CreateItem(
                "Corazón extra",
                "Un corazón más de vida.",
                new StatModifier[0],
                2,
                _heartFull,
                "¡Corazón extra! +1 corazón",
                new Color(1f, 0.4f, 0.5f));

            CreateExpandedItemAssets();
        }

        // ---------------- HELPERS DE SERIALIZACIÓN ----------------

        private static void SetObject(Object target, string field, Object value)
        {
            SerializedObject so = new SerializedObject(target);
            SerializedProperty property = so.FindProperty(field);

            if (property == null)
            {
                Debug.LogError($"[DuckOrDieSetup] Campo '{field}' no encontrado en {target.GetType().Name}.");
                return;
            }

            property.objectReferenceValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetArray(Object target, string field, params Object[] values)
        {
            SerializedObject so = new SerializedObject(target);
            SerializedProperty property = so.FindProperty(field);

            if (property == null)
            {
                Debug.LogError($"[DuckOrDieSetup] Array '{field}' no encontrado en {target.GetType().Name}.");
                return;
            }

            property.arraySize = values.Length;
            for (int i = 0; i < values.Length; i++)
                property.GetArrayElementAtIndex(i).objectReferenceValue = values[i];

            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetInt(Object target, string field, int value)
        {
            SerializedObject so = new SerializedObject(target);
            SerializedProperty property = so.FindProperty(field);

            if (property == null)
            {
                Debug.LogError($"[DuckOrDieSetup] Campo '{field}' no encontrado en {target.GetType().Name}.");
                return;
            }

            property.intValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetFloat(Object target, string field, float value)
        {
            SerializedObject so = new SerializedObject(target);
            SerializedProperty property = so.FindProperty(field);

            if (property == null)
            {
                Debug.LogError($"[DuckOrDieSetup] Campo '{field}' no encontrado en {target.GetType().Name}.");
                return;
            }

            property.floatValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetBool(Object target, string field, bool value)
        {
            SerializedObject so = new SerializedObject(target);
            SerializedProperty property = so.FindProperty(field);

            if (property == null)
            {
                Debug.LogError($"[DuckOrDieSetup] Campo '{field}' no encontrado en {target.GetType().Name}.");
                return;
            }

            property.boolValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetString(Object target, string field, string value)
        {
            SerializedObject so = new SerializedObject(target);
            SerializedProperty property = so.FindProperty(field);

            if (property == null)
            {
                Debug.LogError($"[DuckOrDieSetup] Campo '{field}' no encontrado en {target.GetType().Name}.");
                return;
            }

            property.stringValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetVector2(Object target, string field, Vector2 value)
        {
            SerializedObject so = new SerializedObject(target);
            SerializedProperty property = so.FindProperty(field);

            if (property == null)
            {
                Debug.LogError($"[DuckOrDieSetup] Campo '{field}' no encontrado en {target.GetType().Name}.");
                return;
            }

            property.vector2Value = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetColor(Object target, string field, Color value)
        {
            SerializedObject so = new SerializedObject(target);
            SerializedProperty property = so.FindProperty(field);

            if (property == null)
            {
                Debug.LogError($"[DuckOrDieSetup] Campo '{field}' no encontrado en {target.GetType().Name}.");
                return;
            }

            property.colorValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetEnum(Object target, string field, int enumValueIndex)
        {
            SerializedObject so = new SerializedObject(target);
            SerializedProperty property = so.FindProperty(field);

            if (property == null)
            {
                Debug.LogError($"[DuckOrDieSetup] Campo '{field}' no encontrado en {target.GetType().Name}.");
                return;
            }

            property.enumValueIndex = enumValueIndex;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        // ---------------- PREFABS ----------------

        private static GameObject SavePrefab(GameObject instance, string path)
        {
            EnsureFolder(Path.GetDirectoryName(path)?.Replace("\\", "/"));
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(instance, path);
            Object.DestroyImmediate(instance);
            return prefab;
        }

        private static SpriteRenderer AddSprite(
            Transform parent,
            string name,
            Sprite sprite,
            int sortingOrder,
            Vector3 localPosition,
            Vector3? localScale = null)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPosition;

            if (localScale.HasValue)
                go.transform.localScale = localScale.Value;

            SpriteRenderer renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sortingOrder = sortingOrder;

            if (_spriteMaterial != null)
                renderer.sharedMaterial = _spriteMaterial;

            return renderer;
        }
    }
}
#endif
