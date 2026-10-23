#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace DuckOrDie.EditorTools
{
    /// <summary>
    /// Ejecutor opcional para automatizar la construcción sin usar el menú.
    /// Si existe un archivo "DuckOrDie.auto-build" en la raíz del proyecto,
    /// espera a que Unity termine de importar/compilar y ejecuta BuildAll.
    /// Es una herramienta de desarrollo: no afecta al juego en runtime.
    /// </summary>
    [InitializeOnLoad]
    public static class DuckOrDieAutoRun
    {
        private const string RequestFile = "DuckOrDie.auto-build";

        // Este comentario también sirve para forzar una recarga de dominio
        // cuando se quiere lanzar el auto-build sin usar el menú.
        static DuckOrDieAutoRun()
        {
            EditorApplication.delayCall += TryRun;
        }

        private static string RequestPath => Path.Combine(
            Directory.GetParent(Application.dataPath)?.FullName ?? string.Empty,
            RequestFile);

        private static void TryRun()
        {
            if (!File.Exists(RequestPath))
                return;

            // Esperar a que terminen importación, compilación y recarga de dominio.
            if (EditorApplication.isCompiling || EditorApplication.isUpdating ||
                EditorApplication.isPlayingOrWillChangePlaymode || BuildPipeline.isBuildingPlayer)
            {
                EditorApplication.delayCall += TryRun;
                return;
            }

            Debug.Log("[DuckOrDieAutoRun] Solicitud detectada: construyendo el juego...");

            try
            {
                File.Delete(RequestPath);

                // Evita el diálogo modal de "guardar escena" al crear Main.unity.
                EditorSceneManager.SaveOpenScenes();

                DuckOrDieSetup.BuildAll(openSceneAfterBuild: false);
            }
            catch (System.Exception ex)
            {
                Debug.LogError($"[DuckOrDieAutoRun] La construcción automática falló: {ex}");
            }
        }
    }
}
#endif
