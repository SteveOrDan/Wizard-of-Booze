using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Player
{
    public class PlayerInputManager : MonoBehaviour
    {
        public static PlayerInputManager Instance;
        
        private PlayerInputActions _actions;
        
        private Vector2 _move;
        public bool ControlsInverted { get; set; }
        public Vector2 Move => ControlsInverted ? -_move : _move;
        
        public event Action<int> DrinkPressed;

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
            
            _actions.Gameplay.Drink.performed += Drink;
        }

        private void OnMove(InputAction.CallbackContext context)
        {
            _move = context.ReadValue<Vector2>();
        }

        private void OnStopMove(InputAction.CallbackContext context)
        {
            _move = Vector2.zero;
        }

        private void Drink(InputAction.CallbackContext context)
        {
            // I'm not directly mapping a specific key with a slot, but each binding index in the action map with
            // the corresponding slot index
            DrinkPressed?.Invoke(context.action.GetBindingIndexForControl(context.control));
        }
    }
}
