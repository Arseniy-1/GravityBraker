using UnityEngine;

namespace _Project.Code
{
    public class GroundChecker : MonoBehaviour
    {
        public bool IsGrounded()
        {
            float checkRadius = 0.2f;
            Vector2 checkPosition = transform.position;
    
            Collider2D[] hitColliders = Physics2D.OverlapCircleAll(checkPosition, checkRadius, LayerMask.GetMask("Ground"));
    
            return hitColliders.Length > 0;
        }
    }
}