using UnityEngine;

namespace ParkingFrenzy.Input
{
    /// <summary>
    /// 统一输入接口 - 支持PC键盘/双人/手柄/触屏虚拟摇杆
    /// 所有操控方式都实现此接口，实现操控方式热切换
    /// </summary>
    public interface IInputProvider
    {
        /// <summary>油门 0~1</summary>
        float Throttle { get; }
        
        /// <summary>刹车 0~1</summary>
        float Brake { get; }
        
        /// <summary>转向 -1~1 (左负右正)</summary>
        float Steer { get; }
        
        /// <summary>倒车 -1~0</summary>
        float Reverse { get; }
        
        /// <summary>手刹/紧急刹车</summary>
        bool HandBrake { get; }
        
        /// <summary>输入方式名称</summary>
        string InputName { get; }
        
        /// <summary>是否激活此输入</summary>
        bool IsActive { get; set; }
        
        /// <summary>震动反馈强度 0~1 (手柄/触屏)</summary>
        float HapticIntensity { get; set; }
        
        /// <summary>触发震动反馈</summary>
        void TriggerHaptic(float intensity, float duration);
        
        /// <summary>每帧更新输入状态</summary>
        void UpdateInput();
    }
    
    /// <summary>
    /// 输入模式枚举
    /// </summary>
    public enum InputMode
    {
        PCKeyboard,      // WASD + LShift刹车
        PCDualPlayer,    // 双人: P1=WASD+LShift, P2=方向键+空格
        Gamepad,         // 手柄: 摇杆+Trigger
        MobileTouch      // 触屏: 虚拟摇杆+刹车按钮
    }
}
