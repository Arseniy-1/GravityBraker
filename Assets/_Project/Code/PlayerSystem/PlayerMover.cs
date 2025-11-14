using System;
using UnityEngine;

namespace _Project.Code.PlayerSystem
{
    public class PlayerMover : IDisposable
    {
        private const float GravityForce = 4;
        private const float MoveSpeed = 3;
        private const float RotationSpeed = 140;
        private const float JumpForce = 5;
        
        private readonly Transform _transform;
        private readonly ConstantForce2D _constantForce;
        private readonly PlayerInputHandler _playerInputHandler;
        private readonly PlayerCollisionDetector _playerCollisionDetector;
        private readonly GroundChecker _groundChecker;
        private readonly Rigidbody2D _rigidbody2D;

        private Platform _currentPlatform;

        public PlayerMover(
            ConstantForce2D constantForce, 
            PlayerInputHandler playerInputHandler, 
            PlayerCollisionDetector playerCollisionDetector, 
            GroundChecker groundChecker, 
            Rigidbody2D rigidbody2D, 
            Transform transform)
        {
            _constantForce = constantForce;
            _playerInputHandler = playerInputHandler;
            _playerCollisionDetector = playerCollisionDetector;
            _groundChecker = groundChecker;
            _rigidbody2D = rigidbody2D;
            _transform = transform;

            _playerCollisionDetector.PlatformDetected += OnPlatformDetected;
            _playerInputHandler.JumpPressed += OnJumpPressed;
        }

        public void Update()
        {
            Move();
        }

        private void Move()
        {
            Vector2 moveInput = _playerInputHandler.MoveDirection;

            if (_currentPlatform != null)
            {
                Vector2 gravityDirection = _constantForce.force.normalized;

                Vector2 localRight = new Vector2(gravityDirection.y, -gravityDirection.x);

                Vector2 movement = localRight * (moveInput.x * -MoveSpeed);

                Vector2 currentVelocity = _rigidbody2D.linearVelocity;
                Vector2 verticalVelocity = Vector2.Dot(currentVelocity, gravityDirection) * gravityDirection;

                _rigidbody2D.linearVelocity = movement + verticalVelocity;
    
                _rigidbody2D.angularVelocity = 0f;
    
                Quaternion targetRotation = _currentPlatform.transform.rotation;
                _transform.rotation = Quaternion.RotateTowards(_transform.rotation, targetRotation, RotationSpeed * Time.deltaTime);
            }
        }

        public void Dispose()
        {
            _playerCollisionDetector.PlatformDetected -= OnPlatformDetected;
            _playerInputHandler.JumpPressed -= OnJumpPressed;
        }

        private void OnPlatformDetected(Platform platform)
        {
            if(platform == _currentPlatform)
                return;
                        
            _currentPlatform = platform;
        
            Vector2 directionToPlatform = -platform.transform.up;
            _constantForce.force = directionToPlatform * GravityForce;
        }

        private void OnJumpPressed()
        {
            if (_groundChecker.IsGrounded() == false || _currentPlatform == null)
                return;
            
            Vector2 jumpDirection = -_constantForce.force.normalized;
            
            Vector2 currentVelocity = _rigidbody2D.linearVelocity;
            Vector2 gravityDirection = _constantForce.force.normalized;
            Vector2 localRight = new Vector2(gravityDirection.y, -gravityDirection.x);
            Vector2 horizontalVelocity = Vector2.Dot(currentVelocity, localRight) * localRight;
            
            _rigidbody2D.linearVelocity = horizontalVelocity + jumpDirection * JumpForce;
        }
    }
}