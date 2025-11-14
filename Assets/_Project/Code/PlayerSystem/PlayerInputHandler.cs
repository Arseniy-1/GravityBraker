using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace _Project.Code.PlayerSystem
{
    public class PlayerInputHandler : MonoBehaviour
    {
        private PlayerInput _playerInput;

        public event Action JumpPressed;

        public Vector2 MoveDirection => GetInputDirection();

        private void Awake()
        {
            _playerInput = new PlayerInput();
            _playerInput.Enable();
            _playerInput.PlayerGrounded.Enable();
        }

        private void OnEnable()
        {
            _playerInput.PlayerGrounded.Jump.performed += OnJumpPerformed;
        }

        private void OnDisable()
        {
            _playerInput.PlayerGrounded.Jump.performed -= OnJumpPerformed;
        }

        private Vector2 GetInputDirection() =>
            _playerInput.PlayerGrounded.Move.ReadValue<Vector2>();

        private void OnJumpPerformed(InputAction.CallbackContext _)
        {
            JumpPressed?.Invoke();
        }
    }
}