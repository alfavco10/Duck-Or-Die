#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using DuckOrDie.Core;
using DuckOrDie.Enemies;
using DuckOrDie.Player;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using Object = UnityEngine.Object;

namespace DuckOrDie.EditorTools
{
    internal sealed class CharAnimation
    {
        public string Name;
        public int Frames;
        public float Fps;
        public bool Loop;
        public Action<PixelCanvas, int, int> Draw;
    }

    internal sealed class CharacterSpec
    {
        public string Id;
        public int Size;
        public int PixelsPerUnit;
        public string IdleAnim = "Idle";
        public string MoveAnim = "Move";
        public string AttackAnim = "Attack";
        public string HurtAnim = "Hurt";
        public string AttackParameter = "Attack";

        /// <summary>
        /// Altura del píxel más bajo del idle respecto al pivote, en unidades.
        /// Sirve para colocar la sombra de contacto justo bajo los pies.
        /// </summary>
        public float GroundOffset;

        public readonly List<CharAnimation> Animations = new List<CharAnimation>();

        public string SheetPath => CharacterArtGenerator.ArtFolder + "/" + Id + "Sheet.png";
        public string AnimFolder => CharacterArtGenerator.AnimFolder + "/" + Id;
        public string ControllerPath => AnimFolder + "/" + Id + ".controller";

        public CharAnimation Find(string name)
        {
            for (int i = 0; i < Animations.Count; i++)
            {
                if (Animations[i].Name == name)
                    return Animations[i];
            }

            return null;
        }
    }

    /// <summary>
    /// Genera hojas de sprites animadas para el pato, los enemigos y los jefes,
    /// crea los clips y AnimatorControllers y los conecta a los prefabs.
    /// Todo el arte se dibuja por código en pixel art para que sea reproducible.
    /// </summary>
    internal static partial class CharacterArtGenerator
    {
        public const string ArtFolder = "Assets/_Project/Art/Generated/Characters";
        public const string AnimFolder = "Assets/_Project/Animations/Characters";
        private const string PlayerPrefabPath = "Assets/_Project/Prefabs/Player/Player.prefab";
        private const string EnemyPrefabFolder = "Assets/_Project/Prefabs/Enemies";
        private const string PreviewFolder = "Temp/CharacterPreviews";
        private const float MoveThreshold = 0.2f;

        private static List<CharacterSpec> _cachedSpecs;

        [MenuItem("Duck Or Die/6. Generar personajes animados", priority = 25)]
        public static void GenerateAllAndApply()
        {
            GenerateAllCharacters();
            ApplyAllToPrefabs();
            Debug.Log("[CharacterArtGenerator] Personajes animados generados y conectados a los prefabs.");
        }

