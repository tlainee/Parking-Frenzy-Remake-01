using UnityEngine;
using System;
using System.IO;

namespace ParkingFrenzy.Save
{
    /// <summary>
    /// 游戏存档系统 - JSON本地存储
    /// 保存路径: Application.persistentDataPath/save.json
    /// </summary>
    public class GameSaveSystem
    {
        private static string SavePath => Path.Combine(
            Application.persistentDataPath, "save.json");
        
        /// <summary>
        /// 保存游戏进度
        /// </summary>
        public static void Save(GameSaveData data)
        {
            try
            {
                string json = JsonUtility.ToJson(data, true);
                File.WriteAllText(SavePath, json);
                Debug.Log($"[SaveSystem] 已保存: {SavePath}");
            }
            catch (Exception e)
            {
                Debug.LogError($"[SaveSystem] 保存失败: {e.Message}");
            }
        }
        
        /// <summary>
        /// 加载游戏进度
        /// </summary>
        public static GameSaveData Load()
        {
            try
            {
                if (!File.Exists(SavePath))
                    return CreateNewSave();
                    
                string json = File.ReadAllText(SavePath);
                var data = JsonUtility.FromJson<GameSaveData>(json);
                Debug.Log($"[SaveSystem] 已加载: {SavePath}");
                return data ?? CreateNewSave();
            }
            catch (Exception e)
            {
                Debug.LogError($"[SaveSystem] 加载失败: {e.Message}");
                return CreateNewSave();
            }
        }
        
        /// <summary>
        /// 创建新存档
        /// </summary>
        public static GameSaveData CreateNewSave()
        {
            var data = new GameSaveData();
            data.totalCoins = 0;
            data.levelStars = new int[50]; // 最多50关
            data.levelUnlocked = new bool[50];
            data.levelUnlocked[0] = true;   // 第一关默认解锁
            data.bestTimes = new float[50];
            
            Save(data);
            return data;
        }
        
        /// <summary>
        /// 删除存档
        /// </summary>
        public static void DeleteSave()
        {
            if (File.Exists(SavePath))
            {
                File.Delete(SavePath);
                Debug.Log("[SaveSystem] 存档已删除");
            }
        }
    }
    
    /// <summary>
    /// 存档数据结构
    /// </summary>
    [Serializable]
    public class GameSaveData
    {
        public int totalCoins;
        public int[] levelStars;         // 每关最高星级
        public bool[] levelUnlocked;     // 关卡解锁状态
        public float[] bestTimes;        // 最佳通关时间
        public int selectedCarIndex;     // 当前选中车辆
        public int[] ownedCars;          // 已拥有的车辆索引
        public long lastPlayTimestamp;   // 最后游玩时间戳(用于每日奖励)
        public int dailySpinCount;       // 每日转盘次数
        
        /// <summary>
        /// 解锁下一关
        /// </summary>
        public void UnlockNextLevel(int currentLevel)
        {
            if (currentLevel < levelUnlocked.Length)
                levelUnlocked[currentLevel] = true;
        }
        
        /// <summary>
        /// 更新关卡星级(只保留最高)
        /// </summary>
        public void UpdateLevelStars(int levelIndex, int stars)
        {
            if (levelIndex < levelStars.Length)
                levelStars[levelIndex] = Mathf.Max(levelStars[levelIndex], stars);
        }
        
        /// <summary>
        /// 更新最佳时间
        /// </summary>
        public void UpdateBestTime(int levelIndex, float time)
        {
            if (levelIndex < bestTimes.Length)
            {
                if (bestTimes[levelIndex] <= 0f || time < bestTimes[levelIndex])
                    bestTimes[levelIndex] = time;
            }
        }
        
        /// <summary>
        /// 获取总星数
        /// </summary>
        public int GetTotalStars()
        {
            int total = 0;
            if (levelStars != null)
                foreach (int s in levelStars) total += s;
            return total;
        }
    }
}
