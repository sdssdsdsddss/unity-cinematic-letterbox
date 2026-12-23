using UnityEngine;

namespace Reusable.Letterbox
{
 /// <summary>控制两条 UI 黑边的显示和过渡。</summary>
 [DisallowMultipleComponent]
 public sealed class CinematicLetterbox : MonoBehaviour
 {
  [SerializeField] private RectTransform topBar;
  [SerializeField] private RectTransform bottomBar;
  [SerializeField,Min(0)] private float duration=.45f;
  [SerializeField] private bool unscaledTime=true;
  [SerializeField] private bool showOnStart;
  [SerializeField] private bool matchAspectRatio=true;
  [SerializeField,Min(.01f)] private float targetAspect=2.39f;
  [SerializeField,Range(0,.45f)] private float fixedBarFraction=.12f;
  private readonly LetterboxTransition state=new LetterboxTransition();
  private bool initialized;
  /// <summary>是否尚未达到目标状态。</summary>
  public bool IsMoving=>state.IsMoving;
  /// <summary>当前归一化过渡进度（0 至 1）。</summary>
  public float Progress=>state.Progress;
  private void Awake(){Initialize();}
  private void Initialize()
  {
   if(initialized)return;
   if(topBar==null||bottomBar==null||topBar==bottomBar||topBar.parent!=bottomBar.parent||!(topBar.parent is RectTransform))
   {Debug.LogError("Assign two distinct bars under one UI RectTransform.",this);return;}
   if(transform.IsChildOf(topBar)||transform.IsChildOf(bottomBar))
   {Debug.LogError("Keep the controller outside the two bars.",this);return;}
   initialized=true;state.SetVisible(showOnStart,true);Apply();
  }
  /// <summary>平滑显示黑边。</summary>
  public void Show()=>SetVisible(true);
  /// <summary>平滑收起黑边。</summary>
  public void Hide()=>SetVisible(false);
  /// <summary>切换目标可见状态，反转时保留当前进度。</summary>
  /// <param name="visible">目标是否显示。</param>
  /// <param name="immediate">为 true 时立即跳到目标状态。</param>
  public void SetVisible(bool visible,bool immediate=false)
  {
   Initialize();if(!initialized)return;
   state.SetVisible(visible,immediate||duration<=0);Apply();
  }
  private void LateUpdate()
  {
   if(!initialized)return;
   state.Tick(unscaledTime?Time.unscaledDeltaTime:Time.deltaTime,Mathf.Max(0,duration));Apply();
  }
  private void Apply()
  {
   if(topBar==null||bottomBar==null||!(topBar.parent is RectTransform parent))return;
   var r=parent.rect; if(r.width<=0||r.height<=0)return;
   float fraction=matchAspectRatio?LetterboxTransition.BarFraction(r.width/r.height,Mathf.Max(.01f,targetAspect)):Mathf.Clamp(fixedBarFraction,0,.45f);
   float height=fraction*r.height*state.SmoothProgress;
   Layout(topBar,true,height);Layout(bottomBar,false,height);
  }
  private static void Layout(RectTransform bar,bool top,float height)
  {
   float edge=top?1:0;
   bar.anchorMin=new Vector2(0,edge);bar.anchorMax=new Vector2(1,edge);bar.pivot=new Vector2(.5f,edge);
   bar.anchoredPosition=Vector2.zero;bar.sizeDelta=new Vector2(0,height);
   if(bar.gameObject.activeSelf!=(height>0))bar.gameObject.SetActive(height>0);
  }
 }
}