        /// <summary>Genera solo el arte, clips y controladores (sin tocar prefabs).</summary>
        public static void GenerateAllCharacters()
        {
            EnsureFolder("Assets/_Project/Art/Generated");
            EnsureFolder(ArtFolder);
            EnsureFolder("Assets/_Project/Animations");
            EnsureFolder(AnimFolder);

            List<CharacterSpec> specs = GetSpecs();
            for (int i = 0; i < specs.Count; i++)
            {
                BuildSheet(specs[i]);
                BuildAnimations(specs[i]);
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            BuildPreviews(specs);

            Debug.Log($"[CharacterArtGenerator] {specs.Count} personajes animados generados.");
        }

        public static void ApplyAllToPrefabs()
        {
            ApplyDuckToPrefab();

            List<CharacterSpec> specs = GetSpecs();
            for (int i = 0; i < specs.Count; i++)
            {
                CharacterSpec spec = specs[i];
                if (spec.Id == "Duck")
                    continue;

                ApplyToEnemyPrefab(EnemyPrefabFolder + "/" + spec.Id + ".prefab", spec);
            }

            // Los controladores se borran y recrean en cada generación. El
            // prefab guardado en disco siempre queda con el GUID correcto, pero
            // la copia en memoria conserva una referencia al asset destruido y
            // Animator.runtimeAnimatorController devuelve null hasta reimportar.
            AssetDatabase.SaveAssets();
            RefreshPrefabReferences();
        }

        private static void RefreshPrefabReferences()
        {
            AssetDatabase.ImportAsset(PlayerPrefabPath, ImportAssetOptions.ForceUpdate);

            List<CharacterSpec> specs = GetSpecs();
            for (int i = 0; i < specs.Count; i++)
            {
                CharacterSpec spec = specs[i];
                if (spec.Id == "Duck")
                    continue;

                string path = EnemyPrefabFolder + "/" + spec.Id + ".prefab";
                if (File.Exists(path))
                    AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            }

            AssetDatabase.SaveAssets();
        }

        // ---------------- HOJAS DE SPRITES ----------------

        private static void BuildSheet(CharacterSpec spec)
        {
            int columns = 1;
            for (int i = 0; i < spec.Animations.Count; i++)
                columns = Mathf.Max(columns, spec.Animations[i].Frames);

            int width = columns * spec.Size;
            int height = spec.Animations.Count * spec.Size;
            PixelCanvas sheet = new PixelCanvas(width, height);

            for (int row = 0; row < spec.Animations.Count; row++)
            {
                CharAnimation animation = spec.Animations[row];

                for (int frame = 0; frame < animation.Frames; frame++)
                {
                    PixelCanvas canvas = new PixelCanvas(spec.Size, spec.Size);
                    animation.Draw(canvas, frame, animation.Frames);
                    canvas.CopyTo(sheet, frame * spec.Size, row * spec.Size);
                }
            }

            Texture2D texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            texture.SetPixels32(sheet.Pixels);
            texture.Apply();

            string fullPath = Path.GetFullPath(spec.SheetPath);
            Directory.CreateDirectory(Path.GetDirectoryName(fullPath) ?? ".");
            File.WriteAllBytes(fullPath, texture.EncodeToPNG());
            Object.DestroyImmediate(texture);

            AssetDatabase.ImportAsset(spec.SheetPath, ImportAssetOptions.ForceUpdate);
            ConfigureImporter(spec, columns);
        }

        private static void ConfigureImporter(CharacterSpec spec, int columns)
        {
            TextureImporter importer = AssetImporter.GetAtPath(spec.SheetPath) as TextureImporter;
            if (importer == null)
            {
                Debug.LogError("[CharacterArtGenerator] No se pudo importar " + spec.SheetPath);
                return;
            }

            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Multiple;
            importer.spritePixelsPerUnit = spec.PixelsPerUnit;
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.maxTextureSize = 2048;

            List<SpriteMetaData> metas = new List<SpriteMetaData>();

            for (int row = 0; row < spec.Animations.Count; row++)
            {
                CharAnimation animation = spec.Animations[row];
                for (int frame = 0; frame < animation.Frames; frame++)
                {
                    metas.Add(new SpriteMetaData
                    {
                        name = SpriteName(spec, animation.Name, frame),
                        rect = new Rect(frame * spec.Size, row * spec.Size, spec.Size, spec.Size),
                        alignment = (int)SpriteAlignment.Center,
                        pivot = new Vector2(0.5f, 0.5f),
                        border = Vector4.zero
                    });
                }
            }

            importer.spritesheet = metas.ToArray();

            TextureImporterSettings settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteMeshType = SpriteMeshType.FullRect;
            settings.spriteAlignment = (int)SpriteAlignment.Center;
            importer.SetTextureSettings(settings);
            importer.SaveAndReimport();

            // El importador recorta la hoja si algún sprite queda fuera: comprobamos.
            if (metas.Count == 0)
                Debug.LogWarning("[CharacterArtGenerator] " + spec.Id + " no generó sprites.");
        }

        private static string SpriteName(CharacterSpec spec, string animation, int frame)
        {
            return spec.Id + "_" + animation + "_" + frame;
        }

        // ---------------- CLIPS Y CONTROLADOR ----------------

        private static void BuildAnimations(CharacterSpec spec)
        {
            EnsureFolder(AnimFolder);
            EnsureFolder(spec.AnimFolder);

            Dictionary<string, AnimationClip> clips = new Dictionary<string, AnimationClip>();

            for (int i = 0; i < spec.Animations.Count; i++)
            {
                CharAnimation animation = spec.Animations[i];
                Sprite[] frames = LoadSprites(spec, animation.Name, animation.Frames);
                if (frames.Length == 0)
                    continue;

                clips[animation.Name] = CreateClip(spec, animation, frames);
            }

            CreateController(spec, clips);
        }

        private static Sprite[] LoadSprites(CharacterSpec spec, string animation, int count)
        {
            Dictionary<string, Sprite> byName = new Dictionary<string, Sprite>();
            Object[] assets = AssetDatabase.LoadAllAssetsAtPath(spec.SheetPath);

            for (int i = 0; i < assets.Length; i++)
            {
                if (assets[i] is Sprite sprite)
                    byName[sprite.name] = sprite;
            }

            List<Sprite> frames = new List<Sprite>(count);
            for (int i = 0; i < count; i++)
            {
                if (byName.TryGetValue(SpriteName(spec, animation, i), out Sprite sprite))
                {
                    frames.Add(sprite);
                }
                else
                {
                    Debug.LogError($"[CharacterArtGenerator] Falta el sprite {spec.Id}_{animation}_{i}.");
                    return Array.Empty<Sprite>();
                }
            }

            return frames.ToArray();
        }

        private static AnimationClip CreateClip(CharacterSpec spec, CharAnimation animation, Sprite[] frames)
        {
            string path = spec.AnimFolder + "/" + spec.Id + "_" + animation.Name + ".anim";
            AssetDatabase.DeleteAsset(path);

            AnimationClip clip = new AnimationClip { name = spec.Id + "_" + animation.Name, frameRate = animation.Fps };
            EditorCurveBinding binding = new EditorCurveBinding
            {
                path = string.Empty,
                type = typeof(SpriteRenderer),
                propertyName = "m_Sprite"
            };

            bool addHoldKey = animation.Loop;
            ObjectReferenceKeyframe[] keys = new ObjectReferenceKeyframe[frames.Length + (addHoldKey ? 1 : 0)];

            for (int i = 0; i < frames.Length; i++)
            {
                keys[i] = new ObjectReferenceKeyframe
                {
                    time = i / animation.Fps,
                    value = frames[i]
                };
            }

            if (addHoldKey)
            {
                // Mantiene el último fotograma hasta el final del clip para que
                // el bucle tenga una duración uniforme.
                keys[frames.Length] = new ObjectReferenceKeyframe
                {
                    time = frames.Length / animation.Fps,
                    value = frames[frames.Length - 1]
                };
            }

            AnimationUtility.SetObjectReferenceCurve(clip, binding, keys);

            AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = animation.Loop;
            AnimationUtility.SetAnimationClipSettings(clip, settings);

            AssetDatabase.CreateAsset(clip, path);
            return clip;
        }

        private static void CreateController(CharacterSpec spec, Dictionary<string, AnimationClip> clips)
        {
            if (clips.Count == 0)
                return;

            AssetDatabase.DeleteAsset(spec.ControllerPath);

            AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(spec.ControllerPath);
            controller.AddParameter("Speed", AnimatorControllerParameterType.Float);
            controller.AddParameter(spec.AttackParameter, AnimatorControllerParameterType.Trigger);
            controller.AddParameter("Hurt", AnimatorControllerParameterType.Trigger);

            AnimatorStateMachine machine = controller.layers[0].stateMachine;

            AnimatorState idle = null;
            AnimatorState move = null;
            AnimatorState attack = null;
            AnimatorState hurt = null;

            if (clips.TryGetValue(spec.IdleAnim, out AnimationClip idleClip))
            {
                idle = machine.AddState("Idle");
                idle.motion = idleClip;
                idle.speed = 1f;
            }

            if (clips.TryGetValue(spec.MoveAnim, out AnimationClip moveClip))
            {
                move = machine.AddState("Move");
                move.motion = moveClip;
            }

            if (clips.TryGetValue(spec.AttackAnim, out AnimationClip attackClip))
            {
                attack = machine.AddState("Attack");
                attack.motion = attackClip;
            }

            if (clips.TryGetValue(spec.HurtAnim, out AnimationClip hurtClip))
            {
                hurt = machine.AddState("Hurt");
                hurt.motion = hurtClip;
            }

            AnimatorState defaultState = idle != null ? idle : attack != null ? attack : move != null ? move : hurt;
            if (defaultState != null)
                machine.defaultState = defaultState;

            if (idle != null && move != null)
            {
                AddSpeedTransition(idle, move, AnimatorConditionMode.Greater, MoveThreshold);
                AddSpeedTransition(move, idle, AnimatorConditionMode.Less, MoveThreshold);
            }

            if (attack != null)
                AddTriggerTransition(machine, attack, spec.AttackParameter);

            if (hurt != null)
                AddTriggerTransition(machine, hurt, "Hurt");

            if (attack != null)
                AddReturnTransition(attack, idle, move);

            if (hurt != null)
                AddReturnTransition(hurt, idle, move);

            EditorUtility.SetDirty(controller);
        }

        private static void AddSpeedTransition(
            AnimatorState from,
            AnimatorState to,
            AnimatorConditionMode mode,
            float threshold)
        {
            AnimatorStateTransition transition = from.AddTransition(to);
            transition.hasExitTime = false;
            transition.exitTime = 0f;
            transition.duration = 0f;
            transition.AddCondition(mode, threshold, "Speed");
        }

        private static void AddTriggerTransition(AnimatorStateMachine machine, AnimatorState state, string parameter)
        {
            AnimatorStateTransition transition = machine.AddAnyStateTransition(state);
            transition.hasExitTime = false;
            transition.exitTime = 0f;
            transition.duration = 0f;
            transition.canTransitionToSelf = false;
            transition.AddCondition(AnimatorConditionMode.If, 0f, parameter);
        }

        private static void AddReturnTransition(AnimatorState from, AnimatorState idle, AnimatorState move)
        {
            AnimatorState target = move != null ? move : idle;
            if (target != null && move != null)
            {
                AnimatorStateTransition toMove = from.AddTransition(move);
                toMove.hasExitTime = true;
                toMove.exitTime = 0.92f;
                toMove.duration = 0f;
                toMove.AddCondition(AnimatorConditionMode.Greater, MoveThreshold, "Speed");
            }

            AnimatorState targetIdle = idle != null ? idle : move;
            if (targetIdle != null)
            {
                AnimatorStateTransition toIdle = from.AddTransition(targetIdle);
                toIdle.hasExitTime = true;
                toIdle.exitTime = 0.92f;
                toIdle.duration = 0f;

                if (idle != null)
                    toIdle.AddCondition(AnimatorConditionMode.Less, MoveThreshold, "Speed");
            }
        }

        // ---------------- PREFABS ----------------

        public static void ApplyDuckToPrefab()
        {
            if (!File.Exists(PlayerPrefabPath))
                return;

            GameObject root = PrefabUtility.LoadPrefabContents(PlayerPrefabPath);
            try
            {
                Transform visual = root.transform.Find("Visual");
                if (visual == null)
                {
                    Debug.LogWarning("[CharacterArtGenerator] El prefab del jugador no tiene 'Visual'.");
                    return;
                }

                SpriteRenderer renderer = visual.GetComponent<SpriteRenderer>();
                ApplyDuckToVisual(root, visual.gameObject, renderer);
                PrefabUtility.SaveAsPrefabAsset(root, PlayerPrefabPath);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }

            AssetDatabase.ImportAsset(PlayerPrefabPath, ImportAssetOptions.ForceUpdate);
        }

        /// <summary>Aplica el Animator y el driver del pato a un visual concreto.</summary>
        public static void ApplyDuckToVisual(GameObject player, GameObject visual, SpriteRenderer renderer)
        {
            CharacterSpec spec = GetSpec("Duck");
            if (spec == null || player == null || visual == null || renderer == null)
                return;

            AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(spec.ControllerPath);
            Sprite idleSprite = LoadSprite(spec, spec.IdleAnim, 0);
            if (controller == null || idleSprite == null)
                return;

            renderer.sprite = idleSprite;

            Animator animator = visual.GetComponent<Animator>();
            if (animator == null)
                animator = visual.AddComponent<Animator>();

            animator.runtimeAnimatorController = controller;
            animator.applyRootMotion = false;
            animator.updateMode = AnimatorUpdateMode.Normal;
            animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;

            DuckAnimatorDriver driver = visual.GetComponent<DuckAnimatorDriver>();
            if (driver == null)
                driver = visual.AddComponent<DuckAnimatorDriver>();

            SerializedObject driverObject = new SerializedObject(driver);
            SetObject(driverObject, "animator", animator);
            SetObject(driverObject, "body", player.GetComponent<Rigidbody2D>());
            driverObject.ApplyModifiedPropertiesWithoutUndo();

            PlayerVisualAnimator visualAnimator = visual.GetComponent<PlayerVisualAnimator>();
            if (visualAnimator != null)
            {
                SerializedObject visualObject = new SerializedObject(visualAnimator);
                SetObject(visualObject, "duckAnimator", driver);
                visualObject.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        internal static void ApplyToEnemyPrefab(string prefabPath, CharacterSpec spec)
        {
            if (!File.Exists(prefabPath))
            {
                Debug.LogWarning("[CharacterArtGenerator] No existe el prefab " + prefabPath);
                return;
            }

            GameObject root = PrefabUtility.LoadPrefabContents(prefabPath);
            try
            {
                Transform visual = root.transform.Find("VisualPivot/Visual");
                if (visual == null)
                    visual = root.transform.Find("Visual");

                if (visual == null)
                {
                    Debug.LogWarning("[CharacterArtGenerator] " + spec.Id + " no tiene un hijo Visual.");
                    return;
                }

                SpriteRenderer renderer = visual.GetComponent<SpriteRenderer>();
                AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(spec.ControllerPath);
                Sprite idleSprite = LoadSprite(spec, spec.IdleAnim, 0);

                if (renderer == null || controller == null || idleSprite == null)
                    return;

                renderer.sprite = idleSprite;

                // La animación por sprites sustituye al bob procedural para no
                // acumular dos transformaciones distintas.
                IdleAnimator oldIdle = visual.GetComponent<IdleAnimator>();
                if (oldIdle != null)
                    Object.DestroyImmediate(oldIdle, true);

                Animator animator = visual.GetComponent<Animator>();
                if (animator == null)
                    animator = visual.gameObject.AddComponent<Animator>();

                animator.runtimeAnimatorController = controller;
                animator.applyRootMotion = false;
                animator.updateMode = AnimatorUpdateMode.Normal;
                animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;

                EnemyAnimatorDriver driver = visual.GetComponent<EnemyAnimatorDriver>();
                if (driver == null)
                    driver = visual.gameObject.AddComponent<EnemyAnimatorDriver>();

                SerializedObject driverObject = new SerializedObject(driver);
                SetObject(driverObject, "animator", animator);
                SetObject(driverObject, "body", root.GetComponent<Rigidbody2D>());
                SetObject(driverObject, "health", root.GetComponent<EnemyHealth>());
                driverObject.ApplyModifiedPropertiesWithoutUndo();

                // Los jefes ocupan casi todo el fotograma: recolocamos su
                // sombra según el píxel más bajo real del dibujo.
                if (spec.Size >= 128)
                {
                    Transform shadow = root.transform.Find("Shadow");
                    if (shadow != null)
                    {
                        Vector3 shadowPosition = shadow.localPosition;
                        shadowPosition.y = spec.GroundOffset * visual.localScale.y - 0.04f;
                        shadow.localPosition = shadowPosition;
                    }
                }

                PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }

            // Fuerza a Unity a releer el prefab desde disco para que el
            // Animator resuelva el controlador recién recreado.
            AssetDatabase.ImportAsset(prefabPath, ImportAssetOptions.ForceUpdate);
        }

        private static void SetObject(SerializedObject serialized, string property, Object value)
        {
            SerializedProperty found = serialized.FindProperty(property);
            if (found != null)
                found.objectReferenceValue = value;
        }

        private static Sprite LoadSprite(CharacterSpec spec, string animation, int frame)
        {
            Object[] assets = AssetDatabase.LoadAllAssetsAtPath(spec.SheetPath);
            string wanted = SpriteName(spec, animation, frame);

            for (int i = 0; i < assets.Length; i++)
            {
                if (assets[i] is Sprite sprite && sprite.name == wanted)
                    return sprite;
            }

            return null;
        }

        // ---------------- PREVISUALIZACIÓN ----------------

        private static void BuildPreviews(List<CharacterSpec> specs)
        {
            string folder = Path.GetFullPath(PreviewFolder);
            Directory.CreateDirectory(folder);

            for (int s = 0; s < specs.Count; s++)
            {
                CharacterSpec spec = specs[s];
                int columns = 1;
                int scale = 3;

                for (int i = 0; i < spec.Animations.Count; i++)
                    columns = Mathf.Max(columns, spec.Animations[i].Frames);

                int cellW = spec.Size * scale;
                int cellH = spec.Size * scale;
                int gap = 4;
                int width = columns * (cellW + gap) + gap;
                int height = spec.Animations.Count * (cellH + gap) + gap;

                PixelCanvas preview = new PixelCanvas(width, height);
                Color32 light = Pal.C(52, 56, 70);
                Color32 dark = Pal.C(38, 41, 54);

                for (int y = 0; y < height; y++)
                {
                    for (int x = 0; x < width; x++)
                    {
                        bool checker = ((x / 8) + (y / 8)) % 2 == 0;
                        preview.Set(x, y, checker ? light : dark);
                    }
                }

                // La fila 0 de la hoja (Idle) se muestra arriba en la preview.
                for (int i = 0; i < spec.Animations.Count; i++)
                {
                    CharAnimation animation = spec.Animations[i];
                    int row = spec.Animations.Count - 1 - i;
                    int originY = gap + row * (cellH + gap);

                    for (int frame = 0; frame < animation.Frames; frame++)
                    {
                        PixelCanvas canvas = new PixelCanvas(spec.Size, spec.Size);
                        animation.Draw(canvas, frame, animation.Frames);
                        int originX = gap + frame * (cellW + gap);

                        for (int y = 0; y < spec.Size; y++)
                        {
                            for (int x = 0; x < spec.Size; x++)
                            {
                                Color32 color = canvas.Get(x, y);
                                if (color.a == 0)
                                    continue;

                                for (int sy = 0; sy < scale; sy++)
                                    for (int sx = 0; sx < scale; sx++)
                                        preview.Set(originX + x * scale + sx, originY + y * scale + sy, color);
                            }
                        }
                    }
                }

                Texture2D texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
                texture.SetPixels32(preview.Pixels);
                texture.Apply();
                File.WriteAllBytes(Path.Combine(folder, spec.Id + ".png"), texture.EncodeToPNG());
                Object.DestroyImmediate(texture);
            }
        }

        // ---------------- UTILIDADES ----------------

        private static List<CharacterSpec> GetSpecs()
        {
            if (_cachedSpecs != null)
                return _cachedSpecs;

            List<CharacterSpec> specs = new List<CharacterSpec>();
            specs.Add(BuildDuckSpec());
            AddEnemySpecs(specs);
            AddBossSpecs(specs);
            _cachedSpecs = specs;
            return specs;
        }

        internal static CharacterSpec GetSpec(string id)
        {
            List<CharacterSpec> specs = GetSpecs();
            for (int i = 0; i < specs.Count; i++)
            {
                if (specs[i].Id == id)
                    return specs[i];
            }

            return null;
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path))
                return;

            string parent = Path.GetDirectoryName(path)?.Replace('\\', '/');
            string name = Path.GetFileName(path);

            if (string.IsNullOrEmpty(parent) || string.IsNullOrEmpty(name))
                return;

            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, name);
        }

