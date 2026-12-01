#if UNITY_EDITOR
using UnityEngine;

namespace DuckOrDie.EditorTools
{
    /// <summary>
    /// Pequeño lienzo de píxeles con coordenadas Y hacia arriba y origen en la
    /// esquina inferior izquierda, igual que las texturas de Unity.
    /// </summary>
    internal sealed class PixelCanvas
    {
        public readonly int Width;
        public readonly int Height;
        private readonly Color32[] _pixels;

        public PixelCanvas(int width, int height)
        {
            Width = Mathf.Max(1, width);
            Height = Mathf.Max(1, height);
            _pixels = new Color32[Width * Height];
            Clear(new Color32(0, 0, 0, 0));
        }

        public Color32[] Pixels => _pixels;

        public void Clear(Color32 color)
        {
            for (int i = 0; i < _pixels.Length; i++)
                _pixels[i] = color;
        }

        public bool InBounds(int x, int y) => x >= 0 && y >= 0 && x < Width && y < Height;

        public void Set(int x, int y, Color32 color)
        {
            if (InBounds(x, y))
                _pixels[y * Width + x] = color;
        }

        public Color32 Get(int x, int y)
        {
            return InBounds(x, y) ? _pixels[y * Width + x] : new Color32(0, 0, 0, 0);
        }

        /// <summary>Mezcla el color sobre el píxel existente usando el alfa de ambos.</summary>
        public void Blend(int x, int y, Color32 color)
        {
            if (!InBounds(x, y) || color.a == 0)
                return;

            int index = y * Width + x;
            Color32 dst = _pixels[index];

            if (color.a == 255 || dst.a == 0)
            {
                _pixels[index] = color;
                return;
            }

            float sa = color.a / 255f;
            float da = dst.a / 255f;
            float outA = sa + da * (1f - sa);
            if (outA <= 0.0001f)
            {
                _pixels[index] = new Color32(0, 0, 0, 0);
                return;
            }

            float inv = 1f / outA;
            _pixels[index] = new Color32(
                (byte)Mathf.Clamp(Mathf.RoundToInt((color.r * sa + dst.r * da * (1f - sa)) * inv), 0, 255),
                (byte)Mathf.Clamp(Mathf.RoundToInt((color.g * sa + dst.g * da * (1f - sa)) * inv), 0, 255),
                (byte)Mathf.Clamp(Mathf.RoundToInt((color.b * sa + dst.b * da * (1f - sa)) * inv), 0, 255),
                (byte)Mathf.Clamp(Mathf.RoundToInt(outA * 255f), 0, 255));
        }

        public void Rect(int x0, int y0, int x1, int y1, Color32 color)
        {
            int minX = Mathf.Min(x0, x1);
            int maxX = Mathf.Max(x0, x1);
            int minY = Mathf.Min(y0, y1);
            int maxY = Mathf.Max(y0, y1);

            for (int y = minY; y <= maxY; y++)
                for (int x = minX; x <= maxX; x++)
                    Set(x, y, color);
        }

        public void RectBlend(int x0, int y0, int x1, int y1, Color32 color)
        {
            int minX = Mathf.Min(x0, x1);
            int maxX = Mathf.Max(x0, x1);
            int minY = Mathf.Min(y0, y1);
            int maxY = Mathf.Max(y0, y1);

            for (int y = minY; y <= maxY; y++)
                for (int x = minX; x <= maxX; x++)
                    Blend(x, y, color);
        }

        /// <summary>Elipse rellena. Los radios se miden en píxeles.</summary>
        public void Ellipse(float cx, float cy, float rx, float ry, Color32 color)
        {
            if (rx <= 0f || ry <= 0f)
                return;

            int x0 = Mathf.FloorToInt(cx - rx);
            int x1 = Mathf.CeilToInt(cx + rx);
            int y0 = Mathf.FloorToInt(cy - ry);
            int y1 = Mathf.CeilToInt(cy + ry);

            float invRx = 1f / rx;
            float invRy = 1f / ry;

            for (int y = y0; y <= y1; y++)
            {
                float py = (y + 0.5f - cy) * invRy;
                float py2 = py * py;
                if (py2 > 1f)
                    continue;

                for (int x = x0; x <= x1; x++)
                {
                    float px = (x + 0.5f - cx) * invRx;
                    if (px * px + py2 <= 1f)
                        Set(x, y, color);
                }
            }
        }

