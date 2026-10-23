#if UNITY_EDITOR
using System.Collections.Generic;
using DuckOrDie.CameraSystem;
using DuckOrDie.Core;
using DuckOrDie.Dungeon;
using DuckOrDie.Player;
using DuckOrDie.UI;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace DuckOrDie.EditorTools
{
    public static partial class DuckOrDieSetup
    {
        private const string MenuScenePath = SceneDir + "/Menu.unity";

        private static void CreateScene()
        {
            CreateMainScene();
            CreateMenuScene();
        }

        // ================================================================
        // ESCENA PRINCIPAL
        // ================================================================

        private static void CreateMainScene()
        {
            NewSceneMode mode = Application.isBatchMode ? NewSceneMode.Single : NewSceneMode.Additive;
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, mode);
            SceneManager.SetActiveScene(scene);

            GameObject cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            cameraObject.transform.position = new Vector3(0f, 0f, -10f);

            Camera camera = cameraObject.AddComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = 5.5f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.018f, 0.021f, 0.035f);
            camera.nearClipPlane = 0.1f;
            camera.farClipPlane = 100f;

            cameraObject.AddComponent<AudioListener>();
            CameraController cameraController = cameraObject.AddComponent<CameraController>();

            GameObject player = (GameObject)PrefabUtility.InstantiatePrefab(_playerPrefab);
            player.transform.position = new Vector3(0f, -2f, 0f);

            PlayerInputHandler input = player.GetComponent<PlayerInputHandler>();
            if (input != null)
                SetObject(input, "worldCamera", camera);

            GameObject managers = new GameObject("_Managers");
            GameManager gameManager = managers.AddComponent<GameManager>();
            SetInt(gameManager, "initialMaxHealth", 6);
            SetInt(gameManager, "maxHealth", 6);
            SetInt(gameManager, "currentHealth", 6);
            SetInt(gameManager, "coins", 2);
            SetInt(gameManager, "bombs", 2);
            SetInt(gameManager, "keys", 1);
            SetInt(gameManager, "maxFloors", 5);

            SetObject(cameraController, "target", player.transform);

            if (_audioManagerPrefab != null)
                PrefabUtility.InstantiatePrefab(_audioManagerPrefab);

            CreateEventSystem();

            GameObject dungeonObject = new GameObject("Dungeon");
            DungeonGenerator dungeon = dungeonObject.AddComponent<DungeonGenerator>();
            SetObject(dungeon, "startRoomPrefab", _startRoomPrefab);
            SetObject(dungeon, "combatRoomPrefab", _combatRoomPrefab);
            SetObject(dungeon, "treasureRoomPrefab", _treasureRoomPrefab);
            SetObject(dungeon, "shopRoomPrefab", _shopRoomPrefab);
            SetObject(dungeon, "bossRoomPrefab", _bossRoomPrefab);
            SetObject(dungeon, "doorPrefab", _doorPrefab != null ? _doorPrefab.GetComponent<Door>() : null);
            SetObject(dungeon, "sealedDoorPrefab", _sealedDoorPrefab);
            SetArray(dungeon, "enemyPrefabs", _enemyPrefabs);
            SetArray(dungeon, "bossPrefabs", _bossPrefabs);
            SetArray(dungeon, "obstaclePrefabs", new Object[] { _rockPrefab, _poopPrefab });
            SetArray(dungeon, "treasureItems", _treasureItems.ToArray());
            SetArray(dungeon, "activeTreasureItems", _activeTreasureItems.ToArray());
            SetArray(dungeon, "shopPassiveItems", _shopPassiveItems.ToArray());
            SetArray(dungeon, "shopActiveItems", _shopActiveItems.ToArray());
            SetVector2(dungeon, "roomSpacing", new Vector2(20f, 12f));
            SetInt(dungeon, "roomCount", 12);
            SetFloat(dungeon, "loopChance", 0.16f);
            SetInt(dungeon, "seed", 0); // 0 = nueva mazmorra en cada partida
            SetBool(dungeon, "generateOnStart", true);
            SetInt(dungeon, "maxFloors", 5);
            SetObject(dungeon, "player", player.transform);
            SetObject(dungeon, "cameraController", cameraController);

            CreateMainHud(dungeon);
            CreateBossBar();
            CreateItemBanner();
            CreatePauseMenu();
            CreateRunEndScreen();
            CreateFloorTitleCard();
            CreateScreenFade();

            EditorSceneManager.SaveScene(scene, ScenePath);
            AddSceneToBuildSettings();

            Debug.Log($"[DuckOrDieSetup] Escena guardada en {ScenePath}");
        }

        private static void CreateMainHud(DungeonGenerator dungeon)
        {
            Canvas canvas = CreateCanvas("Canvas_HUD", 0);
            CanvasGroup group = canvas.gameObject.AddComponent<CanvasGroup>();
            HUDController hud = canvas.gameObject.AddComponent<HUDController>();

            Image vignette = CreateFullScreenImage(canvas.transform, "Vignette", _vignette, Color.white);
            vignette.type = Image.Type.Simple;

            Image damageFlash = CreateFullScreenImage(
                canvas.transform, "DamageFlash", _white, new Color(0.7f, 0.05f, 0.08f, 0f));
            damageFlash.raycastTarget = false;

            Image lowHealth = CreateFullScreenImage(
                canvas.transform, "LowHealth", _white, new Color(0.55f, 0f, 0f, 0f));
            lowHealth.raycastTarget = false;

            // ---------------- Vida y recursos (arriba izquierda) ----------------
            Image statusPanel = CreatePanel(
                canvas.transform, "StatusPanel", _panel,
                new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(24f, -24f), new Vector2(342f, 152f));

            GameObject hearts = new GameObject("Hearts", typeof(RectTransform));
            hearts.transform.SetParent(statusPanel.transform, false);
            RectTransform heartsRect = hearts.GetComponent<RectTransform>();
            heartsRect.anchorMin = new Vector2(0f, 1f);
            heartsRect.anchorMax = new Vector2(0f, 1f);
            heartsRect.pivot = new Vector2(0f, 1f);
            heartsRect.anchoredPosition = new Vector2(18f, -14f);
            heartsRect.sizeDelta = new Vector2(306f, 42f);

            HorizontalLayoutGroup layout = hearts.AddComponent<HorizontalLayoutGroup>();
            layout.spacing = 2f;
            layout.childAlignment = TextAnchor.MiddleLeft;
            layout.childControlWidth = false;
            layout.childControlHeight = false;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = false;

            Image heartPrefab = CreateHeartUiPrefab();

            SetObject(hud, "hudCanvas", group);
            SetObject(hud, "heartContainer", hearts.transform);
            SetObject(hud, "heartPrefab", heartPrefab);
            SetObject(hud, "fullHeartSprite", _heartFull);
            SetObject(hud, "halfHeartSprite", _heartHalf);
            SetObject(hud, "emptyHeartSprite", _heartEmpty);
            SetObject(hud, "damageFlash", damageFlash);
            SetObject(hud, "lowHealthOverlay", lowHealth);

            CreateResourceSlot(statusPanel.transform, "Coin", _coin, new Vector2(20f, -68f));
            TextMeshProUGUI coinsText = CreateText(
                statusPanel.transform, "CoinsText", "0",
                new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(48f, -60f),
                new Vector2(54f, 30f), 23f, TextAlignmentOptions.Left,
                new Color(1f, 0.88f, 0.45f));

            CreateResourceSlot(statusPanel.transform, "Bomb", _bomb, new Vector2(128f, -68f));
            TextMeshProUGUI bombsText = CreateText(
                statusPanel.transform, "BombsText", "0",
                new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(156f, -60f),
                new Vector2(54f, 30f), 23f, TextAlignmentOptions.Left,
                new Color(1f, 0.72f, 0.55f));

            CreateResourceSlot(statusPanel.transform, "Key", _key, new Vector2(236f, -68f));
            TextMeshProUGUI keysText = CreateText(
                statusPanel.transform, "KeysText", "0",
                new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(264f, -60f),
                new Vector2(54f, 30f), 23f, TextAlignmentOptions.Left,
                new Color(0.82f, 0.9f, 1f));

            SetObject(hud, "coinsText", coinsText);
            SetObject(hud, "bombsText", bombsText);
            SetObject(hud, "keysText", keysText);

            CreateText(
                statusPanel.transform, "HealthTag", "VIDA",
                new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(18f, -118f),
                new Vector2(120f, 20f), 14f, TextAlignmentOptions.Left,
                new Color(0.62f, 0.68f, 0.78f));

            TextMeshProUGUI floorText = CreateText(
                canvas.transform, "FloorText", "PISO 1  ·  EL SÓTANO",
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -15f),
                new Vector2(780f, 38f), 23f, TextAlignmentOptions.Top,
                new Color(1f, 0.84f, 0.44f));
            SetObject(hud, "floorText", floorText);

            CreateMinimap(canvas.transform, dungeon);
            CreateActiveItemWidget(canvas.transform, hud);
            CreateStatsPanel(canvas.transform, hud);

            if (_font != null)
            {
                CreateText(
                    canvas.transform, "Controls",
                    "WASD mover  ·  Flechas/clic disparar  ·  E/clic derecho bate  ·  ESPACIO bomba  ·  Q objeto  ·  TAB stats  ·  ESC pausa",
                    new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 15f),
                    new Vector2(1500f, 28f), 16f, TextAlignmentOptions.Bottom,
                    new Color(0.72f, 0.78f, 0.9f, 0.9f));
            }
        }

        private static void CreateResourceSlot(Transform parent, string name, Sprite icon, Vector2 position)
        {
            if (icon != null)
            {
                Image image = CreateImage(
                    parent, name + "Icon", icon, Color.white,
                    new Vector2(0f, 1f), new Vector2(0f, 1f),
                    position, new Vector2(26f, 26f));
                image.preserveAspect = true;
            }
        }

        private static void CreateActiveItemWidget(Transform parent, HUDController hud)
        {
            Image panel = CreatePanel(
                parent, "ActiveItemPanel", _panel,
                new Vector2(0f, 0f), new Vector2(0f, 0f),
                new Vector2(24f, 24f), new Vector2(306f, 114f));

            Image glow = CreateImage(
                panel.transform, "ReadyGlow", _glow, new Color(1f, 0.9f, 0.4f, 0f),
                new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(16f, -18f), new Vector2(74f, 74f));
            glow.type = Image.Type.Simple;

            Image icon = CreateImage(
                panel.transform, "Icon", _itemSyringe, Color.white,
                new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(24f, -26f), new Vector2(58f, 58f));
            icon.preserveAspect = true;

            TextMeshProUGUI nameText = CreateText(
                panel.transform, "Name", "OBJETO ACTIVO",
                new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(96f, -18f),
                new Vector2(190f, 28f), 19f, TextAlignmentOptions.Left,
                new Color(1f, 0.9f, 0.62f));

            TextMeshProUGUI chargesText = CreateText(
                panel.transform, "Charges", "LISTO [Q]",
                new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(96f, -46f),
                new Vector2(190f, 24f), 17f, TextAlignmentOptions.Left,
                new Color(0.72f, 0.85f, 1f));

            Image chargeBack = CreateImage(
                panel.transform, "ChargeBack", _barBack, Color.white,
                new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(96f, 24f),
                new Vector2(184f, 10f));

            Image chargeFill = CreateImage(
                chargeBack.transform, "ChargeFill", _barFill, new Color(0.35f, 0.95f, 0.55f),
                Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            chargeFill.type = Image.Type.Filled;
            chargeFill.fillMethod = Image.FillMethod.Horizontal;
            chargeFill.fillOrigin = 0;
            chargeFill.fillAmount = 1f;

            RectTransform fillRect = chargeFill.rectTransform;
            fillRect.anchorMin = Vector2.zero;
            fillRect.anchorMax = Vector2.one;
            fillRect.offsetMin = new Vector2(2f, 2f);
            fillRect.offsetMax = new Vector2(-2f, -2f);

            panel.gameObject.SetActive(false);

            SetObject(hud, "activeItemPanel", panel.gameObject);
            SetObject(hud, "activeItemIcon", icon);
            SetObject(hud, "activeItemName", nameText);
            SetObject(hud, "activeChargesText", chargesText);
            SetObject(hud, "activeChargeFill", chargeFill);
            SetObject(hud, "activeReadyGlow", glow);
        }

        private static void CreateStatsPanel(Transform parent, HUDController hud)
        {
            Image panel = CreatePanel(
                parent, "StatsPanel", _panelDark,
                new Vector2(0f, 0f), new Vector2(0f, 0f),
                new Vector2(24f, 152f), new Vector2(390f, 386f));

            CreateText(
                panel.transform, "Title", "ESTADÍSTICAS  [TAB]",
                new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(20f, -12f),
                new Vector2(350f, 30f), 20f, TextAlignmentOptions.Left,
                new Color(1f, 0.85f, 0.45f));

            string[] labels = { "DAÑO", "VELOCIDAD", "CADENCIA", "ALCANCE", "LÁGRIMA", "DISPAROS", "TAMAÑO", "PERFORAR" };
            string[] defaults = { "0.0", "0.0", "0.00/s", "0.0", "0.0", "1", "1.00", "0" };
            string[] fields =
            {
                "damageText", "moveSpeedText", "attackSpeedText", "tearRangeText",
                "tearSpeedText", "shotCountText", "tearSizeText", "pierceText"
            };

            TextMeshProUGUI[] texts = new TextMeshProUGUI[8];

            for (int i = 0; i < 8; i++)
            {
                int column = i % 2;
                int row = i / 2;
                Vector2 position = new Vector2(22f + column * 182f, -52f - row * 72f);

                texts[i] = CreateText(
                    panel.transform, fields[i], $"{labels[i]}\n{defaults[i]}",
                    new Vector2(0f, 1f), new Vector2(0f, 1f), position,
                    new Vector2(170f, 60f), 17f, TextAlignmentOptions.Left,
                    new Color(0.86f, 0.9f, 1f));
            }

            TextMeshProUGUI statsHint = CreateText(
                panel.transform, "Hint", "Cambia de piso para encontrar más objetos.",
                new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(20f, 14f),
                new Vector2(350f, 24f), 14f, TextAlignmentOptions.Left,
                new Color(0.62f, 0.68f, 0.8f));

            for (int i = 0; i < fields.Length; i++)
                SetObject(hud, fields[i], texts[i]);

            SetObject(hud, "statsPanel", panel.gameObject);
            SetObject(hud, "statsHintText", statsHint);
            panel.gameObject.SetActive(false);
        }

        private static void CreateMinimap(Transform parent, DungeonGenerator dungeon)
        {
            Image panel = CreatePanel(
                parent, "MinimapPanel", _panelDark,
                new Vector2(1f, 1f), new Vector2(1f, 1f),
                new Vector2(-24f, -24f), new Vector2(252f, 202f));

            CreateText(
                panel.transform, "Title", "MAPA",
                new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(16f, -8f),
                new Vector2(160f, 26f), 17f, TextAlignmentOptions.Left,
                new Color(0.74f, 0.82f, 0.98f));

            GameObject cellContainer = new GameObject("CellContainer", typeof(RectTransform));
            cellContainer.transform.SetParent(panel.transform, false);
            RectTransform cellRect = cellContainer.GetComponent<RectTransform>();
            cellRect.anchorMin = Vector2.zero;
            cellRect.anchorMax = Vector2.one;
            cellRect.offsetMin = new Vector2(12f, 12f);
            cellRect.offsetMax = new Vector2(-12f, -38f);
            cellRect.pivot = new Vector2(0.5f, 0.5f);

            Image cellPrefab = CreateMinimapCellPrefab();
            MinimapController minimap = panel.gameObject.AddComponent<MinimapController>();
            SetObject(minimap, "dungeon", dungeon);
            SetObject(minimap, "cellContainer", cellRect);
            SetObject(minimap, "cellPrefab", cellPrefab);
            SetObject(minimap, "bossIcon", _minimapBoss);
            SetObject(minimap, "treasureIcon", _minimapTreasure);
            SetObject(minimap, "startIcon", _minimapStart);
            SetObject(minimap, "shopIcon", _minimapShop);
        }

        private static void CreateBossBar()
        {
            Canvas canvas = CreateCanvas("Canvas_BossBar", 20);

            Image panel = CreatePanel(
                canvas.transform, "BossBar", _panelDark,
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -58f), new Vector2(760f, 106f));

            CanvasGroup group = panel.gameObject.AddComponent<CanvasGroup>();
            BossHealthBar bar = panel.gameObject.AddComponent<BossHealthBar>();

            TextMeshProUGUI nameLabel = CreateText(
                panel.transform, "Name", "JEFE",
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -8f),
                new Vector2(700f, 30f), 23f, TextAlignmentOptions.Top,
                new Color(1f, 0.75f, 0.32f));

            Image barRoot = CreateImage(
                panel.transform, "Bar", _barBack, Color.white,
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -42f),
                new Vector2(660f, 25f));

            Image delayed = CreateImage(
                barRoot.transform, "DelayedFill", _barFill, new Color(1f, 0.56f, 0.18f, 0.8f),
                Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            delayed.type = Image.Type.Filled;
            delayed.fillMethod = Image.FillMethod.Horizontal;
            delayed.fillOrigin = 0;
            delayed.rectTransform.offsetMin = new Vector2(3f, 3f);
            delayed.rectTransform.offsetMax = new Vector2(-3f, -3f);

            Image fill = CreateImage(
                barRoot.transform, "Fill", _barFill, new Color(0.95f, 0.22f, 0.2f),
                Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            fill.type = Image.Type.Filled;
            fill.fillMethod = Image.FillMethod.Horizontal;
            fill.fillOrigin = 0;
            fill.rectTransform.offsetMin = new Vector2(3f, 3f);
            fill.rectTransform.offsetMax = new Vector2(-3f, -3f);

            Image flash = CreateFullScreenImage(barRoot.transform, "Flash", _white, new Color(1f, 1f, 1f, 0f));
            flash.raycastTarget = false;

            TextMeshProUGUI healthLabel = CreateText(
                panel.transform, "Health", "120 / 120",
                new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 8f),
                new Vector2(700f, 24f), 16f, TextAlignmentOptions.Bottom,
                new Color(0.86f, 0.88f, 0.95f));

            SetObject(bar, "canvasGroup", group);
            SetObject(bar, "nameLabel", nameLabel);
            SetObject(bar, "healthLabel", healthLabel);
            SetObject(bar, "fillImage", fill);
            SetObject(bar, "delayedFillImage", delayed);
            SetObject(bar, "barRoot", barRoot.rectTransform);
            SetObject(bar, "flashOverlay", flash);
        }

        private static void CreateItemBanner()
        {
            Canvas canvas = CreateCanvas("Canvas_ItemBanner", 40);
            GameObject root = new GameObject("ItemBanner", typeof(RectTransform));
            root.transform.SetParent(canvas.transform, false);
            RectTransform rootRect = root.GetComponent<RectTransform>();
            rootRect.anchorMin = new Vector2(0.5f, 0.5f);
            rootRect.anchorMax = new Vector2(0.5f, 0.5f);
            rootRect.pivot = new Vector2(0.5f, 0.5f);
            rootRect.anchoredPosition = new Vector2(0f, 190f);
            rootRect.sizeDelta = new Vector2(700f, 120f);

            CanvasGroup group = root.AddComponent<CanvasGroup>();
            ItemBanner banner = root.AddComponent<ItemBanner>();

            Image panel = CreatePanel(
                root.transform, "Panel", _panel,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                Vector2.zero, new Vector2(700f, 120f));

            Image icon = CreateImage(
                panel.transform, "Icon", _itemSyringe, Color.white,
                new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(28f, 0f),
                new Vector2(70f, 70f));
            icon.preserveAspect = true;

            TextMeshProUGUI title = CreateText(
                panel.transform, "Title", "OBJETO",
                new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(112f, -16f),
                new Vector2(550f, 28f), 22f, TextAlignmentOptions.Left,
                new Color(1f, 0.86f, 0.36f));

            TextMeshProUGUI description = CreateText(
                panel.transform, "Description", "Descripción del objeto.",
                new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(112f, -48f),
                new Vector2(550f, 54f), 16f, TextAlignmentOptions.TopLeft,
                new Color(0.84f, 0.88f, 1f), true);

            Image accent = CreateImage(
                panel.transform, "Accent", _white, new Color(1f, 0.78f, 0.25f),
                new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0f, 6f),
                new Vector2(-32f, 4f));

            SetObject(banner, "canvasGroup", group);
            SetObject(banner, "iconImage", icon);
            SetObject(banner, "titleLabel", title);
            SetObject(banner, "descriptionLabel", description);
            SetObject(banner, "bannerRoot", panel.rectTransform);
            SetObject(banner, "accentLine", accent);
        }

        private static void CreatePauseMenu()
        {
            Canvas canvas = CreateCanvas("Canvas_Pause", 70);
            GameObject root = new GameObject("PauseMenu", typeof(RectTransform));
            root.transform.SetParent(canvas.transform, false);
            RectTransform rootRect = root.GetComponent<RectTransform>();
            Stretch(rootRect);

            CanvasGroup group = root.AddComponent<CanvasGroup>();
            PauseMenuController pause = root.AddComponent<PauseMenuController>();

            Image dim = CreateFullScreenImage(root.transform, "Dim", _white, new Color(0f, 0f, 0f, 0.72f));
            dim.raycastTarget = true;

            Image panel = CreatePanel(
                root.transform, "Panel", _panel,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                Vector2.zero, new Vector2(570f, 660f));

            CreateText(
                panel.transform, "Title", "PAUSA",
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -28f),
                new Vector2(480f, 54f), 40f, TextAlignmentOptions.Top,
                new Color(1f, 0.82f, 0.32f));

            CreateText(
                panel.transform, "Subtitle", "EL PATO RESPIRA",
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -82f),
                new Vector2(480f, 24f), 15f, TextAlignmentOptions.Top,
                new Color(0.66f, 0.72f, 0.86f));

            TextMeshProUGUI stats = CreateText(
                panel.transform, "Stats", "PISO 1 · 3/3 CORAZONES",
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -126f),
                new Vector2(470f, 94f), 18f, TextAlignmentOptions.Top,
                new Color(0.88f, 0.9f, 1f));

            Button resume = CreateMenuButton(panel.transform, "Resume", "CONTINUAR", -222f);
            Button restart = CreateMenuButton(panel.transform, "Restart", "REINICIAR", -320f);
            Button menu = CreateMenuButton(panel.transform, "Menu", "MENÚ PRINCIPAL", -418f);
            Button quit = CreateMenuButton(panel.transform, "Quit", "SALIR", -516f);

            SetObject(pause, "panelCanvas", group);
            SetObject(pause, "panelRoot", panel.rectTransform);
            SetObject(pause, "statsLabel", stats);
            SetObject(pause, "resumeButton", resume);
            SetObject(pause, "restartButton", restart);
            SetObject(pause, "menuButton", menu);
            SetObject(pause, "quitButton", quit);
        }

        private static void CreateRunEndScreen()
        {
            Canvas canvas = CreateCanvas("Canvas_RunEnd", 90);
            GameObject root = new GameObject("RunEnd", typeof(RectTransform));
            root.transform.SetParent(canvas.transform, false);
            Stretch(root.GetComponent<RectTransform>());

            CanvasGroup group = root.AddComponent<CanvasGroup>();
            RunEndScreen screen = root.AddComponent<RunEndScreen>();

            Image dim = CreateFullScreenImage(root.transform, "Dim", _white, new Color(0f, 0f, 0f, 0.82f));
            dim.raycastTarget = true;

            Image panel = CreatePanel(
                root.transform, "Panel", _panelDark,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                Vector2.zero, new Vector2(850f, 610f));

            Image accent = CreateImage(
                panel.transform, "Accent", _white, new Color(0.8f, 0.1f, 0.12f),
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -12f),
                new Vector2(640f, 5f));

            TextMeshProUGUI title = CreateText(
                panel.transform, "Title", "HAS MUERTO",
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -38f),
                new Vector2(720f, 74f), 54f, TextAlignmentOptions.Top,
                new Color(0.95f, 0.25f, 0.25f));

            TextMeshProUGUI subtitle = CreateText(
                panel.transform, "Subtitle", "La mazmorra reclama otra pluma.",
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -120f),
                new Vector2(720f, 34f), 20f, TextAlignmentOptions.Top,
                new Color(0.8f, 0.84f, 0.95f));

            TextMeshProUGUI stats = CreateText(
                panel.transform, "Stats", "",
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -30f),
                new Vector2(660f, 190f), 21f, TextAlignmentOptions.Center,
                new Color(0.9f, 0.9f, 1f), true);

            Button retry = CreateMenuButton(panel.transform, "Retry", "REINTENTAR", -226f, -175f, 300f);
            Button menu = CreateMenuButton(panel.transform, "Menu", "MENÚ PRINCIPAL", -226f, 175f, 300f);

            SetObject(screen, "canvasGroup", group);
            SetObject(screen, "panelRoot", panel.rectTransform);
            SetObject(screen, "titleLabel", title);
            SetObject(screen, "subtitleLabel", subtitle);
            SetObject(screen, "statsLabel", stats);
            SetObject(screen, "accent", accent);
            SetObject(screen, "retryButton", retry);
            SetObject(screen, "menuButton", menu);
        }

        private static void CreateFloorTitleCard()
        {
            Canvas canvas = CreateCanvas("Canvas_FloorTitle", 60);
            GameObject root = new GameObject("FloorTitle", typeof(RectTransform));
            root.transform.SetParent(canvas.transform, false);
            Stretch(root.GetComponent<RectTransform>());

            CanvasGroup group = root.AddComponent<CanvasGroup>();
            FloorTitleCard card = root.AddComponent<FloorTitleCard>();

            TextMeshProUGUI floor = CreateText(
                root.transform, "Floor", "PISO 1",
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 138f),
                new Vector2(900f, 40f), 26f, TextAlignmentOptions.Center,
                new Color(0.78f, 0.62f, 0.35f));

            TextMeshProUGUI name = CreateText(
                root.transform, "Name", "EL SÓTANO",
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 56f),
                new Vector2(1400f, 100f), 62f, TextAlignmentOptions.Center,
                new Color(1f, 0.86f, 0.42f));

            Image line = CreateImage(
                root.transform, "Line", _white, new Color(1f, 0.68f, 0.24f, 0.8f),
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 5f),
                new Vector2(920f, 4f));

            TextMeshProUGUI subtitle = CreateText(
                root.transform, "Subtitle", "DESCIENDE",
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -48f),
                new Vector2(900f, 32f), 20f, TextAlignmentOptions.Center,
                new Color(0.7f, 0.76f, 0.88f));

            SetObject(card, "canvasGroup", group);
            SetObject(card, "floorLabel", floor);
            SetObject(card, "nameLabel", name);
            SetObject(card, "subtitleLabel", subtitle);
            SetObject(card, "line", line.rectTransform);
        }

        private static void CreateScreenFade()
        {
            Canvas canvas = CreateCanvas("Canvas_ScreenFade", 100);
            GameObject root = new GameObject("ScreenFade", typeof(RectTransform));
            root.transform.SetParent(canvas.transform, false);
            Stretch(root.GetComponent<RectTransform>());

            CanvasGroup group = root.AddComponent<CanvasGroup>();
            ScreenFade fade = root.AddComponent<ScreenFade>();

            CreateFullScreenImage(root.transform, "Black", _white, Color.black);
            SetObject(fade, "canvasGroup", group);
        }

        // ================================================================
        // MENÚ PRINCIPAL
        // ================================================================

        private static void CreateMenuScene()
        {
            NewSceneMode mode = Application.isBatchMode ? NewSceneMode.Single : NewSceneMode.Additive;
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, mode);
            SceneManager.SetActiveScene(scene);

            GameObject cameraObject = new GameObject("Menu Camera");
            cameraObject.tag = "MainCamera";
            cameraObject.transform.position = new Vector3(0f, 0f, -10f);

            Camera camera = cameraObject.AddComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = 5.5f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.015f, 0.012f, 0.025f);
            camera.nearClipPlane = 0.1f;
            camera.farClipPlane = 100f;
            cameraObject.AddComponent<AudioListener>();

            CreateMenuBackdrop();

            if (_audioManagerPrefab != null)
                PrefabUtility.InstantiatePrefab(_audioManagerPrefab);

            CreateEventSystem();

            Canvas canvas = CreateCanvas("Canvas_Menu", 10);
            CreateFullScreenImage(canvas.transform, "Tint", _white, new Color(0.02f, 0.02f, 0.05f, 0.3f));
            CreateFullScreenImage(canvas.transform, "Vignette", _vignette, Color.white).type = Image.Type.Simple;

            if (_logo != null)
            {
                Image logo = CreateImage(
                    canvas.transform, "Logo", _logo, Color.white,
                    new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -92f),
                    new Vector2(1000f, 156f));
                logo.preserveAspect = true;
            }

            CreateText(
                canvas.transform, "Subtitle", "UN ROGUELIKE DE PATOS Y PERDICIÓN",
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -262f),
                new Vector2(1000f, 34f), 20f, TextAlignmentOptions.Top,
                new Color(0.92f, 0.75f, 0.38f));

            Image menuPanel = CreatePanel(
                canvas.transform, "MenuPanel", _panel,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -42f),
                new Vector2(540f, 440f));

            Button play = CreateMenuButton(menuPanel.transform, "Play", "JUGAR", -108f);
            Button options = CreateMenuButton(menuPanel.transform, "Options", "OPCIONES", -204f);
            Button quit = CreateMenuButton(menuPanel.transform, "Quit", "SALIR", -300f);

            MainMenuController controller = canvas.gameObject.AddComponent<MainMenuController>();

            Image optionsPanel = CreatePanel(
                canvas.transform, "OptionsPanel", _panelDark,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -30f),
                new Vector2(680f, 430f));

            CreateText(
                optionsPanel.transform, "Title", "OPCIONES",
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -30f),
                new Vector2(560f, 48f), 38f, TextAlignmentOptions.Top,
                new Color(1f, 0.82f, 0.32f));

            CreateText(
                optionsPanel.transform, "VolumeTag", "VOLUMEN GENERAL",
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 70f),
                new Vector2(560f, 30f), 18f, TextAlignmentOptions.Center,
                new Color(0.82f, 0.86f, 1f));

            Slider slider = CreateVolumeSlider(optionsPanel.transform, new Vector2(0f, 24f));

            TextMeshProUGUI volumeLabel = CreateText(
                optionsPanel.transform, "VolumeLabel", "80%",
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -24f),
                new Vector2(300f, 30f), 20f, TextAlignmentOptions.Center,
                new Color(1f, 0.86f, 0.45f));

            Button back = CreateMenuButton(optionsPanel.transform, "Back", "VOLVER", -132f);

            optionsPanel.gameObject.SetActive(false);

            SetObject(controller, "playButton", play);
            SetObject(controller, "optionsButton", options);
            SetObject(controller, "quitButton", quit);
            SetObject(controller, "backButton", back);
            SetObject(controller, "optionsPanel", optionsPanel.gameObject);
            SetObject(controller, "volumeSlider", slider);
            SetObject(controller, "volumeLabel", volumeLabel);

            CreateText(
                canvas.transform, "Footer", "Hecho con Unity 6 · WASD + flechas + espacio + Q · ESC pausa",
                new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 22f),
                new Vector2(1400f, 26f), 15f, TextAlignmentOptions.Bottom,
                new Color(0.55f, 0.6f, 0.72f));

            CreateMenuScreenFade();

            EditorSceneManager.SaveScene(scene, MenuScenePath);
            AddSceneToBuildSettings();

            Debug.Log($"[DuckOrDieSetup] Escena guardada en {MenuScenePath}");
        }

        private static void CreateMenuBackdrop()
        {
            GameObject floor = new GameObject("MenuFloor");
            SpriteRenderer floorRenderer = floor.AddComponent<SpriteRenderer>();
            floorRenderer.sprite = _floorTile;
            floorRenderer.drawMode = SpriteDrawMode.Tiled;
            floorRenderer.tileMode = SpriteTileMode.Continuous;
            floorRenderer.size = new Vector2(40f, 22f);
            floorRenderer.sortingOrder = -20;
            floorRenderer.color = new Color(0.35f, 0.3f, 0.4f);
            if (_spriteMaterial != null)
                floorRenderer.sharedMaterial = _spriteMaterial;

            GameObject carpet = new GameObject("MenuCarpet");
            SpriteRenderer carpetRenderer = carpet.AddComponent<SpriteRenderer>();
            carpetRenderer.sprite = _floorTile;
            carpetRenderer.drawMode = SpriteDrawMode.Tiled;
            carpetRenderer.tileMode = SpriteTileMode.Continuous;
            carpetRenderer.size = new Vector2(20f, 8f);
            carpetRenderer.sortingOrder = -19;
            carpetRenderer.color = new Color(0.42f, 0.06f, 0.1f);
            if (_spriteMaterial != null)
                carpetRenderer.sharedMaterial = _spriteMaterial;

            AddSprite(
                floor.transform, "MenuShadow", _shadow, -18, new Vector3(0f, -3.2f, 0f),
                new Vector3(8f, 2.2f, 1f)).color = new Color(0f, 0f, 0f, 0.45f);

            GameObject duck = new GameObject("MenuDuck");
            SpriteRenderer duckRenderer = duck.AddComponent<SpriteRenderer>();
            duckRenderer.sprite = _duck;
            duckRenderer.sortingOrder = 4;
            duck.transform.position = new Vector3(4.8f, -3.55f, 0f);
            duck.transform.localScale = Vector3.one * 3.6f;
            if (_spriteMaterial != null)
                duckRenderer.sharedMaterial = _spriteMaterial;

            IdleAnimator duckIdle = duck.AddComponent<IdleAnimator>();
            SetFloat(duckIdle, "bobHeight", 0.06f);
            SetFloat(duckIdle, "bobSpeed", 1.6f);
            SetFloat(duckIdle, "rotationAmount", 2f);
            SetFloat(duckIdle, "pulseAmount", 0.01f);

            if (_torchPrefab != null)
            {
                GameObject leftTorch = (GameObject)PrefabUtility.InstantiatePrefab(_torchPrefab);
                leftTorch.transform.position = new Vector3(-7.8f, 3.1f, 0f);

                GameObject rightTorch = (GameObject)PrefabUtility.InstantiatePrefab(_torchPrefab);
                rightTorch.transform.position = new Vector3(7.8f, 3.1f, 0f);
            }

            GameObject ambient = new GameObject("MenuAmbient");
            MenuAmbient embers = ambient.AddComponent<MenuAmbient>();
            SetObject(embers, "emberSprite", _glow);
            SetInt(embers, "count", 28);
            SetVector2(embers, "area", new Vector2(22f, 12f));
            SetFloat(embers, "minSpeed", 0.2f);
            SetFloat(embers, "maxSpeed", 0.75f);
        }

        private static void CreateMenuScreenFade()
        {
            Canvas canvas = CreateCanvas("Canvas_MenuFade", 100);
            GameObject root = new GameObject("MenuFade", typeof(RectTransform));
            root.transform.SetParent(canvas.transform, false);
            Stretch(root.GetComponent<RectTransform>());

            CanvasGroup group = root.AddComponent<CanvasGroup>();
            ScreenFade fade = root.AddComponent<ScreenFade>();
            CreateFullScreenImage(root.transform, "Black", _white, Color.black);
            SetObject(fade, "canvasGroup", group);
        }

        // ================================================================
        // UI HELPERS
        // ================================================================

        private static Canvas CreateCanvas(string name, int sortingOrder)
        {
            GameObject canvasObject = new GameObject(name, typeof(RectTransform));

            Canvas canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = sortingOrder;
            canvas.pixelPerfect = false;

            CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            canvasObject.AddComponent<GraphicRaycaster>();
            return canvas;
        }

        private static void CreateEventSystem()
        {
            GameObject eventObject = new GameObject("EventSystem");
            eventObject.AddComponent<EventSystem>();
            eventObject.AddComponent<InputSystemUIInputModule>();
        }

        private static Image CreateFullScreenImage(Transform parent, string name, Sprite sprite, Color color)
        {
            Image image = CreateImage(
                parent, name, sprite, color,
                Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

            Stretch(image.rectTransform);
            image.raycastTarget = false;
            return image;
        }

        private static Image CreatePanel(
            Transform parent,
            string name,
            Sprite sprite,
            Vector2 anchor,
            Vector2 pivot,
            Vector2 position,
            Vector2 size)
        {
            Image image = CreateImage(parent, name, sprite, Color.white, anchor, pivot, position, size);
            image.type = Image.Type.Sliced;
            return image;
        }

        private static Image CreateImage(
            Transform parent,
            string name,
            Sprite sprite,
            Color color,
            Vector2 anchor,
            Vector2 pivot,
            Vector2 position,
            Vector2 size)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);

            RectTransform rect = go.GetComponent<RectTransform>();
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = pivot;
            rect.anchoredPosition = position;
            rect.sizeDelta = size;

            Image image = go.GetComponent<Image>();
            image.sprite = sprite != null ? sprite : _white;
            image.color = color;
            image.raycastTarget = false;
            image.type = image.sprite != null && image.sprite.border.sqrMagnitude > 0f
                ? Image.Type.Sliced
                : Image.Type.Simple;

            return image;
        }

        private static Image CreateHeartUiPrefab()
        {
            GameObject heart = new GameObject("HeartUI", typeof(RectTransform), typeof(Image));
            Image image = heart.GetComponent<Image>();
            image.sprite = _heartFull;
            image.raycastTarget = false;
            image.preserveAspect = true;

            RectTransform rect = heart.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(30f, 30f);

            GameObject prefab = SavePrefab(heart, PrefabDir + "/UI/Heart.prefab");
            return prefab.GetComponent<Image>();
        }

        private static Image CreateMinimapCellPrefab()
        {
            GameObject cell = new GameObject("MinimapCell", typeof(RectTransform), typeof(Image));
            Image background = cell.GetComponent<Image>();
            background.sprite = _white;
            background.color = Color.white;
            background.raycastTarget = false;

            RectTransform cellRect = cell.GetComponent<RectTransform>();
            cellRect.sizeDelta = new Vector2(14f, 14f);

            GameObject icon = new GameObject("Icon", typeof(RectTransform), typeof(Image));
            icon.transform.SetParent(cell.transform, false);

            RectTransform iconRect = icon.GetComponent<RectTransform>();
            iconRect.anchorMin = Vector2.zero;
            iconRect.anchorMax = Vector2.one;
            iconRect.offsetMin = new Vector2(2f, 2f);
            iconRect.offsetMax = new Vector2(-2f, -2f);

            Image iconImage = icon.GetComponent<Image>();
            iconImage.sprite = _white;
            iconImage.color = Color.white;
            iconImage.raycastTarget = false;
            iconImage.enabled = false;

            GameObject prefab = SavePrefab(cell, PrefabDir + "/UI/MinimapCell.prefab");
            return prefab.GetComponent<Image>();
        }

        private static TextMeshProUGUI CreateText(
            Transform parent,
            string name,
            string content,
            Vector2 anchor,
            Vector2 pivot,
            Vector2 anchoredPosition,
            Vector2 size,
            float fontSize,
            TextAlignmentOptions alignment,
            Color color,
            bool wrap = false)
        {
            GameObject textObject = new GameObject(name, typeof(RectTransform));
            textObject.transform.SetParent(parent, false);

            RectTransform rect = textObject.GetComponent<RectTransform>();
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = pivot;
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = size;

            TextMeshProUGUI text = textObject.AddComponent<TextMeshProUGUI>();
            text.font = _font;
            text.fontSize = fontSize;
            text.text = content;
            text.color = color;
            text.alignment = alignment;
            text.raycastTarget = false;
            text.textWrappingMode = wrap ? TextWrappingModes.Normal : TextWrappingModes.NoWrap;
            text.overflowMode = TextOverflowModes.Overflow;

            return text;
        }

        private static Button CreateMenuButton(
            Transform parent,
            string name,
            string label,
            float y,
            float x = 0f,
            float width = 420f)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);

            RectTransform rect = go.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 1f);
            rect.anchorMax = new Vector2(0.5f, 1f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = new Vector2(x, y);
            rect.sizeDelta = new Vector2(width, 78f);

            Image image = go.GetComponent<Image>();
            image.sprite = _button != null ? _button : _white;
            image.color = Color.white;
            image.type = _button != null ? Image.Type.Sliced : Image.Type.Simple;

            Button button = go.GetComponent<Button>();
            button.targetGraphic = image;
            button.transition = Selectable.Transition.SpriteSwap;

            SpriteState state = new SpriteState
            {
                highlightedSprite = _buttonHighlight != null ? _buttonHighlight : _button,
                pressedSprite = _button,
                selectedSprite = _buttonHighlight != null ? _buttonHighlight : _button,
                disabledSprite = _button
            };
            button.spriteState = state;

            TextMeshProUGUI text = CreateText(
                go.transform, "Label", label,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero,
                new Vector2(width - 44f, 50f), 27f, TextAlignmentOptions.Center,
                new Color(1f, 0.87f, 0.52f));

            text.fontStyle = FontStyles.UpperCase;
            go.AddComponent<ButtonJuice>();

            return button;
        }

        private static Slider CreateVolumeSlider(Transform parent, Vector2 position)
        {
            GameObject root = new GameObject("VolumeSlider", typeof(RectTransform), typeof(Slider));
            root.transform.SetParent(parent, false);

            RectTransform rect = root.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = new Vector2(470f, 40f);

            Image background = CreateImage(
                root.transform, "Background", _barBack, Color.white,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero,
                new Vector2(470f, 14f));

            GameObject fillArea = new GameObject("FillArea", typeof(RectTransform));
            fillArea.transform.SetParent(root.transform, false);
            RectTransform fillAreaRect = fillArea.GetComponent<RectTransform>();
            fillAreaRect.anchorMin = Vector2.zero;
            fillAreaRect.anchorMax = Vector2.one;
            fillAreaRect.offsetMin = new Vector2(6f, 0f);
            fillAreaRect.offsetMax = new Vector2(-6f, 0f);

            Image fill = CreateImage(
                fillArea.transform, "Fill", _barFill, new Color(0.98f, 0.72f, 0.24f),
                new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), Vector2.zero,
                new Vector2(0f, 14f));
            fill.type = Image.Type.Filled;
            fill.fillMethod = Image.FillMethod.Horizontal;
            fill.fillOrigin = 0;

            GameObject handleArea = new GameObject("HandleSlideArea", typeof(RectTransform));
            handleArea.transform.SetParent(root.transform, false);
            RectTransform handleAreaRect = handleArea.GetComponent<RectTransform>();
            handleAreaRect.anchorMin = Vector2.zero;
            handleAreaRect.anchorMax = Vector2.one;

            Image handle = CreateImage(
                handleArea.transform, "Handle", _button, new Color(1f, 0.88f, 0.52f),
                new Vector2(0f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero,
                new Vector2(30f, 40f));
            handle.type = Image.Type.Sliced;
            handle.raycastTarget = true;

            Slider slider = root.GetComponent<Slider>();
            slider.fillRect = fill.rectTransform;
            slider.handleRect = handle.rectTransform;
            slider.targetGraphic = handle;
            slider.direction = Slider.Direction.LeftToRight;
            slider.minValue = 0f;
            slider.maxValue = 1f;
            slider.value = 0.8f;

            return slider;
        }

        private static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            rect.pivot = new Vector2(0.5f, 0.5f);
        }

        private static void AddSceneToBuildSettings()
        {
            List<EditorBuildSettingsScene> scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            scenes.RemoveAll(scene => scene.path == MenuScenePath || scene.path == ScenePath);
            scenes.Insert(0, new EditorBuildSettingsScene(MenuScenePath, true));
            scenes.Insert(1, new EditorBuildSettingsScene(ScenePath, true));
            EditorBuildSettings.scenes = scenes.ToArray();
        }
    }
}
#endif