        // ---------------- EL PATO ----------------

        private struct DuckPose
        {
            public float BodyDy;
            public float Squash;
            public float HeadDx;
            public float HeadDy;
            public float WingDx;
            public float WingDy;
            public float TailDy;
            public float FootLx;
            public float FootLy;
            public float FootRx;
            public float FootRy;
            public float BeakOpen;
            public bool Blink;
            public bool Hurt;
            public bool Squawk;
            public float Lean;
        }

        private static CharacterSpec BuildDuckSpec()
        {
            CharacterSpec spec = new CharacterSpec
            {
                Id = "Duck",
                Size = 64,
                PixelsPerUnit = 64,
                IdleAnim = "Idle",
                MoveAnim = "Walk",
                AttackAnim = "Shoot",
                HurtAnim = "Hurt",
                AttackParameter = "Shoot"
            };

            spec.Animations.Add(new CharAnimation
            {
                Name = "Idle", Frames = 6, Fps = 8f, Loop = true, Draw = DrawDuckIdle
            });
            spec.Animations.Add(new CharAnimation
            {
                Name = "Walk", Frames = 8, Fps = 12f, Loop = true, Draw = DrawDuckWalk
            });
            spec.Animations.Add(new CharAnimation
            {
                Name = "Shoot", Frames = 4, Fps = 14f, Loop = false, Draw = DrawDuckShoot
            });
            spec.Animations.Add(new CharAnimation
            {
                Name = "Hurt", Frames = 4, Fps = 10f, Loop = false, Draw = DrawDuckHurt
            });

            return spec;
        }

