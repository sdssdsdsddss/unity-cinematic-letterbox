using Reusable.Letterbox;
using System;
static void Check(bool ok,string name){if(!ok)throw new Exception(name);Console.WriteLine("PASS "+name);}
var t=new LetterboxTransition();
Check(!t.IsMoving&&t.Progress==0,"initial hidden");
t.SetVisible(true); t.Tick(.5f,1);
Check(t.Progress==.5f&&t.SmoothProgress==.5f&&t.IsMoving,"half progress");
t.SetVisible(false);Check(t.Progress==.5f,"no jump on reversal");
t.Tick(.25f,1);Check(t.Progress==.25f,"reverse travels");
t.Tick(5,1);Check(t.Progress==0&&!t.IsMoving,"large step pinned");
t.SetVisible(true,true);Check(t.Progress==1&&!t.IsMoving,"instant");
t.SetVisible(false);t.Tick(0,0);Check(t.Progress==0,"zero duration");
Check(Math.Abs(LetterboxTransition.BarFraction(16f/9,2.39f)-(1-(16f/9)/2.39f)/2)<1e-6,"aspect calculation");
Check(LetterboxTransition.BarFraction(3,2.39f)==0,"no negative bars for wider display");
Check(LetterboxTransition.BarFraction(.1f,10,.2f)==.2f,"max fraction");
