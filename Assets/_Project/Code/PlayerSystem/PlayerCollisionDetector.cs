using System;
using UnityEngine;

namespace _Project.Code.PlayerSystem
{
    public class PlayerCollisionDetector : MonoBehaviour
    {
        public event Action<Platform> PlatformDetected;
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.TryGetComponent(out Platform platform)) 
                PlatformDetected?.Invoke(platform);
        }
    }
}