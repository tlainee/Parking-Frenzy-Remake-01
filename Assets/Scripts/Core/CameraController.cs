using UnityEngine;

namespace ParkingFrenzy.Core
{
    /// <summary>
    /// 摄像机控制器 - 跟随车辆，支持多种视角
    /// </summary>
    public class CameraController : MonoBehaviour
    {
        public enum CameraMode { ThirdPerson, TopDown, Follow, FreeOrbit }
        
        [Header("目标")]
        [SerializeField] private Transform target;
        
        [Header("摄像机模式")]
        [SerializeField] private CameraMode mode = CameraMode.ThirdPerson;
        
        [Header("跟随参数")]
        [SerializeField] private Vector3 offset = new Vector3(0f, 5f, -8f);
        [SerializeField] private float followSpeed = 5f;
        [SerializeField] private float rotationSpeed = 3f;
        
        [Header("俯视参数")]
        [SerializeField] private float topDownHeight = 20f;
        [SerializeField] private float topDownAngle = 75f;
        
        [Header("碰撞")]
        [SerializeField] private LayerMask collisionLayers;
        [SerializeField] private float collisionRadius = 0.2f;
        
        private Transform _currentTarget;
        private Vector3 _currentOffset;
        
        public void SetTarget(Transform newTarget)
        {
            _currentTarget = newTarget;
        }
        
        private void Start()
        {
            _currentTarget = target;
            _currentOffset = offset;
        }
        
        private void LateUpdate()
        {
            if (_currentTarget == null) return;
            
            switch (mode)
            {
                case CameraMode.ThirdPerson:
                    UpdateThirdPerson();
                    break;
                case CameraMode.TopDown:
                    UpdateTopDown();
                    break;
                case CameraMode.Follow:
                    UpdateFollow();
                    break;
                case CameraMode.FreeOrbit:
                    UpdateFreeOrbit();
                    break;
            }
        }
        
        private void UpdateThirdPerson()
        {
            // 计算期望位置
            Vector3 desiredPosition = _currentTarget.position + 
                _currentTarget.rotation * _currentOffset;
            
            // 摄像机碰撞检测
            Vector3 direction = desiredPosition - _currentTarget.position;
            if (Physics.SphereCast(_currentTarget.position, collisionRadius, 
                direction.normalized, out RaycastHit hit, direction.magnitude, collisionLayers))
            {
                desiredPosition = _currentTarget.position + direction.normalized * hit.distance;
            }
            
            // 平滑跟随
            transform.position = Vector3.Lerp(transform.position, desiredPosition, 
                Time.deltaTime * followSpeed);
            
            // 平滑旋转朝向目标
            Quaternion targetRotation = Quaternion.LookRotation(
                _currentTarget.position - transform.position + Vector3.up * 2f);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 
                Time.deltaTime * rotationSpeed);
        }
        
        private void UpdateTopDown()
        {
            Vector3 desiredPosition = _currentTarget.position + 
                new Vector3(0f, topDownHeight, -2f);
            
            transform.position = Vector3.Lerp(transform.position, desiredPosition, 
                Time.deltaTime * followSpeed);
            
            transform.rotation = Quaternion.Euler(topDownAngle, _currentTarget.eulerAngles.y, 0f);
        }
        
        private void UpdateFollow()
        {
            Vector3 desiredPosition = _currentTarget.position + 
                _currentTarget.TransformDirection(_currentOffset);
            
            transform.position = Vector3.Lerp(transform.position, desiredPosition, 
                Time.deltaTime * followSpeed);
            
            transform.LookAt(_currentTarget.position + Vector3.up);
        }
        
        private void UpdateFreeOrbit()
        {
            // 鼠标控制轨道旋转
            float mouseX = UnityEngine.Input.GetAxis("Mouse X") * rotationSpeed;
            float mouseY = UnityEngine.Input.GetAxis("Mouse Y") * rotationSpeed;
            
            _currentOffset = Quaternion.Euler(mouseY, mouseX, 0f) * _currentOffset;
            
            Vector3 desiredPosition = _currentTarget.position + _currentOffset;
            transform.position = Vector3.Lerp(transform.position, desiredPosition, 
                Time.deltaTime * followSpeed);
            
            transform.LookAt(_currentTarget.position);
        }
        
        /// <summary>
        /// 切换摄像机模式
        /// </summary>
        public void SwitchMode(CameraMode newMode)
        {
            mode = newMode;
            Debug.Log($"[Camera] 切换到: {newMode}");
        }
        
        /// <summary>
        /// 快速切换视角 (C键)
        /// </summary>
        private void Update()
        {
            if (UnityEngine.Input.GetKeyDown(KeyCode.C))
            {
                int next = ((int)mode + 1) % System.Enum.GetValues(typeof(CameraMode)).Length;
                SwitchMode((CameraMode)next);
            }
        }
    }
}
