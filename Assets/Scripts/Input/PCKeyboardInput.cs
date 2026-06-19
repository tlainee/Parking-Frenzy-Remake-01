using UnityEngine;

namespace ParkingFrenzy.Input
{
    /// <summary>
    /// PC键盘输入 - WASD方向 + LShift刹车
    /// Player1专用
    /// </summary>
    public class PCKeyboardInput : MonoBehaviour, IInputProvider
    {
        [Header("按键配置")]
        [SerializeField] private KeyCode accelerateKey = KeyCode.W;
        [SerializeField] private KeyCode reverseKey = KeyCode.S;
        [SerializeField] private KeyCode steerLeftKey = KeyCode.A;
        [SerializeField] private KeyCode steerRightKey = KeyCode.D;
        [SerializeField] private KeyCode brakeKey = KeyCode.LeftShift;
        [SerializeField] private KeyCode handBrakeKey = KeyCode.Space;
        
        [Header("灵敏度")]
        [SerializeField] private float steerSpeed = 5f;
        [SerializeField] private float throttleSmoothing = 8f;
        
        private float _throttle;
        private float _brake;
        private float _steer;
        private float _reverse;
        private bool _handBrake;
        
        public float Throttle => _throttle;
        public float Brake => _brake;
        public float Steer => _steer;
        public float Reverse => _reverse;
        public bool HandBrake => _handBrake;
        public string InputName => "PC Keyboard (WASD+LShift)";
        public bool IsActive { get; set; } = true;
        public float HapticIntensity { get; set; } = 0f;
        
        public void TriggerHaptic(float intensity, float duration)
        {
            // PC键盘不支持震动，可扩展为屏幕震动效果
        }
        
        public void UpdateInput()
        {
            if (!IsActive) return;
            
            // 油门
            float targetThrottle = UnityEngine.Input.GetKey(accelerateKey) ? 1f : 0f;
            _throttle = Mathf.Lerp(_throttle, targetThrottle, Time.deltaTime * throttleSmoothing);
            
            // 倒车
            float targetReverse = UnityEngine.Input.GetKey(reverseKey) ? -1f : 0f;
            _reverse = Mathf.Lerp(_reverse, targetReverse, Time.deltaTime * throttleSmoothing);
            
            // 刹车 (LShift)
            float targetBrake = UnityEngine.Input.GetKey(brakeKey) ? 1f : 0f;
            _brake = Mathf.Lerp(_brake, targetBrake, Time.deltaTime * 10f);
            
            // 手刹 (空格)
            _handBrake = UnityEngine.Input.GetKey(handBrakeKey);
            
            // 转向 (A/D)
            float targetSteer = 0f;
            if (UnityEngine.Input.GetKey(steerLeftKey)) targetSteer = -1f;
            if (UnityEngine.Input.GetKey(steerRightKey)) targetSteer = 1f;
            _steer = Mathf.Lerp(_steer, targetSteer, Time.deltaTime * steerSpeed);
            
            // 松开时快速回正
            if (targetSteer == 0f)
                _steer = Mathf.Lerp(_steer, 0f, Time.deltaTime * steerSpeed * 2f);
        }
    }
    
    /// <summary>
    /// PC双人模式 - Player2: 方向键 + 空格刹车
    /// </summary>
    public class PCKeyboardInputP2 : MonoBehaviour, IInputProvider
    {
        [Header("Player2 按键配置")]
        [SerializeField] private KeyCode accelerateKey = KeyCode.UpArrow;
        [SerializeField] private KeyCode reverseKey = KeyCode.DownArrow;
        [SerializeField] private KeyCode steerLeftKey = KeyCode.LeftArrow;
        [SerializeField] private KeyCode steerRightKey = KeyCode.RightArrow;
        [SerializeField] private KeyCode brakeKey = KeyCode.Space;
        
        [Header("灵敏度")]
        [SerializeField] private float steerSpeed = 5f;
        [SerializeField] private float throttleSmoothing = 8f;
        
        private float _throttle;
        private float _brake;
        private float _steer;
        private float _reverse;
        private bool _handBrake;
        
        public float Throttle => _throttle;
        public float Brake => _brake;
        public float Steer => _steer;
        public float Reverse => _reverse;
        public bool HandBrake => _handBrake;
        public string InputName => "PC Keyboard P2 (Arrows+Space)";
        public bool IsActive { get; set; } = true;
        public float HapticIntensity { get; set; } = 0f;
        
        public void TriggerHaptic(float intensity, float duration) { }
        
        public void UpdateInput()
        {
            if (!IsActive) return;
            
            float targetThrottle = UnityEngine.Input.GetKey(accelerateKey) ? 1f : 0f;
            _throttle = Mathf.Lerp(_throttle, targetThrottle, Time.deltaTime * throttleSmoothing);
            
            float targetReverse = UnityEngine.Input.GetKey(reverseKey) ? -1f : 0f;
            _reverse = Mathf.Lerp(_reverse, targetReverse, Time.deltaTime * throttleSmoothing);
            
            float targetBrake = UnityEngine.Input.GetKey(brakeKey) ? 1f : 0f;
            _brake = Mathf.Lerp(_brake, targetBrake, Time.deltaTime * 10f);
            
            _handBrake = UnityEngine.Input.GetKeyDown(brakeKey);
            
            float targetSteer = 0f;
            if (UnityEngine.Input.GetKey(steerLeftKey)) targetSteer = -1f;
            if (UnityEngine.Input.GetKey(steerRightKey)) targetSteer = 1f;
            _steer = Mathf.Lerp(_steer, targetSteer, Time.deltaTime * steerSpeed);
            
            if (targetSteer == 0f)
                _steer = Mathf.Lerp(_steer, 0f, Time.deltaTime * steerSpeed * 2f);
        }
    }
}