        public void EllipseBlend(float cx, float cy, float rx, float ry, Color32 color)
        {
            if (rx <= 0f || ry <= 0f)
                return;

            int x0 = Mathf.FloorToInt(cx - rx);
            int x1 = Mathf.CeilToInt(cx + rx);
            int y0 = Mathf.FloorToInt(cy - ry);
            int y1 = Mathf.CeilToInt(cy + ry);

            float invRx = 1f / rx;
            float invRy = 1f / ry;

            for (int y = y0; y <= y1; y++)
            {
                float py = (y + 0.5f - cy) * invRy;
                float py2 = py * py;
                if (py2 > 1f)
                    continue;

                for (int x = x0; x <= x1; x++)
                {
                    float px = (x + 0.5f - cx) * invRx;
                    if (px * px + py2 <= 1f)
                        Blend(x, y, color);
                }
            }
        }

        public void Circle(float cx, float cy, float radius, Color32 color)
        {
            Ellipse(cx, cy, radius, radius, color);
        }

        public void Triangle(Vector2 a, Vector2 b, Vector2 c, Color32 color)
        {
            int minX = Mathf.FloorToInt(Mathf.Min(a.x, Mathf.Min(b.x, c.x)));
            int maxX = Mathf.CeilToInt(Mathf.Max(a.x, Mathf.Max(b.x, c.x)));
            int minY = Mathf.FloorToInt(Mathf.Min(a.y, Mathf.Min(b.y, c.y)));
            int maxY = Mathf.CeilToInt(Mathf.Max(a.y, Mathf.Max(b.y, c.y)));

            for (int y = minY; y <= maxY; y++)
            {
                for (int x = minX; x <= maxX; x++)
                {
                    if (InsideTriangle(x + 0.5f, y + 0.5f, a, b, c))
                        Set(x, y, color);
                }
            }
        }

        public void Polygon(Vector2[] points, Color32 color)
        {
            if (points == null || points.Length < 3)
                return;

            float minXf = points[0].x;
            float maxXf = points[0].x;
            float minYf = points[0].y;
            float maxYf = points[0].y;

            for (int i = 1; i < points.Length; i++)
            {
                minXf = Mathf.Min(minXf, points[i].x);
                maxXf = Mathf.Max(maxXf, points[i].x);
                minYf = Mathf.Min(minYf, points[i].y);
                maxYf = Mathf.Max(maxYf, points[i].y);
            }

            int minX = Mathf.FloorToInt(minXf);
            int maxX = Mathf.CeilToInt(maxXf);
            int minY = Mathf.FloorToInt(minYf);
            int maxY = Mathf.CeilToInt(maxYf);

            for (int y = minY; y <= maxY; y++)
            {
                for (int x = minX; x <= maxX; x++)
                {
                    if (InsidePolygon(x + 0.5f, y + 0.5f, points))
                        Set(x, y, color);
                }
            }
        }

        /// <summary>Línea gruesa con extremos redondeados.</summary>
        public void Line(Vector2 a, Vector2 b, float thickness, Color32 color)
        {
            float radius = Mathf.Max(0.5f, thickness * 0.5f);
            int minX = Mathf.FloorToInt(Mathf.Min(a.x, b.x) - radius);
            int maxX = Mathf.CeilToInt(Mathf.Max(a.x, b.x) + radius);
            int minY = Mathf.FloorToInt(Mathf.Min(a.y, b.y) - radius);
            int maxY = Mathf.CeilToInt(Mathf.Max(a.y, b.y) + radius);

            Vector2 ab = b - a;
            float lengthSq = ab.sqrMagnitude;

            for (int y = minY; y <= maxY; y++)
            {
                for (int x = minX; x <= maxX; x++)
                {
                    Vector2 p = new Vector2(x + 0.5f, y + 0.5f);
                    float t = lengthSq > 0.0001f ? Mathf.Clamp01(Vector2.Dot(p - a, ab) / lengthSq) : 0f;
                    Vector2 closest = a + ab * t;
                    if ((p - closest).sqrMagnitude <= radius * radius)
                        Set(x, y, color);
                }
            }
        }

