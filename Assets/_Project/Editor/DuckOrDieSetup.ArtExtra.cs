#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace DuckOrDie.EditorTools
{
    public static partial class DuckOrDieSetup
    {
        // Enemigos
        private static Sprite _enemyGaper;
        private static Sprite _enemyFly;
        private static Sprite _enemyPooter;
        private static Sprite _enemyHorf;
        private static Sprite _enemyClotty;
        private static Sprite _enemyHopper;
        private static Sprite _enemyCharger;
        private static Sprite _enemySpinner;
        private static Sprite _enemyMulligan;
        private static Sprite _enemyBoomer;
        private static Sprite _enemyKnight;
        private static Sprite _enemyGhost;
        private static Sprite _enemyTurret;
        private static Sprite _enemyHost;

        // Jefes
        private static Sprite _bossMonstro;
        private static Sprite _bossDuke;
        private static Sprite _bossLarry;
        private static Sprite _bossGemini;

        // Combate y mundo
        private static Sprite _enemyTear;
        private static Sprite _hatch;
        private static Sprite _beam;
        private static Sprite _glow;
        private static Sprite _shadow;
        private static Sprite _doorOpen;
        private static Sprite _doorLocked;
        private static Sprite _sealedDoor;
        private static Sprite _rock;
        private static Sprite _poop;
        private static Sprite _torch;
        private static Sprite _flame;

        // UI
        private static Sprite _panel;
        private static Sprite _panelDark;
        private static Sprite _button;
        private static Sprite _buttonHighlight;
        private static Sprite _barBack;
        private static Sprite _barFill;
        private static Sprite _vignette;
        private static Sprite _logo;
        private static Sprite _iconShop;
        private static Sprite _iconSkull;
        private static Sprite _iconStats;
        private static Sprite _minimapShop;

        // Objetos pasivos
        private static Sprite _itemOnion;
        private static Sprite _itemCricket;
        private static Sprite _itemEye;
        private static Sprite _itemSpoon;
        private static Sprite _itemShoe;
        private static Sprite _itemBottle;
        private static Sprite _itemStone;
        private static Sprite _itemCrystal;
        private static Sprite _itemScissors;
        private static Sprite _itemBib;
        private static Sprite _itemPill;
        private static Sprite _itemMagnet;
        private static Sprite _itemGiantTear;
        private static Sprite _itemBatWing;

        // Objetos activos
        private static Sprite _itemYumHeart;
        private static Sprite _itemNecronomicon;
        private static Sprite _itemBible;
        private static Sprite _itemBelial;
        private static Sprite _itemBombBag;

        private static void CreateExtraSprites()
        {
            // ---------------- ENEMIGOS ----------------
            _enemyGaper = CreateSprite("EnemyGaper", 24, 24, DrawMonster(
                Rgb(214, 130, 120), Rgb(150, 70, 75), Rgb(255, 245, 210),
                2, false, false, true, true, false, false, false, false));

            _enemyFly = CreateSprite("EnemyFly", 24, 24, DrawMonster(
                Rgb(80, 70, 70), Rgb(35, 30, 30), Rgb(235, 60, 65),
                2, true, false, false, false, false, false, false, false));

            _enemyPooter = CreateSprite("EnemyPooter", 24, 24, DrawMonster(
                Rgb(190, 145, 105), Rgb(120, 80, 55), Rgb(255, 240, 200),
                2, false, false, true, false, false, false, false, false));

            _enemyHorf = CreateSprite("EnemyHorf", 24, 24, DrawMonster(
                Rgb(205, 175, 145), Rgb(130, 95, 80), Rgb(250, 250, 230),
                2, false, false, true, false, false, false, false, false));

            _enemyClotty = CreateSprite("EnemyClotty", 24, 24, DrawMonster(
                Rgb(155, 75, 90), Rgb(90, 35, 50), Rgb(255, 230, 150),
                3, false, false, true, true, false, false, false, false));

            _enemyHopper = CreateSprite("EnemyHopper", 24, 24, DrawMonster(
                Rgb(135, 195, 100), Rgb(70, 115, 55), Rgb(245, 250, 210),
                2, false, false, false, true, false, false, false, false));

            _enemyCharger = CreateSprite("EnemyCharger", 24, 24, DrawMonster(
                Rgb(200, 80, 65), Rgb(120, 40, 35), Rgb(255, 245, 200),
                2, false, true, true, true, false, false, false, false));

            _enemySpinner = CreateSprite("EnemySpinner", 24, 24, DrawMonster(
                Rgb(120, 100, 160), Rgb(65, 50, 90), Rgb(240, 225, 255),
                1, false, false, false, false, true, false, false, false));

            _enemyMulligan = CreateSprite("EnemyMulligan", 24, 24, DrawMonster(
                Rgb(195, 155, 100), Rgb(120, 85, 50), Rgb(250, 240, 200),
                2, false, false, true, true, false, false, false, false));

            _enemyBoomer = CreateSprite("EnemyBoomer", 24, 24, DrawMonster(
                Rgb(95, 90, 85), Rgb(45, 45, 40), Rgb(255, 90, 70),
                2, false, false, true, false, false, false, false, true));

            _enemyKnight = CreateSprite("EnemyKnight", 24, 24, DrawMonster(
                Rgb(100, 110, 135), Rgb(55, 60, 80), Rgb(255, 240, 180),
                2, false, false, false, true, false, true, false, false));

            _enemyGhost = CreateSprite("EnemyGhost", 24, 24, DrawMonster(
                new Color(0.78f, 0.9f, 1f, 0.75f), Rgb(95, 125, 160),
                Rgb(35, 45, 80), 2, false, false, false, false, false, false, true, false));

            _enemyTurret = CreateSprite("EnemyTurret", 24, 24, DrawMonster(
                Rgb(165, 125, 85), Rgb(100, 65, 45), Rgb(255, 230, 130),
                1, false, false, true, false, true, false, false, false));

            _enemyHost = CreateSprite("EnemyHost", 24, 24, DrawMonster(
                Rgb(120, 95, 70), Rgb(65, 45, 30), Rgb(245, 230, 180),
                2, false, false, true, false, false, false, false, false));

            // ---------------- JEFES ----------------
            _bossMonstro = CreateSprite("BossMonstro", 64, 64, DrawMonstro());
            _bossDuke = CreateSprite("BossDuke", 64, 64, DrawDuke());
            _bossLarry = CreateSprite("BossLarry", 64, 64, DrawLarry());
            _bossGemini = CreateSprite("BossGemini", 64, 64, DrawGemini());

            // ---------------- COMBATE / MUNDO ----------------
            _enemyTear = CreateSprite("EnemyTear", 14, 14, DrawEnemyTear());
            _hatch = CreateSprite("Hatch", 40, 40, DrawHatch());
            _beam = CreateSprite("HatchBeam", 16, 64, DrawBeam());
            _glow = CreateSprite("Glow", 64, 64, DrawGlow());
            _shadow = CreateSprite("Shadow", 32, 16, DrawShadow());

            _doorOpen = CreateSprite("DoorOpen", 48, 48, DrawDoorState(false));
            _doorLocked = CreateSprite("DoorLocked", 48, 48, DrawDoorState(true));
            _sealedDoor = CreateSprite("SealedDoor", 48, 48, DrawSealedDoor());

            _rock = CreateSprite("Rock", 24, 24, DrawRock());
            _poop = CreateSprite("Poop", 24, 24, DrawPoop());
            _torch = CreateSprite("Torch", 16, 32, DrawTorch());
            _flame = CreateSprite("Flame", 8, 12, DrawFlame());

            // ---------------- UI ----------------
            _panel = CreateBorderedSprite(
                "UIPanel", 64, 64, DrawPanel(Rgb(24, 27, 38), Rgb(170, 130, 65), false), 16);
            _panelDark = CreateBorderedSprite(
                "UIPanelDark", 64, 64, DrawPanel(Rgb(12, 13, 20), Rgb(95, 70, 45), false), 16);
            _button = CreateBorderedSprite(
                "UIButton", 64, 32, DrawButton(false), 12);
            _buttonHighlight = CreateBorderedSprite(
                "UIButtonHover", 64, 32, DrawButton(true), 12);
            _barBack = CreateBorderedSprite(
                "UIBarBack", 16, 16, Solid(16, 16, Rgb(18, 18, 26)), 4);
            _barFill = CreateBorderedSprite(
                "UIBarFill", 16, 16, DrawBarFill(), 4);

            _vignette = CreateSprite("UIVignette", 256, 256, DrawVignette());
            _logo = CreateSprite("TitleLogo", 1024, 160, DrawLogo(), 100);

            _iconShop = CreateSprite("IconShop", 24, 24, DrawShopIcon());
            _iconSkull = CreateSprite("IconSkull", 24, 24, DrawSkullIcon());
            _iconStats = CreateSprite("IconStats", 16, 16, DrawStatsIcon());
            _minimapShop = CreateSprite("MinimapShop", 24, 24, DrawShopIcon());

            // ---------------- OBJETOS ----------------
            _itemOnion = CreateSprite("ItemOnion", 24, 24, DrawOnion());
            _itemCricket = CreateSprite("ItemCricket", 24, 24, DrawCricketHead());
            _itemEye = CreateSprite("ItemEye", 24, 24, DrawInnerEye());
            _itemSpoon = CreateSprite("ItemSpoon", 24, 24, DrawSpoon());
            _itemShoe = CreateSprite("ItemShoe", 24, 24, DrawShoe());
            _itemBottle = CreateSprite("ItemBottle", 24, 24, DrawBottle());
            _itemStone = CreateSprite("ItemStone", 24, 24, DrawStoneHeart());
            _itemCrystal = CreateSprite("ItemCrystal", 24, 24, DrawCrystalBall());
            _itemScissors = CreateSprite("ItemScissors", 24, 24, DrawScissors());
            _itemBib = CreateSprite("ItemBib", 24, 24, DrawBib());
            _itemPill = CreateSprite("ItemPill", 24, 24, DrawPill());
            _itemMagnet = CreateSprite("ItemMagnet", 24, 24, DrawMagnet());
            _itemGiantTear = CreateSprite("ItemGiantTear", 24, 24, DrawGiantTear());
            _itemBatWing = CreateSprite("ItemBatWing", 24, 24, DrawBatWing());

            _itemYumHeart = CreateSprite("ItemYumHeart", 24, 24, DrawYumHeart());
            _itemNecronomicon = CreateSprite("ItemNecronomicon", 24, 24, DrawNecronomicon());
            _itemBible = CreateSprite("ItemBible", 24, 24, DrawBible());
            _itemBelial = CreateSprite("ItemBelial", 24, 24, DrawBelialBook());
            _itemBombBag = CreateSprite("ItemBombBag", 24, 24, DrawBombBag());
        }

        // ---------------- IMPORTADOR CON BORDES 9-SLICE ----------------

        private static Sprite CreateBorderedSprite(
            string name, int width, int height, Color32[] pixels, int border)
        {
            string path = $"{ArtDir}/{name}.png";

            Texture2D texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            texture.SetPixels32(pixels);
            texture.Apply();

            File.WriteAllBytes(path, texture.EncodeToPNG());
            Object.DestroyImmediate(texture);

            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);

            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null)
            {
                Debug.LogError($"[DuckOrDieSetup] No se pudo importar el sprite {path}.");
                return null;
            }

            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 32;
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.npotScale = TextureImporterNPOTScale.None;

            TextureImporterSettings settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteMeshType = SpriteMeshType.FullRect;
            settings.spriteAlignment = (int)SpriteAlignment.Center;
            settings.spriteBorder = new Vector4(border, border, border, border);
            importer.SetTextureSettings(settings);

            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        // ---------------- PRIMITIVAS EXTRA ----------------

        private static Color32[] NewCanvas(int width, int height)
        {
            return new Color32[width * height];
        }

        private static Color32[] DrawMonster(
            Color body,
            Color accent,
            Color eyeColor,
            int eyeCount,
            bool wings,
            bool horns,
            bool bigMouth,
            bool legs,
            bool spikes,
            bool helmet,
            bool ghost,
            bool fuse)
        {
            const int w = 24;
            const int h = 24;
            Color32[] p = NewCanvas(w, h);
            Color outline = Rgb(25, 20, 24);
            Color highlight = Color.Lerp(body, Color.white, 0.25f);

            if (wings)
            {
                FillTriangle(p, w, h, 10, 16, 1, 22, 3, 9, outline);
                FillTriangle(p, w, h, 14, 16, 23, 22, 21, 9, outline);
                FillTriangle(p, w, h, 10, 16, 3, 20, 5, 11, Color.Lerp(body, Color.white, 0.15f));
                FillTriangle(p, w, h, 14, 16, 21, 20, 19, 11, Color.Lerp(body, Color.white, 0.15f));
            }

            if (spikes)
            {
                for (int i = 0; i < 8; i++)
                {
                    float angle = i * Mathf.PI * 2f / 8f;
                    int x = 12 + Mathf.RoundToInt(Mathf.Cos(angle) * 10f);
                    int y = 12 + Mathf.RoundToInt(Mathf.Sin(angle) * 10f);
                    FillTriangle(p, w, h, x, y, x + (int)(Mathf.Cos(angle) * 3f), y + (int)(Mathf.Sin(angle) * 3f), x + 2, y + 2, outline);
                }
            }

            FillEllipse(p, w, h, 12, 11, 9, 8, outline);

            Color fill = ghost ? new Color(body.r, body.g, body.b, 0.7f) : body;
            FillEllipse(p, w, h, 12, 12, 8, 7, fill);
            FillEllipse(p, w, h, 10, 14, 4, 3, new Color(highlight.r, highlight.g, highlight.b, ghost ? 0.4f : 0.8f));
            FillEllipse(p, w, h, 12, 8, 5, 3, new Color(accent.r, accent.g, accent.b, ghost ? 0.5f : 1f));

            if (horns)
            {
                FillTriangle(p, w, h, 5, 17, 3, 23, 9, 18, outline);
                FillTriangle(p, w, h, 19, 17, 21, 23, 15, 18, outline);
            }

            if (helmet)
            {
                FillEllipse(p, w, h, 12, 15, 9, 6, Rgb(70, 78, 100));
                FillRect(p, w, h, 4, 14, 19, 16, Rgb(110, 120, 145));
                FillRect(p, w, h, 11, 17, 12, 22, Rgb(180, 190, 210));
            }

            if (eyeCount == 1)
            {
                FillEllipse(p, w, h, 12, 14, 3, 3, Rgb(255, 255, 240));
                FillCircle(p, w, h, 12, 14, 1, eyeColor);
            }
            else
            {
                FillEllipse(p, w, h, 8, 14, 2, 3, Rgb(255, 255, 240));
                FillEllipse(p, w, h, 16, 14, 2, 3, Rgb(255, 255, 240));
                FillCircle(p, w, h, 9, 14, 1, eyeColor);
                FillCircle(p, w, h, 17, 14, 1, eyeColor);
            }

            if (bigMouth)
            {
                FillEllipse(p, w, h, 12, 7, 5, 3, Rgb(45, 18, 25));
                FillRect(p, w, h, 9, 8, 10, 9, Rgb(250, 240, 220));
                FillRect(p, w, h, 14, 8, 15, 9, Rgb(250, 240, 220));
            }
            else
            {
                FillRect(p, w, h, 10, 7, 13, 7, outline);
            }

            if (legs)
            {
                FillRect(p, w, h, 7, 2, 9, 5, outline);
                FillRect(p, w, h, 14, 2, 16, 5, outline);
                FillRect(p, w, h, 6, 1, 10, 2, Rgb(60, 45, 40));
                FillRect(p, w, h, 13, 1, 17, 2, Rgb(60, 45, 40));
            }

            if (fuse)
            {
                FillRect(p, w, h, 12, 19, 13, 22, Rgb(90, 80, 60));
                FillCircle(p, w, h, 13, 23, 1, Rgb(255, 140, 40));
            }

            return p;
        }

        // ---------------- JEFES ----------------

        private static Color32[] DrawMonstro()
        {
            const int w = 64;
            const int h = 64;
            Color32[] p = NewCanvas(w, h);
            Color outline = Rgb(60, 20, 24);
            Color body = Rgb(220, 120, 130);
            Color dark = Rgb(140, 55, 70);

            FillEllipse(p, w, h, 32, 30, 27, 25, outline);
            FillEllipse(p, w, h, 32, 32, 25, 23, body);
            FillEllipse(p, w, h, 26, 42, 12, 10, Color.Lerp(body, Color.white, 0.2f));
            FillEllipse(p, w, h, 32, 15, 17, 12, dark);

            FillEllipse(p, w, h, 22, 38, 6, 8, Rgb(255, 252, 235));
            FillEllipse(p, w, h, 42, 38, 6, 8, Rgb(255, 252, 235));
            FillCircle(p, w, h, 23, 37, 3, Rgb(30, 15, 20));
            FillCircle(p, w, h, 41, 37, 3, Rgb(30, 15, 20));

            FillEllipse(p, w, h, 32, 14, 16, 10, Rgb(55, 12, 20));
            for (int i = 0; i < 5; i++)
            {
                int x = 19 + i * 6;
                FillTriangle(p, w, h, x, 21, x + 3, 21, x + 1, 15, Rgb(250, 245, 225));
            }

            FillEllipse(p, w, h, 12, 18, 7, 5, outline);
            FillEllipse(p, w, h, 52, 18, 7, 5, outline);
            FillRect(p, w, h, 10, 4, 20, 9, dark);
            FillRect(p, w, h, 44, 4, 54, 9, dark);
            return p;
        }

        private static Color32[] DrawDuke()
        {
            const int w = 64;
            const int h = 64;
            Color32[] p = NewCanvas(w, h);
            Color outline = Rgb(35, 20, 45);
            Color body = Rgb(135, 90, 175);

            FillTriangle(p, w, h, 28, 34, 4, 54, 12, 24, outline);
            FillTriangle(p, w, h, 36, 34, 60, 54, 52, 24, outline);
            FillTriangle(p, w, h, 28, 34, 8, 50, 14, 27, new Color(0.75f, 0.65f, 0.95f, 0.7f));
            FillTriangle(p, w, h, 36, 34, 56, 50, 50, 27, new Color(0.75f, 0.65f, 0.95f, 0.7f));

            FillEllipse(p, w, h, 32, 30, 18, 20, outline);
            FillEllipse(p, w, h, 32, 31, 16, 18, body);
            FillEllipse(p, w, h, 27, 38, 9, 8, Color.Lerp(body, Color.white, 0.2f));

            FillEllipse(p, w, h, 25, 36, 4, 6, Rgb(255, 245, 210));
            FillEllipse(p, w, h, 39, 36, 4, 6, Rgb(255, 245, 210));
            FillCircle(p, w, h, 25, 35, 2, Rgb(150, 20, 30));
            FillCircle(p, w, h, 39, 35, 2, Rgb(150, 20, 30));

            // Corona del Duque.
            FillRect(p, w, h, 24, 51, 40, 54, Rgb(225, 185, 65));
            FillTriangle(p, w, h, 24, 54, 27, 61, 30, 54, Rgb(245, 215, 100));
            FillTriangle(p, w, h, 30, 54, 32, 62, 34, 54, Rgb(245, 215, 100));
            FillTriangle(p, w, h, 34, 54, 37, 61, 40, 54, Rgb(245, 215, 100));
            FillCircle(p, w, h, 32, 58, 1, Rgb(200, 40, 45));

            FillEllipse(p, w, h, 32, 18, 7, 4, outline);
            FillRect(p, w, h, 22, 14, 26, 20, outline);
            FillRect(p, w, h, 38, 14, 42, 20, outline);
            return p;
        }

        private static Color32[] DrawLarry()
        {
            const int w = 64;
            const int h = 64;
            Color32[] p = NewCanvas(w, h);
            Color outline = Rgb(70, 45, 20);
            Color body = Rgb(215, 185, 100);
            Color dark = Rgb(145, 110, 55);

            for (int i = 0; i < 4; i++)
            {
                int cx = 32 + (i % 2 == 0 ? -2 : 2);
                int cy = 12 + i * 11;
                FillEllipse(p, w, h, cx, cy, 15 - i, 8, outline);
                FillEllipse(p, w, h, cx, cy + 1, 13 - i, 6, body);
            }

            FillEllipse(p, w, h, 32, 48, 16, 13, outline);
            FillEllipse(p, w, h, 32, 49, 14, 11, body);
            FillEllipse(p, w, h, 27, 54, 7, 5, Color.Lerp(body, Color.white, 0.2f));

            FillEllipse(p, w, h, 25, 50, 4, 5, Rgb(255, 250, 230));
            FillEllipse(p, w, h, 39, 50, 4, 5, Rgb(255, 250, 230));
            FillCircle(p, w, h, 26, 49, 2, Rgb(40, 25, 15));
            FillCircle(p, w, h, 38, 49, 2, Rgb(40, 25, 15));

            FillEllipse(p, w, h, 32, 42, 9, 5, Rgb(80, 25, 20));
            FillRect(p, w, h, 23, 44, 41, 45, Rgb(250, 235, 200));
            FillRect(p, w, h, 20, 8, 24, 13, dark);
            FillRect(p, w, h, 40, 8, 44, 13, dark);
            return p;
        }

        private static Color32[] DrawGemini()
        {
            const int w = 64;
            const int h = 64;
            Color32[] p = NewCanvas(w, h);
            Color outline = Rgb(60, 20, 30);
            Color bodyA = Rgb(205, 130, 145);
            Color bodyB = Rgb(180, 105, 120);

            FillEllipse(p, w, h, 23, 32, 17, 20, outline);
            FillEllipse(p, w, h, 41, 32, 17, 20, outline);
            FillEllipse(p, w, h, 23, 33, 15, 18, bodyA);
            FillEllipse(p, w, h, 41, 33, 15, 18, bodyB);
            FillEllipse(p, w, h, 32, 28, 10, 12, Rgb(150, 70, 85));

            FillEllipse(p, w, h, 18, 40, 4, 6, Rgb(255, 245, 220));
            FillEllipse(p, w, h, 28, 40, 4, 6, Rgb(255, 245, 220));
            FillEllipse(p, w, h, 36, 40, 4, 6, Rgb(255, 245, 220));
            FillEllipse(p, w, h, 46, 40, 4, 6, Rgb(255, 245, 220));
            FillCircle(p, w, h, 18, 39, 2, Rgb(30, 15, 20));
            FillCircle(p, w, h, 28, 39, 2, Rgb(30, 15, 20));
            FillCircle(p, w, h, 36, 39, 2, Rgb(30, 15, 20));
            FillCircle(p, w, h, 46, 39, 2, Rgb(30, 15, 20));

            FillEllipse(p, w, h, 18, 20, 6, 5, Rgb(70, 20, 25));
            FillEllipse(p, w, h, 46, 20, 6, 5, Rgb(70, 20, 25));
            FillRect(p, w, h, 12, 6, 20, 12, outline);
            FillRect(p, w, h, 44, 6, 52, 12, outline);
            return p;
        }

        // ---------------- MUNDO ----------------

        private static Color32[] DrawEnemyTear()
        {
            const int w = 14;
            const int h = 14;
            Color32[] p = NewCanvas(w, h);
            FillCircle(p, w, h, 7, 7, 6, Rgb(55, 10, 15));
            FillCircle(p, w, h, 7, 7, 5, Rgb(205, 50, 55));
            FillCircle(p, w, h, 5, 9, 2, Rgb(255, 175, 165));
            return p;
        }

        private static Color32[] DrawHatch()
        {
            const int w = 40;
            const int h = 40;
            Color32[] p = NewCanvas(w, h);
            FillEllipse(p, w, h, 20, 18, 19, 14, Rgb(80, 55, 30));
            FillEllipse(p, w, h, 20, 19, 16, 11, Rgb(22, 18, 20));
            FillEllipse(p, w, h, 20, 20, 11, 7, Rgb(8, 8, 12));

            for (int i = 0; i < 4; i++)
            {
                FillRect(p, w, h, 11, 12 + i * 4, 29, 13 + i * 4, Rgb(120, 95, 60));
            }

            FillRect(p, w, h, 4, 29, 36, 33, Rgb(145, 105, 55));
            FillRect(p, w, h, 4, 34, 36, 36, Rgb(200, 160, 80));
            FillRect(p, w, h, 6, 32, 10, 35, Rgb(90, 70, 40));
            FillRect(p, w, h, 30, 32, 34, 35, Rgb(90, 70, 40));
            return p;
        }

        private static Color32[] DrawBeam()
        {
            const int w = 16;
            const int h = 64;
            Color32[] p = NewCanvas(w, h);

            for (int y = 0; y < h; y++)
            {
                float t = y / (float)(h - 1);
                float width = Mathf.Lerp(6.5f, 2.5f, t);
                float alpha = Mathf.Lerp(0.42f, 0f, t);

                for (int x = 0; x < w; x++)
                {
                    float dx = Mathf.Abs(x - (w - 1) * 0.5f);
                    if (dx <= width)
                    {
                        float edge = 1f - Mathf.Clamp01(dx / (width + 0.01f));
                        Plot(p, w, h, x, y, new Color(0.55f, 1f, 0.8f, alpha * edge));
                    }
                }
            }

            return p;
        }

        private static Color32[] DrawGlow()
        {
            const int w = 64;
            const int h = 64;
            Color32[] p = NewCanvas(w, h);

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float dx = (x - 31.5f) / 31.5f;
                    float dy = (y - 31.5f) / 31.5f;
                    float dist = Mathf.Sqrt(dx * dx + dy * dy);
                    float alpha = Mathf.Clamp01(1f - dist);
                    alpha = alpha * alpha * 0.65f;
                    Plot(p, w, h, x, y, new Color(1f, 0.95f, 0.75f, alpha));
                }
            }

            return p;
        }

        private static Color32[] DrawShadow()
        {
            const int w = 32;
            const int h = 16;
            Color32[] p = NewCanvas(w, h);
            FillEllipse(p, w, h, 16, 8, 15, 6, new Color(0f, 0f, 0f, 0.32f));
            FillEllipse(p, w, h, 16, 8, 9, 4, new Color(0f, 0f, 0f, 0.22f));
            return p;
        }

        private static Color32[] DrawDoorState(bool locked)
        {
            const int w = 48;
            const int h = 48;
            Color32[] p = NewCanvas(w, h);

            FillRect(p, w, h, 6, 4, 42, 44, Rgb(55, 32, 22));
            FillRect(p, w, h, 9, 7, 39, 42, Rgb(105, 65, 35));
            FillRect(p, w, h, 12, 10, 36, 39, Rgb(72, 42, 28));

            if (locked)
            {
                FillRect(p, w, h, 16, 16, 32, 36, Rgb(150, 100, 45));
                FillRect(p, w, h, 18, 18, 30, 34, Rgb(185, 135, 60));
                FillRect(p, w, h, 21, 8, 27, 22, Rgb(90, 70, 40));
                FillCircle(p, w, h, 24, 25, 4, Rgb(80, 65, 40));
                FillRect(p, w, h, 23, 20, 25, 25, Rgb(80, 65, 40));
            }
            else
            {
                FillRect(p, w, h, 14, 9, 34, 37, Rgb(12, 10, 16));
                FillRect(p, w, h, 18, 10, 30, 34, new Color(0.1f, 0.12f, 0.2f, 0.7f));
                FillRect(p, w, h, 8, 39, 40, 43, Rgb(135, 95, 55));
            }

            FillRect(p, w, h, 4, 1, 44, 5, Rgb(75, 55, 40));
            return p;
        }

        private static Color32[] DrawSealedDoor()
        {
            const int w = 48;
            const int h = 48;
            Color32[] p = NewCanvas(w, h);
            FillRect(p, w, h, 6, 3, 42, 45, Rgb(50, 44, 40));
            FillRect(p, w, h, 9, 6, 39, 43, Rgb(85, 78, 70));

            for (int y = 8; y < 42; y += 7)
            {
                FillRect(p, w, h, 9, y, 39, y + 5, Rgb(110, 102, 92));
                int offset = (y / 7) % 2 == 0 ? 0 : 6;
                for (int x = 12 + offset; x < 38; x += 12)
                    FillRect(p, w, h, x, y, x + 1, y + 5, Rgb(65, 60, 55));
            }

            FillRect(p, w, h, 20, 18, 28, 30, Rgb(70, 65, 60));
            FillCircle(p, w, h, 24, 26, 3, Rgb(130, 20, 25));
            return p;
        }

        private static Color32[] DrawRock()
        {
            const int w = 24;
            const int h = 24;
            Color32[] p = NewCanvas(w, h);
            FillEllipse(p, w, h, 12, 10, 10, 8, Rgb(45, 45, 50));
            FillEllipse(p, w, h, 12, 11, 8, 7, Rgb(105, 105, 115));
            FillEllipse(p, w, h, 9, 14, 3, 2, Rgb(155, 155, 165));
            FillRect(p, w, h, 7, 2, 17, 4, Rgb(60, 60, 68));
            return p;
        }

        private static Color32[] DrawPoop()
        {
            const int w = 24;
            const int h = 24;
            Color32[] p = NewCanvas(w, h);
            FillEllipse(p, w, h, 12, 6, 9, 5, Rgb(70, 45, 25));
            FillEllipse(p, w, h, 12, 10, 8, 6, Rgb(130, 85, 45));
            FillEllipse(p, w, h, 12, 15, 6, 5, Rgb(150, 100, 55));
            FillEllipse(p, w, h, 12, 19, 4, 3, Rgb(165, 115, 65));
            Plot(p, w, h, 8, 20, Rgb(255, 255, 255));
            Plot(p, w, h, 17, 20, Rgb(255, 255, 255));
            FillRect(p, w, h, 9, 17, 10, 18, Rgb(40, 30, 20));
            FillRect(p, w, h, 15, 17, 16, 18, Rgb(40, 30, 20));
            return p;
        }

        private static Color32[] DrawTorch()
        {
            const int w = 16;
            const int h = 32;
            Color32[] p = NewCanvas(w, h);
            FillRect(p, w, h, 6, 1, 9, 20, Rgb(95, 65, 40));
            FillRect(p, w, h, 4, 20, 11, 23, Rgb(125, 95, 50));
            FillRect(p, w, h, 3, 23, 12, 25, Rgb(170, 130, 65));
            FillEllipse(p, w, h, 8, 25, 3, 2, Rgb(40, 30, 25));
            return p;
        }

        private static Color32[] DrawFlame()
        {
            const int w = 8;
            const int h = 12;
            Color32[] p = NewCanvas(w, h);
            FillEllipse(p, w, h, 4, 4, 3, 4, Rgb(220, 70, 25));
            FillEllipse(p, w, h, 4, 5, 2, 3, Rgb(250, 160, 35));
            FillEllipse(p, w, h, 4, 6, 1, 2, Rgb(255, 240, 150));
            return p;
        }

        // ---------------- UI ----------------

        private static Color32[] DrawPanel(Color fill, Color border, bool bright)
        {
            const int w = 64;
            const int h = 64;
            Color32[] p = NewCanvas(w, h);

            FillRect(p, w, h, 0, 0, 63, 63, border);
            FillRect(p, w, h, 3, 3, 60, 60, Color.Lerp(border, Color.black, 0.45f));
            FillRect(p, w, h, 5, 5, 58, 58, fill);

            Color inner = Color.Lerp(fill, Color.white, bright ? 0.22f : 0.08f);
            FillRect(p, w, h, 6, 56, 57, 57, inner);
            FillRect(p, w, h, 6, 6, 7, 57, inner);

            Color stud = Color.Lerp(border, Color.white, bright ? 0.25f : 0.1f);
            FillRect(p, w, h, 3, 3, 6, 6, stud);
            FillRect(p, w, h, 57, 3, 60, 6, stud);
            FillRect(p, w, h, 3, 57, 6, 60, stud);
            FillRect(p, w, h, 57, 57, 60, 60, stud);

            return p;
        }

        private static Color32[] DrawButton(bool highlight)
        {
            const int w = 64;
            const int h = 32;
            Color32[] p = NewCanvas(w, h);
            Color border = highlight ? Rgb(245, 205, 95) : Rgb(150, 115, 65);
            Color top = highlight ? Rgb(110, 80, 38) : Rgb(62, 48, 34);
            Color bottom = highlight ? Rgb(65, 45, 30) : Rgb(35, 30, 28);

            FillRect(p, w, h, 0, 0, 63, 31, border);
            FillRect(p, w, h, 2, 2, 61, 29, bottom);

            for (int y = 4; y < 28; y++)
            {
                float t = (y - 4) / 23f;
                FillRect(p, w, h, 4, y, 59, y, Color.Lerp(bottom, top, t));
            }

            FillRect(p, w, h, 6, 25, 57, 26, highlight ? Rgb(255, 230, 150) : Rgb(160, 130, 80));
            return p;
        }

        private static Color32[] DrawBarFill()
        {
            const int w = 16;
            const int h = 16;
            Color32[] p = NewCanvas(w, h);
            FillRect(p, w, h, 0, 0, 15, 15, Rgb(70, 10, 15));
            FillRect(p, w, h, 1, 1, 14, 14, Rgb(195, 45, 50));
            FillRect(p, w, h, 1, 10, 14, 14, Rgb(235, 85, 75));
            FillRect(p, w, h, 1, 1, 14, 3, Rgb(115, 20, 25));
            return p;
        }

        private static Color32[] DrawVignette()
        {
            const int w = 256;
            const int h = 256;
            Color32[] p = NewCanvas(w, h);

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float dx = (x - w * 0.5f) / (w * 0.5f);
                    float dy = (y - h * 0.5f) / (h * 0.5f);
                    float dist = Mathf.Sqrt(dx * dx + dy * dy);
                    float alpha = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.45f, 1.05f, dist)) * 0.72f;
                    Plot(p, w, h, x, y, new Color(0f, 0f, 0f, alpha));
                }
            }

            return p;
        }

        private static readonly Dictionary<char, string[]> LogoGlyphs = new Dictionary<char, string[]>
        {
            ['D'] = new[] { "11110", "10001", "10001", "10001", "10001", "10001", "11110" },
            ['U'] = new[] { "10001", "10001", "10001", "10001", "10001", "10001", "01110" },
            ['C'] = new[] { "01111", "10000", "10000", "10000", "10000", "10000", "01111" },
            ['K'] = new[] { "10001", "10010", "10100", "11000", "10100", "10010", "10001" },
            ['O'] = new[] { "01110", "10001", "10001", "10001", "10001", "10001", "01110" },
            ['R'] = new[] { "11110", "10001", "10001", "11110", "10100", "10010", "10001" },
            ['I'] = new[] { "01110", "00100", "00100", "00100", "00100", "00100", "01110" },
            ['E'] = new[] { "11111", "10000", "10000", "11110", "10000", "10000", "11111" },
            [' '] = new[] { "00000", "00000", "00000", "00000", "00000", "00000", "00000" }
        };

        private static Color32[] DrawLogo()
        {
            const int w = 1024;
            const int h = 160;
            Color32[] p = NewCanvas(w, h);

            string text = "DUCK OR DIE";
            int scale = 14;
            int glyphWidth = 5 * scale;
            int advance = 6 * scale;
            int totalWidth = text.Length * advance - scale;
            int startX = (w - totalWidth) / 2;
            int baseY = 34;

            Color shadow = new Color(0.08f, 0.03f, 0.03f, 0.9f);
            Color gold = new Color(1f, 0.78f, 0.24f);
            Color light = new Color(1f, 0.95f, 0.65f);
            Color dark = new Color(0.72f, 0.32f, 0.1f);

            // Sombra.
            DrawLogoText(p, w, h, text, startX + 6, baseY - 7, scale, glyphWidth, advance, shadow);

            // Relleno con degradado por filas.
            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];
                if (!LogoGlyphs.TryGetValue(c, out string[] glyph))
                    continue;

                int gx = startX + i * advance;

                for (int row = 0; row < 7; row++)
                {
                    Color rowColor = row <= 1 ? light : row <= 4 ? gold : dark;

                    for (int col = 0; col < 5; col++)
                    {
                        if (glyph[row][col] == '0')
                            continue;

                        int x0 = gx + col * scale;
                        int y0 = baseY + (6 - row) * scale;
                        FillRect(p, w, h, x0, y0, x0 + scale - 1, y0 + scale - 1, rowColor);
                        FillRect(p, w, h, x0, y0, x0 + scale - 1, y0 + 2, Color.Lerp(rowColor, Color.white, 0.35f));
                    }
                }
            }

            // Línea decorativa y goteo.
            FillRect(p, w, h, 108, 20, 916, 24, new Color(0.85f, 0.55f, 0.2f));
            FillRect(p, w, h, 108, 25, 916, 27, new Color(0.35f, 0.18f, 0.1f));
            FillRect(p, w, h, 512, 13, 516, 22, new Color(0.7f, 0.12f, 0.14f));
            FillCircle(p, w, h, 514, 12, 4, new Color(0.6f, 0.08f, 0.1f));

            return p;
        }

        private static void DrawLogoText(
            Color32[] p, int w, int h, string text, int startX, int baseY,
            int scale, int glyphWidth, int advance, Color color)
        {
            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];
                if (!LogoGlyphs.TryGetValue(c, out string[] glyph))
                    continue;

                int gx = startX + i * advance;

                for (int row = 0; row < 7; row++)
                {
                    for (int col = 0; col < 5; col++)
                    {
                        if (glyph[row][col] == '0')
                            continue;

                        int x0 = gx + col * scale;
                        int y0 = baseY + (6 - row) * scale;
                        FillRect(p, w, h, x0, y0, x0 + scale - 1, y0 + scale - 1, color);
                    }
                }
            }
        }

        private static Color32[] DrawShopIcon()
        {
            const int w = 24;
            const int h = 24;
            Color32[] p = NewCanvas(w, h);
            FillCircle(p, w, h, 12, 13, 9, Rgb(55, 35, 20));
            FillCircle(p, w, h, 12, 13, 7, Rgb(225, 185, 65));
            FillRect(p, w, h, 10, 17, 14, 21, Rgb(160, 120, 45));
            FillRect(p, w, h, 11, 16, 13, 18, Rgb(80, 55, 25));
            FillCircle(p, w, h, 12, 12, 2, Rgb(130, 85, 25));
            return p;
        }

        private static Color32[] DrawSkullIcon()
        {
            const int w = 24;
            const int h = 24;
            Color32[] p = NewCanvas(w, h);
            FillEllipse(p, w, h, 12, 13, 8, 8, Rgb(35, 30, 30));
            FillEllipse(p, w, h, 12, 14, 7, 7, Rgb(225, 220, 195));
            FillRect(p, w, h, 8, 5, 16, 10, Rgb(225, 220, 195));
            FillEllipse(p, w, h, 9, 15, 2, 3, Rgb(35, 30, 30));
            FillEllipse(p, w, h, 15, 15, 2, 3, Rgb(35, 30, 30));
            FillRect(p, w, h, 11, 9, 13, 11, Rgb(35, 30, 30));
            FillRect(p, w, h, 9, 6, 10, 8, Rgb(35, 30, 30));
            FillRect(p, w, h, 14, 6, 15, 8, Rgb(35, 30, 30));
            return p;
        }

        private static Color32[] DrawStatsIcon()
        {
            const int w = 16;
            const int h = 16;
            Color32[] p = NewCanvas(w, h);
            FillCircle(p, w, h, 8, 8, 7, Rgb(40, 35, 30));
            FillCircle(p, w, h, 8, 8, 6, Rgb(190, 155, 80));
            FillRect(p, w, h, 4, 7, 12, 9, Rgb(55, 40, 25));
            for (int i = 0; i < 8; i++)
            {
                float angle = i * Mathf.PI * 2f / 8f;
                int x = 8 + Mathf.RoundToInt(Mathf.Cos(angle) * 6f);
                int y = 8 + Mathf.RoundToInt(Mathf.Sin(angle) * 6f);
                FillRect(p, w, h, x, y, x + 1, y + 1, Rgb(230, 200, 120));
            }
            return p;
        }

        // ---------------- ICONOS DE OBJETOS ----------------

        private static Color32[] ItemBase(Color fill)
        {
            Color32[] p = NewCanvas(24, 24);
            FillCircle(p, 24, 24, 12, 12, 10, new Color(0.1f, 0.08f, 0.12f, 0.6f));
            FillCircle(p, 24, 24, 12, 12, 9, fill);
            FillEllipse(p, 24, 24, 9, 15, 3, 2, Color.Lerp(fill, Color.white, 0.45f));
            return p;
        }

        private static Color32[] DrawOnion()
        {
            Color32[] p = ItemBase(Rgb(225, 215, 185));
            FillEllipse(p, 24, 24, 12, 10, 8, 6, Rgb(235, 225, 195));
            FillRect(p, 24, 24, 11, 16, 12, 21, Rgb(95, 155, 75));
            FillTriangle(p, 24, 24, 12, 19, 6, 22, 9, 17, Rgb(85, 145, 70));
            FillTriangle(p, 24, 24, 12, 19, 18, 22, 15, 17, Rgb(110, 175, 85));
            FillRect(p, 24, 24, 8, 8, 9, 9, Rgb(90, 80, 70));
            FillRect(p, 24, 24, 15, 8, 16, 9, Rgb(90, 80, 70));
            return p;
        }

        private static Color32[] DrawCricketHead()
        {
            Color32[] p = ItemBase(Rgb(210, 180, 120));
            FillEllipse(p, 24, 24, 12, 10, 8, 7, Rgb(195, 160, 100));
            FillEllipse(p, 24, 24, 8, 13, 2, 3, Rgb(250, 245, 210));
            FillEllipse(p, 24, 24, 16, 13, 2, 3, Rgb(250, 245, 210));
            FillCircle(p, 24, 24, 8, 13, 1, Rgb(30, 25, 20));
            FillCircle(p, 24, 24, 16, 13, 1, Rgb(30, 25, 20));
            FillRect(p, 24, 24, 9, 5, 15, 6, Rgb(60, 40, 30));
            return p;
        }

        private static Color32[] DrawInnerEye()
        {
            Color32[] p = ItemBase(Rgb(220, 210, 240));
            FillEllipse(p, 24, 24, 12, 12, 8, 6, Rgb(245, 245, 255));
            FillCircle(p, 24, 24, 12, 12, 4, Rgb(90, 50, 150));
            FillCircle(p, 24, 24, 12, 12, 2, Rgb(20, 10, 30));
            FillCircle(p, 24, 24, 11, 13, 1, Rgb(255, 255, 255));
            return p;
        }

        private static Color32[] DrawSpoon()
        {
            Color32[] p = ItemBase(Rgb(120, 130, 145));
            FillEllipse(p, 24, 24, 12, 16, 5, 4, Rgb(175, 185, 195));
            FillEllipse(p, 24, 24, 12, 16, 3, 2, Rgb(105, 115, 130));
            FillRect(p, 24, 24, 11, 4, 12, 14, Rgb(150, 160, 175));
            return p;
        }

        private static Color32[] DrawShoe()
        {
            Color32[] p = ItemBase(Rgb(150, 90, 55));
            FillRect(p, 24, 24, 5, 8, 15, 14, Rgb(115, 65, 40));
            FillRect(p, 24, 24, 5, 5, 19, 9, Rgb(85, 45, 30));
            FillRect(p, 24, 24, 15, 11, 20, 15, Rgb(140, 85, 50));
            FillRect(p, 24, 24, 6, 4, 18, 5, Rgb(45, 30, 25));
            FillRect(p, 24, 24, 8, 10, 10, 11, Rgb(220, 200, 170));
            return p;
        }

        private static Color32[] DrawBottle()
        {
            Color32[] p = ItemBase(Rgb(235, 225, 200));
            FillRect(p, 24, 24, 10, 12, 14, 19, Rgb(230, 230, 235));
            FillRect(p, 24, 24, 9, 19, 15, 21, Rgb(180, 140, 80));
            FillEllipse(p, 24, 24, 12, 8, 6, 6, Rgb(240, 240, 245));
            FillEllipse(p, 24, 24, 12, 8, 4, 4, Rgb(245, 200, 130));
            return p;
        }

        private static Color32[] DrawStoneHeart()
        {
            Color32[] p = ItemBase(Rgb(100, 100, 110));
            FillCircle(p, 24, 24, 9, 13, 4, Rgb(120, 120, 130));
            FillCircle(p, 24, 24, 15, 13, 4, Rgb(120, 120, 130));
            FillTriangle(p, 24, 24, 5, 13, 19, 13, 12, 4, Rgb(120, 120, 130));
            FillEllipse(p, 24, 24, 9, 15, 2, 1, Rgb(175, 175, 185));
            return p;
        }

        private static Color32[] DrawCrystalBall()
        {
            Color32[] p = ItemBase(Rgb(90, 110, 160));
            FillCircle(p, 24, 24, 12, 11, 8, Rgb(60, 90, 170));
            FillCircle(p, 24, 24, 12, 11, 6, Rgb(120, 185, 255));
            FillCircle(p, 24, 24, 9, 14, 2, Rgb(235, 250, 255));
            FillRect(p, 24, 24, 5, 3, 19, 5, Rgb(120, 90, 55));
            return p;
        }

        private static Color32[] DrawScissors()
        {
            Color32[] p = ItemBase(Rgb(160, 160, 170));
            FillRect(p, 24, 24, 6, 15, 19, 17, Rgb(185, 190, 200));
            FillRect(p, 24, 24, 6, 8, 19, 10, Rgb(165, 170, 180));
            FillCircle(p, 24, 24, 6, 18, 3, Rgb(90, 90, 100));
            FillCircle(p, 24, 24, 6, 7, 3, Rgb(90, 90, 100));
            FillCircle(p, 24, 24, 6, 18, 1, Rgb(40, 40, 45));
            FillCircle(p, 24, 24, 6, 7, 1, Rgb(40, 40, 45));
            return p;
        }

        private static Color32[] DrawBib()
        {
            Color32[] p = ItemBase(Rgb(235, 235, 245));
            FillTriangle(p, 24, 24, 5, 19, 19, 19, 12, 8, Rgb(225, 225, 240));
            FillEllipse(p, 24, 24, 12, 11, 6, 5, Rgb(225, 225, 240));
            FillRect(p, 24, 24, 9, 14, 15, 15, Rgb(180, 185, 210));
            FillCircle(p, 24, 24, 12, 10, 2, Rgb(210, 80, 85));
            return p;
        }

        private static Color32[] DrawPill()
        {
            Color32[] p = ItemBase(Rgb(240, 240, 250));
            FillEllipse(p, 24, 24, 9, 12, 5, 8, Rgb(235, 235, 245));
            FillEllipse(p, 24, 24, 15, 12, 5, 8, Rgb(215, 70, 75));
            FillRect(p, 24, 24, 10, 5, 14, 19, Rgb(250, 250, 255));
            FillEllipse(p, 24, 24, 8, 15, 2, 3, Rgb(255, 255, 255));
            return p;
        }

        private static Color32[] DrawMagnet()
        {
            Color32[] p = ItemBase(Rgb(190, 65, 60));
            FillRect(p, 24, 24, 5, 12, 8, 19, Rgb(200, 55, 50));
            FillRect(p, 24, 24, 15, 12, 18, 19, Rgb(200, 55, 50));
            FillRect(p, 24, 24, 5, 8, 18, 12, Rgb(200, 55, 50));
            FillRect(p, 24, 24, 5, 18, 8, 20, Rgb(220, 220, 230));
            FillRect(p, 24, 24, 15, 18, 18, 20, Rgb(220, 220, 230));
            FillRect(p, 24, 24, 5, 15, 8, 17, Rgb(235, 235, 245));
            FillRect(p, 24, 24, 15, 15, 18, 17, Rgb(235, 235, 245));
            return p;
        }

        private static Color32[] DrawGiantTear()
        {
            Color32[] p = ItemBase(Rgb(70, 150, 220));
            FillCircle(p, 24, 24, 12, 10, 8, Rgb(45, 110, 195));
            FillTriangle(p, 24, 24, 5, 13, 19, 13, 12, 22, Rgb(45, 110, 195));
            FillCircle(p, 24, 24, 12, 10, 6, Rgb(100, 190, 255));
            FillCircle(p, 24, 24, 9, 13, 2, Rgb(225, 250, 255));
            return p;
        }

        private static Color32[] DrawBatWing()
        {
            Color32[] p = ItemBase(Rgb(90, 70, 110));
            FillTriangle(p, 24, 24, 12, 14, 3, 19, 6, 6, Rgb(95, 70, 110));
            FillTriangle(p, 24, 24, 12, 14, 21, 19, 18, 6, Rgb(95, 70, 110));
            FillTriangle(p, 24, 24, 12, 13, 5, 16, 7, 8, Rgb(140, 110, 165));
            FillTriangle(p, 24, 24, 12, 13, 19, 16, 17, 8, Rgb(140, 110, 165));
            FillRect(p, 24, 24, 11, 5, 12, 14, Rgb(55, 40, 70));
            return p;
        }

        private static Color32[] DrawYumHeart()
        {
            Color32[] p = ItemBase(Rgb(245, 210, 210));
            FillCircle(p, 24, 24, 9, 13, 5, Rgb(220, 65, 80));
            FillCircle(p, 24, 24, 15, 13, 5, Rgb(220, 65, 80));
            FillTriangle(p, 24, 24, 4, 13, 20, 13, 12, 3, Rgb(220, 65, 80));
            FillEllipse(p, 24, 24, 8, 16, 2, 2, Rgb(255, 180, 190));
            FillRect(p, 24, 24, 11, 18, 12, 21, Rgb(100, 170, 75));
            return p;
        }

        private static Color32[] DrawNecronomicon()
        {
            Color32[] p = ItemBase(Rgb(60, 40, 50));
            FillRect(p, 24, 24, 5, 4, 19, 19, Rgb(70, 25, 30));
            FillRect(p, 24, 24, 7, 6, 18, 18, Rgb(50, 15, 20));
            FillRect(p, 24, 24, 7, 15, 18, 17, Rgb(220, 190, 110));
            FillCircle(p, 24, 24, 14, 10, 3, Rgb(180, 30, 35));
            FillCircle(p, 24, 24, 14, 10, 1, Rgb(20, 10, 15));
            FillRect(p, 24, 24, 4, 19, 20, 21, Rgb(130, 90, 45));
            return p;
        }

        private static Color32[] DrawBible()
        {
            Color32[] p = ItemBase(Rgb(240, 225, 190));
            FillRect(p, 24, 24, 5, 4, 19, 19, Rgb(95, 55, 35));
            FillRect(p, 24, 24, 7, 6, 18, 18, Rgb(245, 235, 210));
            FillRect(p, 24, 24, 11, 6, 13, 18, Rgb(215, 190, 140));
            FillRect(p, 24, 24, 9, 17, 16, 19, Rgb(210, 180, 120));
            FillRect(p, 24, 24, 4, 18, 20, 21, Rgb(130, 85, 40));
            return p;
        }

        private static Color32[] DrawBelialBook()
        {
            Color32[] p = ItemBase(Rgb(140, 40, 40));
            FillRect(p, 24, 24, 5, 4, 19, 19, Rgb(90, 20, 25));
            FillRect(p, 24, 24, 7, 6, 18, 18, Rgb(155, 45, 45));
            FillTriangle(p, 24, 24, 12, 16, 7, 8, 12, 10, Rgb(230, 190, 80));
            FillTriangle(p, 24, 24, 12, 16, 17, 8, 12, 10, Rgb(230, 190, 80));
            FillCircle(p, 24, 24, 12, 10, 2, Rgb(240, 210, 110));
            FillRect(p, 24, 24, 4, 19, 20, 21, Rgb(120, 80, 40));
            return p;
        }

        private static Color32[] DrawBombBag()
        {
            Color32[] p = ItemBase(Rgb(120, 95, 60));
            FillEllipse(p, 24, 24, 12, 10, 8, 7, Rgb(135, 100, 60));
            FillRect(p, 24, 24, 10, 15, 14, 20, Rgb(95, 70, 45));
            FillEllipse(p, 24, 24, 12, 14, 3, 2, Rgb(60, 45, 30));
            FillCircle(p, 24, 24, 8, 8, 3, Rgb(55, 55, 65));
            FillCircle(p, 24, 24, 16, 8, 3, Rgb(55, 55, 65));
            FillRect(p, 24, 24, 12, 18, 13, 21, Rgb(150, 130, 80));
            return p;
        }
    }
}
#endif
