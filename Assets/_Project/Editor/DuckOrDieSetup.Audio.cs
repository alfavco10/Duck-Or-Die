#if UNITY_EDITOR
using System;
using System.IO;
using DuckOrDie.Core;
using UnityEditor;
using UnityEngine;

namespace DuckOrDie.EditorTools
{
    public static partial class DuckOrDieSetup
    {
        private const int AudioSampleRate = 44100;
        private const string AudioDir = Root + "/Audio/Generated";

        private static AudioClip[] _sfxClips;
        private static AudioClip[] _musicClips;
        private static GameObject _audioManagerPrefab;

        private enum Waveform
        {
            Sine,
            Square,
            Triangle,
            Saw
        }

        private static void CreateAudioAssets()
        {
            EnsureFolder(AudioDir);

            if (TryLoadAudioClips())
                return;

            _sfxClips = new AudioClip[(int)Sfx.Count];
            _musicClips = new AudioClip[(int)MusicTrack.Count];

            _sfxClips[(int)Sfx.Shoot] = BuildSfx("SFX_Shoot", 0.1f, b =>
            {
                AddTone(b, 0f, 0.09f, 980f, 520f, 0.34f, Waveform.Square, 0.004f, 0.08f);
                AddTone(b, 0.006f, 0.05f, 1600f, 900f, 0.12f, Waveform.Sine);
            });

            _sfxClips[(int)Sfx.EnemyShoot] = BuildSfx("SFX_EnemyShoot", 0.14f, b =>
            {
                AddTone(b, 0f, 0.13f, 430f, 230f, 0.3f, Waveform.Saw, 0.005f, 0.12f);
                AddTone(b, 0.02f, 0.08f, 190f, 110f, 0.18f, Waveform.Square);
            });

            _sfxClips[(int)Sfx.EnemyHit] = BuildSfx("SFX_EnemyHit", 0.13f, b =>
            {
                AddNoise(b, 0f, 0.11f, 0.42f, 0.55f);
                AddTone(b, 0f, 0.1f, 190f, 90f, 0.3f, Waveform.Square, 0.002f, 0.1f);
            });

            _sfxClips[(int)Sfx.EnemyDie] = BuildSfx("SFX_EnemyDie", 0.4f, b =>
            {
                AddNoise(b, 0f, 0.36f, 0.34f, 0.22f);
                AddTone(b, 0f, 0.38f, 310f, 65f, 0.35f, Waveform.Saw, 0.005f, 0.3f);
                AddTone(b, 0.16f, 0.22f, 120f, 45f, 0.2f, Waveform.Square);
            });

            _sfxClips[(int)Sfx.PlayerHurt] = BuildSfx("SFX_PlayerHurt", 0.36f, b =>
            {
                AddTone(b, 0f, 0.32f, 280f, 105f, 0.45f, Waveform.Saw, 0.003f, 0.3f);
                AddNoise(b, 0.02f, 0.24f, 0.3f, 0.5f);
                AddTone(b, 0.14f, 0.2f, 90f, 55f, 0.22f, Waveform.Square);
            });

            _sfxClips[(int)Sfx.PlayerDie] = BuildSfx("SFX_PlayerDie", 1.25f, b =>
            {
                AddTone(b, 0f, 1.15f, 240f, 42f, 0.5f, Waveform.Saw, 0.005f, 1f);
                AddNoise(b, 0.1f, 1.0f, 0.26f, 0.18f);
                AddTone(b, 0.35f, 0.8f, 95f, 30f, 0.3f, Waveform.Square);
            });

            _sfxClips[(int)Sfx.Coin] = BuildSfx("SFX_Coin", 0.22f, b =>
            {
                AddTone(b, 0f, 0.09f, 1046f, 1046f, 0.36f, Waveform.Square, 0.002f, 0.07f);
                AddTone(b, 0.07f, 0.13f, 1568f, 1568f, 0.3f, Waveform.Sine, 0.002f, 0.1f);
            });

            _sfxClips[(int)Sfx.Heart] = BuildSfx("SFX_Heart", 0.5f, b =>
            {
                AddTone(b, 0f, 0.25f, 523f, 523f, 0.26f, Waveform.Sine, 0.01f, 0.2f);
                AddTone(b, 0.12f, 0.28f, 659f, 659f, 0.24f, Waveform.Sine, 0.01f, 0.22f);
                AddTone(b, 0.24f, 0.24f, 784f, 784f, 0.22f, Waveform.Sine, 0.01f, 0.2f);
            });

            _sfxClips[(int)Sfx.Key] = BuildSfx("SFX_Key", 0.35f, b =>
            {
                AddTone(b, 0f, 0.16f, 1320f, 1320f, 0.25f, Waveform.Square, 0.002f, 0.13f);
                AddTone(b, 0.11f, 0.2f, 1760f, 1760f, 0.18f, Waveform.Sine, 0.002f, 0.17f);
                AddNoise(b, 0f, 0.06f, 0.12f, 0.8f);
            });

            _sfxClips[(int)Sfx.BombPickup] = BuildSfx("SFX_BombPickup", 0.16f, b =>
            {
                AddTone(b, 0f, 0.14f, 220f, 340f, 0.32f, Waveform.Square, 0.005f, 0.12f);
            });

            _sfxClips[(int)Sfx.ItemPickup] = BuildSfx("SFX_ItemPickup", 0.55f, b =>
            {
                int[] notes = { 523, 659, 784, 1046 };
                for (int i = 0; i < notes.Length; i++)
                    AddTone(b, i * 0.085f, 0.22f, notes[i], notes[i], 0.22f, Waveform.Sine, 0.005f, 0.18f);
                AddTone(b, 0.28f, 0.25f, 1318f, 1318f, 0.13f, Waveform.Sine, 0.005f, 0.2f);
            });

            _sfxClips[(int)Sfx.BombPlace] = BuildSfx("SFX_BombPlace", 0.18f, b =>
            {
                AddTone(b, 0f, 0.16f, 110f, 55f, 0.42f, Waveform.Sine, 0.002f, 0.14f);
                AddNoise(b, 0f, 0.08f, 0.24f, 0.35f);
            });

            _sfxClips[(int)Sfx.Explosion] = BuildSfx("SFX_Explosion", 0.9f, b =>
            {
                AddNoise(b, 0f, 0.85f, 0.6f, 0.09f);
                AddTone(b, 0f, 0.8f, 72f, 28f, 0.55f, Waveform.Sine, 0.002f, 0.7f);
                AddNoise(b, 0f, 0.15f, 0.3f, 0.65f);
            });

            _sfxClips[(int)Sfx.DoorOpen] = BuildSfx("SFX_DoorOpen", 0.55f, b =>
            {
                AddNoise(b, 0f, 0.5f, 0.22f, 0.08f);
                AddTone(b, 0f, 0.45f, 150f, 230f, 0.2f, Waveform.Saw, 0.03f, 0.3f);
                AddTone(b, 0.3f, 0.2f, 520f, 780f, 0.12f, Waveform.Sine);
            });

            _sfxClips[(int)Sfx.DoorClose] = BuildSfx("SFX_DoorClose", 0.3f, b =>
            {
                AddTone(b, 0f, 0.26f, 130f, 55f, 0.45f, Waveform.Sine, 0.002f, 0.22f);
                AddNoise(b, 0f, 0.12f, 0.3f, 0.2f);
            });

            _sfxClips[(int)Sfx.MeleeSwing] = BuildSfx("SFX_MeleeSwing", 0.24f, b =>
            {
                AddNoise(b, 0f, 0.22f, 0.28f, 0.15f);
                AddTone(b, 0f, 0.2f, 430f, 950f, 0.12f, Waveform.Triangle, 0.02f, 0.17f);
            });

            _sfxClips[(int)Sfx.MeleeHit] = BuildSfx("SFX_MeleeHit", 0.18f, b =>
            {
                AddNoise(b, 0f, 0.12f, 0.45f, 0.6f);
                AddTone(b, 0f, 0.15f, 170f, 70f, 0.38f, Waveform.Square, 0.002f, 0.13f);
            });

            _sfxClips[(int)Sfx.BossHurt] = BuildSfx("SFX_BossHurt", 0.3f, b =>
            {
                AddTone(b, 0f, 0.27f, 150f, 85f, 0.45f, Waveform.Square, 0.003f, 0.24f);
                AddNoise(b, 0f, 0.2f, 0.22f, 0.3f);
            });

            _sfxClips[(int)Sfx.BossDie] = BuildSfx("SFX_BossDie", 2.2f, b =>
            {
                AddTone(b, 0f, 2f, 180f, 28f, 0.5f, Waveform.Saw, 0.01f, 1.8f);
                AddNoise(b, 0.1f, 1.9f, 0.3f, 0.08f);
                AddTone(b, 0.6f, 1.2f, 75f, 22f, 0.3f, Waveform.Square);
                AddTone(b, 1.2f, 0.7f, 260f, 50f, 0.2f, Waveform.Triangle);
            });

            _sfxClips[(int)Sfx.BossSlam] = BuildSfx("SFX_BossSlam", 0.65f, b =>
            {
                AddTone(b, 0f, 0.6f, 120f, 32f, 0.6f, Waveform.Sine, 0.002f, 0.55f);
                AddNoise(b, 0f, 0.35f, 0.42f, 0.12f);
            });

            _sfxClips[(int)Sfx.FloorTransition] = BuildSfx("SFX_FloorTransition", 1.25f, b =>
            {
                AddTone(b, 0f, 0.5f, 220f, 760f, 0.28f, Waveform.Sine, 0.02f, 0.4f);
                AddTone(b, 0.35f, 0.8f, 760f, 120f, 0.24f, Waveform.Triangle, 0.02f, 0.7f);
                AddNoise(b, 0.1f, 0.8f, 0.14f, 0.2f);
            });

            _sfxClips[(int)Sfx.MenuClick] = BuildSfx("SFX_MenuClick", 0.08f, b =>
            {
                AddTone(b, 0f, 0.06f, 1250f, 800f, 0.28f, Waveform.Square, 0.001f, 0.05f);
                AddNoise(b, 0f, 0.03f, 0.1f, 0.8f);
            });

            _sfxClips[(int)Sfx.MenuHover] = BuildSfx("SFX_MenuHover", 0.06f, b =>
            {
                AddTone(b, 0f, 0.05f, 880f, 1040f, 0.13f, Waveform.Sine, 0.003f, 0.04f);
            });

            _sfxClips[(int)Sfx.Pause] = BuildSfx("SFX_Pause", 0.25f, b =>
            {
                AddTone(b, 0f, 0.1f, 620f, 620f, 0.22f, Waveform.Sine, 0.002f, 0.08f);
                AddTone(b, 0.08f, 0.14f, 420f, 420f, 0.2f, Waveform.Sine, 0.002f, 0.12f);
            });

            _sfxClips[(int)Sfx.Unpause] = BuildSfx("SFX_Unpause", 0.25f, b =>
            {
                AddTone(b, 0f, 0.1f, 420f, 420f, 0.2f, Waveform.Sine, 0.002f, 0.08f);
                AddTone(b, 0.08f, 0.14f, 620f, 620f, 0.22f, Waveform.Sine, 0.002f, 0.12f);
            });

            _sfxClips[(int)Sfx.ActiveItem] = BuildSfx("SFX_ActiveItem", 0.7f, b =>
            {
                int[] notes = { 660, 880, 1320, 1760 };
                for (int i = 0; i < notes.Length; i++)
                    AddTone(b, i * 0.09f, 0.35f, notes[i], notes[i] * 1.02f, 0.18f, Waveform.Sine, 0.005f, 0.3f);
                AddNoise(b, 0f, 0.5f, 0.08f, 0.6f);
            });

            _sfxClips[(int)Sfx.HatchOpen] = BuildSfx("SFX_HatchOpen", 0.9f, b =>
            {
                AddNoise(b, 0f, 0.75f, 0.3f, 0.07f);
                AddTone(b, 0f, 0.7f, 110f, 70f, 0.25f, Waveform.Saw, 0.05f, 0.6f);
                AddTone(b, 0.45f, 0.35f, 523f, 1046f, 0.14f, Waveform.Sine);
            });

            _sfxClips[(int)Sfx.Unlock] = BuildSfx("SFX_Unlock", 0.4f, b =>
            {
                AddNoise(b, 0f, 0.06f, 0.3f, 0.7f);
                AddTone(b, 0f, 0.12f, 320f, 260f, 0.2f, Waveform.Square);
                AddTone(b, 0.12f, 0.25f, 1200f, 1200f, 0.2f, Waveform.Sine, 0.002f, 0.2f);
            });

            _sfxClips[(int)Sfx.ShopBuy] = BuildSfx("SFX_ShopBuy", 0.5f, b =>
            {
                int[] notes = { 880, 1174, 1568 };
                for (int i = 0; i < notes.Length; i++)
                    AddTone(b, i * 0.08f, 0.18f, notes[i], notes[i], 0.2f, Waveform.Square, 0.002f, 0.14f);
                AddTone(b, 0.26f, 0.2f, 2093f, 2093f, 0.1f, Waveform.Sine);
            });

            _sfxClips[(int)Sfx.Victory] = BuildSfx("SFX_Victory", 2.6f, b =>
            {
                int[] melody = { 523, 659, 784, 1046, 784, 1046, 1318, 1568 };
                float[] times = { 0f, 0.18f, 0.36f, 0.54f, 0.86f, 1.06f, 1.26f, 1.5f };
                float[] lengths = { 0.2f, 0.2f, 0.2f, 0.35f, 0.2f, 0.2f, 0.2f, 0.7f };

                for (int i = 0; i < melody.Length; i++)
                {
                    AddTone(b, times[i], lengths[i], melody[i], melody[i], 0.24f, Waveform.Square, 0.01f, lengths[i] * 0.8f);
                    AddTone(b, times[i], lengths[i], melody[i] * 0.5f, melody[i] * 0.5f, 0.14f, Waveform.Sine, 0.01f, lengths[i] * 0.8f);
                }

                AddTone(b, 1.5f, 0.9f, 523f, 523f, 0.14f, Waveform.Sine, 0.01f, 0.8f);
                AddTone(b, 1.5f, 0.9f, 659f, 659f, 0.12f, Waveform.Sine, 0.01f, 0.8f);
                AddTone(b, 1.5f, 0.9f, 784f, 784f, 0.12f, Waveform.Sine, 0.01f, 0.8f);
            });

            _sfxClips[(int)Sfx.Heal] = BuildSfx("SFX_Heal", 0.6f, b =>
            {
                int[] notes = { 660, 880, 1100 };
                for (int i = 0; i < notes.Length; i++)
                    AddTone(b, i * 0.11f, 0.35f, notes[i], notes[i], 0.18f, Waveform.Sine, 0.01f, 0.3f);
            });

            _musicClips[(int)MusicTrack.Menu] = BuildMusic("Music_Menu", MusicTrack.Menu);
            _musicClips[(int)MusicTrack.Dungeon] = BuildMusic("Music_Dungeon", MusicTrack.Dungeon);
            _musicClips[(int)MusicTrack.Boss] = BuildMusic("Music_Boss", MusicTrack.Boss);
            _musicClips[(int)MusicTrack.Victory] = BuildMusic("Music_Victory", MusicTrack.Victory);

            AssetDatabase.SaveAssets();
            Debug.Log("[DuckOrDieSetup] Audio procedural generado (31 SFX + 4 pistas).");
        }

