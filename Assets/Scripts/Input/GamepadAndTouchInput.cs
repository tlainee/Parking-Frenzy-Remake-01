using UnityEngine;

namespace ParkingFrenzy.Input
{
    /// <summary>
    /// 手柄输入 - Xbox/PS手柄支持 (预留框架)
    /// 摇杆控制方向, RT/LT控制油门刹车, RB震动反馈
    /// </summary>
    public class GamepadInput : MonoBehaviour, IInputProvider
    {
        [Header("手柄映射 (Unity Input System)")]
        [SerializeField] private string throttleAxis = "RightTrigger";
        [SerializeField] private string brakeAxis = "LeftTrigger";
        [SerializeField] private string steerAxis = "LeftStickHorizontal";
        [SerializeField] private string handBrakeButton = "ButtonSouth"; // A/X键
        
        [Header("参数")]
        [SerializeField] private float deadZone = 0.1f;
        [SerializeField] private float steerSmoothing = 5f;
        
        private float _throttle, _brake, _steer, _reverse;
        private bool _handBrake;
        private float _hapticIntensity;
        private float _hapticTimer;
        
        public float Throttle => _throttle;
        public float Brake => _brake;
        public float Steer => _steer;
        public float Reverse => _reverse;
        public bool HandBrake => _handBrake;
        public string InputName => "Gamepad (Xbox/PS)";
        public bool IsActive { get; set; } = true;
        public float HapticIntensity { get => _hapticIntensity; set => _hapticIntensity = value; }
        
        public void TriggerHaptic(float intensity, float duration)
        {
            _hapticIntensity = intensity;
            _hapticTimer = duration;
            // TODO: 使用InputSystem.Gamepad.current.SetMotorSpeeds()
        }
        
        public void UpdateInput()
        {
            if (!IsActive) return;
            
            // 旧版Input管理器 (后续迁移到Input System)
            try
            {
                float rawThrottle = UnityEngine.Input.GetAxis(throttleAxis);
                float rawBrake = UnityEngine.Input.GetAxis(brakeAxis);
                float rawSteer = UnityEngine.Input.GetAxis(steerAxis);
                
                // 应用死区
                _throttle = ApplyDeadZone(rawThrottle, deadZone);
                _brake = ApplyDeadZone(rawBrake, deadZone);
                
                float targetSteer = ApplyDeadZone(rawSteer, deadZone);
                _steer = Mathf.Lerp(_steer, targetSteer, Time.deltaTime * steerSmoothing);
                
                _handBrake = UnityEngine.Input.GetButton(handBrakeButton);
                
                // 震动衰减
                if (_hapticTimer > 0)
                {
                    _hapticTimer -= Time.deltaTime;
                    if (_hapticTimer <= 0) _hapticIntensity = 0;
                }
            }
            catch
            {
                // Input轴未配置时的容错
            }
        }
        
        private float ApplyDeadZone(float value, float zone)
        {
            if (Mathf.Abs(value) < zone) return 0f;
            return (value - Mathf.Sign(value) * zone) / (1f - zone);
        }
    }
    
    /// <summary>
    /// 移动端触屏输入 - 虚拟摇杆+刹车按钮 (预留框架)
    /// </summary>
    public class MobileTouchInput : MonoBehaviour, IInputProvider
    {
        [Header("虚拟摇杆")]
        [SerializeField] private RectTransform joystickArea;
        [SerializeField] private RectTransform joystickKnob;
        [SerializeField] private float joystickRadius = 80f;
        
        [Header("刹车按钮")]
        [SerializeField] private RectTransform brakeButton;
        
        [Header("参数")]
        [SerializeField] private float steerSmoothing = 8f;
        
        private float _throttle, _brake, _steer, _reverse;
        private bool _handBrake;
        private int _joystickTouchId = -1;
        private Vector2 _joystickStartPos;
        
        public float Throttle => _throttle;
        public float Brake => _brake;
        public float Steer => _steer;
        public float Reverse => _reverse;
        public bool HandBrake => _handBrake;
        public string InputName => "Mobile Touch (Joystick+Brake)";
        public bool IsActive { get; set; } = true;
        public float HapticIntensity { get; set; }
        
        public void TriggerHaptic(float intensity, float duration)
        {
            #if UNITY_IOS
            // iOS: UnityEngine.iOS.Device.SetHapticsEnabled
            #elif UNITY_ANDROID
            // Android: Handheld.Vibrate()
            Handheld.Vibrate();
            #endif
        }
        
        public void UpdateInput()
        {
            if (!IsActive) return;
            
            // 摇杆输入处理
            HandleJoystick();
            
            // 刹车按钮
            HandleBrakeButton();
        }
        
        private void HandleJoystick()
        {
            // TODO: 实现虚拟摇杆逻辑
            // 使用Unity.EventSystems或自定义Touch处理
            // 摇杆Y轴 = 油门/倒车, X轴 = 转向
        }
        
        private void HandleBrakeButton()
        {
            // TODO: 实现浮动刹车按钮
            // 支持按住刹车、松开松刹
        }
    }
}
