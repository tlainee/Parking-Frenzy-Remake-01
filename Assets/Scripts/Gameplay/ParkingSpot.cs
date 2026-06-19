using UnityEngine;

namespace ParkingFrenzy.Gameplay
{
    /// <summary>
    /// 停车位检测 - 判断车辆是否正确停入车位
    /// </summary>
    public class ParkingSpot : MonoBehaviour
    {
        [Header("车位参数")]
        [SerializeField] private float positionThreshold = 0.5f;    // 位置误差容限(米)
        [SerializeField] private float angleThreshold = 15f;        // 角度误差容限(度)
        [SerializeField] private float speedThreshold = 0.3f;       // 停车速度阈值
        
        [Header("视觉反馈")]
        [SerializeField] private Renderer spotRenderer;
        [SerializeField] private Color availableColor = Color.yellow;
        [SerializeField] private Color successColor = Color.green;
        [SerializeField] private Color failColor = Color.red;
        
        // 状态
        private bool _isOccupied;
        private bool _isCompleted;
        private Vector3 _targetPosition;
        private Quaternion _targetRotation;
        
        // 事件
        public System.Action<ParkingSpot> OnParkingSuccess;
        public System.Action<ParkingSpot> OnParkingFail;
        
        public bool IsOccupied => _isOccupied;
        public bool IsCompleted => _isCompleted;
        public Vector3 TargetPosition => _targetPosition;
        public Quaternion TargetRotation => _targetRotation;
        
        private void Awake()
        {
            _targetPosition = transform.position;
            _targetRotation = transform.rotation;
            SetColor(availableColor);
        }
        
        /// <summary>
        /// 检测车辆是否正确停入
        /// </summary>
        public ParkingResult CheckParking(Transform carTransform, float carSpeed)
        {
            if (_isCompleted) return new ParkingResult(false, 0, 0, 0);
            
            // 必须几乎静止
            if (Mathf.Abs(carSpeed) > speedThreshold)
                return new ParkingResult(false, 0, 0, 0);
            
            // 位置检测
            float positionError = Vector3.Distance(carTransform.position, _targetPosition);
            bool positionOk = positionError <= positionThreshold;
            
            // 角度检测 (只考虑Y轴旋转)
            float angleError = Mathf.Abs(Mathf.DeltaAngle(
                carTransform.eulerAngles.y, _targetRotation.eulerAngles.y));
            bool angleOk = angleError <= angleThreshold;
            
            // 计算星级
            int stars = 0;
            float positionScore = 1f - (positionError / positionThreshold);
            float angleScore = 1f - (angleError / angleThreshold);
            float totalScore = (positionScore + angleScore) * 0.5f;
            
            if (positionOk && angleOk)
            {
                if (totalScore > 0.9f) stars = 3;
                else if (totalScore > 0.7f) stars = 2;
                else stars = 1;
                
                _isCompleted = true;
                SetColor(successColor);
                OnParkingSuccess?.Invoke(this);
            }
            
            return new ParkingResult(positionOk && angleOk, positionError, angleError, stars);
        }
        
        /// <summary>
        /// 标记停车失败
        /// </summary>
        public void MarkFailed()
        {
            SetColor(failColor);
            OnParkingFail?.Invoke(this);
        }
        
        /// <summary>
        /// 重置车位状态
        /// </summary>
        public void Reset()
        {
            _isOccupied = false;
            _isCompleted = false;
            SetColor(availableColor);
        }
        
        private void SetColor(Color color)
        {
            if (spotRenderer != null)
            {
                spotRenderer.material.color = color;
            }
        }
        
        private void OnDrawGizmos()
        {
            Gizmos.color = _isCompleted ? Color.green : Color.yellow;
            Gizmos.DrawWireCube(transform.position, new Vector3(2.5f, 0.1f, 5f));
            Gizmos.DrawRay(transform.position, transform.forward * 2f);
        }
    }
    
    /// <summary>
    /// 停车结果数据
    /// </summary>
    public struct ParkingResult
    {
        public bool Success;
        public float PositionError;
        public float AngleError;
        public int Stars;
        
        public ParkingResult(bool success, float posError, float angleError, int stars)
        {
            Success = success;
            PositionError = posError;
            AngleError = angleError;
            Stars = stars;
        }
    }
}