        private static bool TryLoadAudioClips()
        {
            AudioClip[] sfx = new AudioClip[(int)Sfx.Count];
            AudioClip[] music = new AudioClip[(int)MusicTrack.Count];

            for (int i = 0; i < (int)Sfx.Count; i++)
            {
                sfx[i] = AssetDatabase.LoadAssetAtPath<AudioClip>($"{AudioDir}/SFX_{GetSfxName(i)}.wav");
                if (sfx[i] == null)
                    return false;
            }

            for (int i = 0; i < (int)MusicTrack.Count; i++)
            {
                music[i] = AssetDatabase.LoadAssetAtPath<AudioClip>($"{AudioDir}/Music_{GetMusicName(i)}.wav");
                if (music[i] == null)
                    return false;
            }

            _sfxClips = sfx;
            _musicClips = music;
            return true;
        }

        private static string GetSfxName(int index)
        {
            Sfx id = (Sfx)index;

            switch (id)
            {
                case Sfx.Shoot: return "Shoot";
                case Sfx.EnemyShoot: return "EnemyShoot";
                case Sfx.EnemyHit: return "EnemyHit";
                case Sfx.EnemyDie: return "EnemyDie";
                case Sfx.PlayerHurt: return "PlayerHurt";
                case Sfx.PlayerDie: return "PlayerDie";
                case Sfx.Coin: return "Coin";
                case Sfx.Heart: return "Heart";
                case Sfx.Key: return "Key";
                case Sfx.BombPickup: return "BombPickup";
                case Sfx.ItemPickup: return "ItemPickup";
                case Sfx.BombPlace: return "BombPlace";
                case Sfx.Explosion: return "Explosion";
                case Sfx.DoorOpen: return "DoorOpen";
                case Sfx.DoorClose: return "DoorClose";
                case Sfx.MeleeSwing: return "MeleeSwing";
                case Sfx.MeleeHit: return "MeleeHit";
                case Sfx.BossHurt: return "BossHurt";
                case Sfx.BossDie: return "BossDie";
                case Sfx.BossSlam: return "BossSlam";
                case Sfx.FloorTransition: return "FloorTransition";
                case Sfx.MenuClick: return "MenuClick";
                case Sfx.MenuHover: return "MenuHover";
                case Sfx.Pause: return "Pause";
                case Sfx.Unpause: return "Unpause";
                case Sfx.ActiveItem: return "ActiveItem";
                case Sfx.HatchOpen: return "HatchOpen";
                case Sfx.Unlock: return "Unlock";
                case Sfx.ShopBuy: return "ShopBuy";
                case Sfx.Victory: return "Victory";
                case Sfx.Heal: return "Heal";
                default: return index.ToString();
            }
        }

