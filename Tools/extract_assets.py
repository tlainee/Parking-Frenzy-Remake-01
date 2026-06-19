"""
Parking Frenzy APK Asset Extractor
使用UnityPy从APK中提取3D模型、纹理、音频等资源
安装依赖: pip install UnityPy (已安装 v1.25.0)
"""
import os
import sys

try:
    import UnityPy
except ImportError:
    print("请先安装UnityPy: pip install UnityPy")
    sys.exit(1)

APK_PATH = r"D:\迅雷下载\com.games2win.parkingfrenzy.apk"
OUTPUT_DIR = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "Assets", "ExtractedAssets")

def extract_assets():
    if not os.path.exists(APK_PATH):
        print(f"APK文件未找到: {APK_PATH}")
        return
    
    # 创建输出目录
    for sub in ["Models", "Textures", "Audio", "Materials", "Shaders", "Scenes", "Animations", "TextAssets"]:
        os.makedirs(os.path.join(OUTPUT_DIR, sub), exist_ok=True)
    
    print(f"正在加载APK: {APK_PATH}")
    env = UnityPy.load(APK_PATH)
    
    stats = {"Mesh": 0, "Texture2D": 0, "AudioClip": 0, "Material": 0, 
             "Shader": 0, "AnimationClip": 0, "TextAsset": 0}
    skipped = 0
    
    print("\n--- 开始提取 ---\n")
    
    for obj in env.objects:
        try:
            if obj.type.name == "Mesh":
                data = obj.read()
                name = data.m_Name
                if not name or name.strip() == "":
                    name = f"mesh_{obj.path_id}"
                
                mesh_data = data.export()
                if mesh_data and len(mesh_data) > 10:
                    path = os.path.join(OUTPUT_DIR, "Models", f"{name}.obj")
                    with open(path, "wt", encoding="utf-8") as f:
                        f.write(mesh_data)
                    stats["Mesh"] += 1
                    if stats["Mesh"] <= 30:
                        print(f"  [模型 #{stats['Mesh']}] {name} ({len(mesh_data)} bytes)")
                        
            elif obj.type.name == "Texture2D":
                data = obj.read()
                name = data.m_Name
                if not name or name.strip() == "":
                    name = f"tex_{obj.path_id}"
                
                try:
                    img = data.image
                    path = os.path.join(OUTPUT_DIR, "Textures", f"{name}.png")
                    img.save(path)
                    stats["Texture2D"] += 1
                    if stats["Texture2D"] <= 30:
                        print(f"  [纹理 #{stats['Texture2D']}] {name} ({img.width}x{img.height})")
                except Exception as e:
                    skipped += 1
                    
            elif obj.type.name == "TextAsset":
                data = obj.read()
                name = data.m_Name or f"text_{obj.path_id}"
                script = data.m_Script
                if isinstance(script, bytes):
                    script = script.decode("utf-8", errors="ignore")
                path = os.path.join(OUTPUT_DIR, "TextAssets", f"{name}.txt")
                with open(path, "wt", encoding="utf-8") as f:
                    f.write(script)
                stats["TextAsset"] += 1
                if stats["TextAsset"] <= 10:
                    print(f"  [文本 #{stats['TextAsset']}] {name}")
                            
            elif obj.type.name == "Material":
                data = obj.read()
                stats["Material"] += 1
                    
            elif obj.type.name == "Shader":
                data = obj.read()
                stats["Shader"] += 1
                
            elif obj.type.name == "AnimationClip":
                data = obj.read()
                stats["AnimationClip"] += 1
                
        except Exception as e:
            skipped += 1
            continue
    
    # 打印所有Mesh名称列表(帮助识别车辆模型)
    print("\n--- Mesh名称列表 ---\n")
    mesh_names = []
    for obj in env.objects:
        if obj.type.name == "Mesh":
            try:
                data = obj.read()
                mesh_names.append(data.m_Name)
            except:
                pass
    for i, name in enumerate(mesh_names):
        print(f"  {i+1:3d}. {name}")
    
    print("\n--- Texture名称列表 ---\n")
    tex_names = []
    for obj in env.objects:
        if obj.type.name == "Texture2D":
            try:
                data = obj.read()
                tex_names.append(data.m_Name)
            except:
                pass
    for i, name in enumerate(tex_names):
        print(f"  {i+1:3d}. {name}")
    
    print("\n" + "=" * 50)
    print("提取统计:")
    print(f"  3D模型:    {stats['Mesh']} 个")
    print(f"  纹理贴图:  {stats['Texture2D']} 个")
    print(f"  音频:      {stats['AudioClip']} 个")
    print(f"  材质:      {stats['Material']} 个")
    print(f"  着色器:    {stats['Shader']} 个")
    print(f"  动画:      {stats['AnimationClip']} 个")
    print(f"  文本资产:  {stats['TextAsset']} 个")
    print(f"  跳过(错误): {skipped} 个")
    print(f"\n所有资源已导出到: {os.path.abspath(OUTPUT_DIR)}")

if __name__ == "__main__":
    extract_assets()
