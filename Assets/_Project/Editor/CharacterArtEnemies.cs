#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEngine;

namespace DuckOrDie.EditorTools
{
    /// <summary>
    /// Pose común a todos los enemigos. Cada dibujo decide qué campos usa:
    /// los bípedos mueven patas y brazos, los flotantes usan el ala y el
    /// balanceo, y los estáticos solo la respiración y el brillo del ataque.
    /// </summary>
    internal struct EnemyPose
    {
        public float Dx;
        public float Dy;
        public float Squash;
        public float Lean;
        public float Mouth;
        public float Arm;
        public float Wing;
        public float Leg;
        public float Glow;
        public bool Hurt;
        public bool Blink;
    }

    internal static partial class CharacterArtGenerator
    {
        // ---------------- FÁBRICA DE ESPECIFICACIONES ----------------

        private static void AddEnemySpecs(List<CharacterSpec> specs)
        {
            specs.Add(EnemySpec("Gaper", DrawGaper, bob: 0.7f, hurtX: -2f));
            specs.Add(EnemySpec("Fly", DrawFly, bob: 1.6f, hurtX: -2f));
            specs.Add(EnemySpec("Pooter", DrawPooter, bob: 1.4f, hurtX: -2f));
            specs.Add(EnemySpec("Horf", DrawHorf, bob: 1.2f, hurtX: -2f));
            specs.Add(EnemySpec("Clotty", DrawClotty, bob: 0.9f, hurtX: -2f));
            specs.Add(EnemySpec("Hopper", DrawHopper, bob: 0.5f, hurtX: -2f));
            specs.Add(EnemySpec("Charger", DrawCharger, bob: 0.6f, hurtX: -2f));
            specs.Add(EnemySpec("Spinner", DrawSpinner, bob: 1.2f, hurtX: -2f));
            specs.Add(EnemySpec("Mulligan", DrawMulligan, bob: 0.8f, hurtX: -2f));
            specs.Add(EnemySpec("Boomer", DrawBoomer, bob: 1.0f, hurtX: -2f));
            specs.Add(EnemySpec("Knight", DrawKnight, bob: 0.5f, hurtX: -2f));
            specs.Add(EnemySpec("Ghost", DrawGhost, bob: 1.5f, hurtX: -2f));
            specs.Add(EnemySpec("Turret", DrawTurret, bob: 0f, hurtX: -2f, staticBody: true));
            specs.Add(EnemySpec("Host", DrawHost, bob: 0.4f, hurtX: -2f, staticBody: true));
        }

        private static void AddBossSpecs(List<CharacterSpec> specs)
        {
            specs.Add(BossSpec("BossMonstro", DrawMonstro, bob: 1.8f));
            specs.Add(BossSpec("BossDuke", DrawDuke, bob: 2.4f));
            specs.Add(BossSpec("BossLarry", DrawLarry, bob: 1.4f));
            specs.Add(BossSpec("BossGemini", DrawGemini, bob: 1.8f));
        }

        private static CharacterSpec EnemySpec(
            string id,
            Action<PixelCanvas, EnemyPose> draw,
            float bob,
            float hurtX,
            bool staticBody = false)
        {
            CharacterSpec spec = new CharacterSpec
            {
                Id = id,
                Size = 48,
                PixelsPerUnit = 64,
                IdleAnim = "Idle",
                MoveAnim = "Move",
                AttackAnim = "Attack",
                HurtAnim = "Hurt",
                AttackParameter = "Attack"
            };

            spec.Animations.Add(new CharAnimation
            {
                Name = "Idle",
                Frames = 4,
                Fps = 7f,
                Loop = true,
                Draw = (canvas, frame, count) =>
                    draw(canvas, IdlePose(frame, count, staticBody ? 0f : bob))
            });

            spec.Animations.Add(new CharAnimation
            {
                Name = "Move",
                Frames = 6,
                Fps = 10f,
                Loop = true,
                Draw = (canvas, frame, count) =>
                    draw(canvas, MovePose(frame, count, staticBody ? 0f : bob))
            });

            spec.Animations.Add(new CharAnimation
            {
                Name = "Attack",
                Frames = 5,
                Fps = 14f,
                Loop = false,
                Draw = (canvas, frame, count) => draw(canvas, AttackPose(frame, count))
            });

            spec.Animations.Add(new CharAnimation
            {
                Name = "Hurt",
                Frames = 4,
                Fps = 11f,
                Loop = false,
                Draw = (canvas, frame, count) => draw(canvas, HurtPose(frame, count, hurtX))
            });

            spec.GroundOffset = MeasureGround(spec);
            return spec;
        }

        private static CharacterSpec BossSpec(string id, Action<PixelCanvas, EnemyPose> draw, float bob)
        {
            CharacterSpec spec = new CharacterSpec
            {
                Id = id,
                Size = 128,
                PixelsPerUnit = 56,
                IdleAnim = "Idle",
                MoveAnim = "Move",
                AttackAnim = "Attack",
                HurtAnim = "Hurt",
                AttackParameter = "Attack"
            };

            spec.Animations.Add(new CharAnimation
            {
                Name = "Idle",
                Frames = 6,
                Fps = 6f,
                Loop = true,
                Draw = (canvas, frame, count) => draw(canvas, IdlePose(frame, count, bob))
            });

            spec.Animations.Add(new CharAnimation
            {
                Name = "Move",
                Frames = 8,
                Fps = 9f,
                Loop = true,
                Draw = (canvas, frame, count) => draw(canvas, MovePose(frame, count, bob * 1.4f))
            });

            spec.Animations.Add(new CharAnimation
            {
                Name = "Attack",
                Frames = 6,
                Fps = 11f,
                Loop = false,
                Draw = (canvas, frame, count) => draw(canvas, AttackPose(frame, count))
            });

            spec.Animations.Add(new CharAnimation
            {
                Name = "Hurt",
                Frames = 4,
                Fps = 10f,
                Loop = false,
                Draw = (canvas, frame, count) => draw(canvas, HurtPose(frame, count, -4f))
            });

            spec.GroundOffset = MeasureGround(spec);
            return spec;
        }

        private static float MeasureGround(CharacterSpec spec)
        {
            CharAnimation idle = spec.Find(spec.IdleAnim);
            if (idle == null)
                return 0f;

            PixelCanvas canvas = new PixelCanvas(spec.Size, spec.Size);
            idle.Draw(canvas, 0, idle.Frames);

            int lowest = spec.Size;
            for (int y = 0; y < spec.Size; y++)
            {
                for (int x = 0; x < spec.Size; x++)
                {
                    if (canvas.Get(x, y).a > 0)
                    {
                        lowest = y;
                        break;
                    }
                }
            }

            if (lowest >= spec.Size)
                return 0f;

            return (lowest - spec.Size * 0.5f) / spec.PixelsPerUnit;
        }

        // ---------------- POSES GENÉRICAS ----------------

        private static EnemyPose IdlePose(int frame, int count, float bob)
        {
            float t = count <= 1 ? 0f : frame / (float)count * Mathf.PI * 2f;

            return new EnemyPose
            {
                Dy = Mathf.Sin(t) * bob,
                Squash = 1f + Mathf.Sin(t) * 0.02f,
                Mouth = 0.18f + Mathf.Max(0f, Mathf.Sin(t)) * 0.1f,
                Wing = Mathf.Sin(t * 2f) * 1.6f,
                Blink = frame == count - 1
            };
        }

        private static EnemyPose MovePose(int frame, int count, float bob)
        {
            float t = count <= 1 ? 0f : frame / (float)count * Mathf.PI * 2f;

            return new EnemyPose
            {
                Dy = Mathf.Abs(Mathf.Sin(t)) * bob * 1.6f,
                Squash = 1f - Mathf.Abs(Mathf.Cos(t)) * 0.02f,
                Lean = Mathf.Sin(t) * 1.2f,
                Mouth = 0.26f,
                Wing = Mathf.Sin(t * 2f) * 2.8f,
                Leg = t,
                Arm = Mathf.Sin(t) * 0.45f
            };
        }

        private static EnemyPose AttackPose(int frame, int count)
        {
            float[] squash = { 0.93f, 0.87f, 1.09f, 1.02f, 0.98f };
            float[] mouth = { 0.22f, 0.62f, 1f, 0.55f, 0.3f };
            float[] glow = { 0.15f, 0.7f, 1f, 0.35f, 0.05f };
            float[] lean = { -0.8f, -2f, 2.6f, 1f, 0f };
            float[] arm = { 0f, 1f, 2f, 0.8f, 0f };

            int index = count <= 1
                ? 0
                : Mathf.Clamp(Mathf.RoundToInt(frame * 4f / (count - 1)), 0, 4);

            return new EnemyPose
            {
                Squash = squash[index],
                Mouth = mouth[index],
                Glow = glow[index],
                Lean = lean[index],
                Arm = arm[index],
                Wing = index == 2 ? -2f : 0f,
                Dy = index == 2 ? -0.8f : 0f
            };
        }

        private static EnemyPose HurtPose(int frame, int count, float hurtX)
        {
            float[] squash = { 0.78f, 0.87f, 0.94f, 1f };
            float[] dx = { hurtX, hurtX * 0.55f, hurtX * 0.22f, 0f };
            bool[] hurt = { true, true, false, false };

            int index = count <= 1
                ? 0
                : Mathf.Clamp(Mathf.RoundToInt(frame * 3f / (count - 1)), 0, 3);

            return new EnemyPose
            {
                Dx = dx[index],
                Dy = index == 0 ? 1.2f : 0f,
                Squash = squash[index],
                Mouth = index < 2 ? 0.85f : 0.25f,
                Arm = index == 0 ? 1.4f : 0f,
                Wing = -2f,
                Hurt = hurt[index],
                Leg = 0f
            };
        }

        // ---------------- AYUDAS DE DIBUJO ----------------

        private static void Limb(PixelCanvas canvas, Vector2 a, Vector2 b, float width, Pal.Skin skin)
        {
            canvas.Line(a, b, width + 2.4f, skin.Outline);
            canvas.Line(a, b, width, skin.Body);

            Vector2 dir = b - a;
            if (dir.sqrMagnitude < 0.001f)
                return;

            dir.Normalize();
            Vector2 perp = new Vector2(-dir.y, dir.x) * width * 0.26f;
            canvas.Line(a + perp, b + perp, width * 0.3f, skin.Light);
        }

        private static void Hand(PixelCanvas canvas, Vector2 p, float radius, Pal.Skin skin)
        {
            canvas.Circle(p.x, p.y, radius + 1.4f, skin.Outline);
            canvas.Circle(p.x, p.y, radius, skin.Body);
            canvas.Set(Mathf.RoundToInt(p.x - radius * 0.35f), Mathf.RoundToInt(p.y + radius * 0.4f), skin.Light);
        }

        private static void Foot(PixelCanvas canvas, Vector2 p, float rx, float ry, Pal.Skin skin)
        {
            canvas.Ellipse(p.x, p.y, rx + 1.4f, ry + 1.2f, skin.Outline);
            canvas.Ellipse(p.x, p.y, rx, ry, skin.Body);
            canvas.Ellipse(p.x - rx * 0.1f, p.y + ry * 0.25f, rx * 0.6f, ry * 0.4f, skin.Light);
        }

        private static void GlowAt(PixelCanvas canvas, float cx, float cy, float radius, Color32 color)
        {
            PixelArt.Glow(canvas, cx, cy, radius, color, 3);
            PixelArt.Spark(canvas, cx, cy, radius * 0.75f, Pal.Alpha(Pal.C(255, 250, 220), 230), 4, 1.2f);
        }

        private static void Blood(PixelCanvas canvas, float cx, float cy, float rx, float ry, Color32 dark, Color32 body)
        {
            canvas.Ellipse(cx, cy, rx + 1.2f, ry + 1.2f, dark);
            canvas.Ellipse(cx, cy, rx, ry, body);
            canvas.Ellipse(cx - rx * 0.25f, cy + ry * 0.35f, rx * 0.45f, ry * 0.3f, Pal.Lighten(body, 0.25f));
        }

        // ---------------- ENEMIGOS ----------------

        private static void DrawGaper(PixelCanvas canvas, EnemyPose pose)
        {
            Pal.Skin skin = new Pal.Skin(
                Pal.C(34, 40, 54),
                Pal.C(176, 198, 208),
                Pal.C(138, 164, 180),
                Pal.C(216, 234, 238));

            Color32 socket = Pal.C(20, 22, 32);
            Color32 pupil = Pal.C(246, 246, 238);
            Color32 mouth = Pal.C(32, 20, 30);
            Color32 tongue = Pal.C(126, 60, 82);
            Color32 tooth = Pal.C(242, 246, 232);

            float squash = Mathf.Max(0.68f, pose.Squash);
            float cx = 24f + pose.Dx + pose.Lean * 0.4f;
            float dy = pose.Dy;
            float bodyCy = 20f * squash + 5f + dy;
            float rx = 10.5f;
            float ry = 12f * squash;
            float headCx = cx + 3.4f + pose.Lean * 0.55f;
            float headCy = bodyCy + ry + 5.2f;
            float headR = 9.4f;

            // Patas.
            float step = Mathf.Sin(pose.Leg) * 2f;
            Vector2 leftFoot = new Vector2(19f + step, 4.8f + dy * 0.2f);
            Vector2 rightFoot = new Vector2(28f - step, 4.8f + dy * 0.2f);
            Limb(canvas, new Vector2(19.5f + pose.Dx * 0.4f, 12f + dy), leftFoot, 3.4f, skin);
            Limb(canvas, new Vector2(27.5f + pose.Dx * 0.4f, 12f + dy), rightFoot, 3.4f, skin);
            Foot(canvas, leftFoot + new Vector2(1f, 0f), 4.2f, 2.2f,
                new Pal.Skin(skin.Outline, Pal.C(150, 174, 188), Pal.C(122, 146, 160), Pal.C(186, 206, 218)));
            Foot(canvas, rightFoot + new Vector2(1f, 0f), 4.2f, 2.2f,
                new Pal.Skin(skin.Outline, Pal.C(150, 174, 188), Pal.C(122, 146, 160), Pal.C(186, 206, 218)));

            // Brazos hacia delante.
            Vector2 shoulder = new Vector2(cx - 1f, bodyCy + ry * 0.55f);
            Vector2 farHand = new Vector2(cx + 14f + pose.Arm * 2.2f, bodyCy - 2f + pose.Arm * 1.4f);
            Vector2 nearHand = new Vector2(cx + 12f + pose.Arm * 1.6f, bodyCy - 5.5f - pose.Arm * 0.8f);

            Limb(canvas, shoulder + new Vector2(-3f, -1f), farHand, 3.2f, skin);
            Hand(canvas, farHand, 2.6f, skin);

            // Torso y cabeza en una sola silueta para evitar costuras.
            Silhouette body = new Silhouette(canvas.Width, canvas.Height);
            body.AddEllipse(cx, bodyCy, rx, ry);
            body.AddEllipse(headCx - 2f, bodyCy + ry + 1.5f, 6.4f, 5.2f);
            body.AddCircle(headCx, headCy, headR);

            PixelArt.PaintSilhouette(canvas, body, skin, 2, false, false);

            // Volumen.
            canvas.EllipseClipped(cx + 3f, bodyCy - ry * 0.45f, rx * 0.9f, ry * 0.5f, skin.Shade, body);
            canvas.EllipseClipped(headCx + 1.5f, headCy - headR * 0.5f, headR * 0.9f, headR * 0.45f, skin.Shade, body);
            canvas.EllipseClipped(cx - rx * 0.15f, bodyCy + ry * 0.2f, rx * 0.55f, ry * 0.45f, skin.Light, body);
            canvas.EllipseClipped(headCx - headR * 0.3f, headCy + headR * 0.35f, headR * 0.55f, headR * 0.34f, skin.Light, body);

            // Costillas.
            canvas.Line(new Vector2(cx - 5f, bodyCy + 3f), new Vector2(cx + 1f, bodyCy + 3.4f), 1f, skin.Shade);
            canvas.Line(new Vector2(cx - 4.5f, bodyCy - 0.5f), new Vector2(cx + 1.5f, bodyCy - 0.1f), 1f, skin.Shade);

            // Ojo hundido.
            float eyeX = headCx + 2.6f;
            float eyeY = headCy + 2.2f;

            if (pose.Hurt)
            {
                canvas.Line(new Vector2(eyeX - 3.4f, eyeY - 3.2f), new Vector2(eyeX + 3.2f, eyeY + 3f), 1.8f, socket);
                canvas.Line(new Vector2(eyeX + 3.4f, eyeY - 3.2f), new Vector2(eyeX - 3.2f, eyeY + 3f), 1.8f, socket);
            }
            else if (pose.Blink)
            {
                canvas.Line(new Vector2(eyeX - 3.6f, eyeY), new Vector2(eyeX + 3.6f, eyeY - 0.5f), 2f, socket);
            }
            else
            {
                canvas.Ellipse(eyeX, eyeY, 4.6f, 5f, socket);
                canvas.Ellipse(eyeX + 0.6f, eyeY - 0.2f, 1.6f, 2f, pupil);
            }

            // Cuencas secundarias (leves).
            canvas.Ellipse(headCx - 5f, headCy + 3.2f, 2.4f, 2.8f, Pal.Alpha(socket, 120));

            // Boca desencajada.
            float mouthOpen = Mathf.Clamp01(pose.Mouth);
            float mouthY = headCy - 4.6f;
            float mouthRx = 4.2f + mouthOpen * 1.2f;
            float mouthRy = 2f + mouthOpen * 4.6f;

            canvas.Ellipse(headCx + 3f, mouthY, mouthRx + 1.4f, mouthRy + 1.2f, skin.Outline);
            canvas.Ellipse(headCx + 3f, mouthY, mouthRx, mouthRy, mouth);
            canvas.Ellipse(headCx + 3f, mouthY - mouthRy * 0.35f, mouthRx * 0.55f, mouthRy * 0.4f, tongue);

            if (mouthOpen > 0.35f)
            {
                for (int i = -1; i <= 1; i++)
                {
                    float tx = headCx + 3f + i * mouthRx * 0.56f;
                    canvas.Triangle(
                        new Vector2(tx - 1.1f, mouthY + mouthRy * 0.85f),
                        new Vector2(tx + 1.1f, mouthY + mouthRy * 0.85f),
                        new Vector2(tx, mouthY + mouthRy * 0.35f),
                        tooth);
                }
            }

            // Mechones.
            canvas.Line(new Vector2(headCx - 3f, headCy + headR - 1f), new Vector2(headCx - 5f, headCy + headR + 3f), 1.4f, skin.Outline);
            canvas.Line(new Vector2(headCx + 1f, headCy + headR - 0.5f), new Vector2(headCx + 0.5f, headCy + headR + 3.5f), 1.4f, skin.Outline);

            // Mano cercana al final para que quede delante.
            Limb(canvas, new Vector2(cx + 3f, bodyCy + ry * 0.35f), nearHand, 3.2f, skin);
            Hand(canvas, nearHand, 2.6f, skin);
        }