        private static string GetMusicName(int index)
        {
            switch ((MusicTrack)index)
            {
                case MusicTrack.Menu: return "Menu";
                case MusicTrack.Dungeon: return "Dungeon";
                case MusicTrack.Boss: return "Boss";
                case MusicTrack.Victory: return "Victory";
                default: return "Unknown" + index;
            }
        }

        // ---------------- SÍNTESIS ----------------

        private static AudioClip BuildSfx(string name, float duration, Action<float[]> fill)
        {
            int count = Mathf.Max(1, Mathf.RoundToInt(duration * AudioSampleRate));
            float[] buffer = new float[count];
            fill(buffer);
            ApplyEdgeFade(buffer, 0.004f);
            return WriteClip(name, buffer);
        }

        private static AudioClip BuildMusic(string name, MusicTrack track)
        {
            float bpm;
            int bars;
            int root;
            int[] scale;
            int[] progression;
            bool drums;

            switch (track)
            {
                case MusicTrack.Menu:
                    bpm = 68f; bars = 8; root = 45; // A2
                    scale = new[] { 0, 3, 5, 7, 10 };
                    progression = new[] { 0, 3, 5, 3 };
                    drums = false;
                    break;
                case MusicTrack.Dungeon:
                    bpm = 96f; bars = 8; root = 40; // E2
                    scale = new[] { 0, 2, 3, 5, 7, 8, 10 };
                    progression = new[] { 0, 5, 3, 4 };
                    drums = true;
                    break;
                case MusicTrack.Boss:
                    bpm = 132f; bars = 8; root = 38; // D2
                    scale = new[] { 0, 1, 3, 5, 6, 8, 10 };
                    progression = new[] { 0, 1, 0, 4 };
                    drums = true;
                    break;
                default:
                    bpm = 112f; bars = 8; root = 48; // C3
                    scale = new[] { 0, 2, 4, 5, 7, 9, 11 };
                    progression = new[] { 0, 3, 4, 0 };
                    drums = true;
                    break;
            }

            float beat = 60f / bpm;
            float barLength = beat * 4f;
            float length = bars * barLength;
            int count = Mathf.Max(1, Mathf.RoundToInt(length * AudioSampleRate));
            float[] buffer = new float[count];
            System.Random random = new System.Random(1337 + (int)track);

            for (int bar = 0; bar < bars; bar++)
            {
                int chordRoot = root + progression[bar % progression.Length];
                float barStart = bar * barLength;

                // Pad sostenido.
                AddTone(buffer, barStart, barLength * 0.95f, MidiFreq(chordRoot), MidiFreq(chordRoot), 0.075f, Waveform.Sine, 0.05f, 0.25f);
                AddTone(buffer, barStart, barLength * 0.95f, MidiFreq(chordRoot + 3), MidiFreq(chordRoot + 3), 0.055f, Waveform.Sine, 0.05f, 0.25f);
                AddTone(buffer, barStart, barLength * 0.95f, MidiFreq(chordRoot + 7), MidiFreq(chordRoot + 7), 0.05f, Waveform.Sine, 0.05f, 0.25f);

                // Bajo pulsante.
                int bassNotes = track == MusicTrack.Menu ? 2 : 8;
                for (int i = 0; i < bassNotes; i++)
                {
                    float time = barStart + i * (barLength / bassNotes);
                    AddTone(buffer, time, beat * 0.7f, MidiFreq(chordRoot - 12), MidiFreq(chordRoot - 12), 0.16f, Waveform.Triangle, 0.005f, 0.18f);
                }

                // Arpegio/melodía.
                int steps = track == MusicTrack.Menu ? 4 : 8;
                for (int i = 0; i < steps; i++)
                {
                    float time = barStart + i * (barLength / steps);
                    int degree = scale[(bar * 3 + i * 2) % scale.Length];
                    int octave = (i % 4 == 3) ? 12 : 0;
                    float freq = MidiFreq(chordRoot + 12 + degree + octave);
                    float amp = track == MusicTrack.Menu ? 0.06f : 0.09f;
                    AddTone(buffer, time, beat * 0.85f, freq, freq, amp, Waveform.Square, 0.008f, 0.15f);
                }

                if (drums)
                {
                    for (int beatIndex = 0; beatIndex < 4; beatIndex++)
                    {
                        float time = barStart + beatIndex * beat;
                        AddKick(buffer, time, 0.2f);

                        if (beatIndex % 2 == 1)
                            AddSnare(buffer, time, 0.11f, random);
                    }

                    for (int i = 0; i < 8; i++)
                        AddHat(buffer, barStart + i * (beat * 0.5f), 0.035f, random);
                }
            }

            // Melodía de fanfarria para la victoria.
            if (track == MusicTrack.Victory)
            {
                int[] melody = { 72, 76, 79, 84, 79, 84, 88, 91 };
                float step = barLength * 0.5f;
                for (int i = 0; i < melody.Length; i++)
                {
                    AddTone(buffer, i * step, step * 0.8f, MidiFreq(melody[i]), MidiFreq(melody[i]), 0.14f, Waveform.Square, 0.01f, 0.3f);
                }
            }

            ApplyEdgeFade(buffer, 0.02f);
            return WriteClip(name, buffer);
        }

