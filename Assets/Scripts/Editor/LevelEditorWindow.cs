#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using ParkingFrenzy.Gameplay;

namespace ParkingFrenzy.Editor
{
    /// <summary>
    /// 关卡编辑器窗口 - 可视化摆放停车位和障碍物
    /// 菜单: ParkingFrenzy > Level Editor
    /// </summary>
    public class LevelEditorWindow : EditorWindow
    {
        private LevelData _currentLevel;
        private Vector2 _scrollPos;
        private int _selectedTab;
        
        private enum EditMode { ParkingSpots, Obstacles, AITraffic, Settings }
        private EditMode _editMode = EditMode.ParkingSpots;
        private bool _isPlacing;
        
        [MenuItem("ParkingFrenzy/Level Editor")]
        public static void ShowWindow()
        {
            GetWindow<LevelEditorWindow>("关卡编辑器");
        }
        
        private void OnGUI()
        {
            GUILayout.Label("Parking Frenzy 关卡编辑器", EditorStyles.boldLabel);
            GUILayout.Space(10);
            
            // 关卡选择
            _currentLevel = (LevelData)EditorGUILayout.ObjectField(
                "当前关卡", _currentLevel, typeof(LevelData), false);
            
            GUILayout.Space(5);
            
            // 创建新关卡按钮
            if (GUILayout.Button("创建新关卡数据"))
            {
                CreateNewLevelData();
            }
            
            if (_currentLevel == null) return;
            
            GUILayout.Space(10);
            
            // 编辑模式选项卡
            _editMode = (EditMode)GUILayout.Toolbar((int)_editMode, 
                new[] { "停车位", "障碍物", "AI交通", "设置" });
            
            _scrollPos = EditorGUILayout.BeginScrollView(_scrollPos);
            
            switch (_editMode)
            {
                case EditMode.ParkingSpots:
                    DrawParkingSpotsEditor();
                    break;
                case EditMode.Obstacles:
                    DrawObstaclesEditor();
                    break;
                case EditMode.AITraffic:
                    DrawAITrafficEditor();
                    break;
                case EditMode.Settings:
                    DrawSettingsEditor();
                    break;
            }
            
            EditorGUILayout.EndScrollView();
            
            GUILayout.Space(10);
            DrawActionButtons();
        }
        
        private void DrawParkingSpotsEditor()
        {
            GUILayout.Label($"停车位数量: {_currentLevel.parkingSpots?.Length ?? 0}");
            
            if (GUILayout.Button("添加停车位"))
            {
                AddParkingSpot();
            }
            
            if (_currentLevel.parkingSpots != null)
            {
                for (int i = 0; i < _currentLevel.parkingSpots.Length; i++)
                {
                    EditorGUILayout.BeginVertical("box");
                    GUILayout.Label($"停车位 #{i + 1}", EditorStyles.boldLabel);
                    
                    _currentLevel.parkingSpots[i].position = EditorGUILayout.Vector3Field(
                        "位置", _currentLevel.parkingSpots[i].position);
                    _currentLevel.parkingSpots[i].rotation = EditorGUILayout.Vector3Field(
                        "旋转", _currentLevel.parkingSpots[i].rotation);
                    _currentLevel.parkingSpots[i].positionThreshold = EditorGUILayout.FloatField(
                        "位置容限", _currentLevel.parkingSpots[i].positionThreshold);
                    _currentLevel.parkingSpots[i].angleThreshold = EditorGUILayout.FloatField(
                        "角度容限", _currentLevel.parkingSpots[i].angleThreshold);
                    _currentLevel.parkingSpots[i].isRequired = EditorGUILayout.Toggle(
                        "必须停入", _currentLevel.parkingSpots[i].isRequired);
                    
                    if (GUILayout.Button($"删除 #{i + 1}"))
                    {
                        RemoveParkingSpot(i);
                    }
                    
                    EditorGUILayout.EndVertical();
                }
            }
        }
        
