#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace DuckOrDie.EditorTools
{
    /// <summary>
    /// Punto de entrada del arte animado. La generación real vive en
    /// <see cref="CharacterArtGenerator"/>, que dibuja el pato, los enemigos y
    /// los jefes con el mismo pipeline de hojas de sprites.
    /// </summary>
    public static class DuckSpriteGenerator
    {
        [MenuItem("Duck Or Die/5. Generar personajes animados", priority = 24)]
        public static void Generate()
        {
            CharacterArtGenerator.GenerateAllAndApply();
        }

        /// <summary>
        /// Conecta el AnimatorController y el DuckAnimatorDriver al visual del
        /// pato. Se llama al reconstruir el prefab del jugador.
        /// </summary>
        public static void ApplyToPlayer(GameObject player, GameObject visual, SpriteRenderer renderer)
        {
            CharacterArtGenerator.ApplyDuckToVisual(player, visual, renderer);
        }
    }
}
#endif
