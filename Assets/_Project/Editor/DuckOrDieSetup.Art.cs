#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;

namespace DuckOrDie.EditorTools
{
    public static partial class DuckOrDieSetup
    {
        private static void CreateSprites()
        {
            EnsureFolder(ArtDir);

            _white = CreateSprite("White", 4, 4, Solid(4, 4, Color.white));
            _duck = CreateSprite("Duck", 32, 32, DrawDuck());
            _enemy = CreateSprite("Enemy", 24, 24, DrawEnemy());
            _boss = CreateSprite("Boss", 48, 48, DrawBoss());
            _tear = CreateSprite("Tear", 16, 16, DrawTear());
            _bomb = CreateSprite("Bomb", 16, 16, DrawBomb());
            _coin = CreateSprite("Coin", 16, 16, DrawCoin());
            _heartFull = CreateSprite("HeartFull", 24, 24, DrawHeart(false, false));
            _heartHalf = CreateSprite("HeartHalf", 24, 24, DrawHeart(true, false));
            _heartEmpty = CreateSprite("HeartEmpty", 24, 24, DrawHeart(false, true));
            _key = CreateSprite("Key", 24, 24, DrawKey());
            _door = CreateSprite("Door", 48, 48, DrawDoor());
            _floorTile = CreateSprite("FloorTile", 32, 32, DrawFloorTile(), 32, TextureWrapMode.Repeat);
            _wallTile = CreateSprite("WallTile", 32, 16, DrawWallTile(), 32, TextureWrapMode.Repeat);
            _bat = CreateSprite("Bat", 32, 8, DrawBat());
            _pedestal = CreateSprite("Pedestal", 24, 24, DrawPedestal());
            _itemSyringe = CreateSprite("ItemSyringe", 24, 24, DrawSyringe());
            _itemWeight = CreateSprite("ItemWeight", 24, 24, DrawWeight());
            _itemCoffee = CreateSprite("ItemCoffee", 24, 24, DrawCoffee());
            _itemGlasses = CreateSprite("ItemGlasses", 24, 24, DrawGlasses());
            _itemFeather = CreateSprite("ItemFeather", 24, 24, DrawFeather());
            _explosion = CreateSprite("Explosion", 32, 32, DrawExplosion());
            _minimapBoss = CreateSprite("MinimapBoss", 16, 16, DrawMinimapBoss());
            _minimapTreasure = CreateSprite("MinimapTreasure", 16, 16, DrawMinimapTreasure());
            _minimapStart = CreateSprite("MinimapStart", 16, 16, DrawMinimapStart());

            CreateExtraSprites();
        }

        private static Sprite CreateSprite(
            string name,
            int width,
            int height,
            Color32[] pixels,
            int pixelsPerUnit = 32,
            TextureWrapMode wrapMode = TextureWrapMode.Clamp)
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
            importer.spritePixelsPerUnit = pixelsPerUnit;
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.wrapMode = wrapMode;
            importer.npotScale = TextureImporterNPOTScale.None;

            TextureImporterSettings settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteMeshType = SpriteMeshType.FullRect;
            settings.spriteAlignment = (int)SpriteAlignment.Center;
            importer.SetTextureSettings(settings);

            importer.SaveAndReimport();

            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        // ---------------- PRIMITIVAS DE DIBUJO ----------------

        private static Color32[] Solid(int width, int height, Color color)
        {
            Color32[] pixels = new Color32[width * height];
            Color32 value = color;
            for (int i = 0; i < pixels.Length; i++)
                pixels[i] = value;
            return pixels;
        }

        private static void Plot(Color32[] pixels, int width, int height, int x, int y, Color color)
        {
            if (x < 0 || x >= width || y < 0 || y >= height)
                return;

            pixels[y * width + x] = color;
        }

        private static void FillRect(Color32[] pixels, int width, int height, int x0, int y0, int x1, int y1, Color color)
        {
            int minX = Mathf.Min(x0, x1);
            int maxX = Mathf.Max(x0, x1);
            int minY = Mathf.Min(y0, y1);
            int maxY = Mathf.Max(y0, y1);

            for (int y = minY; y <= maxY; y++)
                for (int x = minX; x <= maxX; x++)
                    Plot(pixels, width, height, x, y, color);
        }

