using UnityEngine;
using System.Collections.Generic;

namespace ParkingFrenzy.Gameplay
{
    /// <summary>
    /// 关卡管理器 - 控制关卡加载、进度、评分
    /// </summary>
    public class LevelManager : MonoBehaviour
    {
        [Header("关卡配置")]
        [SerializeField] private int currentLevel = 1;
        [SerializeField] private int maxLevel = 10;  // MVP版本先做10关
        [SerializeField] private float timeLimit = 60f;  // 每关时间限制(秒)
        
        [Header("引用")]
        [SerializeField] private Transform carSpawnPoint;
        [SerializeField] private ParkingSpot[] parkingSpots;
        [SerializeField] private GameObject[] obstacles;
        
        [Header("评分")]
        [SerializeField] private int baseScore = 100;
        [SerializeField] private int timeBonusMultiplier = 2;
        [SerializeField] private int starBonus = 50;
        
        // 关卡状态
        private float _timeRemaining;
        private int _collisionCount;
        private int _starsEarned;
        private int _scoreEarned;
        private bool _isLevelActive;
        private bool _isPaused;
        
        // 事件
        public System.Action<int> OnLevelStarted;
        public System.Action<int, int> OnLevelCompleted;  // (关卡, 星级)
        public System.Action OnLevelFailed;
        public System.Action<float> OnTimerUpdate;
        public System.Action<int> OnCollisionOccurred;
        
        // 公开属性
        public int CurrentLevel => currentLevel;
        public float TimeRemaining => _timeRemaining;
        public int StarsEarned => _starsEarned;
        public int ScoreEarned => _scoreEarned;
        public bool IsLevelActive => _isLevelActive;
        
        private void Start()
        {
            LoadLevel(currentLevel);
        }
        
        private void Update()
        {
            if (!_isLevelActive || _isPaused) return;
            
            // 更新计时器
            _timeRemaining -= Time.deltaTime;
            OnTimerUpdate?.Invoke(_timeRemaining);
            
            if (_timeRemaining <= 0)
            {
                FailLevel();
            }
        }
        
        /// <summary>
        /// 加载指定关卡
        /// </summary>
        public void LoadLevel(int level)
        {
            currentLevel = Mathf.Clamp(level, 1, maxLevel);
            
            // 重置状态
            _timeRemaining = timeLimit;
            _collisionCount = 0;
            _starsEarned = 0;
            _scoreEarned = 0;
            _isLevelActive = true;
            _isPaused = false;
            
            // 重置停车位
            foreach (var spot in parkingSpots)
            {
                if (spot != null) spot.Reset();
            }
            
            // TODO: 根据关卡编号加载不同的场景配置
            // 目前MVP版本使用同一个场景，后续可扩展为多关卡
            
            OnLevelStarted?.Invoke(currentLevel);
            Debug.Log($"[LevelManager] 关卡 {currentLevel} 已加载");
        }
        
        /// <summary>
        /// 检测停车是否成功
        /// </summary>
        public void CheckParkingResult(Transform carTransform, float carSpeed)
        {
            if (!_isLevelActive) return;
            
            foreach (var spot in parkingSpots)
            {
                if (spot == null || spot.IsCompleted) continue;
                
                var result = spot.CheckParking(carTransform, carSpeed);
                if (result.Success)
                {
                    _starsEarned = result.Stars;
                    CalculateScore();
                    CompleteLevel();
                    return;
                }
            }
        }
        
        /// <summary>
        /// 记录碰撞
        /// </summary>
        public void RecordCollision(float force)
        {
            if (!_isLevelActive) return;
            
            _collisionCount++;
            OnCollisionOccurred?.Invoke(_collisionCount);
            
            // 碰撞3次以上扣除星级
            if (_collisionCount > 3)
            {
                _starsEarned = Mathf.Max(0, _starsEarned - 1);
            }
            
            Debug.Log($"[LevelManager] 碰撞 #{_collisionCount}, 力度: {force:F2}");
        }
        
        /// <summary>
        /// 完成关卡
        /// </summary>
        private void CompleteLevel()
        {
            _isLevelActive = false;
            CalculateScore();
            
            OnLevelCompleted?.Invoke(currentLevel, _starsEarned);
            Debug.Log($"[LevelManager] 关卡 {currentLevel} 完成! 星级: {_starsEarned}, 分数: {_scoreEarned}");
        }
        
        /// <summary>
        /// 关卡失败
        /// </summary>
        private void FailLevel()
        {
            _isLevelActive = false;
            OnLevelFailed?.Invoke();
            Debug.Log($"[LevelManager] 关卡 {currentLevel} 失败 - 时间耗尽");
        }
        
        /// <summary>
        /// 计算分数
        /// </summary>
        private void CalculateScore()
        {
            int timeBonus = Mathf.RoundToInt(_timeRemaining) * timeBonusMultiplier;
            int starBonusScore = _starsEarned * starBonus;
            int collisionPenalty = _collisionCount * 20;
            
            _scoreEarned = Mathf.Max(0, baseScore + timeBonus + starBonusScore - collisionPenalty);
        }
        
        /// <summary>
        /// 进入下一关
        /// </summary>
        public void NextLevel()
        {
            if (currentLevel < maxLevel)
            {
                LoadLevel(currentLevel + 1);
            }
            else
            {
                Debug.Log("[LevelManager] 已通关!");
            }
        }
        
        /// <summary>
        /// 重试当前关卡
        /// </summary>
        public void RetryLevel()
        {
            LoadLevel(currentLevel);
        }
        
        /// <summary>
        /// 暂停/继续
        /// </summary>
        public void TogglePause()
        {
            _isPaused = !_isPaused;
            Time.timeScale = _isPaused ? 0f : 1f;
        }
    }
}
