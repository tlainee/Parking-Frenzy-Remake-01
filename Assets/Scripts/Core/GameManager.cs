using UnityEngine;
using ParkingFrenzy.Input;
using ParkingFrenzy.Vehicle;
using ParkingFrenzy.Gameplay;

namespace ParkingFrenzy.Core
{
    /// <summary>
    /// 游戏总管理器 - 单例，控制全局游戏状态
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }
        
        [Header("输入模式")]
        [SerializeField] private InputMode currentInputMode = InputMode.PCKeyboard;
        
        [Header("核心引用")]
        [SerializeField] private CarController playerCar;
        [SerializeField] private LevelManager levelManager;
        [SerializeField] private CameraController cameraController;
        
        [Header("输入组件")]
        [SerializeField] private PCKeyboardInput keyboardInputP1;
        [SerializeField] private PCKeyboardInputP2 keyboardInputP2;
        
        [Header("游戏状态")]
        [SerializeField] private int totalCoins;
        [SerializeField] private int currentCarIndex;
        
        // 玩家数据
        private int[] _levelStars;
        private bool[] _levelUnlocked;
        
        // 公开属性
        public InputMode CurrentInputMode => currentInputMode;
        public int TotalCoins => totalCoins;
        public int CurrentCarIndex => currentCarIndex;
        public CarController PlayerCar => playerCar;
        public LevelManager LevelManager => levelManager;
        
        // 事件
        public System.Action<int> OnCoinsChanged;
        public System.Action<InputMode> OnInputModeChanged;
        public System.Action<GameState> OnGameStateChanged;
        
        public enum GameState { Menu, Playing, Paused, LevelComplete, LevelFailed }
        private GameState _currentState = GameState.Menu;
        
        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            
            // 初始化关卡数据
            int maxLevel = levelManager ? 10 : 10;
            _levelStars = new int[maxLevel];
            _levelUnlocked = new bool[maxLevel];
            _levelUnlocked[0] = true; // 第一关默认解锁
        }
        
        private void Start()
        {
            SetupInput();
            SubscribeEvents();
            SetGameState(GameState.Menu);
        }
        
        /// <summary>
        /// 设置输入模式
        /// </summary>
        public void SetInputMode(InputMode mode)
        {
            currentInputMode = mode;
            
            // 禁用所有输入
            if (keyboardInputP1) keyboardInputP1.IsActive = false;
            if (keyboardInputP2) keyboardInputP2.IsActive = false;
            
            // 激活对应输入
            switch (mode)
            {
                case InputMode.PCKeyboard:
                    if (keyboardInputP1) keyboardInputP1.IsActive = true;
                    playerCar?.SetInput(keyboardInputP1);
                    break;
                    
                case InputMode.PCDualPlayer:
                    if (keyboardInputP1) keyboardInputP1.IsActive = true;
                    if (keyboardInputP2) keyboardInputP2.IsActive = true;
                    playerCar?.SetInput(keyboardInputP1);
                    // TODO: 第二辆车的输入设置
                    break;
                    
                case InputMode.Gamepad:
                    // TODO: 实现手柄输入
                    break;
                    
                case InputMode.MobileTouch:
                    // TODO: 实现触屏输入
                    break;
            }
            
            OnInputModeChanged?.Invoke(mode);
            Debug.Log($"[GameManager] 输入模式切换为: {mode}");
        }
        
        private void SetupInput()
        {
            SetInputMode(currentInputMode);
        }
        
        private void SubscribeEvents()
        {
            if (levelManager == null) return;
            
            levelManager.OnLevelStarted += OnLevelStarted;
            levelManager.OnLevelCompleted += OnLevelCompleted;
            levelManager.OnLevelFailed += OnLevelFailed;
            
            if (playerCar != null)
            {
                playerCar.OnCollision += OnCollision;
                playerCar.OnSpeedChanged += OnSpeedChanged;
            }
        }
        
        private void OnLevelStarted(int level)
        {
            SetGameState(GameState.Playing);
        }
        
        private void OnLevelCompleted(int level, int stars)
        {
            SetGameState(GameState.LevelComplete);
            
            // 保存星级
            if (level - 1 < _levelStars.Length)
            {
                _levelStars[level - 1] = Mathf.Max(_levelStars[level - 1], stars);
            }
            
            // 解锁下一关
            if (level < _levelUnlocked.Length)
            {
                _levelUnlocked[level] = true;
            }
            
            // 奖励金币
            int coinReward = stars * 10 + 20;
            AddCoins(coinReward);
        }
        
        private void OnLevelFailed()
        {
            SetGameState(GameState.LevelFailed);
        }
        
        private void OnCollision(float force)
        {
            levelManager?.RecordCollision(force);
        }
        
        private void OnSpeedChanged(float speed)
        {
            // 停车后自动检测
            if (Mathf.Abs(speed) < 0.3f && playerCar != null)
            {
                levelManager?.CheckParkingResult(playerCar.transform, speed);
            }
        }
        
        /// <summary>
        /// 开始游戏
        /// </summary>
        public void StartGame()
        {
            levelManager?.LoadLevel(1);
        }
        
        /// <summary>
        /// 继续下一关
        /// </summary>
        public void ContinueNextLevel()
        {
            levelManager?.NextLevel();
        }
        
        /// <summary>
        /// 重试关卡
        /// </summary>
        public void RetryLevel()
        {
            levelManager?.RetryLevel();
        }
        
        /// <summary>
        /// 返回主菜单
        /// </summary>
        public void ReturnToMenu()
        {
            SetGameState(GameState.Menu);
        }
        
        /// <summary>
        /// 添加金币
        /// </summary>
        public void AddCoins(int amount)
        {
            totalCoins += amount;
            OnCoinsChanged?.Invoke(totalCoins);
        }
        
        private void SetGameState(GameState state)
        {
            _currentState = state;
            OnGameStateChanged?.Invoke(state);
        }
        
        private void OnDestroy()
        {
            if (levelManager != null)
            {
                levelManager.OnLevelStarted -= OnLevelStarted;
                levelManager.OnLevelCompleted -= OnLevelCompleted;
                levelManager.OnLevelFailed -= OnLevelFailed;
            }
            
            if (playerCar != null)
            {
                playerCar.OnCollision -= OnCollision;
                playerCar.OnSpeedChanged -= OnSpeedChanged;
            }
        }
        
        // 调试快捷键
        private void Update()
        {
            if (UnityEngine.Input.GetKeyDown(KeyCode.R))
            {
                RetryLevel();
            }
            if (UnityEngine.Input.GetKeyDown(KeyCode.Escape))
            {
                levelManager?.TogglePause();
            }
            if (UnityEngine.Input.GetKeyDown(KeyCode.N))
            {
                ContinueNextLevel();
            }
        }
    }
}