        private static void DrawDuckIdle(PixelCanvas canvas, int frame, int count)
        {
            float[] bob = { 0f, 0.6f, 1.1f, 1.2f, 0.7f, 0.2f };
            float[] squash = { 1f, 1.01f, 1.03f, 1.02f, 1f, 0.99f };

            DrawDuck(canvas, new DuckPose
            {
                BodyDy = bob[frame],
                Squash = squash[frame],
                HeadDy = bob[frame] * 0.65f,
                WingDy = Mathf.Sin(frame / (float)count * Mathf.PI * 2f) * 0.8f,
                TailDy = Mathf.Sin(frame / (float)count * Mathf.PI * 2f + 1f) * 1.2f,
                Blink = frame == 4
            });
        }

        private static void DrawDuckWalk(PixelCanvas canvas, int frame, int count)
        {
            float phase = frame / (float)count * Mathf.PI * 2f;

            int[] stepX = { 0, 3, 4, 3, 0, -3, -4, -3 };
            int[] lift = { 0, 0, 0, 0, 0, 0, 0, 0 };
            float[] bob = { 1.4f, 1f, 0.2f, 0.9f, 1.4f, 1f, 0.2f, 0.9f };

            int leftX = stepX[frame];
            int rightX = -leftX;

            int leftLift = Mathf.RoundToInt(Mathf.Max(0f, Mathf.Cos(phase)) * 3f);
            int rightLift = Mathf.RoundToInt(Mathf.Max(0f, Mathf.Cos(phase + Mathf.PI)) * 3f);

            DrawDuck(canvas, new DuckPose
            {
                BodyDy = bob[frame],
                Squash = 1f,
                HeadDy = bob[frame] * 0.7f,
                HeadDx = Mathf.Sin(phase * 2f) * 0.8f,
                WingDy = Mathf.Sin(phase * 2f) * 1.6f,
                WingDx = -0.6f,
                TailDy = Mathf.Cos(phase) * 1.5f,
                FootLx = leftX,
                FootLy = leftLift,
                FootRx = rightX,
                FootRy = rightLift,
                Lean = Mathf.Sin(phase) * 1.5f
            });
        }