        private static void FillEllipse(Color32[] pixels, int width, int height, int cx, int cy, int rx, int ry, Color color)
        {
            if (rx <= 0 || ry <= 0)
                return;

            float rx2 = rx * rx;
            float ry2 = ry * ry;

            for (int y = cy - ry; y <= cy + ry; y++)
            {
                for (int x = cx - rx; x <= cx + rx; x++)
                {
                    float dx = x - cx;
                    float dy = y - cy;

                    if ((dx * dx) / rx2 + (dy * dy) / ry2 <= 1f)
                        Plot(pixels, width, height, x, y, color);
                }
            }
        }

        private static void FillCircle(Color32[] pixels, int width, int height, int cx, int cy, int radius, Color color)
        {
            FillEllipse(pixels, width, height, cx, cy, radius, radius, color);
        }

        private static void FillTriangle(
            Color32[] pixels,
            int width,
            int height,
            int ax, int ay,
            int bx, int by,
            int cx, int cy,
            Color color)
        {
            int minX = Mathf.Min(ax, Mathf.Min(bx, cx));
            int maxX = Mathf.Max(ax, Mathf.Max(bx, cx));
            int minY = Mathf.Min(ay, Mathf.Min(by, cy));
            int maxY = Mathf.Max(ay, Mathf.Max(by, cy));

            for (int y = minY; y <= maxY; y++)
            {
                for (int x = minX; x <= maxX; x++)
                {
                    if (InsideTriangle(x + 0.5f, y + 0.5f, ax, ay, bx, by, cx, cy))
                        Plot(pixels, width, height, x, y, color);
                }
            }
        }

        private static bool InsideTriangle(
            float px, float py,
            float ax, float ay,
            float bx, float by,
            float cx, float cy)
        {
            float d1 = Edge(px, py, ax, ay, bx, by);
            float d2 = Edge(px, py, bx, by, cx, cy);
            float d3 = Edge(px, py, cx, cy, ax, ay);

            bool hasNegative = d1 < 0f || d2 < 0f || d3 < 0f;
            bool hasPositive = d1 > 0f || d2 > 0f || d3 > 0f;

            return !(hasNegative && hasPositive);
        }

        private static float Edge(float px, float py, float ax, float ay, float bx, float by)
        {
            return (px - ax) * (by - ay) - (py - ay) * (bx - ax);
        }

        private static Color Rgb(int r, int g, int b, int a = 255)
        {
            return new Color32((byte)r, (byte)g, (byte)b, (byte)a);
        }

        // ---------------- SPRITES ----------------

        private static Color32[] DrawDuck()
        {
            const int w = 32;
            const int h = 32;

            Color32[] p = new Color32[w * h];
            Color outline = Rgb(110, 72, 12);
            Color body = Rgb(255, 214, 64);
            Color shade = Rgb(235, 178, 32);
            Color light = Rgb(255, 240, 160);
            Color beak = Rgb(255, 140, 40);
            Color eye = Rgb(30, 25, 20);

            // Cuerpo y cabeza con contorno.
            FillEllipse(p, w, h, 16, 14, 12, 10, outline);
            FillEllipse(p, w, h, 16, 14, 10, 8, body);
            FillEllipse(p, w, h, 16, 24, 8, 7, outline);
            FillEllipse(p, w, h, 16, 24, 7, 6, body);

            // Ala.
            FillEllipse(p, w, h, 10, 14, 5, 4, shade);
            FillEllipse(p, w, h, 10, 15, 3, 2, light);

            // Pico.
            FillTriangle(p, w, h, 21, 22, 30, 24, 21, 26, beak);
            FillRect(p, w, h, 22, 23, 26, 24, Rgb(230, 105, 25));

            // Ojo.
            FillRect(p, w, h, 18, 25, 20, 27, eye);
            Plot(p, w, h, 18, 27, Color.white);

            // Patas.
            FillRect(p, w, h, 10, 2, 15, 5, beak);
            FillRect(p, w, h, 18, 2, 23, 5, beak);
            FillRect(p, w, h, 9, 2, 16, 3, Rgb(225, 100, 25));
            FillRect(p, w, h, 17, 2, 24, 3, Rgb(225, 100, 25));

            return p;
        }

