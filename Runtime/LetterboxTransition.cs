using System;

namespace Reusable.Letterbox
{
 /// <summary>独立的可反转过场进度状态机。</summary>
 public sealed class LetterboxTransition
 {
  /// <summary>当前归一化过渡进度（0 至 1）。</summary>
  public float Progress {get;private set;}
  /// <summary>目标是否可见。</summary>
  public bool TargetVisible {get;private set;}
  /// <summary>是否尚未达到目标状态。</summary>
  public bool IsMoving => Progress!=(TargetVisible?1f:0f);
  /// <summary>切换目标可见状态，反转时保留当前进度。</summary>
  /// <param name="visible">目标是否显示。</param>
  /// <param name="immediate">为 true 时立即跳到目标状态。</param>
  public void SetVisible(bool visible,bool immediate=false)
  {
   TargetVisible=visible;
   if(immediate)Progress=visible?1f:0f;
  }
  /// <summary>推进过渡进度；全程时长为零时直接完成。</summary>
  /// <param name="elapsed">本次经过秒数，非负。</param>
  /// <param name="fullTravelSeconds">完整过渡秒数，非负。</param>
  public void Tick(float elapsed,float fullTravelSeconds)
  {
   if(float.IsNaN(elapsed)||float.IsInfinity(elapsed)||elapsed<0||float.IsNaN(fullTravelSeconds)||float.IsInfinity(fullTravelSeconds)||fullTravelSeconds<0)throw new ArgumentException("Invalid time");
   float target=TargetVisible?1f:0f;
   if(fullTravelSeconds==0){Progress=target;return;}
   float step=elapsed/fullTravelSeconds;
   Progress=TargetVisible?Math.Min(target,Progress+step):Math.Max(target,Progress-step);
  }
  /// <summary>SmoothStep 平滑后的进度。</summary>
  public float SmoothProgress=>Progress*Progress*(3-2*Progress);
  /// <summary>按当前与目标画幅计算单条上下黑边占高度比例。</summary>
  /// <param name="viewportAspect">当前容器宽高比。</param>
  /// <param name="targetAspect">目标宽高比。</param>
  /// <param name="maxFraction">单条上下黑边最大比例。</param>
  /// <returns>单条黑边高度占比。</returns>
  public static float BarFraction(float viewportAspect,float targetAspect,float maxFraction=.45f)
  {
   if(float.IsNaN(viewportAspect)||float.IsInfinity(viewportAspect)||viewportAspect<=0||
      float.IsNaN(targetAspect)||float.IsInfinity(targetAspect)||targetAspect<=0||
      float.IsNaN(maxFraction)||float.IsInfinity(maxFraction)||maxFraction<0||maxFraction>=.5f)throw new ArgumentException("Invalid aspect");
   return Math.Min(maxFraction,Math.Max(0,(1-viewportAspect/targetAspect)/2));
  }
 }
}