        private void DrawObstaclesEditor()
        {
            GUILayout.Label($"障碍物数量: {_currentLevel.obstacles?.Length ?? 0}");
            
            if (GUILayout.Button("添加障碍物"))
            {
                AddObstacle();
            }
            
            if (_currentLevel.obstacles != null)
            {
                for (int i = 0; i < _currentLevel.obstacles.Length; i++)
                {
                    EditorGUILayout.BeginVertical("box");
                    GUILayout.Label($"障碍物 #{i + 1} [{_currentLevel.obstacles[i].type}]", 
                        EditorStyles.boldLabel);
                    
                    _currentLevel.obstacles[i].position = EditorGUILayout.Vector3Field(
                        "位置", _currentLevel.obstacles[i].position);
                    _currentLevel.obstacles[i].rotation = EditorGUILayout.Vector3Field(
                        "旋转", _currentLevel.obstacles[i].rotation);
                    _currentLevel.obstacles[i].scale = EditorGUILayout.Vector3Field(
                        "缩放", _currentLevel.obstacles[i].scale);
                    _currentLevel.obstacles[i].type = (ObstacleType)EditorGUILayout.EnumPopup(
                        "类型", _currentLevel.obstacles[i].type);
                    
                    if (GUILayout.Button($"删除 #{i + 1}"))
                    {
                        RemoveObstacle(i);
                    }
                    
                    EditorGUILayout.EndVertical();
                }
            }
        }
        
        private void DrawAITrafficEditor()
        {
            GUILayout.Label("AI交通 (拖拽场景中的路径点)");
            EditorGUILayout.HelpBox(
                "在场景中创建空物体作为路径点，然后拖入下方数组", MessageType.Info);
            
            if (_currentLevel.aiTraffic != null)
            {
                for (int i = 0; i < _currentLevel.aiTraffic.Length; i++)
                {
                    EditorGUILayout.BeginVertical("box");
                    GUILayout.Label($"AI车辆 #{i + 1}");
                    _currentLevel.aiTraffic[i].speed = EditorGUILayout.FloatField(
                        "速度", _currentLevel.aiTraffic[i].speed);
                    _currentLevel.aiTraffic[i].loop = EditorGUILayout.Toggle(
                        "循环", _currentLevel.aiTraffic[i].loop);
                    EditorGUILayout.EndVertical();
                }
            }
        }
        
        private void DrawSettingsEditor()
        {
            _currentLevel.levelIndex = EditorGUILayout.IntField("关卡编号", _currentLevel.levelIndex);
            _currentLevel.levelName = EditorGUILayout.TextField("关卡名称", _currentLevel.levelName);
            _currentLevel.season = EditorGUILayout.TextField("季节", _currentLevel.season);
            _currentLevel.city = EditorGUILayout.TextField("城市", _currentLevel.city);
            
            EditorGUILayout.Space();
            _currentLevel.timeLimit = EditorGUILayout.FloatField("时间限制(秒)", _currentLevel.timeLimit);
            _currentLevel.maxCollisions = EditorGUILayout.IntField("最大碰撞次数", _currentLevel.maxCollisions);
            
            EditorGUILayout.Space();
            _currentLevel.star1Threshold = EditorGUILayout.IntField("1星门槛", _currentLevel.star1Threshold);
            _currentLevel.star2Threshold = EditorGUILayout.IntField("2星门槛", _currentLevel.star2Threshold);
            _currentLevel.star3Threshold = EditorGUILayout.IntField("3星门槛", _currentLevel.star3Threshold);
            _currentLevel.levelBonus = EditorGUILayout.IntField("关卡奖励", _currentLevel.levelBonus);
            
            EditorGUILayout.Space();
            _currentLevel.weather = (WeatherType)EditorGUILayout.EnumPopup("天气", _currentLevel.weather);
            _currentLevel.timeOfDay = (TimeOfDay)EditorGUILayout.EnumPopup("时间", _currentLevel.timeOfDay);
        }
        
        private void DrawActionButtons()
        {
            EditorGUILayout.BeginHorizontal();
            
            if (GUILayout.Button("保存关卡", GUILayout.Height(30)))
            {
                EditorUtility.SetDirty(_currentLevel);
                AssetDatabase.SaveAssets();
                Debug.Log("[LevelEditor] 关卡已保存");
            }
            
            if (GUILayout.Button("在Scene中预览", GUILayout.Height(30)))
            {
                PreviewLevelInScene();
            }
            
            EditorGUILayout.EndHorizontal();
        }
        
