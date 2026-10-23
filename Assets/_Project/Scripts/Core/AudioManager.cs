using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DuckOrDie.Core
{
    public enum Sfx
    {
        Shoot = 0,
        EnemyShoot = 1,
        EnemyHit = 2,
        EnemyDie = 3,
        PlayerHurt = 4,
        PlayerDie = 5,
        Coin = 6,
        Heart = 7,
        Key = 8,
        BombPickup = 9,
        ItemPickup = 10,
        BombPlace = 11,
        Explosion = 12,
        DoorOpen = 13,
        DoorClose = 14,
        MeleeSwing = 15,
        MeleeHit = 16,
        BossHurt = 17,
        BossDie = 18,
        BossSlam = 19,
        FloorTransition = 20,
        MenuClick = 21,
        MenuHover = 22,
        Pause = 23,
        Unpause = 24,
        ActiveItem = 25,
        HatchOpen = 26,
        Unlock = 27,
        ShopBuy = 28,
        Victory = 29,
        Heal = 30,
        Count = 31
    }

    public enum MusicTrack
    {
        Menu = 0,
        Dungeon = 1,
        Boss = 2,
        Victory = 3,
        Count = 4
    }

    /// <summary>
    /// Gestor de audio persistente entre escenas. Reproduce efectos con una
    /// pool de AudioSources y música con crossfade. El volumen se guarda en
    /// PlayerPrefs para que el ajuste del menú sobreviva al reinicio.
    /// </summary>
    [DefaultExecutionOrder(-200)]
    public class AudioManager : Singleton<AudioManager>
    {
        private const string VolumeKey = "DOD_MasterVolume";
        private const int SfxSourceCount = 10;

        [Header("Clips (en el orden del enum)")]
        [SerializeField] private AudioClip[] sfxClips = new AudioClip[(int)Sfx.Count];
        [SerializeField] private AudioClip[] musicClips = new AudioClip[(int)MusicTrack.Count];

        [Header("Volumen")]
        [SerializeField, Range(0f, 1f)] private float masterVolume = 0.8f;
        [SerializeField, Range(0f, 1f)] private float musicVolume = 0.35f;
        [SerializeField, Range(0f, 1f)] private float sfxVolume = 0.8f;

        private AudioSource[] _sfxSources;
        private AudioSource _musicA;
        private AudioSource _musicB;
        private AudioSource _activeMusic;
        private MusicTrack _currentTrack = MusicTrack.Count;
        private Coroutine _musicRoutine;
        private bool _paused;
        private int _nextSfx;

        public float MasterVolume => masterVolume;
        public bool IsPaused => _paused;

        protected override void Awake()
        {
            base.Awake();

            if (Instance != this)
                return;

            masterVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(VolumeKey, masterVolume));
            CreateSources();
            SceneManager.sceneLoaded += HandleSceneLoaded;
        }

        protected override void OnDestroy()
        {
            SceneManager.sceneLoaded -= HandleSceneLoaded;
            base.OnDestroy();
        }

        private void Start()
        {
            if (Instance != this)
                return;

            string scene = SceneManager.GetActiveScene().name;
            PlayMusic(scene == "Menu" ? MusicTrack.Menu : MusicTrack.Dungeon);
        }

        private void CreateSources()
        {
            _sfxSources = new AudioSource[SfxSourceCount];
            for (int i = 0; i < SfxSourceCount; i++)
                _sfxSources[i] = CreateSource($"SFX_{i}", false);

            _musicA = CreateSource("Music_A", true);
            _musicB = CreateSource("Music_B", true);
            _musicA.volume = 0f;
            _musicB.volume = 0f;
            _activeMusic = _musicA;
        }

        private AudioSource CreateSource(string name, bool loop)
        {
            GameObject child = new GameObject(name);
            child.transform.SetParent(transform, false);

            AudioSource source = child.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.loop = loop;
            source.spatialBlend = 0f;
            source.ignoreListenerPause = true;
            return source;
        }

        private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (scene.name == "Menu")
                PlayMusic(MusicTrack.Menu);
            else if (scene.name == "Main")
                PlayMusic(MusicTrack.Dungeon);
        }

        // ---------------- EFECTOS ----------------

        public void PlaySfx(Sfx id, float volumeScale = 1f, float pitch = 1f)
        {
            int index = (int)id;
            if (_sfxSources == null || index < 0 || index >= sfxClips.Length)
                return;

            AudioClip clip = sfxClips[index];
            if (clip == null)
                return;

            AudioSource source = _sfxSources[_nextSfx];
            _nextSfx = (_nextSfx + 1) % _sfxSources.Length;

            source.pitch = Mathf.Clamp(pitch, 0.5f, 2f);
            source.PlayOneShot(clip, Mathf.Clamp01(masterVolume * sfxVolume * volumeScale));
        }

        public void PlaySfxAt(Sfx id, Vector3 position, float volumeScale = 1f)
        {
            // El juego es 2D y la cámara está centrada en la sala: no hace falta
            // atenuación espacial, pero mantenemos la API para futuras mejoras.
            PlaySfx(id, volumeScale);
        }

        // ---------------- MÚSICA ----------------

        public void PlayMusic(MusicTrack track, bool force = false)
        {
            if (_musicA == null || _musicB == null)
                return;

            if (!force && _currentTrack == track && _activeMusic != null && _activeMusic.isPlaying)
                return;

            int index = (int)track;
            if (index < 0 || index >= musicClips.Length || musicClips[index] == null)
                return;

            _currentTrack = track;

            if (_musicRoutine != null)
                StopCoroutine(_musicRoutine);

            _musicRoutine = StartCoroutine(CrossfadeRoutine(musicClips[index]));
        }

        private IEnumerator CrossfadeRoutine(AudioClip clip)
        {
            AudioSource from = _activeMusic;
            AudioSource to = from == _musicA ? _musicB : _musicA;
            _activeMusic = to;

            to.clip = clip;
            to.loop = true;
            to.volume = 0f;
            to.Play();

            float target = masterVolume * musicVolume * (_paused ? 0.35f : 1f);
            float elapsed = 0f;
            const float duration = 0.6f;

            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / duration);

                if (from != null)
                    from.volume = Mathf.Lerp(from.volume, 0f, t);
                to.volume = Mathf.Lerp(0f, target, t);
                yield return null;
            }

            if (from != null)
            {
                from.Stop();
                from.volume = 0f;
            }

            to.volume = target;
            _musicRoutine = null;
        }

        public void StopMusic(float fade = 0.4f)
        {
            if (_musicRoutine != null)
                StopCoroutine(_musicRoutine);

            _currentTrack = MusicTrack.Count;
            _musicRoutine = StartCoroutine(FadeOutMusicRoutine(fade));
        }

        private IEnumerator FadeOutMusicRoutine(float duration)
        {
            AudioSource source = _activeMusic;
            float start = source != null ? source.volume : 0f;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                if (source != null)
                    source.volume = Mathf.Lerp(start, 0f, elapsed / duration);
                yield return null;
            }

            if (source != null)
            {
                source.Stop();
                source.volume = 0f;
            }

            _musicRoutine = null;
        }

        public void SetPaused(bool paused)
        {
            _paused = paused;

            if (_activeMusic != null)
            {
                _activeMusic.volume = masterVolume * musicVolume * (paused ? 0.35f : 1f);
            }
        }

        public void SetMasterVolume(float value)
        {
            masterVolume = Mathf.Clamp01(value);
            PlayerPrefs.SetFloat(VolumeKey, masterVolume);
            PlayerPrefs.Save();

            if (_activeMusic != null)
                _activeMusic.volume = masterVolume * musicVolume * (_paused ? 0.35f : 1f);
        }

        public void SetMusicVolume(float value)
        {
            musicVolume = Mathf.Clamp01(value);
            if (_activeMusic != null)
                _activeMusic.volume = masterVolume * musicVolume * (_paused ? 0.35f : 1f);
        }

        public void SetSfxVolume(float value)
        {
            sfxVolume = Mathf.Clamp01(value);
        }
    }
}