        private static Color32[] DrawEnemy()
        {
            const int w = 24;
            const int h = 24;

            Color32[] p = new Color32[w * h];
            Color outline = Rgb(62, 24, 78);
            Color body = Rgb(168, 66, 200);
            Color shade = Rgb(126, 42, 158);
            Color eye = Rgb(255, 245, 245);
            Color pupil = Rgb(30, 12, 36);

            FillEllipse(p, w, h, 12, 12, 11, 10, outline);
            FillEllipse(p, w, h, 12, 12, 9, 8, body);
            FillEllipse(p, w, h, 12, 15, 5, 3, shade);

            // Cuernos.
            FillTriangle(p, w, h, 3, 19, 7, 23, 8, 17, outline);
            FillTriangle(p, w, h, 16, 17, 17, 23, 21, 19, outline);

            // Ojos.
            FillCircle(p, w, h, 8, 14, 2, eye);
            FillCircle(p, w, h, 16, 14, 2, eye);
            FillRect(p, w, h, 8, 14, 9, 15, pupil);
            FillRect(p, w, h, 16, 14, 17, 15, pupil);

            // Boca.
            FillRect(p, w, h, 8, 8, 15, 9, pupil);
            FillRect(p, w, h, 9, 7, 10, 8, pupil);
            FillRect(p, w, h, 13, 7, 14, 8, pupil);

            return p;
        }

        private static Color32[] DrawBoss()
        {
            const int w = 48;
            const int h = 48;

            Color32[] p = new Color32[w * h];
            Color outline = Rgb(60, 8, 24);
            Color body = Rgb(150, 26, 56);
            Color shade = Rgb(110, 16, 40);
            Color belly = Rgb(205, 70, 80);
            Color eye = Rgb(255, 250, 240);
            Color pupil = Rgb(40, 4, 12);
            Color horn = Rgb(235, 215, 170);

            FillEllipse(p, w, h, 24, 22, 19, 17, outline);
            FillEllipse(p, w, h, 24, 22, 17, 15, body);
            FillEllipse(p, w, h, 24, 18, 10, 8, belly);
            FillEllipse(p, w, h, 24, 34, 10, 6, shade);

            // Cuernos.
            FillTriangle(p, w, h, 5, 36, 13, 46, 14, 32, outline);
            FillTriangle(p, w, h, 34, 32, 35, 46, 43, 36, outline);
            FillTriangle(p, w, h, 7, 37, 13, 44, 14, 34, horn);
            FillTriangle(p, w, h, 34, 34, 35, 44, 41, 37, horn);

            // Ojos.
            FillCircle(p, w, h, 16, 28, 4, eye);
            FillCircle(p, w, h, 32, 28, 4, eye);
            FillCircle(p, w, h, 16, 28, 2, pupil);
            FillCircle(p, w, h, 32, 28, 2, pupil);

            // Boca y colmillos.
            FillRect(p, w, h, 14, 13, 34, 15, pupil);
            FillTriangle(p, w, h, 16, 15, 19, 15, 17, 10, eye);
            FillTriangle(p, w, h, 23, 15, 26, 15, 24, 10, eye);
            FillTriangle(p, w, h, 29, 15, 32, 15, 30, 10, eye);

            return p;
        }

        private static Color32[] DrawTear()
        {
            const int w = 16;
            const int h = 16;

            Color32[] p = new Color32[w * h];
            FillCircle(p, w, h, 8, 8, 7, Rgb(22, 74, 150));
            FillCircle(p, w, h, 8, 8, 6, Rgb(80, 180, 255));
            FillCircle(p, w, h, 6, 10, 2, Rgb(200, 240, 255));
            Plot(p, w, h, 6, 11, Color.white);

            return p;
        }

        private static Color32[] DrawBomb()
        {
            const int w = 16;
            const int h = 16;

            Color32[] p = new Color32[w * h];
            FillCircle(p, w, h, 7, 6, 6, Rgb(20, 20, 26));
            FillCircle(p, w, h, 7, 6, 5, Rgb(58, 58, 70));
            FillCircle(p, w, h, 5, 8, 2, Rgb(110, 110, 125));

            // Mecha.
            for (int i = 0; i < 6; i++)
                Plot(p, w, h, 10 + i / 2, 10 + i, Rgb(160, 110, 50));

            FillCircle(p, w, h, 13, 15, 2, Rgb(255, 220, 70));
            Plot(p, w, h, 13, 15, Color.white);

            return p;
        }

