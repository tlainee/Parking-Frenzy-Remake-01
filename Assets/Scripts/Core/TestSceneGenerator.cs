using UnityEngine;

namespace ParkingFrenzy.Core
{
    /// <summary>
    /// 测试场景自动生成器
    /// 在Editor模式下自动创建停车场原型场景
    /// 菜单: ParkingFrenzy > Generate Test Scene
    /// </summary>
    public class TestSceneGenerator : MonoBehaviour
    {
        [Header("场景尺寸")]
        [SerializeField] private float lotWidth = 40f;
        [SerializeField] private float lotLength = 60f;
        
        [Header("停车位")]
        [SerializeField] private int parkingRows = 2;
        [SerializeField] private int spotsPerRow = 5;
        [SerializeField] private float spotWidth = 2.8f;
        [SerializeField] private float spotLength = 5.5f;
        [SerializeField] private float rowSpacing = 8f;
        
        [Header("障碍物")]
        [SerializeField] private int obstacleCount = 3;
        
        [Header("材质")]
        [SerializeField] private Material groundMaterial;
        [SerializeField] private Material spotMaterial;
        [SerializeField] private Material obstacleMaterial;
        
        /// <summary>
        /// 生成测试场景 (可在Inspector中点击按钮调用)
        /// </summary>
        public void GenerateScene()
        {
            ClearScene();
            CreateGround();
            CreateParkingSpots();
            CreateObstacles();
            CreateLighting();
            CreatePlayerCar();
            CreateGameManager();
            
            Debug.Log("[TestSceneGenerator] 测试场景已生成!");
        }
        
        private void ClearScene()
        {
            var existing = GameObject.Find("ParkingLot");
            if (existing) DestroyImmediate(existing);
        }
        
        private void CreateGround()
        {
            var ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ground.name = "Ground";
            ground.transform.position = new Vector3(0, -0.25f, 0);
            ground.transform.localScale = new Vector3(lotWidth, 0.5f, lotLength);
            
            if (groundMaterial)
                ground.GetComponent<Renderer>().material = groundMaterial;
            else
                ground.GetComponent<Renderer>().material.color = new Color(0.3f, 0.3f, 0.35f);
            
            ground.layer = LayerMask.NameToLayer("Default");
            ground.transform.parent = GetOrCreateParent("ParkingLot");
        }
        
        private void CreateParkingSpots()
        {
            var spotsParent = new GameObject("ParkingSpots");
            spotsParent.transform.parent = GetOrCreateParent("ParkingLot");
            
            float startX = -(spotsPerRow * spotWidth) / 2f + spotWidth / 2f;
            float startZ = -rowSpacing / 2f;
            
            for (int row = 0; row < parkingRows; row++)
            {
                for (int col = 0; col < spotsPerRow; col++)
                {
                    var spot = new GameObject($"Spot_{row}_{col}");
                    spot.AddComponent<Gameplay.ParkingSpot>();
                    
                    float x = startX + col * spotWidth;
                    float z = startZ + row * rowSpacing;
                    spot.transform.position = new Vector3(x, 0.01f, z);
                    spot.transform.parent = spotsParent.transform;
                    
                    // 创建车位线
                    var spotVisual = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    spotVisual.name = "Visual";
                    spotVisual.transform.localScale = new Vector3(spotWidth - 0.2f, 0.01f, spotLength - 0.2f);
                    spotVisual.transform.localPosition = Vector3.zero;
                    spotVisual.transform.parent = spot.transform;
                    
                    var renderer = spotVisual.GetComponent<Renderer>();
                    if (spotMaterial)
                        renderer.material = spotMaterial;
                    else
                        renderer.material.color = new Color(1f, 1f, 0f, 0.5f);
                    
                    // 删除碰撞体(只用于视觉)
                    DestroyImmediate(spotVisual.GetComponent<Collider>());
                }
            }
        }
        
        private void CreateObstacles()
        {
            var obstaclesParent = new GameObject("Obstacles");
            obstaclesParent.transform.parent = GetOrCreateParent("ParkingLot");
            
            for (int i = 0; i < obstacleCount; i++)
            {
                var obstacle = GameObject.CreatePrimitive(PrimitiveType.Cube);
                obstacle.name = $"Obstacle_{i}";
                
                float x = Random.Range(-lotWidth / 3f, lotWidth / 3f);
                float z = Random.Range(-lotLength / 3f, lotLength / 3f);
                obstacle.transform.position = new Vector3(x, 0.5f, z);
                obstacle.transform.localScale = new Vector3(
                    Random.Range(1f, 2f), 
                    Random.Range(0.5f, 1.5f), 
                    Random.Range(1f, 2f)
                );
                
                var renderer = obstacle.GetComponent<Renderer>();
                if (obstacleMaterial)
                    renderer.material = obstacleMaterial;
                else
                    renderer.material.color = new Color(0.8f, 0.2f, 0.2f);
                
                obstacle.transform.parent = obstaclesParent.transform;
            }
        }
        
