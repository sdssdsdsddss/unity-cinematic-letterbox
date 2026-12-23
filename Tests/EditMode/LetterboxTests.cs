using NUnit.Framework;
namespace Reusable.Letterbox.Tests
{
 public class LetterboxTests
 {
 [Test] public void Reversal(){var t=new LetterboxTransition();t.SetVisible(true);t.Tick(.5f,1);t.SetVisible(false);t.Tick(.25f,1);Assert.AreEqual(.25f,t.Progress);}
 [Test] public void WideScreen(){Assert.AreEqual(0,LetterboxTransition.BarFraction(3,2.39f));}
 }
}