        private static void DrawDuckShoot(PixelCanvas canvas, int frame, int count)
        {
            DuckPose pose = DetectShootPose(frame);
            DrawDuck(canvas, pose);

            if (frame == 1)
            {
                // Fogonazo del pico.
                PixelArt.Glow(canvas, 61f, 45f, 5f, Pal.C(255, 240, 170, 150), 3);
                PixelArt.Star(canvas, 62f, 45f, 4f, 1.5f, 6, Pal.C(255, 255, 240, 235));
                PixelArt.Star(canvas, 60f, 43f, 2.5f, 1f, 4, Pal.C(120, 220, 255, 210));
            }
        }

        private static DuckPose DetectShootPose(int frame)
        {
            switch (frame)
            {
                case 0:
                    return new DuckPose
                    {
                        BodyDy = 0f,
                        Squash = 0.94f,
                        HeadDx = -2f,
                        HeadDy = 0f,
                        WingDy = 1f,
                        BeakOpen = 0.15f,
                        Lean = -1f
                    };
                case 1:
                    return new DuckPose
                    {
                        BodyDy = -1f,
                        Squash = 1.04f,
                        HeadDx = 3f,
                        HeadDy = -0.5f,
                        WingDy = -1.5f,
                        BeakOpen = 1f,
                        Squawk = true,
                        Lean = 1.5f
                    };
                case 2:
                    return new DuckPose
                    {
                        BodyDy = -1.6f,
                        Squash = 1.06f,
                        HeadDx = 1f,
                        HeadDy = -1f,
                        WingDy = -0.5f,
                        BeakOpen = 0.45f,
                        Lean = 0.5f
                    };
                default:
                    return new DuckPose
                    {
                        BodyDy = -0.4f,
                        Squash = 0.98f,
                        WingDy = 0.4f,
                        BeakOpen = 0f
                    };
            }
        }

