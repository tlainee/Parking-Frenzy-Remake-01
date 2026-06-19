using UnityEngine;

namespace ParkingFrenzy.AI
{
    /// <summary>
    /// AI交通车辆控制器 - 沿路径点自动行驶
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public class AITrafficCar : MonoBehaviour
    {
        [Header("路径")]
        [SerializeField] private Transform[] waypoints;
        [SerializeField] private bool loop = true;
        
        [Header("行驶参数")]
        [SerializeField] private float speed = 5f;
        [SerializeField] private float turnSpeed = 3f;
        [SerializeField] private float stopDistance = 1f;
        [SerializeField] private float waitTime = 1f;
        
        [Header("避障")]
        [SerializeField] private float detectionRadius = 3f;
        [SerializeField] private LayerMask obstacleLayers;
        
        private Rigidbody _rb;
        private int _currentWaypointIndex;
        private float _waitTimer;
        private bool _isWaiting;
        private bool _isReversed;  // 反向行驶(用于往返)
        
        public float Speed => speed;
        public bool IsMoving => !_isWaiting;
        
        private void Awake()
        {
            _rb = GetComponent<Rigidbody>();
            _rb.useGravity = true;
            _rb.linearDamping = 5f;
            _rb.angularDamping = 10f;
        }
        
        private void FixedUpdate()
        {
            if (waypoints == null || waypoints.Length == 0) return;
            
            if (_isWaiting)
            {
                _waitTimer -= Time.fixedDeltaTime;
                if (_waitTimer <= 0) _isWaiting = false;
                _rb.linearVelocity = Vector3.zero;
                return;
            }
            
            Transform target = waypoints[_currentWaypointIndex];
            if (target == null) return;
            
            Vector3 direction = target.position - transform.position;
            direction.y = 0;
            float distance = direction.magnitude;
            
            // 到达路径点
            if (distance < stopDistance)
            {
                AdvanceWaypoint();
                return;
            }
            
            // 前方碰撞检测
            if (Physics.SphereCast(transform.position, 0.5f, transform.forward, 
                out RaycastHit hit, detectionRadius, obstacleLayers))
            {
                // 前方有障碍，减速等待
                _rb.linearVelocity = Vector3.zero;
                return;
            }
            
            // 转向目标
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 
                Time.fixedDeltaTime * turnSpeed);
            
            // 前进
            Vector3 moveForce = transform.forward * speed;
            _rb.linearVelocity = new Vector3(moveForce.x, _rb.linearVelocity.y, moveForce.z);
        }
        
        private void AdvanceWaypoint()
        {
            if (_isReversed)
            {
                _currentWaypointIndex--;
                if (_currentWaypointIndex < 0)
                {
                    if (loop)
                    {
                        _currentWaypointIndex = 1;
                        _isReversed = false;
                    }
                    else
                    {
                        _isWaiting = true;
                        _waitTimer = waitTime * 3f;
                        _currentWaypointIndex = 0;
                    }
                }
            }
            else
            {
                _currentWaypointIndex++;
                if (_currentWaypointIndex >= waypoints.Length)
                {
                    if (loop)
                    {
                        _currentWaypointIndex = 0;
                    }
                    else
                    {
                        // 到达终点，反向行驶
                        _isReversed = true;
                        _currentWaypointIndex = waypoints.Length - 2;
                    }
                    _isWaiting = true;
                    _waitTimer = waitTime;
                }
            }
        }
        
        /// <summary>
        /// 设置路径点
        /// </summary>
        public void SetWaypoints(Transform[] points)
        {
            waypoints = points;
            _currentWaypointIndex = 0;
            _isReversed = false;
        }
        
        /// <summary>
        /// 暂停/恢复AI
        /// </summary>
        public void SetPaused(bool paused)
        {
            _isWaiting = paused;
            if (paused) _rb.linearVelocity = Vector3.zero;
        }
        
        private void OnDrawGizmos()
        {
            if (waypoints == null) return;
            
            Gizmos.color = Color.cyan;
            for (int i = 0; i < waypoints.Length; i++)
            {
                if (waypoints[i] == null) continue;
                
                Gizmos.DrawWireSphere(waypoints[i].position, 0.3f);
                
                if (i > 0 && waypoints[i - 1] != null)
                    Gizmos.DrawLine(waypoints[i - 1].position, waypoints[i].position);
            }
            
            // 连接最后到第一个(循环时)
            if (loop && waypoints.Length > 1 && 
                waypoints[0] != null && waypoints[waypoints.Length - 1] != null)
            {
                Gizmos.color = Color.yellow;
                Gizmos.DrawLine(waypoints[waypoints.Length - 1].position, waypoints[0].position);
            }
        }
    }
    
    /// <summary>
    /// AI交通管理器 - 管理场景中所有AI车辆
    /// </summary>
    public class AITrafficManager : MonoBehaviour
    {
        [SerializeField] private AITrafficCar[] aiCars;
        [SerializeField] private bool spawnOnStart = true;
        
        [Header("预制体")]
        [SerializeField] private GameObject[] aiCarPrefabs;
        
        [Header("生成点")]
        [SerializeField] private Transform[] spawnPoints;
        
        private void Start()
        {
            if (spawnOnStart && spawnPoints != null && aiCarPrefabs != null)
            {
                SpawnTraffic();
            }
        }
        
        /// <summary>
        /// 生成AI交通
        /// </summary>
        public void SpawnTraffic()
        {
            for (int i = 0; i < spawnPoints.Length; i++)
            {
                if (spawnPoints[i] == null) continue;
                
                int prefabIndex = Random.Range(0, aiCarPrefabs.Length);
                if (aiCarPrefabs[prefabIndex] == null) continue;
                
                var car = Instantiate(aiCarPrefabs[prefabIndex], 
                    spawnPoints[i].position, spawnPoints[i].rotation);
                car.transform.parent = transform;
            }
        }
        
        /// <summary>
        /// 暂停/恢复所有AI交通
        /// </summary>
        public void SetAllPaused(bool paused)
        {
            if (aiCars == null) return;
            foreach (var car in aiCars)
            {
                if (car != null) car.SetPaused(paused);
            }
        }
    }
}
