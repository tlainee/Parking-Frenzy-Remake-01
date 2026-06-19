using UnityEngine;
using System.Collections.Generic;

namespace ParkingFrenzy.Gameplay
{
    /// <summary>
    /// 关卡数据 ScriptableObject
    /// 参考原版Parking Frenzy的关卡评分结构 (Star_1/Star_2/Star_3 + Level_Bonus)
    /// </summary>
    [CreateAssetMenu(fileName = "NewLevelData", menuName = "ParkingFrenzy/Level Data")]
    public class LevelData : ScriptableObject
    {
        [Header("基本信息")]
        public int levelIndex = 1;
        public string levelName = "Level 1";
        public string season = "Classic";  // Classic/Fog/Rain/Winter/Autumn
        public string city = "New York";   // New York/London
        
        [Header("评分门槛 (参考原版: Star_1=100, Star_2=200, Star_3=300)")]
        public int star1Threshold = 100;
        public int star2Threshold = 200;
        public int star3Threshold = 300;
        public int levelBonus = 150;
        
        [Header("关卡设置")]
        public float timeLimit = 60f;
        public int maxCollisions = 5;
        public float parkingPositionThreshold = 0.5f;
        public float parkingAngleThreshold = 15f;
        
        [Header("车辆")]
        public int defaultCarIndex = 0;
        public bool allowCarSelection = true;
        
        [Header("场景配置")]
        public string sceneName = "";
        public Vector3 carSpawnPosition = new Vector3(0f, 0f, -15f);
        public Quaternion carSpawnRotation = Quaternion.identity;
        
        [Header("停车位 (可在Editor中编辑)")]
        public ParkingSpotData[] parkingSpots;
        
        [Header("障碍物")]
        public ObstacleData[] obstacles;
        
        [Header("AI交通")]
        public AITrafficData[] aiTraffic;
        
        [Header("天气/环境")]
        public WeatherType weather = WeatherType.Clear;
        public TimeOfDay timeOfDay = TimeOfDay.Day;
        
        /// <summary>
        /// 根据得分计算星级
        /// </summary>
        public int CalculateStars(int score)
        {
            if (score >= star3Threshold) return 3;
            if (score >= star2Threshold) return 2;
            if (score >= star1Threshold) return 1;
            return 0;
        }
    }
    
    /// <summary>
    /// 停车位数据
    /// </summary>
    [System.Serializable]
    public struct ParkingSpotData
    {
        public Vector3 position;
        public Vector3 rotation;  // Euler angles
        public float positionThreshold;
        public float angleThreshold;
        public bool isRequired;   // 是否必须停入
        
        public Quaternion RotationQuaternion => Quaternion.Euler(rotation);
    }
    
    /// <summary>
    /// 障碍物数据
    /// </summary>
    [System.Serializable]
    public struct ObstacleData
    {
        public Vector3 position;
        public Vector3 rotation;
        public Vector3 scale;
        public ObstacleType type;
        public string prefabName;  // 预制体名称
    }
    
    public enum ObstacleType
    {
        StaticCar,      // 静止车辆
        Barrier,        // 路障
        Cone,           // 锥桶
        Wall,           // 墙壁
        TrafficCone     // 交通锥
    }
    
    /// <summary>
    /// AI交通数据
    /// </summary>
    [System.Serializable]
    public struct AITrafficData
    {
        public Vector3[] waypoints;  // 路径点
        public float speed;
        public string carPrefabName;
        public bool loop;            // 是否循环
    }
    
    public enum WeatherType
    {
        Clear,
        Fog,
        Rain,
        Snow
    }
    
    public enum TimeOfDay
    {
        Day,
        Evening,
        Night
    }
    
    /// <summary>
    /// 关卡数据库 - 管理所有关卡
    /// </summary>
    [CreateAssetMenu(fileName = "LevelDatabase", menuName = "ParkingFrenzy/Level Database")]
    public class LevelDatabase : ScriptableObject
    {
        public LevelData[] levels;
        
        public LevelData GetLevel(int index)
        {
            if (levels == null || index < 0 || index >= levels.Length)
                return null;
            return levels[index];
        }
        
        public int TotalLevels => levels?.Length ?? 0;
    }
}