        private static void DrawFly(PixelCanvas canvas, EnemyPose pose)
        {
            Pal.Skin skin = new Pal.Skin(
                Pal.C(18, 20, 34),
                Pal.C(58, 64, 96),
                Pal.C(40, 44, 72),
                Pal.C(92, 102, 140));

            Color32 wingFill = Pal.C(196, 214, 232, 120);
            Color32 wingVein = Pal.C(120, 136, 162, 170);
            Color32 eye = Pal.C(206, 52, 54);
            Color32 eyeDark = Pal.C(138, 26, 38);
            Color32 eyeLight = Pal.C(255, 148, 118);

            float cx = 24f + pose.Dx + pose.Lean * 0.4f;
            float cy = 25f + pose.Dy;
            float squash = Mathf.Max(0.7f, pose.Squash);
            float rx = 8.6f;
            float ry = 8.2f * squash;

            // Alas detrás del cuerpo.
            float flap = pose.Wing;
            LeafWing(canvas, new Vector2(cx - 2f, cy + 5f), 128f + flap * 2.2f, 17f, 7.4f, wingFill, wingVein);
            LeafWing(canvas, new Vector2(cx - 4f, cy + 4f), 154f + flap * 2.6f, 14f, 6.2f, wingFill, wingVein);

            // Patas.
            Color32 leg = Pal.C(34, 32, 46);
            for (int i = 0; i < 3; i++)
            {
                float off = i * 3.4f - 3.4f;
                Vector2 hip = new Vector2(cx + off, cy - 5f);
                Vector2 knee = new Vector2(cx + off - 3.5f, cy - 9.5f + Mathf.Sin(pose.Leg + i) * 0.8f);
                Vector2 foot = new Vector2(cx + off - 6.5f, cy - 12.5f + Mathf.Sin(pose.Leg + i + 1f) * 0.8f);
                canvas.Line(hip, knee, 1.8f, leg);
                canvas.Line(knee, foot, 1.6f, leg);
            }

            // Cuerpo: tórax y abdomen.
            Silhouette body = new Silhouette(canvas.Width, canvas.Height);
            body.AddEllipse(cx - 2.5f, cy, rx * 0.86f, ry);
            body.AddEllipse(cx + 4f, cy - 0.5f, rx * 0.62f, ry * 0.68f);

            PixelArt.PaintSilhouette(canvas, body, skin, 2, false, false);

            canvas.EllipseClipped(cx - 1f, cy - ry * 0.55f, rx * 0.9f, ry * 0.45f, skin.Shade, body);
            canvas.EllipseClipped(cx - 4f, cy + ry * 0.2f, rx * 0.4f, ry * 0.5f, skin.Light, body);

            // Franjas del abdomen.
            canvas.Line(new Vector2(cx - 8f, cy + 1.5f), new Vector2(cx - 2f, cy + 1.8f), 1.1f, skin.Outline);
            canvas.Line(new Vector2(cx - 7.5f, cy - 2f), new Vector2(cx - 2.5f, cy - 1.8f), 1.1f, skin.Outline);

            // Ojo compuesto enorme.
            float eyeX = cx + 5.4f;
            float eyeY = cy + 2.4f;

            if (pose.Hurt)
            {
                canvas.Line(new Vector2(eyeX - 3.8f, eyeY - 3.6f), new Vector2(eyeX + 3.6f, eyeY + 3.4f), 2f, eyeDark);
                canvas.Line(new Vector2(eyeX + 3.8f, eyeY - 3.6f), new Vector2(eyeX - 3.6f, eyeY + 3.4f), 2f, eyeDark);
            }
            else
            {
                canvas.Ellipse(eyeX, eyeY, 5.4f, 5.8f, skin.Outline);
                canvas.Ellipse(eyeX, eyeY, 4.6f, 5f, eye);
                canvas.Ellipse(eyeX + 0.4f, eyeY - 0.6f, 3.2f, 3.6f, eyeLight);

                // Facetas.
                canvas.Ellipse(eyeX - 0.6f, eyeY + 0.8f, 1.1f, 1.2f, eyeDark);
                canvas.Ellipse(eyeX + 1.8f, eyeY + 0.2f, 0.9f, 1f, eyeDark);
                canvas.Ellipse(eyeX - 1.6f, eyeY - 1.2f, 0.9f, 1f, eyeDark);
                canvas.Set(Mathf.RoundToInt(eyeX - 1.8f), Mathf.RoundToInt(eyeY + 2.6f), Pal.C(255, 236, 220));
            }

            // Ojo pequeño trasero.
            if (!pose.Hurt)
                canvas.Ellipse(cx - 1.2f, cy + 4.2f, 1.5f, 1.8f, eyeDark);

            // Antenas y trompa.
            canvas.Line(new Vector2(cx + 9f, cy + 3.2f), new Vector2(cx + 12f, cy + 6.2f), 1.2f, skin.Outline);
            canvas.Set(Mathf.RoundToInt(cx + 12f), Mathf.RoundToInt(cy + 6f), Pal.C(150, 160, 190));

            if (pose.Mouth > 0.45f)
            {
                canvas.Ellipse(cx + 9.5f, cy - 2.6f, 1.8f, 1.2f, Pal.C(30, 12, 20));
                canvas.Ellipse(cx + 9.5f, cy - 2.8f, 1f, 0.7f, Pal.C(180, 70, 90));
            }

            // Destello de ataque en las alas.
            if (pose.Glow > 0.4f)
            {
                canvas.Line(new Vector2(cx - 13f, cy + 12f), new Vector2(cx - 8f, cy + 15f), 1.4f,
                    Pal.Alpha(Pal.C(220, 240, 255), Mathf.RoundToInt(180 * pose.Glow)));
            }
        }

        private static void LeafWing(
            PixelCanvas canvas,
            Vector2 root,
            float angleDeg,
            float length,
            float width,
            Color32 fill,
            Color32 vein)
        {
            float rad = angleDeg * Mathf.Deg2Rad;
            Vector2 axis = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad));
            Vector2 perp = new Vector2(-axis.y, axis.x);
            Vector2 center = root + axis * (length * 0.5f);

            Vector2[] points = new Vector2[10];
            for (int i = 0; i < points.Length; i++)
            {
                float a = Mathf.PI * 2f * i / points.Length;
                float along = Mathf.Cos(a) * length * 0.5f;
                float across = Mathf.Sin(a) * width * 0.5f;
                float taper = 1f - Mathf.Max(0f, along / (length * 0.5f)) * 0.22f;
                points[i] = center + axis * along + perp * across * taper;
            }

