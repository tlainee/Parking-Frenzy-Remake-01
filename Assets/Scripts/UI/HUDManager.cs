using UnityEngine;
using ParkingFrenzy.Vehicle;
using ParkingFrenzy.Gameplay;

namespace ParkingFrenzy.UI
{
    /// <summary>
    /// HUD显示 - 游戏内信息面板
    /// </summary>
    public class HUDManager : MonoBehaviour
    {
        [Header("引用")]
        [SerializeField] private CarController car;
        [SerializeField] private LevelManager levelManager;
        
        [Header("UI元素")]
        [SerializeField] private UnityEngine.UI.Text speedText;
        [SerializeField] private UnityEngine.UI.Text timerText;
        [SerializeField] private UnityEngine.UI.Text levelText;
        [SerializeField] private UnityEngine.UI.Text starsText;
        [SerializeField] private UnityEngine.UI.Text coinsText;
        [SerializeField] private UnityEngine.UI.Text messageText;
        [SerializeField] private UnityEngine.UI.Image star1;
        [SerializeField] private UnityEngine.UI.Image star2;
        [SerializeField] private UnityEngine.UI.Image star3;
        
        [Header("颜色")]
        [SerializeField] private Color timerWarningColor = Color.yellow;
        [SerializeField] private Color timerDangerColor = Color.red;
        
        private void Start()
        {
            if (levelManager != null)
            {
                levelManager.OnTimerUpdate += UpdateTimer;
                levelManager.OnLevelStarted += OnLevelStarted;
                levelManager.OnLevelCompleted += OnLevelCompleted;
                levelManager.OnLevelFailed += OnLevelFailed;
                levelManager.OnCollisionOccurred += OnCollision;
            }
            
            if (car != null)
            {
                car.OnSpeedChanged += UpdateSpeed;
            }
        }
        
        private void UpdateSpeed(float speed)
        {
            if (speedText == null) return;
            float kmh = Mathf.Abs(speed) * 3.6f; // m/s 转 km/h
            speedText.text = $"{kmh:F0} km/h";
        }
        
        private void UpdateTimer(float timeRemaining)
        {
            if (timerText == null) return;
            
            int minutes = Mathf.FloorToInt(timeRemaining / 60f);
            int seconds = Mathf.FloorToInt(timeRemaining % 60f);
            timerText.text = $"{minutes:00}:{seconds:00}";
            
            // 时间警告颜色
            if (timeRemaining < 10f)
                timerText.color = timerDangerColor;
            else if (timeRemaining < 20f)
                timerText.color = timerWarningColor;
            else
                timerText.color = Color.white;
        }
        
        private void OnLevelStarted(int level)
        {
            if (levelText != null) levelText.text = $"关卡 {level}";
            if (messageText != null) messageText.text = "";
            ClearStars();
        }
        
        private void OnLevelCompleted(int level, int stars)
        {
            ShowStars(stars);
            if (messageText != null)
            {
                messageText.text = $"停车成功!\n获得 {stars} 星";
                messageText.color = Color.green;
            }
        }
        
        private void OnLevelFailed()
        {
            if (messageText != null)
            {
                messageText.text = "时间耗尽!\n按R重试";
                messageText.color = Color.red;
            }
        }
        
        private void OnCollision(int count)
        {
            if (messageText != null && count > 0)
            {
                messageText.text = $"碰撞 {count} 次";
                messageText.color = Color.yellow;
                Invoke(nameof(ClearMessage), 1f);
            }
        }
        
        private void ShowStars(int count)
        {
            if (star1) star1.enabled = count >= 1;
            if (star2) star2.enabled = count >= 2;
            if (star3) star3.enabled = count >= 3;
        }
        
        private void ClearStars()
        {
            if (star1) star1.enabled = false;
            if (star2) star2.enabled = false;
            if (star3) star3.enabled = false;
        }
        
        private void ClearMessage()
        {
            if (messageText != null) messageText.text = "";
        }
        
        private void OnDestroy()
        {
            if (levelManager != null)
            {
                levelManager.OnTimerUpdate -= UpdateTimer;
                levelManager.OnLevelStarted -= OnLevelStarted;
                levelManager.OnLevelCompleted -= OnLevelCompleted;
                levelManager.OnLevelFailed -= OnLevelFailed;
                levelManager.OnCollisionOccurred -= OnCollision;
            }
            
            if (car != null)
            {
                car.OnSpeedChanged -= UpdateSpeed;
            }
        }
    }
}