        private static void DrawDuckHurt(PixelCanvas canvas, int frame, int count)
        {
            float[] squash = { 0.72f, 0.8f, 0.9f, 1f };
            float[] bodyDy = { -2.5f, -1.5f, -0.7f, 0f };
            float[] headDy = { -4f, -3f, -1.2f, 0f };

            DuckPose pose = new DuckPose
            {
                BodyDy = bodyDy[frame],
                Squash = squash[frame],
                HeadDy = headDy[frame],
                HeadDx = frame == 0 ? -2f : frame == 1 ? 1.5f : 0f,
                WingDy = -2f,
                FootLx = frame == 0 ? -2f : 0f,
                FootRx = frame == 0 ? 2f : 0f,
                BeakOpen = frame < 2 ? 0.8f : 0.15f,
                Hurt = frame < 2,
                Squawk = frame < 2,
                Blink = frame == 2,
                Lean = frame == 0 ? -3f : frame == 1 ? 2f : 0f
            };

            DrawDuck(canvas, pose);

            if (frame < 2)
            {
                canvas.Set(50, 47, Pal.C(120, 214, 255));
                canvas.Set(50, 45, Pal.C(150, 230, 255));
                canvas.Set(51, 43, Pal.C(120, 214, 255));
                canvas.Set(53, 46, Pal.C(120, 214, 255));
            }
        }

        private static void DrawDuck(PixelCanvas canvas, DuckPose pose)
        {
            Pal.Skin bodySkin = new Pal.Skin(
                Pal.C(88, 52, 10),
                Pal.C(255, 214, 64),
                Pal.C(233, 168, 28),
                Pal.C(255, 245, 172));

            Color32 beak = Pal.C(255, 152, 46);
            Color32 beakDark = Pal.C(214, 96, 20);
            Color32 beakLight = Pal.C(255, 196, 96);
            Color32 foot = Pal.C(255, 160, 52);
            Color32 footDark = Pal.C(206, 100, 22);
            Color32 eyeDark = Pal.C(40, 30, 24);
            Color32 white = Pal.C(255, 255, 255);
            Color32 blush = Pal.C(255, 146, 116, 145);
            Color32 wingBase = Pal.C(255, 228, 104);
            Color32 wingShade = Pal.C(236, 174, 36);
            Color32 wingLight = Pal.C(255, 248, 182);
            Color32 mouth = Pal.C(116, 40, 28);
            Color32 tongue = Pal.C(232, 108, 92);

            float squash = Mathf.Max(0.62f, pose.Squash);
            float rx = 18.5f * (1f + (1f - squash) * 0.5f);
            float ry = 14.5f * squash;
            float bodyCx = 30f + pose.Lean * 0.25f;
            float bodyCy = 7.5f + ry + pose.BodyDy;

            float headR = 12.5f;
            float headCx = 43f + pose.HeadDx + pose.Lean * 0.55f;
            float headCy = 41.5f + pose.HeadDy + pose.BodyDy * 0.25f;

            // ---------------- COLA ----------------
            DrawDuckTail(canvas, bodyCx - rx, bodyCy, pose.TailDy, bodySkin);

            // ---------------- PATAS Y PIES ----------------
            float leftFootX = 22f + pose.FootLx;
            float rightFootX = 39f + pose.FootRx;
            float leftFootY = 2.5f + pose.FootLy;
            float rightFootY = 2.5f + pose.FootRy;

            DrawDuckLeg(canvas, leftFootX, leftFootY, bodyCy - ry * 0.45f, foot, footDark, bodySkin.Outline);
            DrawDuckLeg(canvas, rightFootX, rightFootY, bodyCy - ry * 0.45f, foot, footDark, bodySkin.Outline);

            // ---------------- CUERPO + CUELLO + CABEZA ----------------
            Silhouette shape = new Silhouette(canvas.Width, canvas.Height);
            shape.AddEllipse(bodyCx, bodyCy, rx, ry);
            shape.AddEllipse(headCx - 3.5f, bodyCy + ry * 0.7f, rx * 0.48f, ry * 0.62f);
            shape.AddCircle(headCx, headCy, headR);

            // Relleno base.
            PixelArt.PaintSilhouette(canvas, shape, bodySkin, outlineWidth: 2, shade: false, highlight: false);

            // Sombreado por zonas, siempre recortado a la silueta.
            canvas.EllipseClipped(bodyCx + 2f, bodyCy - ry * 0.62f, rx * 0.98f, ry * 0.55f, bodySkin.Shade, shape);
            canvas.EllipseClipped(bodyCx + rx * 0.45f, bodyCy - ry * 0.25f, rx * 0.45f, ry * 0.45f, bodySkin.Shade, shape);
            canvas.EllipseClipped(headCx + 2f, headCy - headR * 0.55f, headR * 0.9f, headR * 0.5f, bodySkin.Shade, shape);

            // Barriga y luces.
            canvas.EllipseClipped(bodyCx + 4.5f, bodyCy - ry * 0.08f, rx * 0.62f, ry * 0.52f, Pal.C(255, 232, 126), shape);
            canvas.EllipseClipped(bodyCx + 5.5f, bodyCy + ry * 0.08f, rx * 0.36f, ry * 0.3f, Pal.C(255, 246, 180), shape);
            canvas.EllipseClipped(headCx - headR * 0.32f, headCy + headR * 0.4f, headR * 0.5f, headR * 0.34f, bodySkin.Light, shape);

            // ---------------- ALA ----------------
            DrawDuckWing(canvas, bodyCx - 2.5f + pose.WingDx, bodyCy + 1.8f + pose.WingDy, wingBase, wingShade, wingLight, bodySkin.Outline);

            // ---------------- CARA ----------------
            float eyeX = headCx + 2.6f;
            float eyeY = headCy + 3.8f;

            if (pose.Hurt)
            {
                DrawDuckCrossEye(canvas, eyeX, eyeY, eyeDark);
                canvas.Line(new Vector2(eyeX - 4f, eyeY + 5.5f), new Vector2(eyeX + 3f, eyeY + 4.5f), 1.5f, bodySkin.Outline);
            }
            else if (pose.Blink)
            {
                canvas.Line(new Vector2(eyeX - 2.4f, eyeY), new Vector2(eyeX + 2.4f, eyeY - 0.4f), 1.8f, eyeDark);
                canvas.Line(new Vector2(eyeX - 3.5f, eyeY + 2.4f), new Vector2(eyeX + 4.5f, eyeY + 1.8f), 1.2f, bodySkin.Outline);
            }
            else
            {
                canvas.Ellipse(eyeX, eyeY, 4.3f, 4.9f, bodySkin.Outline);
                canvas.Ellipse(eyeX, eyeY, 3.5f, 4.1f, white);
                canvas.Ellipse(eyeX + 0.7f, eyeY - 0.2f, 2f, 2.7f, eyeDark);
                canvas.Set(Mathf.RoundToInt(eyeX - 0.8f), Mathf.RoundToInt(eyeY + 1.7f), white);
                canvas.Set(Mathf.RoundToInt(eyeX + 0.1f), Mathf.RoundToInt(eyeY + 0.9f), white);

                // Párpado superior.
                canvas.Line(new Vector2(eyeX - 3.6f, eyeY + 2.5f), new Vector2(eyeX + 4.4f, eyeY + 1.9f), 1.2f, bodySkin.Outline);

                // Ceja fina y algo inclinada.
                canvas.Line(new Vector2(eyeX - 2.6f, eyeY + 5.1f), new Vector2(eyeX + 3.2f, eyeY + 4.4f), 1.1f, bodySkin.Outline);
            }

            // Mejilla.
            canvas.Ellipse(headCx + 1.8f, headCy - 3.6f, 3.1f, 2f, blush);

            // ---------------- PICO ----------------
            DrawDuckBill(canvas, headCx + headR * 0.68f, headCy, pose.BeakOpen, beak, beakDark, beakLight, mouth, tongue);

            // ---------------- MECHÓN ----------------
            DrawDuckTuft(canvas, headCx, headCy, headR, bodySkin);
        }