        private static void AddTone(
            float[] buffer,
            float start,
            float duration,
            float startFrequency,
            float endFrequency,
            float amplitude,
            Waveform waveform,
            float attack = 0.005f,
            float release = 0.1f)
        {
            int startSample = Mathf.RoundToInt(start * AudioSampleRate);
            int samples = Mathf.RoundToInt(duration * AudioSampleRate);

            if (samples <= 0 || startSample >= buffer.Length)
                return;

            double phase = 0.0;
            float attackSamples = Mathf.Max(1f, attack * AudioSampleRate);
            float releaseSamples = Mathf.Max(1f, release * AudioSampleRate);

            for (int i = 0; i < samples; i++)
            {
                int index = startSample + i;
                if (index >= buffer.Length)
                    break;

                float t = i / (float)samples;
                float frequency = Mathf.Lerp(startFrequency, endFrequency, t);
                phase += frequency / AudioSampleRate;

                float value;

                switch (waveform)
                {
                    case Waveform.Square:
                        value = Mathf.Sin((float)(phase * Math.PI * 2.0)) >= 0f ? 1f : -1f;
                        break;
                    case Waveform.Triangle:
                        value = (float)(Math.Asin(Math.Sin(phase * Math.PI * 2.0)) * 2.0 / Math.PI);
                        break;
                    case Waveform.Saw:
                        value = (float)(2.0 * (phase - Math.Floor(phase + 0.5)));
                        break;
                    default:
                        value = Mathf.Sin((float)(phase * Math.PI * 2.0));
                        break;
                }

                float envelope = 1f;
                if (i < attackSamples)
                    envelope = i / attackSamples;
                else if (i > samples - releaseSamples)
                    envelope = Mathf.Clamp01((samples - i) / releaseSamples);

                buffer[index] += value * amplitude * envelope;
            }
        }

