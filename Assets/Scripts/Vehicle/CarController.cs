using UnityEngine;
using ParkingFrenzy.Input;

namespace ParkingFrenzy.Vehicle
{
    /// <summary>
    /// 车辆物理控制器 - Arcade风格驾驶手感
    /// 参考原版Parking Frenzy的"易上手难精通"物理模型
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public class CarController : MonoBehaviour
    {
        [Header("引用")]
        [SerializeField] private Transform[] wheels;           // 4个车轮视觉模型
        [SerializeField] private Transform centerOfMass;        // 重心位置
        [SerializeField] private ParticleSystem exhaustParticle; // 排气特效
        [SerializeField] private AudioSource engineAudio;       // 引擎音效
        [SerializeField] private AudioSource brakeAudio;        // 刹车音效
        [SerializeField] private AudioSource crashAudio;        // 碰撞音效
        
        [Header("动力参数")]
        [SerializeField] private float maxSpeed = 15f;          // 最大速度 m/s
        [SerializeField] private float acceleration = 8f;       // 加速度
        [SerializeField] private float brakeForce = 12f;        // 刹车力
        [SerializeField] private float reverseSpeed = 5f;       // 倒车速度
        [SerializeField] private float idleDeceleration = 2f;   // 自然减速
        
        [Header("转向参数")]
        [SerializeField] private float maxSteerAngle = 35f;     // 最大转向角
        [SerializeField] private float steerSpeed = 3f;         // 转向速度
        [SerializeField] private float steerSpeedFactor = 0.5f; // 高速时转向衰减
        
        [Header("物理参数")]
        [SerializeField] private float gripFactor = 0.9f;       // 抓地力
        [SerializeField] private float driftFactor = 0.3f;      // 漂移系数
        [SerializeField] private float handBrakeDrift = 0.8f;   // 手刹漂移强度
        
        [Header("碰撞反馈")]
        [SerializeField] private float collisionHapticThreshold = 2f; // 触发震动阈值
        [SerializeField] private float maxCollisionForce = 10f;
        
        // 当前状态
        private Rigidbody _rb;
        private IInputProvider _input;
        private float _currentSpeed;
        private float _currentSteerAngle;
        private float _currentThrottle;
        private bool _isGrounded = true;
        private bool _isDrifting;
        private Vector3 _lastVelocity;
        
        // 事件
        public System.Action<float> OnSpeedChanged;       // 速度变化回调
        public System.Action<float> OnCollision;          // 碰撞回调(力度)
        public System.Action<bool> OnParkingSuccess;      // 停车成功回调
        public System.Action OnCarDamaged;                // 车辆受损回调
        
        // 公开属性
        public float CurrentSpeed => _currentSpeed;
        public float CurrentSteerAngle => _currentSteerAngle;
        public bool IsMoving => Mathf.Abs(_currentSpeed) > 0.1f;
        public bool IsDrifting => _isDrifting;
        
        private void Awake()
        {
            _rb = GetComponent<Rigidbody>();
            _rb.centerOfMass = centerOfMass ? 
                transform.InverseTransformPoint(centerOfMass.position) : 
                Vector3.zero;
            _rb.interpolation = RigidbodyInterpolation.Interpolate;
        }
        
        public void SetInput(IInputProvider input)
        {
            _input = input;
        }
        
        private void Update()
        {
            _input?.UpdateInput();
            UpdateWheels();
            UpdateAudio();
        }
        
        private void FixedUpdate()
        {
            if (_input == null) return;
            
            _currentSpeed = transform.InverseTransformDirection(_rb.linearVelocity).z;
            OnSpeedChanged?.Invoke(_currentSpeed);
            
            ApplySteering();
            ApplyThrottle();
            ApplyBraking();
            ApplyLateralFriction();
            
            _lastVelocity = _rb.linearVelocity;
        }
        
        private void ApplySteering()
        {
            float targetSteer = _input.Steer * maxSteerAngle;
            
            // 速度越高转向越迟钝
            float speedFactor = 1f - (Mathf.Abs(_currentSpeed) / maxSpeed) * steerSpeedFactor;
            float adjustedSteerSpeed = steerSpeed * speedFactor;
            
            _currentSteerAngle = Mathf.Lerp(_currentSteerAngle, targetSteer, 
                Time.fixedDeltaTime * adjustedSteerSpeed);
        }
        
        private void ApplyThrottle()
        {
            float throttle = _input.Throttle;
            float reverse = _input.Reverse;
            
            // 前进
            if (throttle > 0.01f && _currentSpeed < maxSpeed)
            {
                float force = acceleration * throttle;
                _rb.AddForce(transform.forward * force, ForceMode.Acceleration);
                _currentThrottle = throttle;
            }
            // 倒车
            else if (reverse < -0.01f && _currentSpeed > -reverseSpeed)
            {
                float force = acceleration * reverse * 0.6f;
                _rb.AddForce(transform.forward * force, ForceMode.Acceleration);
                _currentThrottle = reverse;
            }
            else
            {
                // 自然减速
                if (Mathf.Abs(_currentSpeed) > 0.1f)
                {
                    float decel = idleDeceleration * Mathf.Sign(_currentSpeed);
                    _rb.AddForce(-transform.forward * decel, ForceMode.Acceleration);
                }
                _currentThrottle = 0f;
            }
        }
        
        private void ApplyBraking()
        {
            float brake = _input.Brake;
            bool handBrake = _input.HandBrake;
            
            if (brake > 0.01f)
            {
                float brakeAmount = brakeForce * brake;
                _rb.AddForce(-transform.forward * Mathf.Sign(_currentSpeed) * brakeAmount, 
                    ForceMode.Acceleration);
                
                // 刹车音效
                if (brakeAudio && Mathf.Abs(_currentSpeed) > 2f)
                {
                    if (!brakeAudio.isPlaying) brakeAudio.Play();
                    brakeAudio.volume = Mathf.Clamp01(brake * Mathf.Abs(_currentSpeed) / maxSpeed);
                }
            }
            else if (brakeAudio && brakeAudio.isPlaying)
            {
                brakeAudio.Stop();
            }
            
            // 手刹漂移
            if (handBrake && Mathf.Abs(_currentSpeed) > 3f)
            {
                _isDrifting = true;
                _rb.AddForce(-transform.forward * Mathf.Sign(_currentSpeed) * brakeForce * 1.5f, 
                    ForceMode.Acceleration);
            }
            else
            {
                _isDrifting = false;
            }
        }
        
        private void ApplyLateralFriction()
        {
            // 侧向摩擦力 - 防止侧滑
            Vector3 lateralVelocity = _rb.linearVelocity - transform.forward * _currentSpeed;
            
            float grip = _isDrifting ? gripFactor * (1f - handBrakeDrift) : gripFactor;
            
            if (lateralVelocity.magnitude > 0.1f)
            {
                Vector3 lateralForce = -lateralVelocity.normalized * 
                    lateralVelocity.magnitude * grip * _rb.mass;
                _rb.AddForce(lateralForce * Time.fixedDeltaTime, ForceMode.Force);
            }
        }
        
        private void UpdateWheels()
        {
            if (wheels == null || wheels.Length < 4) return;
            
            // 前轮转向
            if (wheels[0]) wheels[0].localEulerAngles = new Vector3(0, _currentSteerAngle, 0);
            if (wheels[1]) wheels[1].localEulerAngles = new Vector3(0, _currentSteerAngle, 0);
            
            // 所有车轮旋转
            float wheelRotation = _currentSpeed * Time.deltaTime * 50f;
            foreach (var wheel in wheels)
            {
                if (wheel)
                {
                    wheel.Rotate(wheelRotation, 0, 0, Space.Self);
                }
            }
        }
        
        private void UpdateAudio()
        {
            if (engineAudio == null) return;
            
            float normalizedSpeed = Mathf.Abs(_currentSpeed) / maxSpeed;
            engineAudio.pitch = Mathf.Lerp(0.8f, 2f, normalizedSpeed);
            engineAudio.volume = Mathf.Lerp(0.3f, 1f, Mathf.Abs(_currentThrottle));
            
            if (!engineAudio.isPlaying && gameObject.activeInHierarchy)
                engineAudio.Play();
        }
        
        private void OnCollisionEnter(Collision collision)
        {
            float impactForce = collision.relativeVelocity.magnitude;
            
            if (impactForce > collisionHapticThreshold)
            {
                float normalizedForce = Mathf.Clamp01(impactForce / maxCollisionForce);
                OnCollision?.Invoke(normalizedForce);
                
                // 触发震动反馈
                _input?.TriggerHaptic(normalizedForce, 0.3f);
                
                // 播放碰撞音效
                if (crashAudio)
                {
                    crashAudio.volume = normalizedForce;
                    crashAudio.Play();
                }
                
                // 速度惩罚
                if (impactForce > 5f)
                {
                    OnCarDamaged?.Invoke();
                }
            }
        }
        
        /// <summary>
        /// 强制停车
        /// </summary>
        public void StopCar()
        {
            _rb.linearVelocity = Vector3.zero;
            _rb.angularVelocity = Vector3.zero;
            _currentSpeed = 0f;
        }
        
        /// <summary>
        /// 重置车辆位置和状态
        /// </summary>
        public void ResetCar(Vector3 position, Quaternion rotation)
        {
            StopCar();
            transform.position = position;
            transform.rotation = rotation;
        }
    }
}