        private static void DrawDuckTail(
            PixelCanvas canvas,
            float joinX,
            float bodyCy,
            float tailDy,
            Pal.Skin skin)
        {
            Vector2[] tips =
            {
                new Vector2(joinX - 9.5f, bodyCy + 10f + tailDy),
                new Vector2(joinX - 12.5f, bodyCy + 3.5f + tailDy),
                new Vector2(joinX - 9f, bodyCy - 3.5f + tailDy)
            };

            Vector2 baseTop = new Vector2(joinX + 2f, bodyCy + 3f);
            Vector2 baseBottom = new Vector2(joinX + 2f, bodyCy - 4f);

            for (int i = 0; i < tips.Length; i++)
            {
                Vector2 basePoint = i == 0 ? baseTop : i == 1 ? (baseTop + baseBottom) * 0.5f : baseBottom;
                DrawFeather(canvas, basePoint, tips[i], 5.6f, skin.Outline, i == 1 ? skin.Shade : skin.Body);
            }
        }

        private static void DrawFeather(
            PixelCanvas canvas,
            Vector2 root,
            Vector2 tip,
            float width,
            Color32 outline,
            Color32 fill)
        {
            Vector2 dir = (tip - root).normalized;
            Vector2 perp = new Vector2(-dir.y, dir.x) * width * 0.5f;

            Vector2[] outer =
            {
                root - perp,
                root + perp,
                tip + perp * 0.1f,
                tip,
                tip - perp * 0.1f
            };

            canvas.Polygon(outer, outline);

            Vector2 innerRoot = root + dir * 1.2f;
            Vector2 innerTip = tip - dir * 1.6f;
            Vector2[] inner =
            {
                innerRoot - perp * 0.55f,
                innerRoot + perp * 0.55f,
                innerTip + perp * 0.08f,
                innerTip,
                innerTip - perp * 0.08f
            };

            canvas.Polygon(inner, fill);
        }

        private static void DrawDuckWing(
            PixelCanvas canvas,
            float cx,
            float cy,
            Color32 baseColor,
            Color32 shadeColor,
            Color32 lightColor,
            Color32 outline)
        {
            // Ala plegada sobre el costado: hombro redondeado arriba y tres
            // puntas de pluma escalonadas hacia atrás (izquierda).
            Vector2[] points =
            {
                new Vector2(cx + 4.0f, cy + 5.5f),
                new Vector2(cx - 0.5f, cy + 7.2f),
                new Vector2(cx - 6.0f, cy + 5.5f),
                new Vector2(cx - 9.5f, cy + 2.5f),
                new Vector2(cx - 11.5f, cy + 0.5f),
                new Vector2(cx - 8.5f, cy - 0.4f),
                new Vector2(cx - 11.0f, cy - 2.4f),
                new Vector2(cx - 7.5f, cy - 3.4f),
                new Vector2(cx - 8.5f, cy - 5.4f),
                new Vector2(cx - 3.5f, cy - 4.4f),
                new Vector2(cx + 1.5f, cy - 1.8f),
                new Vector2(cx + 4.5f, cy + 1.0f)
            };

            Silhouette wing = new Silhouette(canvas.Width, canvas.Height);
            wing.AddPolygon(points);

            // Relleno algo más oscuro que el cuerpo y contorno cálido fino:
            // así el ala se lee como plumaje y no como un agujero.
            Color32 wingLine = Pal.C(158, 98, 18);
            PixelArt.PaintSilhouette(canvas, wing, new Pal.Skin(wingLine, baseColor, shadeColor, lightColor), 1, false, false);

            canvas.EllipseClipped(cx - 1.5f, cy - 2.4f, 7.5f, 2.9f, shadeColor, wing);
            canvas.EllipseClipped(cx - 1.5f, cy + 3.0f, 6.0f, 2.4f, lightColor, wing);

            // Una sola línea de coberteras; las puntas ya las marca la silueta.
            canvas.Line(new Vector2(cx + 0.8f, cy + 3.6f), new Vector2(cx - 7.6f, cy - 0.4f), 1.1f, wingLine);
            canvas.Line(new Vector2(cx - 6.6f, cy - 0.6f), new Vector2(cx - 9.2f, cy - 2.2f), 1.0f, wingLine);

            // Brillo del hombro.
            canvas.Line(new Vector2(cx + 0.5f, cy + 5.2f), new Vector2(cx - 4.2f, cy + 4.8f), 1.1f, lightColor);
        }

