using UnityEngine;

namespace ParkingFrenzy.Gameplay
{
    /// <summary>
    /// 天气和环境特效管理器
    /// 支持: 雾、雨、雪、夜晚光照
    /// </summary>
    public class WeatherManager : MonoBehaviour
    {
        [Header("天气效果")]
        [SerializeField] private ParticleSystem rainEffect;
        [SerializeField] private ParticleSystem snowEffect;
        [SerializeField] private GameObject fogVolume;
        
        [Header("光照")]
        [SerializeField] private Light directionalLight;
        [SerializeField] private float dayIntensity = 1.2f;
        [SerializeField] private float eveningIntensity = 0.6f;
        [SerializeField] private float nightIntensity = 0.2f;
        
        [Header("路面效果")]
        [SerializeField] private Renderer groundRenderer;
        [SerializeField] private float wetSmoothness = 0.9f;
        [SerializeField] private float drySmoothness = 0.3f;
        
        private WeatherType _currentWeather = WeatherType.Clear;
        private TimeOfDay _currentTime = TimeOfDay.Day;
        
        /// <summary>
        /// 设置天气
        /// </summary>
        public void SetWeather(WeatherType weather)
        {
            _currentWeather = weather;
            ApplyWeather();
        }
        
        /// <summary>
        /// 设置时间
        /// </summary>
        public void SetTimeOfDay(TimeOfDay time)
        {
            _currentTime = time;
            ApplyTimeOfDay();
        }
        
        private void ApplyWeather()
        {
            // 停止所有粒子
            if (rainEffect) rainEffect.Stop();
            if (snowEffect) snowEffect.Stop();
            if (fogVolume) fogVolume.SetActive(false);
            
            switch (_currentWeather)
            {
                case WeatherType.Clear:
                    SetGroundWetness(false);
                    break;
                    
                case WeatherType.Fog:
                    if (fogVolume) fogVolume.SetActive(true);
                    RenderSettings.fog = true;
                    RenderSettings.fogDensity = 0.02f;
                    RenderSettings.fogColor = new Color(0.7f, 0.7f, 0.75f);
                    SetGroundWetness(false);
                    break;
                    
                case WeatherType.Rain:
                    if (rainEffect) rainEffect.Play();
                    RenderSettings.fog = true;
                    RenderSettings.fogDensity = 0.005f;
                    SetGroundWetness(true);
                    break;
                    
                case WeatherType.Snow:
                    if (snowEffect) snowEffect.Play();
                    RenderSettings.fog = true;
                    RenderSettings.fogDensity = 0.008f;
                    RenderSettings.fogColor = new Color(0.9f, 0.9f, 0.95f);
                    SetGroundWetness(false);
                    break;
            }
        }
        
        private void ApplyTimeOfDay()
        {
            if (directionalLight == null) return;
            
            switch (_currentTime)
            {
                case TimeOfDay.Day:
                    directionalLight.intensity = dayIntensity;
                    directionalLight.color = new Color(1f, 0.95f, 0.9f);
                    directionalLight.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
                    RenderSettings.ambientIntensity = 1f;
                    break;
                    
                case TimeOfDay.Evening:
                    directionalLight.intensity = eveningIntensity;
                    directionalLight.color = new Color(1f, 0.7f, 0.4f);
                    directionalLight.transform.rotation = Quaternion.Euler(20f, -30f, 0f);
                    RenderSettings.ambientIntensity = 0.6f;
                    break;
                    
                case TimeOfDay.Night:
                    directionalLight.intensity = nightIntensity;
                    directionalLight.color = new Color(0.5f, 0.5f, 0.7f);
                    directionalLight.transform.rotation = Quaternion.Euler(60f, -30f, 0f);
                    RenderSettings.ambientIntensity = 0.3f;
                    break;
            }
        }
        
        private void SetGroundWetness(bool wet)
        {
            if (groundRenderer == null) return;
            
            // 设置地面材质光滑度(雨天地面反光)
            var mat = groundRenderer.material;
            if (mat.HasProperty("_Smoothness"))
                mat.SetFloat("_Smoothness", wet ? wetSmoothness : drySmoothness);
        }
        
        private void OnDisable()
        {
            RenderSettings.fog = false;
        }
    }
}