        private void AddParkingSpot()
        {
            var spots = _currentLevel.parkingSpots ?? new ParkingSpotData[0];
            var newSpots = new ParkingSpotData[spots.Length + 1];
            spots.CopyTo(newSpots, 0);
            newSpots[spots.Length] = new ParkingSpotData
            {
                position = Vector3.zero,
                rotation = Vector3.zero,
                positionThreshold = 0.5f,
                angleThreshold = 15f,
                isRequired = true
            };
            _currentLevel.parkingSpots = newSpots;
            EditorUtility.SetDirty(_currentLevel);
        }
        
        private void RemoveParkingSpot(int index)
        {
            var spots = _currentLevel.parkingSpots;
            var newSpots = new ParkingSpotData[spots.Length - 1];
            for (int i = 0, j = 0; i < spots.Length; i++)
            {
                if (i != index) newSpots[j++] = spots[i];
            }
            _currentLevel.parkingSpots = newSpots;
            EditorUtility.SetDirty(_currentLevel);
        }
        
        private void AddObstacle()
        {
            var obs = _currentLevel.obstacles ?? new ObstacleData[0];
            var newObs = new ObstacleData[obs.Length + 1];
            obs.CopyTo(newObs, 0);
            newObs[obs.Length] = new ObstacleData
            {
                position = Vector3.zero,
                rotation = Vector3.zero,
                scale = Vector3.one,
                type = ObstacleType.StaticCar
            };
            _currentLevel.obstacles = newObs;
            EditorUtility.SetDirty(_currentLevel);
        }
        
        private void RemoveObstacle(int index)
        {
            var obs = _currentLevel.obstacles;
            var newObs = new ObstacleData[obs.Length - 1];
            for (int i = 0, j = 0; i < obs.Length; i++)
            {
                if (i != index) newObs[j++] = obs[i];
            }
            _currentLevel.obstacles = newObs;
            EditorUtility.SetDirty(_currentLevel);
        }
        
        private void CreateNewLevelData()
        {
            string path = EditorUtility.SaveFilePanelInProject(
                "创建关卡数据", "NewLevelData", "asset", "选择保存位置");
            
            if (!string.IsNullOrEmpty(path))
            {
                var level = CreateInstance<LevelData>();
                AssetDatabase.CreateAsset(level, path);
                AssetDatabase.SaveAssets();
                _currentLevel = level;
                Selection.activeObject = level;
            }
        }
        
        private void PreviewLevelInScene()
        {
            if (_currentLevel == null) return;
            
            // 清除旧预览
            var old = GameObject.Find("_LevelPreview");
            if (old) DestroyImmediate(old);
            
            var preview = new GameObject("_LevelPreview");
            
            // 停车位预览
            if (_currentLevel.parkingSpots != null)
            {
                for (int i = 0; i < _currentLevel.parkingSpots.Length; i++)
                {
                    var spot = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    spot.name = $"Preview_Spot_{i}";
                    spot.transform.position = _currentLevel.parkingSpots[i].position;
                    spot.transform.rotation = _currentLevel.parkingSpots[i].RotationQuaternion;
                    spot.transform.localScale = new Vector3(2.5f, 0.05f, 5f);
                    spot.GetComponent<Renderer>().material.color = Color.yellow;
                    spot.transform.parent = preview.transform;
                    DestroyImmediate(spot.GetComponent<Collider>());
                }
            }
            
            // 障碍物预览
            if (_currentLevel.obstacles != null)
            {
                for (int i = 0; i < _currentLevel.obstacles.Length; i++)
                {
                    var obs = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    obs.name = $"Preview_Obs_{i}";
                    obs.transform.position = _currentLevel.obstacles[i].position;
                    obs.transform.rotation = Quaternion.Euler(_currentLevel.obstacles[i].rotation);
                    obs.transform.localScale = _currentLevel.obstacles[i].scale;
                    obs.GetComponent<Renderer>().material.color = Color.red;
                    obs.transform.parent = preview.transform;
                }
            }
            
            Selection.activeGameObject = preview;
            Debug.Log("[LevelEditor] 场景预览已生成");
        }
        
        // Scene视图Gizmos绘制
        [DrawGizmo(GizmoType.InSelectionHierarchy)]
        private static void DrawGizmos(Transform transform, GizmoType gizmoType)
        {
            // 在Scene视图中为停车位绘制辅助线
        }
    }
}
#endif
