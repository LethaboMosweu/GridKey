using System;
using System.Drawing;
using System.Windows.Forms;
class Check : Aim {
    public Check(Bitmap b):base(b,new Rectangle(-1366,0,1366,768)){}
    void Key(Keys k){Message m=new Message();if(!ProcessCmdKey(ref m,k))throw new Exception("key");}
    void Pick(int n){Key((Keys)((int)Keys.NumPad0+n));}
    void Verify(bool ok){if(!ok)throw new Exception("check failed "+Controls[0].Text);}
    [STAThread] static void Main(){
        Application.EnableVisualStyles();
        using(Bitmap b=new Bitmap(1366,768)){
            using(Graphics g=Graphics.FromImage(b)){using(var bg=new System.Drawing.Drawing2D.LinearGradientBrush(new Rectangle(0,0,1366,768),Color.CadetBlue,Color.MidnightBlue,35f))g.FillRectangle(bg,0,0,1366,768);}
            using(Check a=new Check(b)){
                a.OnMouseClick(new MouseEventArgs(MouseButtons.Left,1,100,120,0));
                a.Verify(a.Controls[0].Text.EndsWith("7"));
                using(Bitmap render=new Bitmap(1366,768)){
                    a.DrawToBitmap(render,a.ClientRectangle);foreach(Control ctrl in a.Controls)ctrl.DrawToBitmap(render,ctrl.Bounds);
                    using(Bitmap small=new Bitmap(render,683,384))small.Save("bin/preview.png");
                }
                a.Key(Keys.Add);a.Key(Keys.Subtract);
                a.Verify(a.Controls[0].Text.StartsWith("Grid 1"));
                for(int i=0;i<4;i++){a.Pick(9);a.Key(Keys.Add);}
                a.Pick(9);a.Key(Keys.Add);
                a.Verify(!a.Controls[2].Enabled && a.Controls[1].Enabled && a.Controls[0].Text.StartsWith("Max zoom"));
                a.Key(Keys.Enter);Console.WriteLine(a.Target);a.Verify(a.Target.X==-3 && a.Target.Y==1);
            }
            for(int n=1;n<=9;n++)using(Check a=new Check(b)){
                a.Pick(n);a.Key(Keys.Enter);
                a.Verify(Math.Abs(a.Target.X+1366-((n-1)%3+.5)*1366/3)<=1 && a.Target.Y==128+(9-n)/3*256);
            }
        }
        Console.WriteLine("Passed");
    }
}