        private static void DrawDuckBill(
            PixelCanvas canvas,
            float baseX,
            float centerY,
            float open,
            Color32 beak,
            Color32 beakDark,
            Color32 beakLight,
            Color32 mouth,
            Color32 tongue)
        {
            float openPx = open * 4.5f;
            float tipX = Mathf.Min(63.5f, baseX + 9.5f);
            float topY = centerY + 4.2f;
            float midY = centerY + 0.2f;

            // Mandíbula superior: alta en la base y redondeada en la punta.
            Vector2[] upper =
            {
                new Vector2(baseX - 1f, topY),
                new Vector2(tipX - 4.5f, topY + 0.5f),
                new Vector2(tipX - 0.6f, midY + 2.0f),
                new Vector2(tipX + 0.6f, midY + 0.8f),
                new Vector2(tipX - 0.8f, midY - 0.5f),
                new Vector2(baseX - 1f, midY - 0.7f)
            };

            // Mandíbula inferior: más corta y fina; baja al abrir el pico.
            Vector2[] lower =
            {
                new Vector2(baseX - 1f, midY - 0.9f),
                new Vector2(tipX - 4.2f, midY - 1.5f - openPx * 0.22f),
                new Vector2(tipX - 1.4f, midY - 2.1f - openPx * 0.72f),
                new Vector2(baseX - 1f, midY - 1.4f - openPx)
            };

            Silhouette bill = new Silhouette(canvas.Width, canvas.Height);
            bill.AddPolygon(upper);
            bill.AddPolygon(lower);

            PixelArt.PaintSilhouette(canvas, bill, new Pal.Skin(beakDark, beak, beakDark, beakLight), 1, false, false);

            // Luz superior del pico.
            canvas.Line(new Vector2(baseX + 1f, topY - 0.8f), new Vector2(tipX - 4.6f, topY - 0.2f), 1.2f, beakLight);

            if (open > 0.2f)
            {
                Vector2[] mouthShape =
                {
                    new Vector2(baseX + 0.5f, midY - 0.7f),
                    new Vector2(tipX - 4.4f, midY - 1.0f - openPx * 0.2f),
                    new Vector2(tipX - 2.2f, midY - 1.9f - openPx * 0.7f),
                    new Vector2(baseX + 0.5f, midY - 1.2f - openPx)
                };

                canvas.Polygon(mouthShape, mouth);

                if (open > 0.6f)
                    canvas.Ellipse(baseX + 3f, midY - 1.5f - openPx * 0.55f, 2.4f, 1.1f, tongue);
            }
            else
            {
                canvas.Line(new Vector2(baseX + 1f, midY - 0.9f), new Vector2(tipX - 4.2f, midY - 1.2f), 1.1f, beakDark);
            }

            // Fosa nasal.
            canvas.Set(Mathf.RoundToInt(baseX + 2.6f), Mathf.RoundToInt(topY - 1.5f), beakDark);
        }

        private static void DrawDuckTuft(PixelCanvas canvas, float headCx, float headCy, float headR, Pal.Skin skin)
        {
            Vector2 root = new Vector2(headCx - headR * 0.3f, headCy + headR * 0.8f);

            DrawDuckFeather(canvas, root + new Vector2(-2.2f, 0.2f), root + new Vector2(-5.2f, 5.8f), 5.4f, skin);
            DrawDuckFeather(canvas, root + new Vector2(1.8f, 0.4f), root + new Vector2(0.8f, 6.6f), 5.2f, skin);
        }

        private static void DrawDuckFeather(PixelCanvas canvas, Vector2 root, Vector2 tip, float width, Pal.Skin skin)
        {
            DrawFeather(canvas, root, tip, width, skin.Outline, skin.Body);
        }

        private static void DrawDuckLeg(
            PixelCanvas canvas,
            float footX,
            float footY,
            float hipY,
            Color32 foot,
            Color32 footDark,
            Color32 outline)
        {
            int fx = Mathf.RoundToInt(footX);
            int fy = Mathf.RoundToInt(footY);

            // Pierna escondida tras el cuerpo.
            canvas.Rect(fx - 1, fy + 2, fx + 1, Mathf.RoundToInt(hipY), outline);
            canvas.Rect(fx, fy + 2, fx + 1, Mathf.RoundToInt(hipY), footDark);

            // Pie palmeado con tres dedos.
            DrawWebbedToe(canvas, fx, fy + 1.2f, 7.5f, 0.5f, foot, footDark, outline, 3.6f);
            DrawWebbedToe(canvas, fx, fy + 1.8f, 9.5f, 2.4f, foot, footDark, outline, 3.6f);
            DrawWebbedToe(canvas, fx, fy + 2.4f, 7.5f, 4.2f, foot, footDark, outline, 3.6f);

            canvas.Ellipse(fx, fy + 2f, 4.2f, 2.8f, outline);
            canvas.Ellipse(fx, fy + 2f, 3.2f, 2f, foot);

            canvas.Line(new Vector2(fx - 1f, fy + 0.8f), new Vector2(fx + 6f, fy + 0.8f), 1.1f, footDark);
        }

        private static void DrawWebbedToe(
            PixelCanvas canvas,
            float fx,
            float fy,
            float length,
            float angleY,
            Color32 foot,
            Color32 footDark,
            Color32 outline,
            float width)
        {
            Vector2 a = new Vector2(fx, fy + 0.5f);
            Vector2 b = new Vector2(fx + length, fy + angleY);
            canvas.Line(a, b, width + 1.6f, outline);
            canvas.Line(a, b, width, foot);
            canvas.Line(a + new Vector2(1f, 0f), b - new Vector2(0.5f, 0f), width * 0.35f, footDark);
        }

        private static void DrawDuckCrossEye(PixelCanvas canvas, float x, float y, Color32 color)
        {
            canvas.Line(new Vector2(x - 2.6f, y - 2.6f), new Vector2(x + 2.6f, y + 2.6f), 1.7f, color);
            canvas.Line(new Vector2(x + 2.6f, y - 2.6f), new Vector2(x - 2.6f, y + 2.6f), 1.7f, color);
        }

    }
}
#endif