        private void CreateLighting()
        {
            // 方向光
            var light = new GameObject("DirectionalLight");
            var lightComp = light.AddComponent<Light>();
            lightComp.type = LightType.Directional;
            lightComp.color = new Color(1f, 0.95f, 0.9f);
            lightComp.intensity = 1.2f;
            light.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            light.transform.parent = GetOrCreateParent("ParkingLot");
        }
        
        private void CreatePlayerCar()
        {
            var existingCar = GameObject.Find("PlayerCar");
            if (existingCar) DestroyImmediate(existingCar);
            
            // 创建简单车辆原型
            var car = new GameObject("PlayerCar");
            car.AddComponent<Rigidbody>();
            car.AddComponent<Vehicle.CarController>();
            car.AddComponent<Input.PCKeyboardInput>();
            
            // 车身
            var body = GameObject.CreatePrimitive(PrimitiveType.Cube);
            body.name = "Body";
            body.transform.localScale = new Vector3(2f, 1f, 4.5f);
            body.transform.localPosition = new Vector3(0f, 0.7f, 0f);
            body.transform.parent = car.transform;
            body.GetComponent<Renderer>().material.color = new Color(0.2f, 0.5f, 1f);
            
            // 车顶
            var roof = GameObject.CreatePrimitive(PrimitiveType.Cube);
            roof.name = "Roof";
            roof.transform.localScale = new Vector3(1.8f, 0.8f, 2.5f);
            roof.transform.localPosition = new Vector3(0f, 1.5f, -0.3f);
            roof.transform.parent = car.transform;
            roof.GetComponent<Renderer>().material.color = new Color(0.2f, 0.5f, 1f);
            
            // 车轮 (简单圆柱)
            float wheelY = 0.4f;
            float wheelZ_front = 1.5f;
            float wheelZ_rear = -1.5f;
            float wheelX = 1f;
            
            CreateWheel(car.transform, "FL", new Vector3(-wheelX, wheelY, wheelZ_front));
            CreateWheel(car.transform, "FR", new Vector3(wheelX, wheelY, wheelZ_front));
            CreateWheel(car.transform, "RL", new Vector3(-wheelX, wheelY, wheelZ_rear));
            CreateWheel(car.transform, "RR", new Vector3(wheelX, wheelY, wheelZ_rear));
            
            // 设置初始位置
            car.transform.position = new Vector3(0f, 0f, -15f);
            
            // 设置重心
            var com = new GameObject("CenterOfMass");
            com.transform.position = new Vector3(0f, 0.5f, 0f);
            com.transform.parent = car.transform;
            
            // 更新CarController引用 (需要在Editor中手动设置)
            Debug.Log("[TestSceneGenerator] 玩家车辆已创建 - 请在Inspector中手动设置CarController引用");
        }
        
        private void CreateWheel(Transform parent, string name, Vector3 localPos)
        {
            var wheel = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            wheel.name = $"Wheel_{name}";
            wheel.transform.localScale = new Vector3(0.5f, 0.15f, 0.5f);
            wheel.transform.localPosition = localPos;
            wheel.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            wheel.transform.parent = parent;
            wheel.GetComponent<Renderer>().material.color = Color.black;
            DestroyImmediate(wheel.GetComponent<Collider>());
        }
        
        private void CreateGameManager()
        {
            var existing = GameObject.Find("GameManager");
            if (existing) return;
            
            var gm = new GameObject("GameManager");
            gm.AddComponent<Core.GameManager>();
            gm.AddComponent<Gameplay.LevelManager>();
            gm.AddComponent<UI.HUDManager>();
            
            Debug.Log("[TestSceneGenerator] GameManager已创建 - 请在Inspector中连接引用");
        }
        
        private Transform GetOrCreateParent(string name)
        {
            var existing = GameObject.Find(name);
            if (existing) return existing.transform;
            return new GameObject(name).transform;
        }
    }
    
    // Editor扩展 - 添加菜单按钮
    #if UNITY_EDITOR
    [UnityEditor.CustomEditor(typeof(TestSceneGenerator))]
    public class TestSceneGeneratorEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            
            if (GUILayout.Button("生成测试场景", GUILayout.Height(40)))
            {
                ((TestSceneGenerator)target).GenerateScene();
            }
        }
    }
    #endif
}
