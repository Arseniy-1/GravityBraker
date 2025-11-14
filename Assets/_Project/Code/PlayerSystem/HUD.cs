using UnityEngine;

namespace _Project.Code.PlayerSystem
{
    public class HUD : MonoBehaviour
    {
        [SerializeField] private CanvasGroup _virtualControls;
    
        private void Awake()
        {
            SetupControls();
        }

        private void SetupControls()
        {
            if(Application.isMobilePlatform)
                _virtualControls.alpha = 0;
            else
                _virtualControls.alpha = 0;
        }
    }
}