        /// <summary>Tramado de tablero para dar textura sin degradados.</summary>
        public void DitherEllipse(float cx, float cy, float rx, float ry, Color32 color, int step = 2, int offset = 0)
        {
            int x0 = Mathf.FloorToInt(cx - rx);
            int x1 = Mathf.CeilToInt(cx + rx);
            int y0 = Mathf.FloorToInt(cy - ry);
            int y1 = Mathf.CeilToInt(cy + ry);

            float invRx = 1f / rx;
            float invRy = 1f / ry;

            for (int y = y0; y <= y1; y++)
            {
                float py = (y + 0.5f - cy) * invRy;
                for (int x = x0; x <= x1; x++)
                {
                    float px = (x + 0.5f - cx) * invRx;
                    if (px * px + py * py > 1f)
                        continue;

                    if (Mathf.Abs(x + y - offset) % step == 0)
                        Set(x, y, color);
                }
            }
        }

        /// <summary>Copia el lienzo en otra hoja, con desplazamiento en píxeles.</summary>
        public void CopyTo(PixelCanvas target, int targetX, int targetY)
        {
            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    Color32 color = _pixels[y * Width + x];
                    if (color.a != 0)
                        target.Set(targetX + x, targetY + y, color);
                }
            }
        }

        /// <summary>Elipse recortada por una silueta (para sombras y luces internas).</summary>
        public void EllipseClipped(float cx, float cy, float rx, float ry, Color32 color, Silhouette clip)
        {
            if (rx <= 0f || ry <= 0f)
                return;

            int x0 = Mathf.FloorToInt(cx - rx);
            int x1 = Mathf.CeilToInt(cx + rx);
            int y0 = Mathf.FloorToInt(cy - ry);
            int y1 = Mathf.CeilToInt(cy + ry);

            float invRx = 1f / rx;
            float invRy = 1f / ry;

            for (int y = y0; y <= y1; y++)
            {
                float py = (y + 0.5f - cy) * invRy;
                float py2 = py * py;
                if (py2 > 1f)
                    continue;

                for (int x = x0; x <= x1; x++)
                {
                    float px = (x + 0.5f - cx) * invRx;
                    if (px * px + py2 <= 1f && clip.Contains(x, y))
                        Set(x, y, color);
                }
            }
        }

        private static bool InsideTriangle(float px, float py, Vector2 a, Vector2 b, Vector2 c)
        {
            float d1 = Edge(px, py, a, b);
            float d2 = Edge(px, py, b, c);
            float d3 = Edge(px, py, c, a);

            bool hasNegative = d1 < 0f || d2 < 0f || d3 < 0f;
            bool hasPositive = d1 > 0f || d2 > 0f || d3 > 0f;

            return !(hasNegative && hasPositive);
        }

        private static bool InsidePolygon(float px, float py, Vector2[] points)
        {
            bool inside = false;
            int count = points.Length;

            for (int i = 0, j = count - 1; i < count; j = i++)
            {
                Vector2 pi = points[i];
                Vector2 pj = points[j];

                bool intersects = (pi.y > py) != (pj.y > py) &&
                                  px < (pj.x - pi.x) * (py - pi.y) / (pj.y - pi.y) + pi.x;

                if (intersects)
                    inside = !inside;
            }

            return inside;
        }

        private static float Edge(float px, float py, Vector2 a, Vector2 b)
        {
            return (px - a.x) * (b.y - a.y) - (py - a.y) * (b.x - a.x);
        }
    }

    /// <summary>Máscara booleana para construir siluetas compuestas sin costuras internas.</summary>
    internal sealed class Silhouette
    {
        public readonly int Width;
        public readonly int Height;
        private readonly bool[] _bits;

        public int MinX { get; private set; }
        public int MinY { get; private set; }
        public int MaxX { get; private set; }
        public int MaxY { get; private set; }

        public Silhouette(int width, int height)
        {
            Width = width;
            Height = height;
            _bits = new bool[width * height];
            MinX = width;
            MinY = height;
            MaxX = -1;
            MaxY = -1;
        }

        public bool Contains(int x, int y)
        {
            return x >= 0 && y >= 0 && x < Width && y < Height && _bits[y * Width + x];
        }

        private void Add(int x, int y)
        {
            if (x < 0 || y < 0 || x >= Width || y >= Height)
                return;

            int index = y * Width + x;
            if (_bits[index])
                return;

            _bits[index] = true;
            MinX = Mathf.Min(MinX, x);
            MinY = Mathf.Min(MinY, y);
            MaxX = Mathf.Max(MaxX, x);
            MaxY = Mathf.Max(MaxY, y);
        }

        public void AddEllipse(float cx, float cy, float rx, float ry)
        {
            if (rx <= 0f || ry <= 0f)
                return;

            int x0 = Mathf.FloorToInt(cx - rx);
            int x1 = Mathf.CeilToInt(cx + rx);
            int y0 = Mathf.FloorToInt(cy - ry);
            int y1 = Mathf.CeilToInt(cy + ry);

            float invRx = 1f / rx;
            float invRy = 1f / ry;

            for (int y = y0; y <= y1; y++)
            {
                float py = (y + 0.5f - cy) * invRy;
                float py2 = py * py;
                if (py2 > 1f)
                    continue;

                for (int x = x0; x <= x1; x++)
                {
                    float px = (x + 0.5f - cx) * invRx;
                    if (px * px + py2 <= 1f)
                        Add(x, y);
                }
            }
        }

        public void AddCircle(float cx, float cy, float radius)
        {
            AddEllipse(cx, cy, radius, radius);
        }

        public void AddRect(int x0, int y0, int x1, int y1)
        {
            for (int y = Mathf.Min(y0, y1); y <= Mathf.Max(y0, y1); y++)
                for (int x = Mathf.Min(x0, x1); x <= Mathf.Max(x0, x1); x++)
                    Add(x, y);
        }

        public void AddPolygon(Vector2[] points)
        {
            if (points == null || points.Length < 3)
                return;

            float minXf = points[0].x;
            float maxXf = points[0].x;
            float minYf = points[0].y;
            float maxYf = points[0].y;

            for (int i = 1; i < points.Length; i++)
            {
                minXf = Mathf.Min(minXf, points[i].x);
                maxXf = Mathf.Max(maxXf, points[i].x);
                minYf = Mathf.Min(minYf, points[i].y);
                maxYf = Mathf.Max(maxYf, points[i].y);
            }

            int minX = Mathf.FloorToInt(minXf);
            int maxX = Mathf.CeilToInt(maxXf);
            int minY = Mathf.FloorToInt(minYf);
            int maxY = Mathf.CeilToInt(maxYf);

            for (int y = minY; y <= maxY; y++)
            {
                for (int x = minX; x <= maxX; x++)
                {
                    if (InsidePolygon(x + 0.5f, y + 0.5f, points))
                        Add(x, y);
                }
            }
        }

        public void AddTriangle(Vector2 a, Vector2 b, Vector2 c)
        {
            AddPolygon(new[] { a, b, c });
        }

        /// <summary>Copia la silueta desplazada, útil para patas y brazos.</summary>
        public void AddOffsetCopy(Silhouette source, int dx, int dy)
        {
            if (source == null)
                return;

            for (int y = 0; y < source.Height; y++)
            {
                for (int x = 0; x < source.Width; x++)
                {
                    if (source.Contains(x, y))
                        Add(x + dx, y + dy);
                }
            }
        }

        public Silhouette Dilated(int radius)
        {
            Silhouette result = new Silhouette(Width, Height);

            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    if (!Contains(x, y))
                        continue;

                    for (int oy = -radius; oy <= radius; oy++)
                        for (int ox = -radius; ox <= radius; ox++)
                            result.Add(x + ox, y + oy);
                }
            }

            return result;
        }

        private static bool InsidePolygon(float px, float py, Vector2[] points)
        {
            bool inside = false;
            int count = points.Length;

            for (int i = 0, j = count - 1; i < count; j = i++)
            {
                Vector2 pi = points[i];
                Vector2 pj = points[j];

                bool intersects = (pi.y > py) != (pj.y > py) &&
                                  px < (pj.x - pi.x) * (py - pi.y) / (pj.y - pi.y) + pi.x;

                if (intersects)
                    inside = !inside;
            }

            return inside;
        }
    }

    /// <summary>Paleta y utilidades de color compartidas por todo el arte.</summary>
    internal static class Pal
    {
        public static Color32 C(int r, int g, int b, int a = 255)
        {
            return new Color32((byte)r, (byte)g, (byte)b, (byte)a);
        }

        public static Color32 Darken(Color32 color, float amount)
        {
            float t = Mathf.Clamp01(1f - amount);
            return new Color32(
                (byte)Mathf.RoundToInt(color.r * t),
                (byte)Mathf.RoundToInt(color.g * t),
                (byte)Mathf.RoundToInt(color.b * t),
                color.a);
        }

        public static Color32 Lighten(Color32 color, float amount)
        {
            return Lerp(color, C(255, 255, 255, color.a), Mathf.Clamp01(amount));
        }

        public static Color32 Lerp(Color32 a, Color32 b, float t)
        {
            t = Mathf.Clamp01(t);
            return new Color32(
                (byte)Mathf.RoundToInt(Mathf.Lerp(a.r, b.r, t)),
                (byte)Mathf.RoundToInt(Mathf.Lerp(a.g, b.g, t)),
                (byte)Mathf.RoundToInt(Mathf.Lerp(a.b, b.b, t)),
                (byte)Mathf.RoundToInt(Mathf.Lerp(a.a, b.a, t)));
        }

        public static Color32 Alpha(Color32 color, int alpha)
        {
            return new Color32(color.r, color.g, color.b, (byte)Mathf.Clamp(alpha, 0, 255));
        }

        /// <summary>Paleta estándar de un material orgánico: contorno, base, sombra y luz.</summary>
        public struct Skin
        {
            public Color32 Outline;
            public Color32 Body;
            public Color32 Shade;
            public Color32 Light;

            public Skin(Color32 outline, Color32 body, Color32 shade, Color32 light)
            {
                Outline = outline;
                Body = body;
                Shade = shade;
                Light = light;
            }

            public static Skin FromBody(Color32 outline, Color32 body)
            {
                return new Skin(outline, body, Darken(body, 0.24f), Lighten(body, 0.32f));
            }
        }
    }

    /// <summary>Piezas de dibujo reutilizables (cuerpos, ojos, bocas, alas...).</summary>
    internal static class PixelArt
    {
        /// <summary>
        /// Pinta una silueta compuesta: contorno dilatado, relleno, sombra
        /// inferior y luz superior izquierda. Evita las costuras que aparecen
        /// al superponer elipses con contorno.
        /// </summary>
        public static void PaintSilhouette(
            PixelCanvas canvas,
            Silhouette shape,
            Pal.Skin skin,
            int outlineWidth = 2,
            bool shade = true,
            bool highlight = true)
        {
            Silhouette outline = shape.Dilated(outlineWidth);

            for (int y = 0; y < canvas.Height; y++)
            {
                for (int x = 0; x < canvas.Width; x++)
                {
                    if (outline.Contains(x, y) && !shape.Contains(x, y))
                        canvas.Set(x, y, skin.Outline);
                }
            }

            for (int y = 0; y < canvas.Height; y++)
            {
                for (int x = 0; x < canvas.Width; x++)
                {
                    if (shape.Contains(x, y))
                        canvas.Set(x, y, skin.Body);
                }
            }

            if (!shade && !highlight)
                return;

            float cx = (shape.MinX + shape.MaxX) * 0.5f;
            float cy = (shape.MinY + shape.MaxY) * 0.5f;
            float rx = Mathf.Max(1f, (shape.MaxX - shape.MinX) * 0.5f);
            float ry = Mathf.Max(1f, (shape.MaxY - shape.MinY) * 0.5f);

            if (shade)
            {
                canvas.EllipseClipped(cx + rx * 0.18f, cy - ry * 0.5f, rx * 0.9f, ry * 0.5f, skin.Shade, shape);
                canvas.EllipseClipped(cx + rx * 0.5f, cy - ry * 0.28f, rx * 0.45f, ry * 0.42f, skin.Shade, shape);
            }

            if (highlight)
                canvas.EllipseClipped(cx - rx * 0.3f, cy + ry * 0.38f, rx * 0.52f, ry * 0.34f, skin.Light, shape);
        }

        public static void Body(
            PixelCanvas canvas,
            float cx,
            float cy,
            float rx,
            float ry,
            Pal.Skin skin,
            int outline = 2,
            bool highlight = true,
            bool belly = true)
        {
            canvas.Ellipse(cx, cy, rx + outline, ry + outline, skin.Outline);
            canvas.Ellipse(cx, cy, rx, ry, skin.Body);

            if (belly)
                canvas.Ellipse(cx - rx * 0.05f, cy - ry * 0.34f, rx * 0.82f, ry * 0.52f, skin.Shade);

            if (highlight)
                canvas.Ellipse(cx - rx * 0.32f, cy + ry * 0.34f, rx * 0.4f, ry * 0.28f, skin.Light);
        }

        /// <summary>Ojo redondo con esclerótica, pupila y brillo.</summary>
        public static void Eye(
            PixelCanvas canvas,
            float cx,
            float cy,
            float rx,
            float ry,
            Color32 sclera,
            Color32 pupil,
            Color32 outline,
            float pupilScale = 0.55f,
            bool shine = true)
        {
            canvas.Ellipse(cx, cy, rx + 1f, ry + 1f, outline);
            canvas.Ellipse(cx, cy, rx, ry, sclera);
            canvas.Ellipse(cx + rx * 0.08f, cy - ry * 0.05f, rx * pupilScale, ry * pupilScale, pupil);

            if (shine)
                canvas.Set(Mathf.RoundToInt(cx - rx * 0.28f), Mathf.RoundToInt(cy + ry * 0.32f), Pal.C(255, 255, 255));
        }

        /// <summary>Ojo hueco y oscuro con pupila encendida, para monstruos.</summary>
        public static void HollowEye(
            PixelCanvas canvas,
            float cx,
            float cy,
            float rx,
            float ry,
            Color32 socket,
            Color32 glow,
            Color32 outline)
        {
            canvas.Ellipse(cx, cy, rx + 1f, ry + 1f, outline);
            canvas.Ellipse(cx, cy, rx, ry, socket);
            canvas.Ellipse(cx, cy, rx * 0.45f, ry * 0.45f, glow);
            canvas.Set(Mathf.RoundToInt(cx - rx * 0.22f), Mathf.RoundToInt(cy + ry * 0.22f), Pal.C(255, 255, 255));
        }

        /// <summary>Ceja inclinada para dar expresión de enfado.</summary>
        public static void Brow(PixelCanvas canvas, float x0, float y0, float x1, float y1, Color32 color, float thickness = 2f)
        {
            canvas.Line(new Vector2(x0, y0), new Vector2(x1, y1), thickness, color);
        }

        /// <summary>Boca/belfo abierto con dientes opcionales.</summary>
        public static void Maw(
            PixelCanvas canvas,
            float cx,
            float cy,
            float rx,
            float ry,
            float open,
            Color32 outline,
            Color32 inner,
            Color32 tongue,
            Color32 teeth,
            int teethCount = 4,
            float toothHeight = 3f)
        {
            float h = Mathf.Max(1f, ry * open);
            canvas.Ellipse(cx, cy, rx + 1.5f, h + 1.5f, outline);
            canvas.Ellipse(cx, cy, rx, h, inner);

            if (open > 0.35f)
            {
                canvas.Ellipse(cx, cy - h * 0.35f, rx * 0.55f, h * 0.45f, tongue);

                if (teethCount > 0)
                {
                    for (int i = 0; i < teethCount; i++)
                    {
                        float t = teethCount == 1 ? 0.5f : i / (float)(teethCount - 1);
                        float tx = Mathf.Lerp(cx - rx * 0.72f, cx + rx * 0.72f, t);
                        canvas.Triangle(
                            new Vector2(tx - rx * 0.09f, cy + h * 0.55f),
                            new Vector2(tx + rx * 0.09f, cy + h * 0.55f),
                            new Vector2(tx, cy + h * 0.55f - toothHeight),
                            teeth);
                    }
                }
            }
        }

        /// <summary>Pata corta con pie plano, usada por bípedos y bichos.</summary>
        public static void StubbyLeg(
            PixelCanvas canvas,
            float hipX,
            float hipY,
            float footX,
            float footY,
            Color32 skin,
            Color32 outline,
            Color32 foot,
            float thickness = 4f,
            bool toes = true)
        {
            canvas.Line(new Vector2(hipX, hipY), new Vector2(footX, footY + 1.5f), thickness + 2f, outline);
            canvas.Line(new Vector2(hipX, hipY), new Vector2(footX, footY + 1.5f), thickness, skin);

            canvas.Ellipse(footX, footY, thickness * 1.15f, thickness * 0.55f, outline);
            canvas.Ellipse(footX, footY, thickness, thickness * 0.4f, foot);

            if (toes)
            {
                canvas.Set(Mathf.RoundToInt(footX + thickness * 0.9f), Mathf.RoundToInt(footY + 1f), outline);
                canvas.Set(Mathf.RoundToInt(footX + thickness * 0.7f), Mathf.RoundToInt(footY + 1f), outline);
            }
        }

        /// <summary>Ala de murciélago/mosca: membrana translúcida con dedos.</summary>
        public static void Wing(
            PixelCanvas canvas,
            Vector2 root,
            Vector2 tip,
            float width,
            Color32 membrane,
            Color32 vein,
            float flap = 0f)
        {
            Vector2 up = new Vector2(0f, width);
            Vector2 mid = (root + tip) * 0.5f + up * (0.5f + flap * 0.5f);

            Vector2[] points =
            {
                root,
                root + up * 0.35f,
                mid,
                tip,
                tip - up * 0.15f,
                root - up * 0.2f
            };

            canvas.Polygon(points, membrane);
            canvas.Line(root, mid, 1.2f, vein);
            canvas.Line(mid, tip, 1.2f, vein);
        }

        /// <summary>Cuerno curvado.</summary>
        public static void Horn(PixelCanvas canvas, Vector2 root, Vector2 tip, float width, Color32 color, Color32 outline)
        {
            Vector2 dir = (tip - root).normalized;
            Vector2 perp = new Vector2(-dir.y, dir.x) * width * 0.5f;

            Vector2[] points =
            {
                root - perp,
                root + perp,
                tip + perp * 0.15f,
                tip,
                tip - perp * 0.15f
            };

            canvas.Polygon(points, outline);
            Vector2 shrink = dir * 1.5f;
            Vector2 innerPerp = perp * 0.55f;
            canvas.Polygon(new[]
            {
                root - innerPerp + shrink,
                root + innerPerp + shrink,
                tip - dir * 1.5f + innerPerp * 0.15f,
                tip - dir * 1.5f,
                tip - dir * 1.5f - innerPerp * 0.15f
            }, color);
        }

        /// <summary>Estrella de púas (explosiones, ataques, brillos).</summary>
        public static void Star(
            PixelCanvas canvas,
            float cx,
            float cy,
            float outer,
            float inner,
            int points,
            Color32 color)
        {
            Vector2[] verts = new Vector2[points * 2];

            for (int i = 0; i < verts.Length; i++)
            {
                float angle = Mathf.PI * 2f * i / verts.Length + Mathf.PI * 0.5f;
                float radius = i % 2 == 0 ? outer : inner;
                verts[i] = new Vector2(cx + Mathf.Cos(angle) * radius, cy + Mathf.Sin(angle) * radius);
            }

            canvas.Polygon(verts, color);
        }

        /// <summary>Anillo de brillo suave (para ataques y orbes).</summary>
        public static void Glow(PixelCanvas canvas, float cx, float cy, float radius, Color32 color, int layers = 3)
        {
            for (int i = layers; i >= 1; i--)
            {
                float t = i / (float)layers;
                Color32 c = Pal.Alpha(color, Mathf.RoundToInt(color.a * (1f - t) * 0.9f));
                canvas.EllipseBlend(cx, cy, radius * t, radius * t, c);
            }
        }

        public static void Spark(PixelCanvas canvas, float cx, float cy, float length, Color32 color, int arms = 4, float thickness = 1.5f)
        {
            for (int i = 0; i < arms; i++)
            {
                float angle = Mathf.PI * 2f * i / arms + Mathf.PI * 0.25f;
                Vector2 dir = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
                canvas.Line(new Vector2(cx, cy), new Vector2(cx, cy) + dir * length, thickness, color);
            }
        }

        /// <summary>Sombra de contacto bajo el personaje.</summary>
        public static void ContactShadow(PixelCanvas canvas, float cx, float cy, float rx, float ry)
        {
            canvas.EllipseBlend(cx, cy, rx, ry, Pal.C(0, 0, 0, 70));
            canvas.EllipseBlend(cx, cy, rx * 0.72f, ry * 0.7f, Pal.C(0, 0, 0, 55));
        }
    }
}
#endif