        private static Color32[] DrawCoin()
        {
            const int w = 16;
            const int h = 16;

            Color32[] p = new Color32[w * h];
            FillCircle(p, w, h, 8, 8, 7, Rgb(150, 100, 0));
            FillCircle(p, w, h, 8, 8, 6, Rgb(255, 205, 40));
            FillCircle(p, w, h, 8, 8, 4, Rgb(255, 230, 110));
            FillRect(p, w, h, 7, 5, 8, 11, Rgb(200, 145, 0));
            FillCircle(p, w, h, 5, 11, 1, Rgb(255, 250, 200));

            return p;
        }

        private static Color32[] DrawHeart(bool half, bool empty)
        {
            const int w = 24;
            const int h = 24;

            Color32[] p = new Color32[w * h];
            Color outline = Rgb(120, 8, 34);
            Color fill = empty ? Rgb(70, 58, 68) : Rgb(232, 36, 70);
            Color inner = empty ? Rgb(54, 44, 54) : Rgb(255, 92, 112);

            // Forma exterior.
            FillCircle(p, w, h, 7, 15, 7, outline);
            FillCircle(p, w, h, 17, 15, 7, outline);
            FillTriangle(p, w, h, 0, 15, 24, 15, 12, 1, outline);

            // Relleno.
            FillCircle(p, w, h, 7, 15, 6, fill);
            FillCircle(p, w, h, 17, 15, 6, fill);
            FillTriangle(p, w, h, 2, 15, 22, 15, 12, 3, fill);

            // Brillo.
            if (!empty)
            {
                FillCircle(p, w, h, 6, 18, 2, inner);
                Plot(p, w, h, 6, 19, Color.white);
            }

            // Mitad derecha vacía.
            if (half)
            {
                for (int y = 0; y < h; y++)
                {
                    for (int x = 12; x < w; x++)
                    {
                        int index = y * w + x;
                        if (p[index].a == 0)
                            continue;

                        Color current = p[index];
                        if (current.r < 100 && current.g < 20 && current.b < 50)
                            continue; // conserva el contorno oscuro rojizo

                        p[index] = Rgb(70, 58, 68);
                    }
                }
            }

            return p;
        }

        private static Color32[] DrawKey()
        {
            const int w = 24;
            const int h = 24;

            Color32[] p = new Color32[w * h];
            Color outline = Rgb(140, 95, 0);
            Color gold = Rgb(255, 210, 60);

            FillCircle(p, w, h, 12, 16, 7, outline);
            FillCircle(p, w, h, 12, 16, 5, gold);
            FillCircle(p, w, h, 12, 16, 2, new Color(0f, 0f, 0f, 0f));

            FillRect(p, w, h, 9, 2, 15, 16, outline);
            FillRect(p, w, h, 10, 3, 14, 15, gold);
            FillRect(p, w, h, 14, 3, 19, 6, outline);
            FillRect(p, w, h, 15, 4, 18, 5, gold);
            FillRect(p, w, h, 14, 8, 18, 11, outline);
            FillRect(p, w, h, 15, 9, 17, 10, gold);

            return p;
        }

        private static Color32[] DrawDoor()
        {
            const int w = 48;
            const int h = 48;

            Color32[] p = new Color32[w * h];
            Color outline = Rgb(42, 24, 14);
            Color wood = Rgb(118, 70, 34);
            Color panel = Rgb(88, 50, 24);
            Color light = Rgb(158, 98, 48);
            Color metal = Rgb(70, 74, 86);
            Color metalLight = Rgb(115, 120, 136);
            Color handle = Rgb(255, 205, 70);

            FillRect(p, w, h, 0, 0, w - 1, h - 1, outline);
            FillRect(p, w, h, 2, 2, w - 3, h - 3, wood);

            // Paneles verticales.
            FillRect(p, w, h, 7, 14, 22, 34, panel);
            FillRect(p, w, h, 8, 15, 21, 33, light);
            FillRect(p, w, h, 9, 17, 20, 31, wood);

            FillRect(p, w, h, 26, 14, 41, 34, panel);
            FillRect(p, w, h, 27, 15, 40, 33, light);
            FillRect(p, w, h, 28, 17, 39, 31, wood);

            // Bandas metálicas.
            FillRect(p, w, h, 2, 8, w - 3, 11, metal);
            FillRect(p, w, h, 2, 37, w - 3, 40, metal);
            FillRect(p, w, h, 2, 10, w - 3, 11, metalLight);

            for (int x = 8; x <= 40; x += 8)
            {
                FillCircle(p, w, h, x, 9, 1, metalLight);
                FillCircle(p, w, h, x, 39, 1, metalLight);
            }

            // Marco interior.
            FillRect(p, w, h, 0, 0, w - 1, 1, Rgb(25, 16, 10));
            FillRect(p, w, h, 0, h - 2, w - 1, h - 1, Rgb(25, 16, 10));
            FillRect(p, w, h, 0, 0, 1, h - 1, Rgb(25, 16, 10));
            FillRect(p, w, h, w - 2, 0, w - 1, h - 1, Rgb(25, 16, 10));

            // Tiradores.
            FillCircle(p, w, h, 23, 24, 3, outline);
            FillCircle(p, w, h, 23, 24, 2, handle);
            FillCircle(p, w, h, 25, 24, 3, outline);
            FillCircle(p, w, h, 25, 24, 2, handle);

            return p;
        }

