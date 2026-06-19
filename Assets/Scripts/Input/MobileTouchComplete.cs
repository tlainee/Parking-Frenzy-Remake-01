using UnityEngine;
using UnityEngine.EventSystems;

namespace ParkingFrenzy.Input
{
    /// <summary>
    /// 虚拟摇杆组件 - 用于移动端触屏操控
    /// 挂在Canvas下的UI物体上，左半屏触发
    /// </summary>
    public class VirtualJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        [Header("引用")]
        [SerializeField] private RectTransform joystickArea;    // 摇杆活动区域(整个左半屏)
        [SerializeField] private RectTransform joystickBase;    // 摇杆底座(圆形)
        [SerializeField] private RectTransform joystickKnob;    // 摇杆摇柄(小圆)
        
        [Header("参数")]
        [SerializeField] private float radius = 80f;            // 摇杆半径
        [SerializeField] private float deadZone = 0.1f;         // 死区
        
        private Vector2 _inputVector;
        private bool _isActive;
        private int _pointerId = -1;
        private Vector2 _basePosition;
        
        /// <summary>水平值 -1~1</summary>
        public float Horizontal => _inputVector.x;
        /// <summary>垂直值 -1~1</summary>
        public float Vertical => _inputVector.y;
        
        private void Start()
        {
            if (joystickKnob) joystickKnob.anchoredPosition = Vector2.zero;
            if (joystickBase) joystickBase.gameObject.SetActive(false);
        }
        
        public void OnPointerDown(PointerEventData eventData)
        {
            _isActive = true;
            _pointerId = eventData.pointerId;
            _basePosition = eventData.position;
            
            // 移动底座到触摸位置
            if (joystickBase)
            {
                joystickBase.gameObject.SetActive(true);
                joystickBase.position = eventData.position;
            }
            
            OnDrag(eventData);
        }
        
        public void OnDrag(PointerEventData eventData)
        {
            if (!_isActive || eventData.pointerId != _pointerId) return;
            
            Vector2 offset = eventData.position - _basePosition;
            float distance = offset.magnitude;
            
            if (distance > radius)
                offset = offset.normalized * radius;
            
            // 计算归一化输入
            _inputVector = offset / radius;
            
            // 应用死区
            if (_inputVector.magnitude < deadZone)
                _inputVector = Vector2.zero;
            
            // 更新摇柄位置
            if (joystickKnob)
                joystickKnob.anchoredPosition = offset;
        }
        
        public void OnPointerUp(PointerEventData eventData)
        {
            if (eventData.pointerId != _pointerId) return;
            
            _isActive = false;
            _pointerId = -1;
            _inputVector = Vector2.zero;
            
            if (joystickKnob) joystickKnob.anchoredPosition = Vector2.zero;
            if (joystickBase) joystickBase.gameObject.SetActive(false);
        }
    }
    
    /// <summary>
    /// 浮动刹车按钮 - 按住刹车松开释放
    /// </summary>
    public class VirtualBrakeButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        [SerializeField] private UnityEngine.UI.Image buttonImage;
        [SerializeField] private Color normalColor = new Color(1f, 0.3f, 0.3f, 0.6f);
        [SerializeField] private Color pressedColor = new Color(1f, 0.1f, 0.1f, 0.9f);
        
        private bool _isPressed;
        
        public bool IsPressed => _isPressed;
        
        private void Start()
        {
            if (buttonImage) buttonImage.color = normalColor;
        }
        
        public void OnPointerDown(PointerEventData eventData)
        {
            _isPressed = true;
            if (buttonImage) buttonImage.color = pressedColor;
        }
        
        public void OnPointerUp(PointerEventData eventData)
        {
            _isPressed = false;
            if (buttonImage) buttonImage.color = normalColor;
        }
    }
    
    /// <summary>
    /// 完整的移动端触屏输入 - 整合虚拟摇杆+刹车按钮
    /// </summary>
    public class MobileTouchInputComplete : MonoBehaviour, IInputProvider
    {
        [Header("UI引用")]
        [SerializeField] private VirtualJoystick joystick;
        [SerializeField] private VirtualBrakeButton brakeButton;
        
        [Header("参数")]
        [SerializeField] private float steerSmoothing = 8f;
        [SerializeField] private float throttleSmoothing = 10f;
        [SerializeField] private bool invertVerticalForReverse = true; // 摇杆下拉=倒车
        
        private float _throttle, _brake, _steer, _reverse;
        private bool _handBrake;
        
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
            // iOS触觉反馈
            // iOSHapticFeedback.Instance.TriggerFeedback(intensity);
            #elif UNITY_ANDROID
            if (intensity > 0.3f)
                Handheld.Vibrate();
            #endif
        }
        
        public void UpdateInput()
        {
            if (!IsActive) return;
            
            float targetThrottle = 0f;
            float targetReverse = 0f;
            float targetSteer = 0f;
            
            // 摇杆输入
            if (joystick != null)
            {
                float vertical = joystick.Vertical;
                float horizontal = joystick.Horizontal;
                
                // Y轴: 上推=油门，下拉=倒车
                if (vertical > 0f)
                    targetThrottle = vertical;
                else if (vertical < 0f && invertVerticalForReverse)
                    targetReverse = vertical;
                
                // X轴: 转向
                targetSteer = horizontal;
            }
            
            // 平滑处理
            _throttle = Mathf.Lerp(_throttle, targetThrottle, Time.deltaTime * throttleSmoothing);
            _reverse = Mathf.Lerp(_reverse, targetReverse, Time.deltaTime * throttleSmoothing);
            _steer = Mathf.Lerp(_steer, targetSteer, Time.deltaTime * steerSmoothing);
            
            // 松开回正
            if (Mathf.Abs(targetSteer) < 0.01f)
                _steer = Mathf.Lerp(_steer, 0f, Time.deltaTime * steerSmoothing * 2f);
            
            // 刹车按钮
            _brake = brakeButton != null && brakeButton.IsPressed ? 1f : 0f;
            _handBrake = false;
        }
    }
}