        private static void AddNoise(
            float[] buffer,
            float start,
            float duration,
            float amplitude,
            float lowPass)
        {
            int startSample = Mathf.RoundToInt(start * AudioSampleRate);
            int samples = Mathf.RoundToInt(duration * AudioSampleRate);
            if (samples <= 0 || startSample >= buffer.Length)
                return;

            System.Random random = new System.Random(9001 + startSample);
            float state = 0f;

            for (int i = 0; i < samples; i++)
            {
                int index = startSample + i;
                if (index >= buffer.Length)
                    break;

                float white = (float)(random.NextDouble() * 2.0 - 1.0);
                state += (white - state) * Mathf.Clamp01(lowPass);
                float t = i / (float)samples;
                float envelope = Mathf.Pow(1f - t, 1.4f);
                buffer[index] += state * amplitude * envelope;
            }
        }

        private static void AddKick(float[] buffer, float start, float amplitude)
        {
            AddTone(buffer, start, 0.16f, 105f, 42f, amplitude, Waveform.Sine, 0.002f, 0.14f);
        }

        private static void AddSnare(float[] buffer, float start, float amplitude, System.Random random)
        {
            AddNoise(buffer, start, 0.1f, amplitude, 0.55f);
            AddTone(buffer, start, 0.08f, 180f, 120f, amplitude * 0.5f, Waveform.Triangle, 0.002f, 0.07f);
        }

