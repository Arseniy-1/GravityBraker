using UnityEngine;

namespace _Project.Code.PlayerSystem
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class Player : MonoBehaviour
    {
        [SerializeField] private ConstantForce2D _constantForce;
        [SerializeField] private PlayerInputHandler _playerInputHandler;
        [SerializeField] private PlayerCollisionDetector _playerCollisionDetector;
        [SerializeField] private GroundChecker _groundChecker;

        private PlayerMover _playerMover;
        
        private Rigidbody2D _rigidbody2D;

        private void Awake()
        {
            _rigidbody2D = GetComponent<Rigidbody2D>();

            _playerMover = new PlayerMover(_constantForce, _playerInputHandler, _playerCollisionDetector, _groundChecker, _rigidbody2D, transform);
        }

        private void Update()
        {
            _playerMover.Update();
        }

        private void OnDestroy()
        {
            _playerMover.Dispose();
        }
    }
}