# 过场电影黑边 · API 使用手册

无第三方 Tween 依赖的可反转过场黑边过渡。
## 公共接口

### `Runtime/LetterboxTransition.cs`

`public sealed class LetterboxTransition`

独立的可反转过场进度状态机。


`public float Progress`

当前归一化过渡进度（0 至 1）。


`public bool TargetVisible`

目标是否可见。


`public bool IsMoving`

是否尚未达到目标状态。


`public void SetVisible(bool visible,bool immediate=false)`

切换目标可见状态，反转时保留当前进度。

- `visible`：目标是否显示。
- `immediate`：为 true 时立即跳到目标状态。

`public void Tick(float elapsed,float fullTravelSeconds)`

推进过渡进度；全程时长为零时直接完成。

- `elapsed`：本次经过秒数，非负。
- `fullTravelSeconds`：完整过渡秒数，非负。

`public float SmoothProgress`

SmoothStep 平滑后的进度。


`public static float BarFraction(float viewportAspect,float targetAspect,float maxFraction=.45f)`

按当前与目标画幅计算单条上下黑边占高度比例。

- `viewportAspect`：当前容器宽高比。
- `targetAspect`：目标宽高比。
- `maxFraction`：单条上下黑边最大比例。
- 返回：单条黑边高度占比。

### `Unity/CinematicLetterbox.cs`

`public sealed class CinematicLetterbox : MonoBehaviour`

控制两条 UI 黑边的显示和过渡。


`public bool IsMoving`

是否尚未达到目标状态。


`public float Progress`

当前归一化过渡进度（0 至 1）。


`public void Show()`

平滑显示黑边。


`public void Hide()`

平滑收起黑边。


`public void SetVisible(bool visible,bool immediate=false)`

切换目标可见状态，反转时保留当前进度。

- `visible`：目标是否显示。
- `immediate`：为 true 时立即跳到目标状态。

## 快速集成与预期结果
在全屏 Canvas 容器创建上下两个黑色 Image，关闭 Raycast Target，绑定 CinematicLetterbox 的 topBar/bottomBar，示例绑定控制器。Play 后右键示例组件选 Show bars / Hide bars。预期平滑滑出和收回。
## 生命周期与限制
详见主 README 的使用契约、参数单位及验证说明。所有示例预期值尚未在 Unity Editor 实机运行。