        private static void AddHat(float[] buffer, float start, float amplitude, System.Random random)
        {
            AddNoise(buffer, start, 0.035f, amplitude, 0.9f);
        }

        private static float MidiFreq(int midi)
        {
            return 440f * Mathf.Pow(2f, (midi - 69) / 12f);
        }

        private static void ApplyEdgeFade(float[] buffer, float fadeSeconds)
        {
            int fade = Mathf.Min(buffer.Length / 2, Mathf.RoundToInt(fadeSeconds * AudioSampleRate));

            for (int i = 0; i < fade; i++)
            {
                float t = i / (float)fade;
                buffer[i] *= t;
                buffer[buffer.Length - 1 - i] *= t;
            }
        }

        private static AudioClip WriteClip(string name, float[] samples)
        {
            string path = $"{AudioDir}/{name}.wav";
            int count = samples.Length;

            using (FileStream stream = new FileStream(path, FileMode.Create, FileAccess.Write))
            using (BinaryWriter writer = new BinaryWriter(stream))
            {
                int dataSize = count * 2;

                writer.Write(new[] { 'R', 'I', 'F', 'F' });
                writer.Write(36 + dataSize);
                writer.Write(new[] { 'W', 'A', 'V', 'E' });
                writer.Write(new[] { 'f', 'm', 't', ' ' });
                writer.Write(16);
                writer.Write((short)1);
                writer.Write((short)1);
                writer.Write(AudioSampleRate);
                writer.Write(AudioSampleRate * 2);
                writer.Write((short)2);
                writer.Write((short)16);
                writer.Write(new[] { 'd', 'a', 't', 'a' });
                writer.Write(dataSize);

                for (int i = 0; i < count; i++)
                {
                    float value = Mathf.Clamp(samples[i], -1f, 1f);
                    writer.Write((short)Mathf.RoundToInt(value * short.MaxValue));
                }
            }

            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            AudioImporter importer = AssetImporter.GetAtPath(path) as AudioImporter;

            if (importer != null)
            {
                importer.forceToMono = true;
                importer.loadInBackground = false;

                AudioImporterSampleSettings settings = importer.defaultSampleSettings;
                settings.loadType = AudioClipLoadType.DecompressOnLoad;
                settings.compressionFormat = AudioCompressionFormat.PCM;
                settings.quality = 1f;
                importer.defaultSampleSettings = settings;
                importer.SaveAndReimport();
            }

            return AssetDatabase.LoadAssetAtPath<AudioClip>(path);
        }

        private static void CreateAudioManagerPrefab()
        {
            if (_sfxClips == null || _musicClips == null)
                CreateAudioAssets();

            EnsureFolder(PrefabDir + "/Core");

            GameObject go = new GameObject("AudioManager");
            AudioManager manager = go.AddComponent<AudioManager>();

            SetArray(manager, "sfxClips", _sfxClips);
            SetArray(manager, "musicClips", _musicClips);
            SetBool(manager, "persistAcrossScenes", true);
            SetFloat(manager, "masterVolume", 0.8f);
            SetFloat(manager, "musicVolume", 0.32f);
            SetFloat(manager, "sfxVolume", 0.8f);

            _audioManagerPrefab = SavePrefab(go, PrefabDir + "/Core/AudioManager.prefab");
        }
    }
}
#endif
