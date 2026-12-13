using UnityEngine;
using UnityEngine.InputSystem;

namespace Player
{
    public class PlayerInputManager : MonoBehaviour
    {
        public static PlayerInputManager Instance;
        
        private PlayerInputActions _actions;

        public Vector2 Move { get; private set; }

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
                return;
            }
            
            _actions = new PlayerInputActions();
        }

        private void OnEnable()
        {
            _actions.Enable();
            
            _actions.Gameplay.Move.performed += OnMove;
            _actions.Gameplay.Move.canceled += OnStopMove;
        }

        private void OnMove(InputAction.CallbackContext context)
        {
            Move = context.ReadValue<Vector2>();
        }

        private void OnStopMove(InputAction.CallbackContext context)
        {
            Move = Vector2.zero;
        }
    }
}
