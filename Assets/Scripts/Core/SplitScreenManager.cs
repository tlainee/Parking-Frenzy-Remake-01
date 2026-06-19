using UnityEngine;

namespace ParkingFrenzy.Core
{
    /// <summary>
    /// 双人分屏摄像机管理器
    /// </summary>
    public class SplitScreenManager : MonoBehaviour
    {
        [Header("摄像机")]
        [SerializeField] private Camera cameraP1;
        [SerializeField] private Camera cameraP2;
        
        [Header("分屏模式")]
        [SerializeField] private SplitMode mode = SplitMode.Horizontal;
        
        public enum SplitMode
        {
            Horizontal,   // 左右分屏
            Vertical,     // 上下分屏
            SingleP1,     // 仅P1
            SingleP2      // 仅P2
        }
        
        [Header("跟随目标")]
        [SerializeField] private Transform targetP1;
        [SerializeField] private Transform targetP2;
        
        private CameraController _ccP1;
        private CameraController _ccP2;
        
        private void Awake()
        {
            _ccP1 = cameraP1?.GetComponent<CameraController>();
            _ccP2 = cameraP2?.GetComponent<CameraController>();
        }
        
        private void Start()
        {
            ApplySplitMode();
        }
        
        public void SetTargets(Transform p1, Transform p2)
        {
            targetP1 = p1;
            targetP2 = p2;
            _ccP1?.SetTarget(p1);
            _ccP2?.SetTarget(p2);
        }
        
        public void SetMode(SplitMode newMode)
        {
            mode = newMode;
            ApplySplitMode();
        }
        
        private void ApplySplitMode()
        {
            switch (mode)
            {
                case SplitMode.Horizontal:
                    if (cameraP1)
                    {
                        cameraP1.gameObject.SetActive(true);
                        cameraP1.rect = new Rect(0f, 0f, 0.5f, 1f);
                    }
                    if (cameraP2)
                    {
                        cameraP2.gameObject.SetActive(true);
                        cameraP2.rect = new Rect(0.5f, 0f, 0.5f, 1f);
                    }
                    break;
                    
                case SplitMode.Vertical:
                    if (cameraP1)
                    {
                        cameraP1.gameObject.SetActive(true);
                        cameraP1.rect = new Rect(0f, 0.5f, 1f, 0.5f);
                    }
                    if (cameraP2)
                    {
                        cameraP2.gameObject.SetActive(true);
                        cameraP2.rect = new Rect(0f, 0f, 1f, 0.5f);
                    }
                    break;
                    
                case SplitMode.SingleP1:
                    if (cameraP1)
                    {
                        cameraP1.gameObject.SetActive(true);
                        cameraP1.rect = new Rect(0f, 0f, 1f, 1f);
                    }
                    if (cameraP2) cameraP2.gameObject.SetActive(false);
                    break;
                    
                case SplitMode.SingleP2:
                    if (cameraP1) cameraP1.gameObject.SetActive(false);
                    if (cameraP2)
                    {
                        cameraP2.gameObject.SetActive(true);
                        cameraP2.rect = new Rect(0f, 0f, 1f, 1f);
                    }
                    break;
            }
        }
        
        // F1~F4切换分屏模式
        private void Update()
        {
            if (UnityEngine.Input.GetKeyDown(KeyCode.F1)) SetMode(SplitMode.SingleP1);
            if (UnityEngine.Input.GetKeyDown(KeyCode.F2)) SetMode(SplitMode.SingleP2);
            if (UnityEngine.Input.GetKeyDown(KeyCode.F3)) SetMode(SplitMode.Horizontal);
            if (UnityEngine.Input.GetKeyDown(KeyCode.F4)) SetMode(SplitMode.Vertical);
        }
    }
}