        private static Color32[] DrawFloorTile()
        {
            const int w = 32;
            const int h = 32;

            Color32[] p = new Color32[w * h];
            Color baseColor = Rgb(27, 31, 45);
            Color border = Rgb(37, 43, 60);
            Color spot = Rgb(38, 44, 62);

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    bool edge = x == 0 || y == 0 || x == w - 1 || y == h - 1;
                    p[y * w + x] = edge ? border : baseColor;
                }
            }

            // Ruido determinista para que la loseta no sea totalmente plana.
            int seed = 17;
            for (int i = 0; i < 14; i++)
            {
                seed = (seed * 1103515245 + 12345) & 0x7fffffff;
                int x = 3 + seed % (w - 6);
                seed = (seed * 1103515245 + 12345) & 0x7fffffff;
                int y = 3 + seed % (h - 6);
                Plot(p, w, h, x, y, spot);
            }

            FillRect(p, w, h, 2, 2, 4, 2, Rgb(32, 37, 52));
            FillRect(p, w, h, 2, 2, 2, 4, Rgb(32, 37, 52));

            return p;
        }

        private static Color32[] DrawWallTile()
        {
            const int w = 32;
            const int h = 16;

            Color32[] p = new Color32[w * h];
            Color baseColor = Rgb(67, 72, 90);
            Color light = Rgb(86, 92, 112);
            Color mortar = Rgb(38, 40, 52);

            FillRect(p, w, h, 0, 0, w - 1, h - 1, baseColor);
            FillRect(p, w, h, 0, 0, w - 1, 1, mortar);
            FillRect(p, w, h, 0, h - 2, w - 1, h - 1, light);

            FillRect(p, w, h, 0, 0, 1, h - 1, mortar);
            FillRect(p, w, h, 16, 0, 17, h - 1, mortar);

            FillRect(p, w, h, 2, 2, 15, 3, light);
            FillRect(p, w, h, 18, 2, 29, 3, light);
            FillRect(p, w, h, 2, 8, 6, 9, Rgb(78, 84, 102));
            FillRect(p, w, h, 21, 9, 26, 10, Rgb(58, 62, 78));

            return p;
        }

        private static Color32[] DrawBat()
        {
            const int w = 32;
            const int h = 8;

            Color32[] p = new Color32[w * h];
            Color outline = Rgb(65, 38, 16);
            Color wood = Rgb(150, 95, 45);
            Color light = Rgb(190, 130, 65);
            Color grip = Rgb(50, 30, 18);

            FillRect(p, w, h, 0, 1, w - 1, 6, outline);
            FillRect(p, w, h, 1, 2, w - 2, 5, wood);
            FillRect(p, w, h, 0, 2, 8, 5, grip);
            FillRect(p, w, h, 9, 4, w - 3, 5, light);
            FillCircle(p, w, h, 30, 3, 3, outline);
            FillCircle(p, w, h, 30, 3, 2, light);

            return p;
        }

        private static Color32[] DrawPedestal()
        {
            const int w = 24;
            const int h = 24;

            Color32[] p = new Color32[w * h];
            Color outline = Rgb(42, 44, 54);
            Color stone = Rgb(112, 118, 136);
            Color light = Rgb(148, 154, 174);
            Color dark = Rgb(82, 86, 102);

            FillEllipse(p, w, h, 12, 4, 10, 3, outline);
            FillEllipse(p, w, h, 12, 4, 9, 2, dark);

            FillRect(p, w, h, 3, 3, 20, 5, outline);
            FillRect(p, w, h, 4, 4, 19, 5, stone);
            FillRect(p, w, h, 8, 5, 15, 15, outline);
            FillRect(p, w, h, 9, 6, 14, 15, dark);
            FillRect(p, w, h, 10, 6, 12, 15, light);

            FillRect(p, w, h, 3, 14, 20, 18, outline);
            FillRect(p, w, h, 4, 15, 19, 17, stone);
            FillRect(p, w, h, 5, 17, 18, 18, light);
            FillEllipse(p, w, h, 12, 18, 8, 2, light);

            return p;
        }

        private static Color32[] DrawSyringe()
        {
            const int w = 24;
            const int h = 24;

            Color32[] p = new Color32[w * h];
            Color outline = Rgb(40, 60, 55);
            Color glass = Rgb(225, 240, 238);
            Color liquid = Rgb(70, 220, 130);
            Color metal = Rgb(165, 175, 185);

            FillRect(p, w, h, 4, 8, 20, 16, outline);
            FillRect(p, w, h, 5, 9, 19, 15, glass);
            FillRect(p, w, h, 7, 10, 15, 14, liquid);
            FillRect(p, w, h, 2, 9, 4, 15, metal);
            FillRect(p, w, h, 0, 11, 2, 13, metal);
            FillRect(p, w, h, 20, 11, 23, 13, metal);
            FillRect(p, w, h, 17, 10, 19, 14, metal);
            FillRect(p, w, h, 8, 9, 9, 15, Rgb(255, 255, 255));

            return p;
        }

        private static Color32[] DrawWeight()
        {
            const int w = 24;
            const int h = 24;

            Color32[] p = new Color32[w * h];
            Color outline = Rgb(40, 42, 50);
            Color metal = Rgb(120, 126, 142);
            Color light = Rgb(165, 172, 190);

            FillRect(p, w, h, 7, 10, 16, 14, outline);
            FillRect(p, w, h, 8, 11, 15, 13, metal);

            FillRect(p, w, h, 3, 6, 8, 18, outline);
            FillRect(p, w, h, 4, 7, 7, 17, metal);
            FillRect(p, w, h, 5, 8, 6, 16, light);

            FillRect(p, w, h, 15, 6, 20, 18, outline);
            FillRect(p, w, h, 16, 7, 19, 17, metal);
            FillRect(p, w, h, 17, 8, 18, 16, light);

            return p;
        }

        private static Color32[] DrawCoffee()
        {
            const int w = 24;
            const int h = 24;

            Color32[] p = new Color32[w * h];
            Color outline = Rgb(60, 34, 20);
            Color cup = Rgb(210, 160, 110);
            Color coffee = Rgb(90, 48, 24);
            Color steam = Rgb(220, 230, 235);

            FillCircle(p, w, h, 18, 11, 5, outline);
            FillCircle(p, w, h, 18, 11, 3, new Color(0f, 0f, 0f, 0f));
            FillCircle(p, w, h, 18, 11, 2, cup);

            FillRect(p, w, h, 5, 4, 18, 15, outline);
            FillRect(p, w, h, 6, 5, 17, 14, cup);
            FillRect(p, w, h, 6, 12, 17, 15, outline);
            FillRect(p, w, h, 7, 12, 16, 14, coffee);

            FillRect(p, w, h, 3, 3, 20, 5, outline);
            FillRect(p, w, h, 4, 4, 19, 4, Rgb(175, 125, 80));

            FillRect(p, w, h, 9, 17, 9, 20, steam);
            FillRect(p, w, h, 13, 17, 13, 21, steam);
            FillRect(p, w, h, 11, 18, 11, 22, steam);

            return p;
        }

        private static Color32[] DrawGlasses()
        {
            const int w = 24;
            const int h = 24;

            Color32[] p = new Color32[w * h];
            Color frame = Rgb(35, 42, 55);
            Color lens = Rgb(120, 190, 255);
            Color shine = Rgb(230, 245, 255);

            FillCircle(p, w, h, 7, 12, 6, frame);
            FillCircle(p, w, h, 7, 12, 5, lens);
            FillCircle(p, w, h, 17, 12, 6, frame);
            FillCircle(p, w, h, 17, 12, 5, lens);

            FillRect(p, w, h, 11, 13, 13, 15, frame);
            FillRect(p, w, h, 1, 12, 3, 14, frame);
            FillRect(p, w, h, 21, 12, 23, 14, frame);

            FillRect(p, w, h, 5, 14, 6, 16, shine);
            FillRect(p, w, h, 15, 14, 16, 16, shine);

            return p;
        }

        private static Color32[] DrawFeather()
        {
            const int w = 24;
            const int h = 24;

            Color32[] p = new Color32[w * h];
            Color outline = Rgb(75, 105, 130);
            Color feather = Rgb(185, 225, 250);
            Color light = Rgb(240, 252, 255);
            Color shaft = Rgb(110, 150, 180);

            FillTriangle(p, w, h, 3, 3, 21, 19, 9, 22, outline);
            FillTriangle(p, w, h, 4, 4, 20, 18, 10, 21, feather);
            FillTriangle(p, w, h, 6, 5, 18, 17, 12, 19, light);

            for (int i = 0; i < 12; i++)
                Plot(p, w, h, 4 + i, 4 + i, shaft);

            FillRect(p, w, h, 2, 2, 4, 4, outline);
            FillRect(p, w, h, 3, 3, 4, 4, light);

            return p;
        }

        private static Color32[] DrawExplosion()
        {
            const int w = 32;
            const int h = 32;

            Color32[] p = new Color32[w * h];
            FillCircle(p, w, h, 16, 16, 15, Rgb(255, 100, 20, 220));
            FillCircle(p, w, h, 16, 16, 11, Rgb(255, 175, 30));
            FillCircle(p, w, h, 16, 16, 7, Rgb(255, 235, 120));
            FillCircle(p, w, h, 16, 16, 4, Rgb(255, 255, 235));

            for (int i = 0; i < 8; i++)
            {
                float angle = i * Mathf.PI * 2f / 8f;
                int x = 16 + Mathf.RoundToInt(Mathf.Cos(angle) * 13f);
                int y = 16 + Mathf.RoundToInt(Mathf.Sin(angle) * 13f);
                FillCircle(p, w, h, x, y, 2, Rgb(255, 140, 30, 210));
            }

            return p;
        }

        private static Color32[] DrawMinimapBoss()
        {
            const int w = 16;
            const int h = 16;

            Color32[] p = new Color32[w * h];
            FillCircle(p, w, h, 8, 8, 7, Rgb(90, 10, 20));
            FillCircle(p, w, h, 8, 8, 6, Rgb(190, 40, 50));
            FillRect(p, w, h, 4, 8, 6, 10, Rgb(30, 10, 14));
            FillRect(p, w, h, 9, 8, 11, 10, Rgb(30, 10, 14));
            FillRect(p, w, h, 5, 4, 10, 5, Rgb(30, 10, 14));
            FillRect(p, w, h, 7, 2, 8, 4, Rgb(30, 10, 14));

            return p;
        }

        private static Color32[] DrawMinimapTreasure()
        {
            const int w = 16;
            const int h = 16;

            Color32[] p = new Color32[w * h];
            FillRect(p, w, h, 2, 4, 13, 12, Rgb(140, 95, 0));
            FillRect(p, w, h, 3, 5, 12, 11, Rgb(255, 205, 55));
            FillRect(p, w, h, 2, 10, 13, 13, Rgb(255, 225, 110));
            FillRect(p, w, h, 7, 6, 9, 9, Rgb(120, 80, 0));
            FillRect(p, w, h, 7, 8, 8, 8, Rgb(255, 240, 180));

            return p;
        }

        private static Color32[] DrawMinimapStart()
        {
            const int w = 16;
            const int h = 16;

            Color32[] p = new Color32[w * h];
            FillCircle(p, w, h, 8, 8, 7, Rgb(110, 72, 12));
            FillCircle(p, w, h, 8, 8, 6, Rgb(255, 214, 64));
            FillTriangle(p, w, h, 12, 6, 16, 8, 12, 10, Rgb(255, 140, 40));
            FillRect(p, w, h, 8, 9, 10, 11, Rgb(30, 25, 20));

            return p;
        }
    }
}
#endif
