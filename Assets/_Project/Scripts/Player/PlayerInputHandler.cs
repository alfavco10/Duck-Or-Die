using UnityEngine;
using UnityEngine.InputSystem;

namespace DuckOrDie.Player
{
    /// <summary>
    /// Capa de entrada aislada del resto de scripts.
    /// Usa el Input System moderno (Keyboard.current / Mouse.current).
    ///
    /// Controles:
    ///  - WASD: mover
    ///  - Flechas: apuntar, girar al pato y disparar (auto-fire tipo Isaac)
    ///  - Clic izquierdo: disparar en la dirección apuntada con las flechas
    ///  - Clic derecho / E: bate de béisbol
    ///  - Espacio: colocar bomba
    ///  - Q: usar objeto activo (reservado)
    /// </summary>
    [DefaultExecutionOrder(-100)] // Se ejecuta antes que los scripts que consumen la entrada.
    public class PlayerInputHandler : MonoBehaviour
    {
        [Header("Cámara")]
        [SerializeField] private Camera worldCamera;

        public Vector2 Move { get; private set; }
        public Vector2 ArrowAim { get; private set; }
        public Vector2 MouseWorldPosition { get; private set; }
        public bool ArrowFireHeld { get; private set; }
        public bool MouseFireHeld { get; private set; }
        public bool MeleePressed { get; private set; }
        public bool BombPressed { get; private set; }
        public bool ItemPressed { get; private set; }

        private void Awake()
        {
            if (worldCamera == null)
                worldCamera = Camera.main;

            if (worldCamera == null)
                Debug.LogWarning("[PlayerInputHandler] No hay cámara asignada. No se podrá calcular la posición del ratón.", this);
        }

        private void Update()
        {
            var keyboard = Keyboard.current;
            var mouse = Mouse.current;

            if (keyboard == null)
            {
                ResetInput();
                return;
            }

            // --- Movimiento (WASD) ---
            Vector2 move = Vector2.zero;
            if (keyboard.wKey.isPressed) move.y += 1f;
            if (keyboard.sKey.isPressed) move.y -= 1f;
            if (keyboard.aKey.isPressed) move.x -= 1f;
            if (keyboard.dKey.isPressed) move.x += 1f;
            Move = move.sqrMagnitude > 1f ? move.normalized : move;

            // --- Apuntado/disparo con flechas ---
            Vector2 arrows = Vector2.zero;
            if (keyboard.upArrowKey.isPressed) arrows.y += 1f;
            if (keyboard.downArrowKey.isPressed) arrows.y -= 1f;
            if (keyboard.leftArrowKey.isPressed) arrows.x -= 1f;
            if (keyboard.rightArrowKey.isPressed) arrows.x += 1f;

            ArrowAim = arrows.normalized;
            ArrowFireHeld = arrows.sqrMagnitude > 0.01f;

            // --- Ratón ---
            if (mouse != null)
            {
                MouseFireHeld = mouse.leftButton.isPressed;
                MeleePressed = mouse.rightButton.wasPressedThisFrame;
                UpdateMouseWorldPosition(mouse.position.ReadValue());
            }
            else
            {
                MouseFireHeld = false;
                MeleePressed = false;
            }

            // --- Acciones ---
            if (keyboard.eKey.wasPressedThisFrame)
                MeleePressed = true;

            BombPressed = keyboard.spaceKey.wasPressedThisFrame;
            ItemPressed = keyboard.qKey.wasPressedThisFrame;
        }

        private void UpdateMouseWorldPosition(Vector2 screenPosition)
        {
            if (worldCamera == null)
            {
                MouseWorldPosition = Vector2.zero;
                return;
            }

            float depth = Mathf.Abs(worldCamera.transform.position.z);
            Vector3 world = worldCamera.ScreenToWorldPoint(new Vector3(screenPosition.x, screenPosition.y, depth));
            MouseWorldPosition = new Vector2(world.x, world.y);
        }

        private void ResetInput()
        {
            Move = Vector2.zero;
            ArrowAim = Vector2.zero;
            ArrowFireHeld = false;
            MouseFireHeld = false;
            MeleePressed = false;
            BombPressed = false;
            ItemPressed = false;
        }
    }
}
