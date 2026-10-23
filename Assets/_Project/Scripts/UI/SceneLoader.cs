using DuckOrDie.Core;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DuckOrDie.UI
{
    /// <summary>
    /// Cambios de escena con fundido y reinicio limpio de tiempo/audio.
    /// </summary>
    public static class SceneLoader
    {
        public const string MainScene = "Main";
        public const string MenuScene = "Menu";

        private static bool _loading;

        public static void LoadGame()
        {
            LoadScene(MainScene);
        }

        public static void LoadMenu()
        {
            LoadScene(MenuScene);
        }

        public static void RestartRun()
        {
            LoadScene(MainScene);
        }

        public static void QuitGame()
        {
            if (AudioManager.HasInstance)
                AudioManager.Instance.PlaySfx(Sfx.MenuClick, 0.7f);

#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        private static void LoadScene(string sceneName)
        {
            if (_loading)
                return;

            _loading = true;

            if (AudioManager.HasInstance)
                AudioManager.Instance.SetPaused(false);

            if (ScreenFade.Instance != null)
            {
                ScreenFade.Instance.FadeOut(() => DoLoad(sceneName), 0.4f);
            }
            else
            {
                DoLoad(sceneName);
            }
        }

        private static void DoLoad(string sceneName)
        {
            Time.timeScale = 1f;

            if (AudioManager.HasInstance)
                AudioManager.Instance.SetPaused(false);

            SceneManager.LoadScene(sceneName);
            _loading = false;
        }
    }
}
