# Cinematic Letterbox / 过场电影黑边

Reversible cinematic letterbox UI transitions without a tween dependency.

无第三方 Tween 依赖的可反转过场黑边过渡。

**Unity target:** 2022.3 LTS / Unity 6 · **C#** · **MIT**

## Quick start / 快速开始

1. In Unity, open Window → Package Manager → + → Install package from git URL. Paste:

   `https://github.com/sdssdsdsddss/unity-cinematic-letterbox.git#v0.1.0`

   或下载 Release ZIP 后解压，选择 Add package from disk，选择根目录的 package.json。
2. Select the package → Samples → Import **Quick Start**. 选择包，导入 Quick Start 示例。
3. Create two black UI Images under a full-screen Canvas container, disable Raycast Target, assign bars in the controller and bind the example. In Play mode run Show bars or Hide bars from the example context menu. Bars should transition smoothly.

在全屏 Canvas 容器创建上下两个黑色 Image，关闭 Raycast Target，绑定 CinematicLetterbox 的 topBar/bottomBar，示例绑定控制器。Play 后右键示例组件选 Show bars / Hide bars。预期平滑滑出和收回。

完整示例脚本：

```csharp
using UnityEngine;
using Reusable.Letterbox;
public class LetterboxExample : MonoBehaviour
{
    [SerializeField] CinematicLetterbox letterbox;
    [ContextMenu("Show bars")]
    void Show() => letterbox.Show();
    [ContextMenu("Hide bars")]
    void Hide() => letterbox.Hide();
}
```

[API 使用手册（中文）](Documentation~/API.zh-CN.md) · [版本记录](CHANGELOG.md) · [MIT License](LICENSE)

> Validation status: standalone C# core tests passed; Unity Editor, rendering and sample Play mode have not yet been run. 以下为预期效果，不是 Unity 实机验证结果。

独立的过场黑边动画，无 DOTween、特定场景或协程绑定，支持暂停时继续、动画中反向切换、分辨率变化以及固定占比或目标画幅。
## 安装 / 场景搭建
Unity Package Manager → + → Add package from disk → package.json。Unity 2022.3/6。
在屏幕空间 Canvas 下面创建全屏 RectTransform 容器，包含两条黑色 UI Image（关闭 Raycast Target），不使用 LayoutGroup 控制这两个条带。将 CinematicLetterbox 挂到容器或独立物体，关联顶部和底部条带。控制器不能在任一条带内。默认隐藏，Show()/Hide() 切换；SetVisible(true,true) 立即显示。当前以改变黑边高度实现滑出/收回视觉效果，不裁切 Camera，不支持左右柱状黑边。宽屏已经达到目标比例时无需上下黑边。
## 设计
单一归一化进度、固定全程时长，无重复并发协程或 Tween。反转时保留当前进度，常速推进、SmoothStep 变换显示。可选 unscaledTime；以容器的真实宽高求条带高度。纯逻辑可单独测试；条带位置由组件接管。
## 价值
[Unity Composition Tools](https://github.com/RafaelColpani/Unity-Composition-Tools) 也有 Letterbox 构图覆盖层；本模块偏向游戏运行期间、无插件依赖和可反转过场过渡。技术难度低，适合复用，作品集辨识度一般。
## 验证
纯逻辑独立测试和 netstandard2.1 编译；尚未在 Unity 里实际预览，。

已实际执行：独立 .NET 8 测试 10/10 通过，netstandard2.1 编译 0 错误、0 警告。Unity 引擎相关 Editor/组件未编译或实际运行。

## License

MIT. See [LICENSE](LICENSE).

## Run Unity EditMode tests / Unity 测试

在目标 Unity 工程的 Packages/manifest.json 的根级别加入或扩展 `"testables": ["com.sdasd.cinematic-letterbox"]`，然后打开 Window → General → Test Runner，切换 EditMode 并运行对应测试。需要安装 Unity Test Framework。