            canvas.Polygon(points, fill);
            canvas.Line(root, root + axis * length * 0.92f, 1f, vein);
        }

        private static void DrawPooter(PixelCanvas canvas, EnemyPose pose)
        {
            Pal.Skin skin = new Pal.Skin(
                Pal.C(54, 30, 50),
                Pal.C(206, 158, 192),
                Pal.C(168, 118, 158),
                Pal.C(238, 204, 226));

            Color32 eyeWhite = Pal.C(250, 246, 214);
            Color32 pupil = Pal.C(44, 30, 52);
            Color32 mouth = Pal.C(96, 38, 62);
            Color32 gas = Pal.C(214, 196, 236, 110);

            float cx = 24f + pose.Dx + pose.Lean * 0.4f;
            float cy = 25f + pose.Dy;
            float squash = Mathf.Max(0.7f, pose.Squash);
            float rx = 13.2f;
            float ry = 12.2f * squash;

            // Burbujas de gas detrás.
            for (int i = 0; i < 3; i++)
            {
                float angle = pose.Leg + i * 2.1f;
                float bx = cx - 10f - (i % 2) * 5f + Mathf.Sin(angle) * 1.5f;
                float by = cy + 8f + i * 4.5f + Mathf.Cos(angle) * 1.5f;
                canvas.Circle(bx, by, 1.8f + i * 0.6f, gas);
            }

            // Faldón/alas translúcidas.
            LeafWing(canvas, new Vector2(cx - 7f, cy - 2f), 205f, 12f, 5f,
                Pal.C(198, 168, 216, 90), Pal.C(150, 110, 170, 120));
            LeafWing(canvas, new Vector2(cx + 7f, cy - 2f), -25f, 12f, 5f,
                Pal.C(198, 168, 216, 90), Pal.C(150, 110, 170, 120));

            // Cuerpo redondo.
            Silhouette body = new Silhouette(canvas.Width, canvas.Height);
            body.AddEllipse(cx, cy, rx, ry);
            PixelArt.PaintSilhouette(canvas, body, skin, 2, false, false);

            canvas.EllipseClipped(cx + 2f, cy - ry * 0.5f, rx * 0.9f, ry * 0.5f, skin.Shade, body);
            canvas.EllipseClipped(cx - rx * 0.25f, cy + ry * 0.25f, rx * 0.55f, ry * 0.45f, skin.Light, body);

            // Pliegues.
            canvas.Line(new Vector2(cx - 8f, cy - 6f), new Vector2(cx - 2f, cy - 8f), 1.1f, skin.Shade);
            canvas.Line(new Vector2(cx + 5f, cy - 7f), new Vector2(cx + 9f, cy - 4.5f), 1.1f, skin.Shade);

            // Ojo único.
            float eyeX = cx + 1.6f;
            float eyeY = cy + 3.6f;

            if (pose.Hurt)
            {
                canvas.Line(new Vector2(eyeX - 4.4f, eyeY - 4.2f), new Vector2(eyeX + 4.2f, eyeY + 4f), 2f, pupil);
                canvas.Line(new Vector2(eyeX + 4.4f, eyeY - 4.2f), new Vector2(eyeX - 4.2f, eyeY + 4f), 2f, pupil);
            }
            else if (pose.Blink)
            {
                canvas.Line(new Vector2(eyeX - 5f, eyeY), new Vector2(eyeX + 5f, eyeY - 0.6f), 2f, pupil);
            }
            else
            {
                float eyeR = 5.2f + pose.Glow * 0.8f;
                canvas.Circle(eyeX, eyeY, eyeR + 1.4f, skin.Outline);
                canvas.Circle(eyeX, eyeY, eyeR, eyeWhite);
                canvas.Circle(eyeX + 0.7f, eyeY - 0.4f, eyeR * 0.55f, pupil);
                canvas.Set(Mathf.RoundToInt(eyeX - 1.4f), Mathf.RoundToInt(eyeY + 2f), Pal.C(255, 255, 255));
            }

            // Boca pequeña.
            float open = Mathf.Clamp01(pose.Mouth);
            canvas.Ellipse(cx - 1.5f, cy - 5.2f, 3.4f, 1.6f + open * 2.4f, skin.Outline);
            canvas.Ellipse(cx - 1.5f, cy - 5.2f, 2.6f, 0.9f + open * 1.9f, mouth);

            // Mofletes al atacar.
            if (pose.Glow > 0.4f)
            {
                canvas.Ellipse(cx - 8f, cy - 1.5f, 3.2f, 2.6f, Pal.Alpha(skin.Light, 150));
                canvas.Ellipse(cx + 8f, cy - 1.5f, 3.2f, 2.6f, Pal.Alpha(skin.Light, 150));
            }
        }

        private static void DrawHorf(PixelCanvas canvas, EnemyPose pose)
        {
            Pal.Skin skin = new Pal.Skin(
                Pal.C(74, 38, 38),
                Pal.C(238, 202, 192),
                Pal.C(204, 160, 152),
                Pal.C(255, 232, 222));

            Color32 mouth = Pal.C(52, 16, 26);
            Color32 tongue = Pal.C(176, 66, 78);
            Color32 tooth = Pal.C(250, 244, 226);
            Color32 eye = Pal.C(52, 26, 34);

            float cx = 24f + pose.Dx + pose.Lean * 0.4f;
            float cy = 26f + pose.Dy;
            float squash = Mathf.Max(0.7f, pose.Squash);
            float rx = 14.4f;
            float ry = 13.6f * squash;

            // Masa principal con pliegues.
            Silhouette body = new Silhouette(canvas.Width, canvas.Height);
            body.AddEllipse(cx, cy, rx, ry);
            body.AddEllipse(cx - 5f, cy + 6f, rx * 0.55f, ry * 0.45f);
            body.AddEllipse(cx + 6f, cy - 5f, rx * 0.52f, ry * 0.42f);

            PixelArt.PaintSilhouette(canvas, body, skin, 2, false, false);

            canvas.EllipseClipped(cx + 2f, cy - ry * 0.5f, rx * 0.92f, ry * 0.5f, skin.Shade, body);
            canvas.EllipseClipped(cx - rx * 0.2f, cy + ry * 0.25f, rx * 0.6f, ry * 0.45f, skin.Light, body);

            // Venas y pliegues.
            canvas.Line(new Vector2(cx - 11f, cy + 5f), new Vector2(cx - 5f, cy + 8f), 1.1f, skin.Shade);
            canvas.Line(new Vector2(cx - 8f, cy + 1f), new Vector2(cx - 2f, cy + 3f), 1f, skin.Shade);
            canvas.Line(new Vector2(cx + 7f, cy + 8f), new Vector2(cx + 11f, cy + 5f), 1.1f, skin.Shade);

            // Ojos pequeños y juntos.
            float eyeLx = cx + 2.5f;
            float eyeRx = cx + 8.4f;
            float eyeY = cy + 7.4f;

            if (pose.Hurt)
            {
                canvas.Line(new Vector2(eyeLx - 2.4f, eyeY - 2.2f), new Vector2(eyeLx + 2.2f, eyeY + 2f), 1.6f, eye);
                canvas.Line(new Vector2(eyeRx - 2.4f, eyeY - 2.2f), new Vector2(eyeRx + 2.2f, eyeY + 2f), 1.6f, eye);
            }
            else if (pose.Blink)
            {
                canvas.Line(new Vector2(eyeLx - 2.2f, eyeY), new Vector2(eyeLx + 2.2f, eyeY), 1.6f, eye);
                canvas.Line(new Vector2(eyeRx - 2.2f, eyeY), new Vector2(eyeRx + 2.2f, eyeY), 1.6f, eye);
            }
            else
            {
                canvas.Ellipse(eyeLx, eyeY, 2.4f, 2.8f, Pal.C(255, 248, 236));
                canvas.Ellipse(eyeLx + 0.3f, eyeY - 0.2f, 1.2f, 1.5f, eye);
                canvas.Ellipse(eyeRx, eyeY, 2.2f, 2.6f, Pal.C(255, 248, 236));
                canvas.Ellipse(eyeRx + 0.3f, eyeY - 0.2f, 1.1f, 1.4f, eye);
            }

            // Boca enorme.
            float open = Mathf.Clamp01(pose.Mouth);
            float mouthY = cy - 5.5f;
            float mouthRx = 9.2f;
            float mouthRy = 2.4f + open * 6.4f;

            canvas.Ellipse(cx + 2.5f, mouthY, mouthRx + 1.6f, mouthRy + 1.4f, skin.Outline);
            canvas.Ellipse(cx + 2.5f, mouthY, mouthRx, mouthRy, mouth);
            canvas.Ellipse(cx + 2.5f, mouthY - mouthRy * 0.38f, mouthRx * 0.6f, mouthRy * 0.4f, tongue);

            if (open > 0.25f)
            {
                // Dientes superiores e inferiores.
                for (int i = 0; i < 4; i++)
                {
                    float tx = cx + 2.5f + (i - 1.5f) * mouthRx * 0.42f;

                    canvas.Triangle(
                        new Vector2(tx - 1.2f, mouthY + mouthRy * 0.95f),
                        new Vector2(tx + 1.2f, mouthY + mouthRy * 0.95f),
                        new Vector2(tx, mouthY + mouthRy * 0.55f),
                        tooth);

                    canvas.Triangle(
                        new Vector2(tx - 1f, mouthY - mouthRy * 0.95f),
                        new Vector2(tx + 1f, mouthY - mouthRy * 0.95f),
                        new Vector2(tx, mouthY - mouthRy * 0.58f),
                        tooth);
                }
            }

            // Fosa nasal.
            canvas.Set(Mathf.RoundToInt(cx + 6f), Mathf.RoundToInt(cy + 3.4f), skin.Outline);
            canvas.Set(Mathf.RoundToInt(cx + 8f), Mathf.RoundToInt(cy + 3f), skin.Shade);

            if (pose.Glow > 0.5f)
                canvas.Ellipse(cx + 2.5f, mouthY, mouthRx * 0.5f, mouthRy * 0.3f,
                    Pal.Alpha(Pal.C(255, 120, 110), Mathf.RoundToInt(120 * pose.Glow)));
        }

        private static void DrawClotty(PixelCanvas canvas, EnemyPose pose)
        {
            Pal.Skin skin = new Pal.Skin(
                Pal.C(58, 14, 24),
                Pal.C(152, 44, 56),
                Pal.C(112, 26, 40),
                Pal.C(200, 82, 86));

            Color32 eye = Pal.C(250, 214, 86);
            Color32 pupil = Pal.C(44, 10, 18);
            Color32 crack = Pal.C(40, 8, 16);
            Color32 pus = Pal.C(214, 138, 118);

            float cx = 24f + pose.Dx + pose.Lean * 0.4f;
            float cy = 23f + pose.Dy;
            float squash = Mathf.Max(0.68f, pose.Squash);
            float rx = 14.6f;
            float ry = 13.2f * squash;

            // Bultos y púas.
            Silhouette body = new Silhouette(canvas.Width, canvas.Height);
            body.AddEllipse(cx, cy, rx, ry);
            body.AddEllipse(cx - 7f, cy - 4f, rx * 0.55f, ry * 0.5f);
            body.AddEllipse(cx + 7f, cy + 3f, rx * 0.5f, ry * 0.48f);

            for (int i = 0; i < 10; i++)
            {
                float angle = Mathf.PI * 2f * i / 10f + 0.2f;
                Vector2 root = new Vector2(cx + Mathf.Cos(angle) * rx * 0.92f, cy + Mathf.Sin(angle) * ry * 0.92f);
                Vector2 dir = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
                Vector2 perp = new Vector2(-dir.y, dir.x);
                float len = 2.6f + (i % 3) * 1.4f;

                body.AddTriangle(
                    root + perp * 2.6f,
                    root - perp * 2.6f,
                    root + dir * len);
            }

            PixelArt.PaintSilhouette(canvas, body, skin, 2, false, false);

            canvas.EllipseClipped(cx + 2f, cy - ry * 0.55f, rx * 0.95f, ry * 0.45f, skin.Shade, body);
            canvas.EllipseClipped(cx - rx * 0.25f, cy + ry * 0.2f, rx * 0.55f, ry * 0.45f, skin.Light, body);

            // Pústulas.
            canvas.Ellipse(cx - 7f, cy + 4f, 2.6f, 2.2f, skin.Shade);
            canvas.Ellipse(cx - 7.4f, cy + 4.6f, 1.3f, 1.1f, pus);
            canvas.Ellipse(cx + 8f, cy - 4.5f, 2.1f, 1.8f, skin.Shade);
            canvas.Ellipse(cx + 7.6f, cy - 4f, 1f, 0.9f, pus);
            canvas.Ellipse(cx - 1f, cy - 8f, 1.9f, 1.6f, skin.Shade);
            canvas.Ellipse(cx - 1.3f, cy - 7.5f, 0.9f, 0.8f, pus);

            // Ojos pequeños y malvados.
            float eyeY = cy + 5.5f;

            if (pose.Hurt)
            {
                canvas.Line(new Vector2(cx + 1.2f, eyeY - 1.8f), new Vector2(cx + 4.6f, eyeY + 1.6f), 1.5f, crack);
                canvas.Line(new Vector2(cx + 6.4f, eyeY - 1.8f), new Vector2(cx + 9.8f, eyeY + 1.6f), 1.5f, crack);
            }
            else
            {
                canvas.Ellipse(cx + 3f, eyeY, 2.6f, 2.2f, skin.Outline);
                canvas.Ellipse(cx + 3f, eyeY, 2f, 1.6f, eye);
                canvas.Ellipse(cx + 3.4f, eyeY - 0.2f, 0.9f, 1.1f, pupil);

                canvas.Ellipse(cx + 8.2f, eyeY, 2.4f, 2f, skin.Outline);
                canvas.Ellipse(cx + 8.2f, eyeY, 1.8f, 1.4f, eye);
                canvas.Ellipse(cx + 8.6f, eyeY - 0.2f, 0.8f, 1f, pupil);

                canvas.Line(new Vector2(cx + 0.5f, eyeY + 2.6f), new Vector2(cx + 5.4f, eyeY + 2.1f), 1.1f, skin.Outline);
                canvas.Line(new Vector2(cx + 6f, eyeY + 2.2f), new Vector2(cx + 10.4f, eyeY + 1.6f), 1.1f, skin.Outline);
            }

            // Grieta-boca.
            float open = Mathf.Clamp01(pose.Mouth);
            float mouthY = cy - 5f;

            canvas.Line(new Vector2(cx - 4.5f, mouthY + 1f), new Vector2(cx + 1f, mouthY - 1.5f), 1.8f, crack);
            canvas.Line(new Vector2(cx + 1f, mouthY - 1.5f), new Vector2(cx + 5.5f, mouthY + 1.5f), 1.8f, crack);
            canvas.Line(new Vector2(cx + 5.5f, mouthY + 1.5f), new Vector2(cx + 9.5f, mouthY - 1f), 1.8f, crack);

            if (open > 0.4f)
            {
                canvas.Ellipse(cx + 2.5f, mouthY - 0.4f, 5f, 1.2f + open * 2.2f, mouthY < cy ? Pal.C(40, 6, 14) : crack);
                canvas.Ellipse(cx + 2.5f, mouthY - 0.9f, 2.4f, 0.7f + open * 1f, Pal.C(196, 74, 86));
            }

            // Brillo al atacar.
            if (pose.Glow > 0.45f)
            {
                PixelArt.Glow(canvas, cx, cy, 9f, Pal.Alpha(Pal.C(255, 120, 90), Mathf.RoundToInt(90 * pose.Glow)), 2);
            }
        }

        private static void DrawHopper(PixelCanvas canvas, EnemyPose pose)
        {
            Pal.Skin skin = new Pal.Skin(
                Pal.C(28, 52, 30),
                Pal.C(112, 174, 86),
                Pal.C(78, 134, 60),
                Pal.C(164, 216, 124));

            Color32 eyeWhite = Pal.C(250, 250, 222);
            Color32 pupil = Pal.C(28, 36, 26);
            Color32 mouth = Pal.C(44, 24, 30);
            Color32 tongue = Pal.C(210, 104, 108);
            Color32 wart = Pal.C(88, 146, 66);

            // Salto extra durante el movimiento.
            float hop = Mathf.Abs(Mathf.Sin(pose.Leg)) * 3.4f;
            float squash = Mathf.Max(0.66f, pose.Squash);
            float cx = 24f + pose.Dx + pose.Lean * 0.4f;
            float cy = 18f + pose.Dy + hop;
            float rx = 13.2f;
            float ry = 10.4f * squash;

            // Pata trasera plegada.
            Vector2 hip = new Vector2(cx - 8f, cy - 2f);
            Vector2 knee = new Vector2(cx - 15f, cy + 2f + Mathf.Sin(pose.Leg) * 1.2f);
            Vector2 backFoot = new Vector2(cx - 10f, 4.6f + pose.Dy * 0.2f);
            Limb(canvas, hip, knee, 4f, skin);
            Limb(canvas, knee, backFoot, 3.4f, skin);
            Foot(canvas, backFoot + new Vector2(1.5f, 0f), 5.2f, 2.2f, skin);

            // Pata delantera.
            Vector2 frontHip = new Vector2(cx + 5f, cy - 4f);
            Vector2 frontFoot = new Vector2(cx + 9f + Mathf.Sin(pose.Leg) * 1.4f, 4.6f);
            Limb(canvas, frontHip, frontFoot, 3.4f, skin);
            Foot(canvas, frontFoot + new Vector2(1f, 0f), 4.6f, 2f, skin);

            // Cuerpo y cabeza.
            Silhouette body = new Silhouette(canvas.Width, canvas.Height);
            body.AddEllipse(cx, cy, rx, ry);
            body.AddEllipse(cx + 7f, cy + 7.5f, 8.2f, 7.4f);

            PixelArt.PaintSilhouette(canvas, body, skin, 2, false, false);

            canvas.EllipseClipped(cx + 2f, cy - ry * 0.6f, rx * 0.9f, ry * 0.45f, skin.Shade, body);
            canvas.EllipseClipped(cx + 5f, cy + 7f, 6f, 3.4f, skin.Shade, body);
            canvas.EllipseClipped(cx - 4f, cy + ry * 0.25f, rx * 0.45f, ry * 0.4f, skin.Light, body);
            canvas.EllipseClipped(cx + 6f, cy + 10f, 4.2f, 2.6f, skin.Light, body);

            // Verrugas.
            canvas.Ellipse(cx - 6f, cy + 3.5f, 1.5f, 1.2f, wart);
            canvas.Ellipse(cx - 2f, cy + 6f, 1.1f, 0.9f, wart);
            canvas.Ellipse(cx + 1f, cy - 2f, 1.2f, 1f, wart);

            // Ojo grande.
            float eyeX = cx + 10f;
            float eyeY = cy + 10f;

            if (pose.Hurt)
            {
                canvas.Line(new Vector2(eyeX - 3.6f, eyeY - 3.2f), new Vector2(eyeX + 3.4f, eyeY + 3f), 1.8f, pupil);
                canvas.Line(new Vector2(eyeX + 3.6f, eyeY - 3.2f), new Vector2(eyeX - 3.4f, eyeY + 3f), 1.8f, pupil);
            }
            else if (pose.Blink)
            {
                canvas.Line(new Vector2(eyeX - 4f, eyeY), new Vector2(eyeX + 4f, eyeY - 0.6f), 1.9f, pupil);
            }
            else
            {
                canvas.Ellipse(eyeX, eyeY, 4.4f, 4.8f, skin.Outline);
                canvas.Ellipse(eyeX, eyeY, 3.6f, 4f, eyeWhite);
                canvas.Ellipse(eyeX + 0.6f, eyeY - 0.4f, 2f, 2.6f, pupil);
                canvas.Set(Mathf.RoundToInt(eyeX - 1.2f), Mathf.RoundToInt(eyeY + 1.8f), Pal.C(255, 255, 255));
            }

            // Ceja enfadada.
            canvas.Line(new Vector2(eyeX - 4.6f, eyeY + 3.4f), new Vector2(eyeX + 2.6f, eyeY + 4.4f), 1.6f, skin.Outline);

            // Boca ancha.
            float open = Mathf.Clamp01(pose.Mouth);
            float mouthY = cy + 3.5f;

            canvas.Line(new Vector2(cx + 7f, mouthY + 0.8f), new Vector2(cx + 14f, mouthY + 1.2f), 1.6f, skin.Outline);
            canvas.Line(new Vector2(cx + 14f, mouthY + 1.2f), new Vector2(cx + 17f, mouthY - 0.6f), 1.6f, skin.Outline);

            if (open > 0.3f)
            {
                float mouthRy = 0.9f + open * 2.6f;
                canvas.Ellipse(cx + 12f, mouthY - 0.4f, 4.6f, mouthRy, mouth);
                canvas.Ellipse(cx + 12f, mouthY - 0.4f - mouthRy * 0.3f, 2.6f, mouthRy * 0.4f, tongue);
            }

            // Vientre claro.
            canvas.EllipseClipped(cx + 1f, cy - 3.5f, rx * 0.6f, ry * 0.5f, Pal.C(206, 232, 158), body);
        }

        private static void DrawCharger(PixelCanvas canvas, EnemyPose pose)
        {
            Pal.Skin skin = new Pal.Skin(
                Pal.C(48, 20, 22),
                Pal.C(150, 68, 58),
                Pal.C(112, 42, 40),
                Pal.C(198, 108, 88));

            Color32 tusk = Pal.C(242, 232, 204);
            Color32 hoof = Pal.C(62, 38, 40);
            Color32 eyeWhite = Pal.C(250, 240, 214);
            Color32 pupil = Pal.C(36, 18, 22);

            float squash = Mathf.Max(0.7f, pose.Squash);
            float cx = 22f + pose.Dx + pose.Lean * 0.5f;
            float cy = 19f + pose.Dy;
            float rx = 15.4f;
            float ry = 10.4f * squash;

            // Patas.
            float step = Mathf.Sin(pose.Leg) * 2.2f;
            Color32 legSkin = Pal.C(126, 52, 46);

            for (int i = 0; i < 4; i++)
            {
                float lx = cx - 10f + i * 7f + (i % 2 == 0 ? step : -step);
                Limb(canvas,
                    new Vector2(lx, cy - ry * 0.6f),
                    new Vector2(lx + (i % 2 == 0 ? 1f : -1f), 4.6f),
                    3.2f,
                    new Pal.Skin(skin.Outline, legSkin, Pal.Darken(legSkin, 0.2f), Pal.Lighten(legSkin, 0.2f)));
                canvas.Ellipse(lx + 0.5f, 4f, 2.6f, 1.6f, hoof);
            }

            // Cola.
            canvas.Line(new Vector2(cx - rx + 1f, cy + 3f), new Vector2(cx - rx - 4f, cy + 6f), 1.6f, skin.Outline);
            canvas.Line(new Vector2(cx - rx - 4f, cy + 6f), new Vector2(cx - rx - 3f, cy + 9f), 1.4f, skin.Outline);

            // Cuerpo y cabeza de jabalí.
            Silhouette body = new Silhouette(canvas.Width, canvas.Height);
            body.AddEllipse(cx, cy, rx, ry);
            body.AddEllipse(cx + 12f, cy + 1f, 9.2f, 8.6f * squash);
            body.AddEllipse(cx + 17f, cy - 1.5f, 5f, 4f);

            PixelArt.PaintSilhouette(canvas, body, skin, 2, false, false);

            canvas.EllipseClipped(cx - 1f, cy - ry * 0.6f, rx * 0.95f, ry * 0.45f, skin.Shade, body);
            canvas.EllipseClipped(cx + 13f, cy - 2f, 8f, 5.5f, skin.Shade, body);
            canvas.EllipseClipped(cx + 2f, cy + ry * 0.3f, rx * 0.6f, ry * 0.4f, skin.Light, body);
            canvas.EllipseClipped(cx + 13f, cy + 5f, 5.5f, 2.8f, skin.Light, body);

            // Cerdas del lomo.
            for (int i = 0; i < 4; i++)
            {
                float bx = cx - 8f + i * 5.5f;
                canvas.Line(new Vector2(bx, cy + ry - 1f), new Vector2(bx - 1.5f, cy + ry + 3.4f), 1.3f, skin.Outline);
            }

            // Oreja.
            canvas.Triangle(
                new Vector2(cx + 10f, cy + 8f),
                new Vector2(cx + 14f, cy + 14f),
                new Vector2(cx + 17f, cy + 7f),
                skin.Outline);
            canvas.Triangle(
                new Vector2(cx + 11.5f, cy + 8.2f),
                new Vector2(cx + 14f, cy + 12f),
                new Vector2(cx + 15.5f, cy + 7.6f),
                Pal.C(170, 82, 72));

            // Ojo.
            float eyeX = cx + 14f;
            float eyeY = cy + 5.4f;

            if (pose.Hurt)
            {
                canvas.Line(new Vector2(eyeX - 2.6f, eyeY - 2.4f), new Vector2(eyeX + 2.4f, eyeY + 2.2f), 1.7f, pupil);
                canvas.Line(new Vector2(eyeX + 2.6f, eyeY - 2.4f), new Vector2(eyeX - 2.4f, eyeY + 2.2f), 1.7f, pupil);
            }
            else
            {
                canvas.Ellipse(eyeX, eyeY, 2.6f, 2.8f, skin.Outline);
                canvas.Ellipse(eyeX, eyeY, 1.9f, 2.1f, eyeWhite);
                canvas.Ellipse(eyeX + 0.4f, eyeY - 0.2f, 1.1f, 1.4f, pupil);
                canvas.Line(new Vector2(eyeX - 4f, eyeY + 3.2f), new Vector2(eyeX + 2.6f, eyeY + 2.4f), 1.8f, skin.Outline);
            }

            // Hocico y colmillos.
            canvas.Ellipse(cx + 19f, cy - 1.5f, 3.6f, 3f, skin.Outline);
            canvas.Ellipse(cx + 19f, cy - 1.5f, 2.6f, 2f, Pal.C(196, 116, 104));
            canvas.Set(Mathf.RoundToInt(cx + 19f), Mathf.RoundToInt(cy - 2f), Pal.C(70, 34, 36));
            canvas.Set(Mathf.RoundToInt(cx + 21f), Mathf.RoundToInt(cy - 2f), Pal.C(70, 34, 36));

            canvas.Triangle(
                new Vector2(cx + 17f, cy - 4f),
                new Vector2(cx + 20f, cy - 4.5f),
                new Vector2(cx + 18.5f, cy - 8f),
                tusk);
            canvas.Triangle(
                new Vector2(cx + 22f, cy - 3.5f),
                new Vector2(cx + 24.5f, cy - 2.8f),
                new Vector2(cx + 23.5f, cy - 6.4f),
                tusk);

            if (pose.Glow > 0.4f)
            {
                canvas.Line(new Vector2(cx + 25f, cy + 3f), new Vector2(cx + 29f, cy + 4f), 1.2f,
                    Pal.Alpha(Pal.C(255, 196, 120), Mathf.RoundToInt(200 * pose.Glow)));
                canvas.Line(new Vector2(cx + 25f, cy - 2f), new Vector2(cx + 28f, cy - 1f), 1.2f,
                    Pal.Alpha(Pal.C(255, 196, 120), Mathf.RoundToInt(200 * pose.Glow)));
            }
        }

        private static void DrawSpinner(PixelCanvas canvas, EnemyPose pose)
        {
            Pal.Skin skin = new Pal.Skin(
                Pal.C(28, 30, 40),
                Pal.C(104, 112, 130),
                Pal.C(72, 78, 96),
                Pal.C(154, 164, 184));

            Color32 eyeWhite = Pal.C(250, 236, 202);
            Color32 iris = Pal.C(228, 92, 58);
            Color32 pupil = Pal.C(34, 20, 28);
            Color32 rivet = Pal.C(56, 60, 74);

            float cx = 24f + pose.Dx;
            float cy = 24f + pose.Dy;
            float squash = Mathf.Max(0.72f, pose.Squash);
            float r = 11.6f;

            // Estela de giro.
            if (pose.Glow > 0.25f || Mathf.Abs(pose.Lean) > 0.3f)
            {
                Color32 trail = Pal.Alpha(Pal.C(190, 204, 224), Mathf.RoundToInt(90 + pose.Glow * 90));
                canvas.Line(new Vector2(cx - 17f, cy + 7f), new Vector2(cx - 12f, cy + 10f), 1.6f, trail);
                canvas.Line(new Vector2(cx - 19f, cy), new Vector2(cx - 13f, cy + 1f), 1.6f, trail);
                canvas.Line(new Vector2(cx - 17f, cy - 8f), new Vector2(cx - 12f, cy - 8f), 1.6f, trail);
            }

            // Corona de púas.
            Silhouette body = new Silhouette(canvas.Width, canvas.Height);
            body.AddEllipse(cx, cy, r, r * squash);

            for (int i = 0; i < 10; i++)
            {
                float angle = Mathf.PI * 2f * i / 10f - Mathf.PI * 0.5f;
                Vector2 dir = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
                Vector2 perp = new Vector2(-dir.y, dir.x);
                Vector2 root = new Vector2(cx, cy) + dir * (r * 0.9f);

                body.AddTriangle(
                    root + perp * 3.2f,
                    root - perp * 3.2f,
                    root + dir * (5.2f + (i % 2) * 1.4f));
            }

            PixelArt.PaintSilhouette(canvas, body, skin, 2, false, false);

            canvas.EllipseClipped(cx + 2f, cy - r * 0.55f, r * 0.9f, r * 0.45f, skin.Shade, body);
            canvas.EllipseClipped(cx - r * 0.35f, cy + r * 0.3f, r * 0.5f, r * 0.4f, skin.Light, body);

            // Remaches.
            for (int i = 0; i < 4; i++)
            {
                float angle = Mathf.PI * 2f * i / 4f + Mathf.PI * 0.25f;
                canvas.Circle(cx + Mathf.Cos(angle) * 7.6f, cy + Mathf.Sin(angle) * 7.6f, 1.5f, rivet);
            }

            // Ojo central.
            float eyeR = 5.4f + pose.Glow * 1.1f;

            if (pose.Hurt)
            {
                canvas.Line(new Vector2(cx - 4.4f, cy - 4.2f), new Vector2(cx + 4.2f, cy + 4f), 2f, pupil);
                canvas.Line(new Vector2(cx + 4.4f, cy - 4.2f), new Vector2(cx - 4.2f, cy + 4f), 2f, pupil);
            }
            else
            {
                canvas.Circle(cx, cy, eyeR + 1.6f, skin.Outline);
                canvas.Circle(cx, cy, eyeR, eyeWhite);
                canvas.Circle(cx + 0.6f, cy - 0.3f, eyeR * 0.62f, iris);
                canvas.Circle(cx + 0.8f, cy - 0.4f, eyeR * 0.34f, pupil);
                canvas.Set(Mathf.RoundToInt(cx - 1.6f), Mathf.RoundToInt(cy + 2.2f), Pal.C(255, 255, 255));
            }

            if (pose.Glow > 0.4f)
                PixelArt.Glow(canvas, cx, cy, 13f, Pal.Alpha(Pal.C(255, 150, 90), Mathf.RoundToInt(120 * pose.Glow)), 2);
        }

        private static void DrawMulligan(PixelCanvas canvas, EnemyPose pose)
        {
            Pal.Skin skin = new Pal.Skin(
                Pal.C(40, 50, 24),
                Pal.C(132, 164, 82),
                Pal.C(98, 126, 56),
                Pal.C(178, 206, 118));

            Color32 eyeWhite = Pal.C(246, 244, 212);
            Color32 pupil = Pal.C(34, 34, 24);
            Color32 mouth = Pal.C(52, 30, 28);
            Color32 tooth = Pal.C(238, 226, 168);
            Color32 wart = Pal.C(104, 136, 60);

            float squash = Mathf.Max(0.66f, pose.Squash);
            float cx = 24f + pose.Dx + pose.Lean * 0.4f;
            float cy = 20f + pose.Dy;
            float rx = 15.6f;
            float ry = 13.2f * squash;

            // Patitas.
            Vector2 leftFoot = new Vector2(cx - 8f, 4.6f);
            Vector2 rightFoot = new Vector2(cx + 7f, 4.6f);
            Limb(canvas, new Vector2(cx - 6f, cy - ry * 0.55f), leftFoot, 3.4f, skin);
            Limb(canvas, new Vector2(cx + 5f, cy - ry * 0.55f), rightFoot, 3.4f, skin);
            Foot(canvas, leftFoot + new Vector2(1f, 0f), 4.2f, 2f, skin);
            Foot(canvas, rightFoot + new Vector2(1f, 0f), 4.2f, 2f, skin);

            // Masa bulbosa.
            Silhouette body = new Silhouette(canvas.Width, canvas.Height);
            body.AddEllipse(cx, cy, rx, ry);
            body.AddEllipse(cx - 7f, cy + 5f, rx * 0.5f, ry * 0.48f);
            body.AddEllipse(cx + 7f, cy - 3f, rx * 0.48f, ry * 0.5f);

            PixelArt.PaintSilhouette(canvas, body, skin, 2, false, false);

            canvas.EllipseClipped(cx + 2f, cy - ry * 0.58f, rx * 0.95f, ry * 0.42f, skin.Shade, body);
            canvas.EllipseClipped(cx - rx * 0.2f, cy + ry * 0.25f, rx * 0.55f, ry * 0.45f, skin.Light, body);

            // Verrugas y pliegues.
            canvas.Ellipse(cx - 9f, cy + 2.5f, 2.2f, 1.8f, wart);
            canvas.Ellipse(cx + 9f, cy + 5f, 1.8f, 1.5f, wart);
            canvas.Ellipse(cx - 3f, cy + 9.5f, 1.5f, 1.2f, wart);
            canvas.Line(new Vector2(cx - 12f, cy - 4f), new Vector2(cx - 6f, cy - 6.5f), 1.1f, skin.Shade);
            canvas.Line(new Vector2(cx + 6f, cy - 8f), new Vector2(cx + 12f, cy - 5f), 1.1f, skin.Shade);

            // Tres ojos torcidos.
            float[] eyeX = { cx + 1.5f, cx + 7.6f, cx - 4.2f };
            float[] eyeY = { cy + 6.4f, cy + 8.4f, cy + 8.8f };

            for (int i = 0; i < 3; i++)
            {
                if (pose.Hurt)
                {
                    canvas.Line(new Vector2(eyeX[i] - 2f, eyeY[i] - 1.8f), new Vector2(eyeX[i] + 1.8f, eyeY[i] + 1.6f), 1.4f, pupil);
                    continue;
                }

                float eyeR = i == 2 ? 1.7f : 2.2f;
                canvas.Ellipse(eyeX[i], eyeY[i], eyeR + 1f, eyeR + 1.1f, skin.Outline);
                canvas.Ellipse(eyeX[i], eyeY[i], eyeR, eyeR * 1.05f, eyeWhite);
                canvas.Ellipse(eyeX[i] + 0.3f, eyeY[i] - 0.2f, eyeR * 0.55f, eyeR * 0.65f, pupil);
            }

            // Boca ancha.
            float open = Mathf.Clamp01(pose.Mouth);
            float mouthY = cy - 4.5f;
            float mouthRx = 8.6f;
            float mouthRy = 1.6f + open * 4.2f;

            canvas.Ellipse(cx + 1f, mouthY, mouthRx + 1.4f, mouthRy + 1.2f, skin.Outline);
            canvas.Ellipse(cx + 1f, mouthY, mouthRx, mouthRy, mouth);

            if (open > 0.3f)
            {
                for (int i = 0; i < 5; i++)
                {
                    float tx = cx + 1f + (i - 2f) * mouthRx * 0.36f;
                    canvas.Triangle(
                        new Vector2(tx - 1f, mouthY + mouthRy * 0.9f),
                        new Vector2(tx + 1f, mouthY + mouthRy * 0.9f),
                        new Vector2(tx, mouthY + mouthRy * 0.35f),
                        tooth);
                }
            }

            // Hinchazón previa a la separación.
            if (pose.Glow > 0.4f)
                PixelArt.Glow(canvas, cx, cy, 15f, Pal.Alpha(Pal.C(190, 240, 120), Mathf.RoundToInt(95 * pose.Glow)), 2);
        }

        private static void DrawBoomer(PixelCanvas canvas, EnemyPose pose)
        {
            Pal.Skin skin = pose.Hurt
                ? new Pal.Skin(Pal.C(50, 30, 34), Pal.C(216, 216, 222), Pal.C(180, 180, 192), Pal.C(244, 244, 248))
                : new Pal.Skin(
                    Pal.C(20, 20, 28),
                    Pal.C(64, 66, 80),
                    Pal.C(44, 46, 58),
                    Pal.C(104, 108, 126));

            Color32 eyeWhite = Pal.C(250, 244, 226);
            Color32 pupil = Pal.C(32, 20, 26);
            Color32 cap = Pal.C(120, 104, 88);
            Color32 fuse = Pal.C(164, 136, 94);
            Color32 spark = Pal.C(255, 206, 86);
            Color32 sparkHot = Pal.C(255, 248, 202);

            float squash = Mathf.Max(0.68f, pose.Squash);
            float cx = 24f + pose.Dx + pose.Lean * 0.4f;
            float cy = 22f + pose.Dy;
            float r = 12.6f;

            // Mecha y chispa.
            Vector2 fuseBase = new Vector2(cx + 3f, cy + r - 1f);
            Vector2 fuseTip = new Vector2(cx + 7f, cy + r + 5.4f);

            canvas.Line(fuseBase, fuseTip, 2.6f, skin.Outline);
            canvas.Line(fuseBase, fuseTip, 1.4f, fuse);

            float sparkR = 2.2f + pose.Glow * 2.4f;
            canvas.Circle(fuseTip.x, fuseTip.y, sparkR + 1.2f, Pal.Alpha(Pal.C(255, 150, 60), 90));
            canvas.Circle(fuseTip.x, fuseTip.y, sparkR, spark);
            canvas.Circle(fuseTip.x, fuseTip.y, sparkR * 0.55f, sparkHot);

            // Cuerpo esférico.
            Silhouette body = new Silhouette(canvas.Width, canvas.Height);
            body.AddEllipse(cx, cy, r * (1f + pose.Glow * 0.05f), r * squash * (1f + pose.Glow * 0.05f));

            PixelArt.PaintSilhouette(canvas, body, skin, 2, false, false);

            canvas.EllipseClipped(cx + 2f, cy - r * 0.55f, r * 0.95f, r * 0.45f, skin.Shade, body);
            canvas.EllipseClipped(cx - r * 0.35f, cy + r * 0.32f, r * 0.5f, r * 0.36f, skin.Light, body);

            // Banda metálica y remaches.
            canvas.Rect(Mathf.RoundToInt(cx - 11f), Mathf.RoundToInt(cy + 6f), Mathf.RoundToInt(cx + 10f), Mathf.RoundToInt(cy + 8f), cap);
            canvas.Line(new Vector2(cx - 9f, cy + 7f), new Vector2(cx + 9f, cy + 7f), 1f, Pal.Darken(cap, 0.25f));
            canvas.Circle(cx - 8f, cy + 7f, 1.2f, Pal.Darken(cap, 0.3f));
            canvas.Circle(cx + 8f, cy + 7f, 1.2f, Pal.Darken(cap, 0.3f));

            // Ojos enfadados.
            float eyeY = cy + 2.4f;

            if (pose.Hurt)
            {
                canvas.Line(new Vector2(cx - 7.4f, eyeY - 2f), new Vector2(cx - 2.4f, eyeY + 2f), 1.8f, pupil);
                canvas.Line(new Vector2(cx - 7.4f, eyeY + 2f), new Vector2(cx - 2.4f, eyeY - 2f), 1.8f, pupil);
                canvas.Line(new Vector2(cx + 1.4f, eyeY - 2f), new Vector2(cx + 6.4f, eyeY + 2f), 1.8f, pupil);
                canvas.Line(new Vector2(cx + 1.4f, eyeY + 2f), new Vector2(cx + 6.4f, eyeY - 2f), 1.8f, pupil);
            }
            else
            {
                canvas.Ellipse(cx - 5f, eyeY, 3f, 3.2f, skin.Outline);
                canvas.Ellipse(cx - 5f, eyeY, 2.3f, 2.5f, eyeWhite);
                canvas.Ellipse(cx - 4.5f, eyeY - 0.2f, 1.3f, 1.6f, pupil);

                canvas.Ellipse(cx + 3.8f, eyeY - 0.2f, 2.7f, 2.9f, skin.Outline);
                canvas.Ellipse(cx + 3.8f, eyeY - 0.2f, 2f, 2.2f, eyeWhite);
                canvas.Ellipse(cx + 4.2f, eyeY - 0.4f, 1.1f, 1.4f, pupil);

                canvas.Line(new Vector2(cx - 8f, eyeY + 4f), new Vector2(cx - 2f, eyeY + 3.2f), 1.6f, skin.Outline);
                canvas.Line(new Vector2(cx + 1f, eyeY + 3.2f), new Vector2(cx + 6.6f, eyeY + 4f), 1.6f, skin.Outline);
            }

            // Grietas incandescentes.
            if (pose.Glow > 0.45f)
            {
                Color32 hot = Pal.Alpha(Pal.C(255, 130, 60), Mathf.RoundToInt(120 + pose.Glow * 120));
                canvas.Line(new Vector2(cx - 6f, cy + 10f), new Vector2(cx - 3f, cy + 5f), 1.2f, hot);
                canvas.Line(new Vector2(cx - 3f, cy + 5f), new Vector2(cx - 6f, cy + 1f), 1.2f, hot);
                canvas.Line(new Vector2(cx + 4f, cy + 9f), new Vector2(cx + 7f, cy + 5f), 1.2f, hot);
                canvas.Line(new Vector2(cx + 7f, cy + 5f), new Vector2(cx + 4f, cy + 1f), 1.2f, hot);

                PixelArt.Glow(canvas, cx, cy, 15f, Pal.Alpha(spark, Mathf.RoundToInt(80 * pose.Glow)), 2);
            }
        }

        private static void DrawKnight(PixelCanvas canvas, EnemyPose pose)
        {
            Pal.Skin steel = new Pal.Skin(
                Pal.C(26, 30, 42),
                Pal.C(126, 138, 160),
                Pal.C(92, 102, 124),
                Pal.C(184, 196, 216));

            Color32 gold = Pal.C(232, 190, 82);
            Color32 goldDark = Pal.C(172, 128, 42);
            Color32 plume = Pal.C(198, 58, 66);
            Color32 plumeDark = Pal.C(148, 36, 48);
            Color32 visor = Pal.C(18, 20, 30);
            Color32 glow = Pal.C(132, 244, 255);
            Color32 leather = Pal.C(92, 64, 52);

            float squash = Mathf.Max(0.7f, pose.Squash);
            float cx = 22f + pose.Dx + pose.Lean * 0.45f;
            float dy = pose.Dy;
            float torsoCy = 18f * squash + 7f + dy;
            float headCx = cx + 3.2f + pose.Lean * 0.5f;
            float headCy = torsoCy + 12.5f;
            float headR = 8.6f;

            // Piernas y escarpes.
            float step = Mathf.Sin(pose.Leg) * 2f;
            Vector2 leftFoot = new Vector2(cx - 5f + step, 4.6f + dy * 0.2f);
            Vector2 rightFoot = new Vector2(cx + 6f - step, 4.6f + dy * 0.2f);
            Limb(canvas, new Vector2(cx - 4f, torsoCy - 8f), leftFoot, 3.8f, steel);
            Limb(canvas, new Vector2(cx + 5f, torsoCy - 8f), rightFoot, 3.8f, steel);
            canvas.Ellipse(leftFoot.x + 1.4f, 4.2f, 4.2f, 2.2f, steel.Outline);
            canvas.Ellipse(leftFoot.x + 1.4f, 4.2f, 3.2f, 1.4f, steel.Shade);
            canvas.Ellipse(rightFoot.x + 1.4f, 4.2f, 4.2f, 2.2f, steel.Outline);
            canvas.Ellipse(rightFoot.x + 1.4f, 4.2f, 3.2f, 1.4f, steel.Shade);

            // Escudo a la espalda (izquierda).
            Vector2 shieldC = new Vector2(cx - 12.5f, torsoCy + 1f);
            Silhouette shield = new Silhouette(canvas.Width, canvas.Height);
            shield.AddCircle(shieldC.x, shieldC.y + 1f, 7.4f);
            shield.AddTriangle(
                new Vector2(shieldC.x - 7.4f, shieldC.y + 1f),
                new Vector2(shieldC.x + 7.4f, shieldC.y + 1f),
                new Vector2(shieldC.x, shieldC.y - 8f));

            PixelArt.PaintSilhouette(canvas, shield, new Pal.Skin(steel.Outline, Pal.C(78, 88, 108), Pal.C(58, 66, 84), Pal.C(112, 124, 146)), 2, false, false);
            canvas.Circle(shieldC.x, shieldC.y + 1f, 2.4f, gold);
            canvas.Circle(shieldC.x, shieldC.y + 1f, 1.2f, goldDark);
            canvas.Line(new Vector2(shieldC.x, shieldC.y + 7f), new Vector2(shieldC.x, shieldC.y - 5f), 1f, goldDark);

            // Torso y yelmo.
            Silhouette body = new Silhouette(canvas.Width, canvas.Height);
            body.AddEllipse(cx, torsoCy, 10f, 10.5f * squash);
            body.AddEllipse(cx - 3f, torsoCy + 7f, 8f, 6f);
            body.AddRect(
                Mathf.RoundToInt(cx - 9f),
                Mathf.RoundToInt(torsoCy - 7f),
                Mathf.RoundToInt(cx + 9f),
                Mathf.RoundToInt(torsoCy + 7f));
            body.AddCircle(headCx, headCy, headR);

            PixelArt.PaintSilhouette(canvas, body, steel, 2, false, false);

            canvas.EllipseClipped(cx + 2f, torsoCy - 5.5f, 9f, 5f, steel.Shade, body);
            canvas.EllipseClipped(cx - 2f, torsoCy + 6f, 7f, 4.4f, steel.Light, body);
            canvas.EllipseClipped(headCx - 2f, headCy + headR * 0.35f, headR * 0.6f, headR * 0.35f, steel.Light, body);
            canvas.EllipseClipped(headCx + 1f, headCy - headR * 0.55f, headR * 0.9f, headR * 0.4f, steel.Shade, body);

            // Peto y cinturón.
            canvas.Line(new Vector2(cx - 7f, torsoCy + 4f), new Vector2(cx + 7f, torsoCy + 4f), 1.2f, steel.Outline);
            canvas.Rect(Mathf.RoundToInt(cx - 8f), Mathf.RoundToInt(torsoCy - 5f), Mathf.RoundToInt(cx + 8f), Mathf.RoundToInt(torsoCy - 3f), leather);
            canvas.Rect(Mathf.RoundToInt(cx - 2f), Mathf.RoundToInt(torsoCy - 5f), Mathf.RoundToInt(cx + 1f), Mathf.RoundToInt(torsoCy - 3f), gold);

            // Hombreras.
            canvas.Ellipse(cx - 8.5f, torsoCy + 6f, 4.6f, 3.4f, steel.Outline);
            canvas.Ellipse(cx - 8.5f, torsoCy + 6f, 3.6f, 2.6f, steel.Body);
            canvas.Ellipse(cx - 9f, torsoCy + 6.6f, 2f, 1.2f, steel.Light);

            // Visor.
            canvas.Rect(
                Mathf.RoundToInt(headCx - 1f),
                Mathf.RoundToInt(headCy - 1f),
                Mathf.RoundToInt(headCx + headR + 1f),
                Mathf.RoundToInt(headCy + 2.5f),
                visor);

            if (!pose.Hurt)
            {
                Color32 eyeGlow = Pal.Alpha(glow, 170 + Mathf.RoundToInt(pose.Glow * 80));
                canvas.Line(new Vector2(headCx + 3f, headCy + 1f), new Vector2(headCx + 6.4f, headCy + 0.6f), 1.4f, eyeGlow);
                canvas.Line(new Vector2(headCx - 0.4f, headCy + 0.6f), new Vector2(headCx + 1.6f, headCy + 0.5f), 1.2f, Pal.Alpha(glow, 150));
            }

            // Cresta y remate del yelmo.
            canvas.Line(new Vector2(headCx, headCy + headR - 1f), new Vector2(headCx - 1f, headCy + headR + 3f), 2f, gold);
            canvas.Line(new Vector2(headCx - 1f, headCy + headR + 1f), new Vector2(headCx - 9f, headCy + headR + 3.5f), 2.4f, steel.Outline);
            canvas.Line(new Vector2(headCx - 1f, headCy + headR + 1f), new Vector2(headCx - 8f, headCy + headR + 2.5f), 1.4f, plume);
            canvas.Line(new Vector2(headCx - 4f, headCy + headR + 2.4f), new Vector2(headCx - 6f, headCy + headR - 1f), 1.4f, plumeDark);
            canvas.Set(Mathf.RoundToInt(headCx - 1f), Mathf.RoundToInt(headCy + headR + 3f), gold);

            // Espada (brazo derecho).
            Vector2 hand = new Vector2(cx + 12f + pose.Arm * 1.6f, torsoCy + 2f + pose.Arm * 2.2f);
            Limb(canvas, new Vector2(cx + 7f, torsoCy + 5f), hand, 3.2f, steel);
            Hand(canvas, hand, 2.4f, steel);

            if (pose.Glow > 0.35f || pose.Arm > 0.5f)
            {
                float tilt = Mathf.Lerp(0.2f, 0.8f, Mathf.Clamp01(pose.Arm * 0.5f));
                Vector2 tip = hand + new Vector2(10f, 4f + tilt * 3f);
                canvas.Line(hand, tip, 3.4f, steel.Outline);
                canvas.Line(hand, tip, 2f, Pal.C(196, 206, 226));
                canvas.Line(hand + new Vector2(-1f, 2f), hand + new Vector2(1f, -2f), 2.4f, gold);
                canvas.Line(hand, tip, 0.8f, Pal.C(255, 255, 255));
            }
            else
            {
                Vector2 tip = hand + new Vector2(-1f, -10f);
                canvas.Line(hand, tip, 3.4f, steel.Outline);
                canvas.Line(hand, tip, 1.8f, Pal.C(196, 206, 226));
            }
        }

        private static void DrawGhost(PixelCanvas canvas, EnemyPose pose)
        {
            Pal.Skin skin = new Pal.Skin(
                Pal.C(36, 64, 82),
                Pal.C(204, 234, 240),
                Pal.C(160, 202, 214),
                Pal.C(244, 252, 252));

            Color32 socket = Pal.C(32, 44, 62);
            Color32 pupil = Pal.C(224, 248, 255);
            Color32 mouth = Pal.C(40, 52, 70);

            float cx = 24f + pose.Dx + pose.Lean * 0.5f;
            float cy = 27f + pose.Dy;
            float squash = Mathf.Max(0.72f, pose.Squash);
            float r = 11.4f;
            float wave = Mathf.Sin(pose.Leg) * 2f;

            // Brazos ondeantes.
            Color32 armColor = Pal.Alpha(skin.Body, 235);
            canvas.Line(new Vector2(cx - 9f, cy + 2f), new Vector2(cx - 16f, cy + 6f - pose.Arm * 2f), 3.2f, skin.Outline);
            canvas.Line(new Vector2(cx - 9f, cy + 2f), new Vector2(cx - 15f, cy + 5.5f - pose.Arm * 2f), 2.2f, armColor);
            canvas.Line(new Vector2(cx + 9f, cy + 2f), new Vector2(cx + 16f, cy + 6f + pose.Arm * 2f), 3.2f, skin.Outline);
            canvas.Line(new Vector2(cx + 9f, cy + 2f), new Vector2(cx + 15f, cy + 5.5f + pose.Arm * 2f), 2.2f, armColor);

            // Cuerpo con cola ondulada.
            Silhouette body = new Silhouette(canvas.Width, canvas.Height);
            body.AddCircle(cx, cy, r * squash);
            body.AddRect(
                Mathf.RoundToInt(cx - r),
                Mathf.RoundToInt(cy - 10f),
                Mathf.RoundToInt(cx + r),
                Mathf.RoundToInt(cy + 2f));
            body.AddCircle(cx - 7f + wave, cy - 12f, 4.6f);
            body.AddCircle(cx + 1f, cy - 14f - wave * 0.5f, 4.8f);
            body.AddCircle(cx + 8f - wave, cy - 12f, 4.4f);

            PixelArt.PaintSilhouette(canvas, body, skin, 2, false, false);

            canvas.EllipseClipped(cx + 1f, cy - r * 0.55f, r * 0.9f, r * 0.4f, skin.Shade, body);
            canvas.EllipseClipped(cx - r * 0.25f, cy + r * 0.3f, r * 0.6f, r * 0.4f, skin.Light, body);

            // Ojos huecos.
            float eyeY = cy + 2.4f;

            if (pose.Hurt)
            {
                canvas.Line(new Vector2(cx - 7f, eyeY - 3f), new Vector2(cx - 1.5f, eyeY + 2.6f), 1.8f, socket);
                canvas.Line(new Vector2(cx - 7f, eyeY + 2.6f), new Vector2(cx - 1.5f, eyeY - 3f), 1.8f, socket);
                canvas.Line(new Vector2(cx + 2f, eyeY - 3f), new Vector2(cx + 7.5f, eyeY + 2.6f), 1.8f, socket);
                canvas.Line(new Vector2(cx + 2f, eyeY + 2.6f), new Vector2(cx + 7.5f, eyeY - 3f), 1.8f, socket);
            }
            else if (pose.Blink)
            {
                canvas.Line(new Vector2(cx - 7.5f, eyeY), new Vector2(cx - 1.5f, eyeY - 0.5f), 1.9f, socket);
                canvas.Line(new Vector2(cx + 1.5f, eyeY - 0.5f), new Vector2(cx + 7.5f, eyeY), 1.9f, socket);
            }
            else
            {
                canvas.Ellipse(cx - 4.4f, eyeY, 3.2f, 4f, socket);
                canvas.Ellipse(cx + 4.4f, eyeY, 3.2f, 4f, socket);
                canvas.Ellipse(cx - 4.2f, eyeY - 0.6f, 1.4f, 1.8f, pupil);
                canvas.Ellipse(cx + 4.6f, eyeY - 0.6f, 1.4f, 1.8f, pupil);
            }

            // Boca.
            float open = Mathf.Clamp01(pose.Mouth);
            float mouthY = cy - 5.5f;

            if (pose.Hurt)
            {
                canvas.Ellipse(cx, mouthY, 3.2f, 2.6f, mouth);
            }
            else
            {
                canvas.Ellipse(cx, mouthY, 2.2f, 0.7f + open * 2.8f, mouth);
                if (open > 0.4f)
                    canvas.Ellipse(cx, mouthY - 0.6f, 1.4f, 0.5f + open * 1.1f, Pal.C(96, 132, 156));
            }

            // Aura y destello de ataque.
            if (pose.Glow > 0.35f)
                PixelArt.Glow(canvas, cx, cy + 2f, 16f, Pal.Alpha(Pal.C(140, 236, 255), Mathf.RoundToInt(80 * pose.Glow)), 2);
        }

        private static void DrawTurret(PixelCanvas canvas, EnemyPose pose)
        {
            Pal.Skin stone = new Pal.Skin(
                Pal.C(30, 32, 40),
                Pal.C(110, 112, 124),
                Pal.C(82, 84, 98),
                Pal.C(152, 154, 168));

            Color32 moss = Pal.C(90, 126, 82);
            Color32 socket = Pal.C(28, 24, 30);
            Color32 iris = Pal.C(226, 72, 62);
            Color32 irisLight = Pal.C(255, 168, 116);
            Color32 pupil = Pal.C(30, 16, 22);
            Color32 rune = Pal.C(64, 76, 92);

            float cx = 24f + pose.Dx;
            float glow = Mathf.Clamp01(pose.Glow);

            // Base escalonada.
            canvas.Rect(10, 3, 38, 8, stone.Outline);
            canvas.Rect(12, 4, 36, 7, stone.Body);
            canvas.Rect(9, 8, 39, 12, stone.Outline);
            canvas.Rect(11, 9, 37, 11, stone.Shade);
            canvas.Line(new Vector2(12f, 5f), new Vector2(36f, 5f), 1f, stone.Light);

            // Columna.
            Silhouette column = new Silhouette(canvas.Width, canvas.Height);
            column.AddRect(14, 12, 34, 35);
            PixelArt.PaintSilhouette(canvas, column, stone, 2, false, false);

            // Bloques de piedra.
            canvas.Line(new Vector2(15f, 18f), new Vector2(33f, 18f), 1.1f, stone.Outline);
            canvas.Line(new Vector2(15f, 26f), new Vector2(33f, 26f), 1.1f, stone.Outline);
            canvas.Line(new Vector2(15f, 31f), new Vector2(33f, 31f), 1f, stone.Outline);
            canvas.Line(new Vector2(22f, 12f), new Vector2(22f, 18f), 1f, stone.Outline);
            canvas.Line(new Vector2(27f, 18f), new Vector2(27f, 26f), 1f, stone.Outline);
            canvas.Line(new Vector2(19f, 26f), new Vector2(19f, 31f), 1f, stone.Outline);

            // Musgo.
            canvas.Ellipse(17f, 31.5f, 2.6f, 1.6f, moss);
            canvas.Ellipse(31f, 12.5f, 2f, 1.4f, moss);
            canvas.Ellipse(29f, 31f, 1.6f, 1.2f, Pal.Darken(moss, 0.2f));

            // Capitel.
            canvas.Rect(10, 35, 38, 40, stone.Outline);
            canvas.Rect(12, 36, 36, 39, stone.Body);
            canvas.Line(new Vector2(12f, 38f), new Vector2(36f, 38f), 1f, stone.Shade);
            canvas.Rect(14, 40, 34, 42, stone.Outline);
            canvas.Rect(16, 40, 32, 41, stone.Light);

            // Símbolos grabados.
            canvas.Line(new Vector2(20f, 21f), new Vector2(23f, 21f), 1.2f, rune);
            canvas.Line(new Vector2(21.5f, 19.5f), new Vector2(21.5f, 22.5f), 1.2f, rune);
            canvas.Line(new Vector2(27f, 20.5f), new Vector2(29f, 22.5f), 1.1f, rune);
            canvas.Line(new Vector2(27f, 22.5f), new Vector2(29f, 20.5f), 1.1f, rune);

            // Ojo central.
            float eyeY = 27f;

            if (pose.Hurt)
            {
                canvas.Line(new Vector2(cx - 6f, eyeY - 5f), new Vector2(cx + 6f, eyeY + 5f), 2.2f, socket);
                canvas.Line(new Vector2(cx + 6f, eyeY - 5f), new Vector2(cx - 6f, eyeY + 5f), 2.2f, socket);
            }
            else
            {
                canvas.Circle(cx, eyeY, 7f, stone.Outline);
                canvas.Circle(cx, eyeY, 6f, socket);
                canvas.Circle(cx, eyeY, 4.4f, iris);
                canvas.Circle(cx + 0.4f, eyeY - 0.4f, 2.4f, pupil);
                canvas.Circle(cx - 1.4f, eyeY + 1.8f, 1.2f, irisLight);
                canvas.Set(Mathf.RoundToInt(cx - 1.8f), Mathf.RoundToInt(eyeY + 2.4f), Pal.C(255, 246, 226));

                if (glow > 0.25f)
                    PixelArt.Glow(canvas, cx, eyeY, 10f, Pal.Alpha(Pal.C(255, 122, 84), Mathf.RoundToInt(110 * glow)), 2);
            }

            // Cañones laterales que se iluminan al disparar.
            if (glow > 0.45f)
            {
                canvas.Circle(11f, 22f, 2.4f, Pal.Alpha(iris, Mathf.RoundToInt(200 * glow)));
                canvas.Circle(37f, 22f, 2.4f, Pal.Alpha(iris, Mathf.RoundToInt(200 * glow)));
                canvas.Line(new Vector2(8f, 22f), new Vector2(5f, 22f), 1.4f, Pal.Alpha(irisLight, Mathf.RoundToInt(220 * glow)));
                canvas.Line(new Vector2(40f, 22f), new Vector2(43f, 22f), 1.4f, Pal.Alpha(irisLight, Mathf.RoundToInt(220 * glow)));
            }
        }

        private static void DrawHost(PixelCanvas canvas, EnemyPose pose)
        {
            Pal.Skin skin = new Pal.Skin(
                Pal.C(38, 42, 26),
                Pal.C(124, 148, 88),
                Pal.C(94, 116, 64),
                Pal.C(168, 190, 118));

            Color32 soil = Pal.C(76, 54, 38);
            Color32 soilDark = Pal.C(52, 36, 26);
            Color32 soilLight = Pal.C(102, 76, 52);
            Color32 socket = Pal.C(30, 28, 22);
            Color32 pupil = Pal.C(232, 240, 190);
            Color32 mouth = Pal.C(46, 26, 26);
            Color32 tooth = Pal.C(232, 222, 168);

            // El cuerpo sube al atacar/asalariar.
            float rise = Mathf.Max(0f, pose.Dy) + pose.Arm * 1.6f;
            float cx = 24f + pose.Dx;
            float cy = 20f + pose.Dy * 0.8f;
            float squash = Mathf.Max(0.72f, pose.Squash);

            // Montículo de tierra.
            Silhouette mound = new Silhouette(canvas.Width, canvas.Height);
            mound.AddEllipse(24f, 7.5f, 17.5f, 5.4f);
            mound.AddEllipse(17f, 9f, 7f, 5f);
            mound.AddEllipse(31f, 9.5f, 8f, 5.4f);

            PixelArt.PaintSilhouette(canvas, mound, new Pal.Skin(soilDark, soil, soilDark, soilLight), 2, false, false);

            canvas.Ellipse(15f, 10f, 2.2f, 1.4f, soilLight);
            canvas.Ellipse(30f, 11f, 1.8f, 1.2f, soilLight);
            canvas.Ellipse(21f, 5.5f, 2.6f, 1f, soilDark);

            // Cuerpo emergente.
            float bodyCy = cy + rise;
            float headCx = cx + 2.5f + pose.Lean * 0.4f;
            float headCy = bodyCy + 11f;
            float headR = 8.6f;

            // Brazos.
            Vector2 leftShoulder = new Vector2(cx - 6f, bodyCy + 2f);
            Vector2 rightShoulder = new Vector2(cx + 8f, bodyCy + 2f);
            Vector2 leftHand = new Vector2(cx - 14f, bodyCy - 1f + pose.Arm);
            Vector2 rightHand = new Vector2(cx + 15f, bodyCy + 1f + pose.Arm * 1.4f);

            Limb(canvas, leftShoulder, leftHand, 3f, skin);
            Hand(canvas, leftHand, 2.2f, skin);
            Limb(canvas, rightShoulder, rightHand, 3f, skin);
            Hand(canvas, rightHand, 2.2f, skin);

            Silhouette body = new Silhouette(canvas.Width, canvas.Height);
            body.AddEllipse(cx, bodyCy, 9.4f, 9f * squash);
            body.AddRect(
                Mathf.RoundToInt(cx - 5f),
                Mathf.RoundToInt(bodyCy - 4f),
                Mathf.RoundToInt(cx + 7f),
                Mathf.RoundToInt(bodyCy + 9f));
            body.AddCircle(headCx, headCy, headR);

            PixelArt.PaintSilhouette(canvas, body, skin, 2, false, false);

            canvas.EllipseClipped(cx + 1f, bodyCy - 5f, 8f, 4.4f, skin.Shade, body);
            canvas.EllipseClipped(cx - 2f, bodyCy + 3f, 6f, 4f, skin.Light, body);
            canvas.EllipseClipped(headCx - 2f, headCy + headR * 0.3f, headR * 0.55f, headR * 0.35f, skin.Light, body);
            canvas.EllipseClipped(headCx + 1f, headCy - headR * 0.5f, headR * 0.85f, headR * 0.4f, skin.Shade, body);

            // Costillas y ropa podrida.
            canvas.Line(new Vector2(cx - 4f, bodyCy + 3f), new Vector2(cx + 4f, bodyCy + 3.4f), 1.1f, skin.Shade);

            // Ojo.
            float eyeX = headCx + 2.6f;
            float eyeY = headCy + 2.2f;

            if (pose.Hurt)
            {
                canvas.Line(new Vector2(eyeX - 3f, eyeY - 2.8f), new Vector2(eyeX + 2.8f, eyeY + 2.6f), 1.7f, socket);
                canvas.Line(new Vector2(eyeX + 3f, eyeY - 2.8f), new Vector2(eyeX - 2.8f, eyeY + 2.6f), 1.7f, socket);
            }
            else if (pose.Blink)
            {
                canvas.Line(new Vector2(eyeX - 3.2f, eyeY), new Vector2(eyeX + 3.2f, eyeY - 0.4f), 1.8f, socket);
            }
            else
            {
                canvas.Ellipse(eyeX, eyeY, 3.8f, 4.2f, socket);
                canvas.Ellipse(eyeX + 0.4f, eyeY - 0.3f, 1.4f, 1.8f, pupil);
            }

            canvas.Line(new Vector2(eyeX - 4f, eyeY + 4f), new Vector2(eyeX + 2.4f, eyeY + 3.2f), 1.4f, skin.Outline);

            // Boca con dientes.
            float open = Mathf.Clamp01(pose.Mouth);
            float mouthY = headCy - 4.2f;
            float mouthRx = 4.6f;
            float mouthRy = 1.4f + open * 3.4f;

            canvas.Ellipse(headCx + 2.6f, mouthY, mouthRx + 1.2f, mouthRy + 1f, skin.Outline);
            canvas.Ellipse(headCx + 2.6f, mouthY, mouthRx, mouthRy, mouth);

            if (open > 0.3f)
            {
                for (int i = 0; i < 3; i++)
                {
                    float tx = headCx + 2.6f + (i - 1f) * mouthRx * 0.55f;
                    canvas.Triangle(
                        new Vector2(tx - 1f, mouthY + mouthRy * 0.9f),
                        new Vector2(tx + 1f, mouthY + mouthRy * 0.9f),
                        new Vector2(tx, mouthY + mouthRy * 0.3f),
                        tooth);
                }
            }

            // Pelo ralo.
            canvas.Line(new Vector2(headCx - 3f, headCy + headR - 0.5f), new Vector2(headCx - 5f, headCy + headR + 3f), 1.2f, skin.Outline);
            canvas.Line(new Vector2(headCx + 1f, headCy + headR - 0.2f), new Vector2(headCx + 0.5f, headCy + headR + 3.4f), 1.2f, skin.Outline);

            if (pose.Glow > 0.4f)
                PixelArt.Glow(canvas, headCx + 2.6f, mouthY, 8f, Pal.Alpha(Pal.C(180, 230, 120), Mathf.RoundToInt(90 * pose.Glow)), 2);
        }

        // ---------------- JEFES ----------------

        private static void DrawMonstro(PixelCanvas canvas, EnemyPose pose)
        {
            Pal.Skin skin = new Pal.Skin(
                Pal.C(96, 52, 56),
                Pal.C(238, 198, 192),
                Pal.C(202, 154, 152),
                Pal.C(255, 228, 218));

            Color32 mouth = Pal.C(48, 14, 24);
            Color32 tongue = Pal.C(180, 70, 82);
            Color32 tooth = Pal.C(250, 244, 224);
            Color32 socket = Pal.C(26, 22, 30);
            Color32 pupil = Pal.C(250, 250, 240);

            float squash = Mathf.Max(0.7f, pose.Squash);
            float cx = 64f + pose.Dx + pose.Lean * 1.4f;
            float cy = 56f + pose.Dy;
            float rx = 43f;
            float ry = 41f * squash;

            // Masa principal con pliegues.
            Silhouette body = new Silhouette(canvas.Width, canvas.Height);
            body.AddEllipse(cx, cy, rx, ry);
            body.AddEllipse(cx - 18f, cy + 16f, rx * 0.55f, ry * 0.45f);
            body.AddEllipse(cx + 20f, cy - 12f, rx * 0.5f, ry * 0.45f);

            PixelArt.PaintSilhouette(canvas, body, skin, 3, false, false);

            canvas.EllipseClipped(cx + 4f, cy - ry * 0.55f, rx * 0.95f, ry * 0.5f, skin.Shade, body);
            canvas.EllipseClipped(cx - rx * 0.2f, cy + ry * 0.22f, rx * 0.6f, ry * 0.45f, skin.Light, body);

            // Pliegues suaves a los lados de la boca, lejos de los ojos.
            Color32 crease = Pal.Darken(skin.Body, 0.12f);
            canvas.Line(new Vector2(cx - 37f, cy + 6f), new Vector2(cx - 29f, cy + 1f), 1.6f, crease);
            canvas.Line(new Vector2(cx + 37f, cy + 4f), new Vector2(cx + 30f, cy - 1f), 1.6f, crease);

            // Mechón.
            Color32 tuft = Pal.C(196, 128, 130);
            canvas.Triangle(
                new Vector2(cx - 6f, cy + ry - 2f),
                new Vector2(cx - 12f, cy + ry + 14f),
                new Vector2(cx + 2f, cy + ry - 1f),
                skin.Outline);
            canvas.Triangle(
                new Vector2(cx - 5f, cy + ry - 2f),
                new Vector2(cx - 10f, cy + ry + 10f),
                new Vector2(cx + 1f, cy + ry - 1f),
                tuft);
            canvas.Triangle(
                new Vector2(cx + 2f, cy + ry - 2f),
                new Vector2(cx + 10f, cy + ry + 12f),
                new Vector2(cx + 12f, cy + ry - 4f),
                skin.Outline);
            canvas.Triangle(
                new Vector2(cx + 3f, cy + ry - 2f),
                new Vector2(cx + 9f, cy + ry + 9f),
                new Vector2(cx + 11f, cy + ry - 3f),
                tuft);

            // Ojos.
            float eyeY = cy + 22f;

            if (pose.Hurt)
            {
                DrawBossCross(canvas, cx - 18f, eyeY, 9f, socket);
                DrawBossCross(canvas, cx + 20f, eyeY - 2f, 9f, socket);
            }
            else
            {
                DrawBossEye(canvas, cx - 18f, eyeY, 9.5f, socket, pupil, pose.Blink && !pose.Hurt);
                DrawBossEye(canvas, cx + 20f, eyeY - 2f, 8.5f, socket, pupil, false);
            }

            // Cejas.
            canvas.Line(new Vector2(cx - 29f, eyeY + 13f), new Vector2(cx - 10f, eyeY + 16f), 3f, skin.Outline);
            canvas.Line(new Vector2(cx + 11f, eyeY + 15f), new Vector2(cx + 29f, eyeY + 11f), 3f, skin.Outline);

            // Boca gigante.
            float open = Mathf.Clamp01(pose.Mouth);
            float mouthY = cy - 14f;
            float mouthRx = 23f + open * 3f;
            float mouthRy = 8f + open * 16f;

            canvas.Ellipse(cx + 2f, mouthY, mouthRx + 3f, mouthRy + 3f, skin.Outline);
            canvas.Ellipse(cx + 2f, mouthY, mouthRx, mouthRy, mouth);
            canvas.Ellipse(cx + 2f, mouthY - mouthRy * 0.42f, mouthRx * 0.62f, mouthRy * 0.45f, tongue);
            canvas.Ellipse(cx + 2f, mouthY - mouthRy * 0.45f, mouthRx * 0.3f, mouthRy * 0.22f, Pal.C(224, 112, 120));

            if (open > 0.2f)
            {
                for (int i = 0; i < 6; i++)
                {
                    float tx = cx + 2f + (i - 2.5f) * mouthRx * 0.34f;
                    float h = mouthRy * 0.32f;

                    canvas.Triangle(
                        new Vector2(tx - 3f, mouthY + mouthRy * 1.02f),
                        new Vector2(tx + 3f, mouthY + mouthRy * 1.02f),
                        new Vector2(tx, mouthY + mouthRy * 1.02f - h),
                        tooth);

                    canvas.Triangle(
                        new Vector2(tx - 2.6f, mouthY - mouthRy * 1.02f),
                        new Vector2(tx + 2.6f, mouthY - mouthRy * 1.02f),
                        new Vector2(tx, mouthY - mouthRy * 1.02f + h * 0.85f),
                        tooth);
                }
            }

            // Brazos rechonchos con codo, en primer plano.
            float raise = pose.Arm * 5f;
            Vector2 leftShoulder = new Vector2(cx - rx + 8f, cy - 1f);
            Vector2 leftElbow = new Vector2(cx - rx - 7f, cy - 8f - raise * 0.35f);
            Vector2 leftHand = new Vector2(cx - rx - 10f, cy - 18f - raise);
            Vector2 rightShoulder = new Vector2(cx + rx - 8f, cy);
            Vector2 rightElbow = new Vector2(cx + rx + 7f, cy - 7f - raise * 0.35f);
            Vector2 rightHand = new Vector2(cx + rx + 10f, cy - 16f - raise);

            Limb(canvas, leftShoulder, leftElbow, 8.5f, skin);
            Limb(canvas, leftElbow, leftHand, 7.5f, skin);
            Hand(canvas, leftHand, 6.5f, skin);
            Limb(canvas, rightShoulder, rightElbow, 8.5f, skin);
            Limb(canvas, rightElbow, rightHand, 7.5f, skin);
            Hand(canvas, rightHand, 6.5f, skin);

            // Nudillos.
            canvas.Line(leftHand + new Vector2(-3f, -3f), leftHand + new Vector2(-6.5f, -4.5f), 1.3f, skin.Outline);
            canvas.Line(leftHand + new Vector2(0f, -4f), leftHand + new Vector2(-1.5f, -6.5f), 1.3f, skin.Outline);
            canvas.Line(leftHand + new Vector2(3f, -3f), leftHand + new Vector2(4f, -5.5f), 1.3f, skin.Outline);
            canvas.Line(rightHand + new Vector2(3f, -3f), rightHand + new Vector2(6.5f, -4.5f), 1.3f, skin.Outline);
            canvas.Line(rightHand + new Vector2(0f, -4f), rightHand + new Vector2(1.5f, -6.5f), 1.3f, skin.Outline);
            canvas.Line(rightHand + new Vector2(-3f, -3f), rightHand + new Vector2(-4f, -5.5f), 1.3f, skin.Outline);

            // Brillo de ataque.
            if (pose.Glow > 0.35f)
                PixelArt.Glow(canvas, cx + 2f, mouthY, 30f, Pal.Alpha(Pal.C(255, 120, 120), Mathf.RoundToInt(80 * pose.Glow)), 2);
        }

        private static void DrawDuke(PixelCanvas canvas, EnemyPose pose)
        {
            Pal.Skin skin = new Pal.Skin(
                Pal.C(40, 24, 62),
                Pal.C(116, 78, 158),
                Pal.C(84, 52, 120),
                Pal.C(152, 112, 196));

            Color32 wingFill = Pal.C(210, 198, 236, 120);
            Color32 wingVein = Pal.C(150, 136, 188, 150);
            Color32 eye = Pal.C(214, 56, 62);
            Color32 eyeDark = Pal.C(138, 24, 38);
            Color32 eyeLight = Pal.C(255, 160, 120);
            Color32 crown = Pal.C(246, 206, 88);
            Color32 crownDark = Pal.C(176, 128, 40);
            Color32 shirt = Pal.C(238, 232, 214);
            Color32 coat = Pal.C(38, 34, 54);
            Color32 mouth = Pal.C(52, 18, 30);

            float squash = Mathf.Max(0.72f, pose.Squash);
            float cx = 64f + pose.Dx + pose.Lean * 1.2f;
            float cy = 54f + pose.Dy;
            float rx = 41f;
            float ry = 38f * squash;

            // Alas detrás.
            float flap = pose.Wing;
            LeafWing(canvas, new Vector2(cx - 22f, cy + 20f), 128f + flap * 2f, 46f, 20f, wingFill, wingVein);
            LeafWing(canvas, new Vector2(cx - 30f, cy + 14f), 158f + flap * 2.6f, 40f, 17f, wingFill, wingVein);
            LeafWing(canvas, new Vector2(cx + 22f, cy + 20f), 52f - flap * 2f, 42f, 18f, wingFill, wingVein);

            // Cuerpo rechoncho.
            Silhouette body = new Silhouette(canvas.Width, canvas.Height);
            body.AddEllipse(cx, cy, rx, ry);
            body.AddEllipse(cx - 16f, cy + 12f, rx * 0.5f, ry * 0.45f);

            PixelArt.PaintSilhouette(canvas, body, skin, 3, false, false);

            canvas.EllipseClipped(cx + 4f, cy - ry * 0.55f, rx * 0.96f, ry * 0.45f, skin.Shade, body);
            canvas.EllipseClipped(cx - rx * 0.25f, cy + ry * 0.22f, rx * 0.55f, ry * 0.42f, skin.Light, body);

            // Esmoquin: chaqueta oscura y camisa en V.
            float torsoTop = cy + 8f;
            float torsoBottom = cy - 30f;

            Vector2[] coatLeft =
            {
                new Vector2(cx - 32f, torsoTop),
                new Vector2(cx - 7f, torsoTop),
                new Vector2(cx - 2f, torsoBottom - 4f),
                new Vector2(cx - 26f, torsoBottom)
            };
            Vector2[] coatRight =
            {
                new Vector2(cx + 7f, torsoTop),
                new Vector2(cx + 32f, torsoTop - 1f),
                new Vector2(cx + 30f, torsoBottom - 2f),
                new Vector2(cx + 2f, torsoBottom - 4f)
            };

            canvas.Polygon(coatLeft, coat);
            canvas.Polygon(coatRight, coat);

            Vector2[] shirtShape =
            {
                new Vector2(cx - 8f, torsoTop + 1f),
                new Vector2(cx + 10f, torsoTop + 1f),
                new Vector2(cx + 5f, torsoBottom + 9f),
                new Vector2(cx + 1f, torsoBottom + 13f),
                new Vector2(cx - 3f, torsoBottom + 9f)
            };
            canvas.Polygon(shirtShape, shirt);

            // Solapas.
            canvas.Line(new Vector2(cx - 8f, torsoTop), new Vector2(cx - 2f, torsoBottom + 10f), 2.2f, skin.Outline);
            canvas.Line(new Vector2(cx + 10f, torsoTop), new Vector2(cx + 4f, torsoBottom + 10f), 2.2f, skin.Outline);

            // Pajarita.
            Color32 bow = Pal.C(158, 38, 56);
            Color32 bowDark = Pal.C(98, 20, 36);
            canvas.Triangle(new Vector2(cx + 1f, cy + 5f), new Vector2(cx - 8f, cy + 9f), new Vector2(cx - 8f, cy + 1f), bow);
            canvas.Triangle(new Vector2(cx + 1f, cy + 5f), new Vector2(cx + 10f, cy + 9f), new Vector2(cx + 10f, cy + 1f), bow);
            canvas.Rect(Mathf.RoundToInt(cx - 2f), Mathf.RoundToInt(cy + 2f), Mathf.RoundToInt(cx + 4f), Mathf.RoundToInt(cy + 8f), bowDark);

            // Botones.
            canvas.Circle(cx + 1f, cy - 4f, 1.5f, crown);
            canvas.Circle(cx + 1f, cy - 12f, 1.5f, crown);

            // Manitas con garras.
            Vector2 leftHand = new Vector2(cx - rx - 2f, cy - 10f - pose.Arm * 4f);
            Vector2 rightHand = new Vector2(cx + rx + 2f, cy - 10f - pose.Arm * 4f);
            Limb(canvas, new Vector2(cx - 26f, cy + 2f), leftHand, 5.4f, skin);
            Limb(canvas, new Vector2(cx + 26f, cy + 2f), rightHand, 5.4f, skin);
            Hand(canvas, leftHand, 3.6f, skin);
            Hand(canvas, rightHand, 3.6f, skin);

            for (int i = -1; i <= 1; i++)
            {
                canvas.Line(leftHand + new Vector2(-2f, i * 2f), leftHand + new Vector2(-6f, i * 2f - 1.5f), 1f, skin.Outline);
                canvas.Line(rightHand + new Vector2(2f, i * 2f), rightHand + new Vector2(6f, i * 2f - 1.5f), 1f, skin.Outline);
            }

            // Cabeza sobre el torso, con la mandíbula marcada.
            float headCx = cx + 2f;
            float headCy = cy + 28f;

            Silhouette head = new Silhouette(canvas.Width, canvas.Height);
            head.AddEllipse(headCx, headCy, 23f, 19.5f);
            PixelArt.PaintSilhouette(canvas, head, skin, 2, false, false);
            canvas.EllipseClipped(headCx - 3f, headCy + 6f, 16f, 8f, skin.Light, head);
            canvas.EllipseClipped(headCx + 5f, headCy - 11f, 15f, 6f, skin.Shade, head);

            // Ojos compuestos.
            float eyeY = headCy + 3f;

            if (pose.Hurt)
            {
                DrawBossCross(canvas, headCx - 11f, eyeY, 6.5f, eyeDark);
                DrawBossCross(canvas, headCx + 11f, eyeY, 6.5f, eyeDark);
            }
            else
            {
                canvas.Ellipse(headCx - 11f, eyeY, 8.6f, 9.4f, skin.Outline);
                canvas.Ellipse(headCx - 11f, eyeY, 7.6f, 8.4f, eye);
                canvas.Ellipse(headCx - 12f, eyeY - 1.2f, 4.6f, 5f, eyeLight);
                canvas.Ellipse(headCx + 11f, eyeY, 8.6f, 9.4f, skin.Outline);
                canvas.Ellipse(headCx + 11f, eyeY, 7.6f, 8.4f, eye);
                canvas.Ellipse(headCx + 10f, eyeY - 1.2f, 4.6f, 5f, eyeLight);

                canvas.Ellipse(headCx - 12.5f, eyeY - 1f, 1.4f, 1.6f, eyeDark);
                canvas.Ellipse(headCx + 9.5f, eyeY - 1f, 1.4f, 1.6f, eyeDark);
            }

            // Boca/trompa.
            float open = Mathf.Clamp01(pose.Mouth);
            canvas.Ellipse(headCx, headCy - 10f, 7f, 2.4f + open * 4f, skin.Outline);
            canvas.Ellipse(headCx, headCy - 10f, 5.6f, 1.4f + open * 3.2f, mouth);

            // Corona.
            float crownY = headCy + 16f;
            canvas.Rect(Mathf.RoundToInt(headCx - 15f), Mathf.RoundToInt(crownY), Mathf.RoundToInt(headCx + 15f), Mathf.RoundToInt(crownY + 7f), skin.Outline);
            canvas.Rect(Mathf.RoundToInt(headCx - 13f), Mathf.RoundToInt(crownY + 1f), Mathf.RoundToInt(headCx + 13f), Mathf.RoundToInt(crownY + 6f), crown);

            for (int i = 0; i < 3; i++)
            {
                float px = headCx + (i - 1) * 9f;
                canvas.Triangle(
                    new Vector2(px - 3.5f, crownY + 6f),
                    new Vector2(px + 3.5f, crownY + 6f),
                    new Vector2(px, crownY + 14f),
                    crown);
                canvas.Triangle(
                    new Vector2(px - 2.4f, crownY + 6.4f),
                    new Vector2(px + 2.4f, crownY + 6.4f),
                    new Vector2(px, crownY + 11.6f),
                    Pal.C(255, 236, 150));
            }

            canvas.Circle(headCx, crownY + 3.4f, 2f, crownDark);

            if (pose.Glow > 0.35f)
                PixelArt.Glow(canvas, headCx, eyeY, 32f, Pal.Alpha(Pal.C(255, 130, 90), Mathf.RoundToInt(70 * pose.Glow)), 2);
        }

        private static void DrawBossEye(
            PixelCanvas canvas,
            float cx,
            float cy,
            float radius,
            Color32 socket,
            Color32 shine,
            bool blink)
        {
            if (blink)
            {
                canvas.Line(new Vector2(cx - radius, cy), new Vector2(cx + radius, cy - 1f), 2.4f, socket);
                return;
            }

            canvas.Circle(cx, cy, radius + 1.6f, Pal.Darken(socket, 0.35f));
            canvas.Circle(cx, cy, radius, socket);
            canvas.Circle(cx - radius * 0.18f, cy + radius * 0.1f, radius * 0.34f, shine);
        }

        private static void DrawBossCross(PixelCanvas canvas, float cx, float cy, float radius, Color32 color)
        {
            canvas.Line(new Vector2(cx - radius, cy - radius), new Vector2(cx + radius, cy + radius), 2.6f, color);
            canvas.Line(new Vector2(cx + radius, cy - radius), new Vector2(cx - radius, cy + radius), 2.6f, color);
        }

        private static void DrawLarry(PixelCanvas canvas, EnemyPose pose)
        {
            Pal.Skin skin = new Pal.Skin(
                Pal.C(30, 62, 50),
                Pal.C(102, 190, 152),
                Pal.C(68, 148, 116),
                Pal.C(150, 222, 186));

            Color32 belly = Pal.C(176, 222, 160);
            Color32 mouth = Pal.C(44, 22, 30);
            Color32 tongue = Pal.C(190, 94, 102);
            Color32 tooth = Pal.C(246, 240, 214);
            Color32 eyeWhite = Pal.C(250, 246, 218);
            Color32 pupil = Pal.C(30, 40, 34);

            float squash = Mathf.Max(0.72f, pose.Squash);
            float cx = 64f + pose.Dx + pose.Lean * 1.6f;
            float dy = pose.Dy;
            float lean = pose.Lean * 1.2f;

            // Segmentos del cuerpo.
            Silhouette body = new Silhouette(canvas.Width, canvas.Height);
            body.AddEllipse(cx - 30f, 40f + dy, 22f, 19f * squash);
            body.AddEllipse(cx - 6f + lean * 0.4f, 48f + dy, 25f, 23f * squash);
            body.AddEllipse(cx + 22f + lean, 54f + dy, 26f, 25f * squash);

            PixelArt.PaintSilhouette(canvas, body, skin, 3, false, false);

            // Volumen: sombra inferior y vientre claro por segmentos.
            canvas.EllipseClipped(cx - 4f, 30f + dy, 50f, 12f, skin.Shade, body);
            canvas.EllipseClipped(cx - 31f, 37f + dy, 13f, 8f, belly, body);
            canvas.EllipseClipped(cx - 6f, 45f + dy, 15f, 9f, belly, body);
            canvas.EllipseClipped(cx + 20f, 51f + dy, 15f, 9f, belly, body);
            canvas.EllipseClipped(cx - 32f, 46f + dy, 10f, 5f, skin.Light, body);
            canvas.EllipseClipped(cx - 8f, 55f + dy, 11f, 5f, skin.Light, body);

            // Anillos entre segmentos.
            canvas.Line(new Vector2(cx - 22f, 28f + dy), new Vector2(cx - 24f, 56f + dy), 2.2f, skin.Outline);
            canvas.Line(new Vector2(cx + 3f, 28f + dy), new Vector2(cx + 2f, 58f + dy), 2.2f, skin.Outline);
            canvas.Line(new Vector2(cx - 24f, 34f + dy), new Vector2(cx - 16f, 36f + dy), 1.6f, skin.Shade);
            canvas.Line(new Vector2(cx + 1f, 35f + dy), new Vector2(cx + 9f, 37f + dy), 1.6f, skin.Shade);

            // Cola.
            canvas.Triangle(
                new Vector2(cx - 50f, 44f + dy),
                new Vector2(cx - 62f, 54f + dy),
                new Vector2(cx - 48f, 34f + dy),
                skin.Outline);
            canvas.Triangle(
                new Vector2(cx - 49f, 44f + dy),
                new Vector2(cx - 58f, 51f + dy),
                new Vector2(cx - 48f, 36f + dy),
                skin.Body);

            // Brazos cortos con garras.
            Vector2 leftHand = new Vector2(cx - 14f, 28f + dy - pose.Arm * 2.5f);
            Vector2 rightHand = new Vector2(cx + 32f, 26f + dy - pose.Arm * 2.5f);
            Limb(canvas, new Vector2(cx - 6f, 40f + dy), leftHand, 4.8f, skin);
            Limb(canvas, new Vector2(cx + 24f, 40f + dy), rightHand, 4.8f, skin);
            Hand(canvas, leftHand, 3.8f, skin);
            Hand(canvas, rightHand, 3.8f, skin);

            canvas.Line(leftHand + new Vector2(-3f, 0f), leftHand + new Vector2(-6f, -1.5f), 1f, skin.Outline);
            canvas.Line(rightHand + new Vector2(3f, 0f), rightHand + new Vector2(6f, -1.5f), 1f, skin.Outline);

            // Cabeza redonda al frente.
            float headCx = cx + 26f + lean;
            float headCy = 58f + dy;
            float headR = 24f;

            canvas.Circle(headCx, headCy, headR + 3f, skin.Outline);
            canvas.Circle(headCx, headCy, headR, skin.Body);
            canvas.Ellipse(headCx + 3f, headCy - headR * 0.55f, headR * 0.9f, headR * 0.4f, skin.Shade);
            canvas.Ellipse(headCx - headR * 0.3f, headCy + headR * 0.35f, headR * 0.55f, headR * 0.35f, skin.Light);

            // Ojos.
            float eyeY = headCy + 9f;

            if (pose.Hurt)
            {
                DrawBossCross(canvas, headCx - 7f, eyeY, 5f, pupil);
                DrawBossCross(canvas, headCx + 10f, eyeY, 5f, pupil);
            }
            else if (pose.Blink)
            {
                canvas.Line(new Vector2(headCx - 12f, eyeY), new Vector2(headCx - 2f, eyeY - 1f), 2.2f, pupil);
                canvas.Line(new Vector2(headCx + 5f, eyeY - 1f), new Vector2(headCx + 15f, eyeY), 2.2f, pupil);
            }
            else
            {
                canvas.Ellipse(headCx - 7f, eyeY, 5.4f, 6f, skin.Outline);
                canvas.Ellipse(headCx - 7f, eyeY, 4.4f, 5f, eyeWhite);
                canvas.Ellipse(headCx - 6.4f, eyeY - 0.6f, 2.4f, 3f, pupil);

                canvas.Ellipse(headCx + 10f, eyeY, 5.4f, 6f, skin.Outline);
                canvas.Ellipse(headCx + 10f, eyeY, 4.4f, 5f, eyeWhite);
                canvas.Ellipse(headCx + 10.6f, eyeY - 0.6f, 2.4f, 3f, pupil);
            }

            // Cejas.
            canvas.Line(new Vector2(headCx - 13f, eyeY + 8f), new Vector2(headCx - 2f, eyeY + 9f), 2.4f, skin.Outline);
            canvas.Line(new Vector2(headCx + 5f, eyeY + 9f), new Vector2(headCx + 16f, eyeY + 7f), 2.4f, skin.Outline);

            // Boca enorme.
            float open = Mathf.Clamp01(pose.Mouth);
            float mouthY = headCy - 10f;
            float mouthRx = 13f;
            float mouthRy = 4f + open * 9f;

            canvas.Ellipse(headCx + 2f, mouthY, mouthRx + 2.4f, mouthRy + 2.2f, skin.Outline);
            canvas.Ellipse(headCx + 2f, mouthY, mouthRx, mouthRy, mouth);
            canvas.Ellipse(headCx + 2f, mouthY - mouthRy * 0.4f, mouthRx * 0.6f, mouthRy * 0.4f, tongue);

            if (open > 0.25f)
            {
                for (int i = 0; i < 4; i++)
                {
                    float tx = headCx + 2f + (i - 1.5f) * mouthRx * 0.44f;
                    canvas.Triangle(
                        new Vector2(tx - 1.8f, mouthY + mouthRy * 0.98f),
                        new Vector2(tx + 1.8f, mouthY + mouthRy * 0.98f),
                        new Vector2(tx, mouthY + mouthRy * 0.45f),
                        tooth);
                }
            }

            // Manchas.
            canvas.Ellipse(cx - 24f, 52f + dy, 4f, 3f, Pal.Alpha(skin.Shade, 150));
            canvas.Ellipse(cx - 2f, 58f + dy, 5f, 3.4f, Pal.Alpha(skin.Shade, 150));

            if (pose.Glow > 0.35f)
                PixelArt.Glow(canvas, headCx + 2f, mouthY, 22f, Pal.Alpha(Pal.C(150, 255, 190), Mathf.RoundToInt(70 * pose.Glow)), 2);
        }

        private static void DrawGemini(PixelCanvas canvas, EnemyPose pose)
        {
            Pal.Skin skin = new Pal.Skin(
                Pal.C(84, 44, 52),
                Pal.C(236, 194, 198),
                Pal.C(198, 148, 156),
                Pal.C(255, 226, 224));

            Color32 eyeWhite = Pal.C(252, 248, 232);
            Color32 pupil = Pal.C(32, 24, 30);
            Color32 mouth = Pal.C(56, 18, 28);
            Color32 tongue = Pal.C(186, 80, 92);
            Color32 tooth = Pal.C(250, 244, 224);

            float squash = Mathf.Max(0.72f, pose.Squash);
            float cx = 70f + pose.Dx + pose.Lean * 1.2f;
            float cy = 52f + pose.Dy;

            // Brazos y patas.
            Vector2 leftHand = new Vector2(cx - 44f, cy - 12f - pose.Arm * 4f);
            Vector2 rightHand = new Vector2(cx + 40f, cy - 8f - pose.Arm * 4f);
            Limb(canvas, new Vector2(cx - 30f, cy - 4f), leftHand, 5.6f, skin);
            Hand(canvas, leftHand, 4.6f, skin);
            Limb(canvas, new Vector2(cx + 28f, cy - 2f), rightHand, 5.6f, skin);
            Hand(canvas, rightHand, 4.6f, skin);

            Limb(canvas, new Vector2(cx - 19f, cy - 22f), new Vector2(cx - 22f, 13f), 6.4f, skin);
            Limb(canvas, new Vector2(cx + 20f, cy - 18f), new Vector2(cx + 23f, 13f), 6.4f, skin);
            Foot(canvas, new Vector2(cx - 20f, 12f), 7.5f, 3.6f, skin);
            Foot(canvas, new Vector2(cx + 25f, 12f), 7.5f, 3.6f, skin);

            // Masa fusionada: gemelo grande + pequeño.
            Silhouette body = new Silhouette(canvas.Width, canvas.Height);
            body.AddEllipse(cx, cy, 36f, 34f * squash);
            body.AddEllipse(cx - 31f, cy - 15f, 23f, 22f * squash);
            body.AddEllipse(cx + 12f, cy + 6f, 30f, 30f * squash);

            PixelArt.PaintSilhouette(canvas, body, skin, 3, false, false);

            canvas.EllipseClipped(cx + 3f, cy - 22f, 32f, 16f, skin.Shade, body);
            canvas.EllipseClipped(cx - 10f, cy + 8f, 22f, 14f, skin.Light, body);
            canvas.EllipseClipped(cx - 31f, cy - 12f, 14f, 8f, skin.Light, body);
            canvas.EllipseClipped(cx - 34f, cy - 24f, 16f, 7f, skin.Shade, body);

            // Pliegue de unión entre los gemelos.
            Color32 fold = Pal.Darken(skin.Body, 0.10f);
            canvas.EllipseClipped(cx - 22f, cy - 4f, 5f, 15f, fold, body);
            canvas.Line(new Vector2(cx - 19f, cy + 8f), new Vector2(cx - 22f, cy - 3f), 1.4f, fold);
            canvas.Line(new Vector2(cx - 22f, cy - 3f), new Vector2(cx - 18f, cy - 15f), 1.4f, fold);

            // Cara grande (derecha).
            float bigEyeX = cx + 8f;
            float bigEyeY = cy + 12f;

            if (pose.Hurt)
            {
                DrawBossCross(canvas, bigEyeX, bigEyeY, 5.4f, pupil);
            }
            else
            {
                canvas.Ellipse(bigEyeX, bigEyeY, 7f, 7.6f, skin.Outline);
                canvas.Ellipse(bigEyeX, bigEyeY, 6f, 6.6f, eyeWhite);
                canvas.Ellipse(bigEyeX + 0.8f, bigEyeY - 0.6f, 3f, 3.6f, pupil);
                canvas.Set(Mathf.RoundToInt(bigEyeX - 1.6f), Mathf.RoundToInt(bigEyeY + 2.4f), Pal.C(255, 255, 255));
                canvas.Line(new Vector2(bigEyeX - 8f, bigEyeY + 7f), new Vector2(bigEyeX + 7f, bigEyeY + 9f), 2.6f, skin.Outline);
            }

            // Boca grande.
            float open = Mathf.Clamp01(pose.Mouth);
            float bigMouthY = cy - 6f;
            float mouthRy = 3.5f + open * 7f;

            canvas.Ellipse(cx + 10f, bigMouthY, 12.5f, mouthRy + 2f, skin.Outline);
            canvas.Ellipse(cx + 10f, bigMouthY, 11f, mouthRy, mouth);
            canvas.Ellipse(cx + 10f, bigMouthY - mouthRy * 0.4f, 6f, mouthRy * 0.4f, tongue);

            if (open > 0.3f)
            {
                for (int i = 0; i < 3; i++)
                {
                    float tx = cx + 10f + (i - 1f) * 6f;
                    canvas.Triangle(
                        new Vector2(tx - 1.6f, bigMouthY + mouthRy * 0.98f),
                        new Vector2(tx + 1.6f, bigMouthY + mouthRy * 0.98f),
                        new Vector2(tx, bigMouthY + mouthRy * 0.45f),
                        tooth);
                }
            }

            // Cara pequeña (izquierda).
            float smallCx = cx - 32f;
            float smallCy = cy - 12f;

            if (pose.Hurt)
            {
                DrawBossCross(canvas, smallCx, smallCy + 2f, 4.2f, pupil);
            }
            else
            {
                canvas.Ellipse(smallCx, smallCy + 3f, 5.4f, 5.8f, skin.Outline);
                canvas.Ellipse(smallCx, smallCy + 3f, 4.6f, 5f, eyeWhite);
                canvas.Ellipse(smallCx + 0.4f, smallCy + 2.6f, 2.3f, 2.8f, pupil);
                canvas.Line(new Vector2(smallCx - 5.4f, smallCy + 9f), new Vector2(smallCx + 4.4f, smallCy + 9.8f), 1.9f, skin.Outline);
            }

            canvas.Ellipse(smallCx, smallCy - 4.4f, 3.8f, 1.6f + open * 2.6f, mouth);

            // Piel arrugada.
            canvas.Line(new Vector2(cx + 22f, cy + 22f), new Vector2(cx + 30f, cy + 14f), 1.6f, fold);
            canvas.Line(new Vector2(cx + 26f, cy - 18f), new Vector2(cx + 34f, cy - 12f), 1.6f, fold);

            if (pose.Glow > 0.35f)
                PixelArt.Glow(canvas, cx + 2f, cy, 50f, Pal.Alpha(Pal.C(255, 120, 130), Mathf.RoundToInt(65 * pose.Glow)), 2);
        }

    }
}
#endif
