using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Collections.Generic;

class GridKey : Form {
    [DllImport("user32.dll")] static extern bool SetProcessDpiAwarenessContext(IntPtr mode);
    [DllImport("user32.dll")] static extern bool SetProcessDPIAware();
    [DllImport("user32.dll")] static extern bool RegisterHotKey(IntPtr h,int id,uint mods,Keys key);
    [DllImport("user32.dll")] static extern bool UnregisterHotKey(IntPtr h,int id);
    [DllImport("dwmapi.dll")] static extern int DwmFlush();
    [DllImport("user32.dll")] static extern bool SetCursorPos(int x,int y);
    [DllImport("user32.dll")] static extern void mouse_event(uint flags,uint x,uint y,uint data,UIntPtr extra);
    [STAThread] static void Main() {
        try {SetProcessDpiAwarenessContext(new IntPtr(-4));} catch(EntryPointNotFoundException){SetProcessDPIAware();}
        Application.EnableVisualStyles();
        Application.Run(new GridKey());
    }
    public static Color Blue=Color.FromArgb(15,92,205), Ink=Color.FromArgb(22,35,54);
    public static Font Face(float size,bool bold=false){return new Font(bold?"Segoe UI Semibold":"Segoe UI",size,FontStyle.Regular,GraphicsUnit.Pixel);}
    public static Button ActionButton(string title,Color bg,Action action){
        Button b=new Button {Text=title,FlatStyle=FlatStyle.Flat,BackColor=bg,ForeColor=Color.White,Cursor=Cursors.Hand};
        b.FlatAppearance.BorderSize=0;
        b.Click+=delegate{action();};
        return b;
    }
    Label hint;
    bool busy,registered;
    public GridKey(){
        Text="GridKey"; Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        StartPosition=FormStartPosition.CenterScreen;
        FormBorderStyle=FormBorderStyle.FixedSingle;
        MaximizeBox=false;
        AutoScaleMode=AutoScaleMode.None;
        float s; using(Graphics g=CreateGraphics())s=g.DpiX/96;
        ClientSize=new Size((int)(414*s),(int)(314*s));
        BackColor=Color.FromArgb(246,248,252);
        ForeColor=Ink;
        LabelAt("Numpad mouse",22,25, true,s);
        LabelAt("Choose a square to aim at its centre.",65,16,false,s);
        string[] rows={"7   8   9","4   5   6","1   2   3"};
        for(int i=0;i<3;i++){
            LabelAt(rows[i],105+i*31,18,true,s);
            Label l=LabelAt(new[]{"1–9     Select a square","Enter   Click the centre","+          Zoom in (up to 4 times)"}[i],108+i*31,15,false,s);
            l.Left=(int)(134*s);
        }
        Button start=ActionButton("Show grid",Blue,OpenGrid);
        start.Font=Face(17*s,true);
        start.SetBounds((int)(24*s),(int)(213*s),(int)(366*s),(int)(46*s));
        Controls.Add(start); AcceptButton=start;
        hint=LabelAt("Press Ctrl + Alt + G from any app.",273,14,false,s);
        registered=RegisterHotKey(Handle,1,0x4003,Keys.G);
        if(!registered) hint.Text="Shortcut unavailable. Use Show grid.";
        FormClosed+=delegate{if(registered)UnregisterHotKey(Handle,1);};
    }
    Label LabelAt(string t,int y,int size,bool bold,float s){
        Label l=new Label{AutoSize=true,Text=t,Font=Face(size*s,bold),Left=(int)(22*s),Top=(int)(y*s)};
        Controls.Add(l);return l;
    }
    protected override void WndProc(ref Message m){
        if(m.Msg==0x312){OpenGrid();return;}
        base.WndProc(ref m);
    }
    async void OpenGrid(){
        if(busy)return;
        busy=true;
        Rectangle screen=Screen.FromPoint(Cursor.Position).Bounds;
        bool restore=WindowState!=FormWindowState.Minimized && ActiveForm==this;
        try{
            if(WindowState!=FormWindowState.Minimized)WindowState=FormWindowState.Minimized;
            await System.Threading.Tasks.Task.Delay(250);
            if(IsDisposed)return;
            DwmFlush();
            using(Bitmap shot=new Bitmap(screen.Width,screen.Height)){
                using(Graphics g=Graphics.FromImage(shot))g.CopyFromScreen(screen.Location,Point.Empty,shot.Size);
                using(Aim a=new Aim(shot,screen)){
                    if(a.ShowDialog()==DialogResult.OK){
                        DwmFlush();
                        Point p=a.Target;
                        if(Screen.FromPoint(p).Bounds!=screen || !SetCursorPos(p.X,p.Y) || Cursor.Position!=p)
                            throw new Exception("The pointer could not reach the target. Try again.");
                        mouse_event(2,0,0,0,UIntPtr.Zero);
                        mouse_event(4,0,0,0,UIntPtr.Zero);
                        restore=false;
                    }
                }
            }
        } catch(Exception ex){restore=true;MessageBox.Show(ex.Message,"GridKey");}
        finally{busy=false;if(restore && !IsDisposed){WindowState=FormWindowState.Normal;Activate();}}
    }
}

class Aim : Form {
    readonly Bitmap shot;
    readonly Rectangle screen;
    readonly Stack<Rectangle> history=new Stack<Rectangle>();
    Rectangle source,view;
    int selected,hover;
    Button click,zoom,back,cancel;
    Label status;
    float scale;
    const int Limit=4;
    public Point Target {get;private set;}
    public Aim(Bitmap image,Rectangle bounds){
        shot=image;screen=bounds;source=new Rectangle(Point.Empty,image.Size);
        AutoScaleMode=AutoScaleMode.None;
        FormBorderStyle=FormBorderStyle.None;
        StartPosition=FormStartPosition.Manual;
        ShowInTaskbar=false; TopMost=true;DoubleBuffered=true;BackColor=GridKey.Ink;
        Bounds=bounds;
        status=new Label{ForeColor=Color.White,TextAlign=ContentAlignment.MiddleLeft};
        Color muted=Color.FromArgb(52,70,95);
        click=GridKey.ActionButton("Click  ·  Enter",GridKey.Blue,Confirm);
        zoom=GridKey.ActionButton("Zoom  ·  +",muted,Zoom);
        back=GridKey.ActionButton("Back  ·  −",muted,Back);
        cancel=GridKey.ActionButton("Cancel  ·  Esc",muted,Close);
        Controls.AddRange(new Control[]{status,click,zoom,back,cancel});
        Arrange(1);
        Shown+=delegate{Bounds=screen;using(Graphics g=CreateGraphics())Arrange(g.DpiX/96);Activate();};
        Deactivate+=delegate{if(Visible && DialogResult==DialogResult.None)Close();};
    }
    void Arrange(float dpi){
        scale=Math.Min(dpi,ClientSize.Width/840f);
        int bar=(int)(62*scale),gap=(int)(9*scale),w=(int)(132*scale);
        int x=ClientSize.Width-4*(w+gap);
        status.SetBounds(gap*2,0,x-gap*2,bar);
        status.Font=GridKey.Face(16*scale,true);
        foreach(Button b in new[]{click,zoom,back,cancel}){
            b.SetBounds(x,gap,w,bar-gap*2);b.Font=GridKey.Face(15*scale,true);x+=w+gap;
        }
        view=new Rectangle(0,bar,ClientSize.Width,ClientSize.Height-bar);
        UpdateState();
    }
    public static Rectangle Cell(Rectangle r,int n){
        int x=(n-1)%3,y=(9-n)/3;
        return Rectangle.FromLTRB(r.X+r.Width*x/3,r.Y+r.Height*y/3,r.X+r.Width*(x+1)/3,r.Y+r.Height*(y+1)/3);
    }
    static Point Centre(Rectangle r){return new Point(r.X+r.Width/2,r.Y+r.Height/2);}
    void UpdateState(){
        click.Enabled=selected!=0;
        bool last=history.Count>=Limit || source.Width<9 || source.Height<9;
        zoom.Enabled=selected!=0 && !last;
        zoom.Visible=!last;
        back.Enabled=history.Count>0 || selected!=0;
        status.Text=(last?"Max zoom     ":"Grid "+(history.Count+1)+" / 5     ")+(selected==0?"Choose 1–9":"Square "+selected);
        AccessibleName=status.Text;
        Invalidate();
    }
    void Zoom(){
        if(!zoom.Enabled)return;
        history.Push(source);source=Cell(source,selected);selected=hover=0;UpdateState();
    }
    void Back(){
        if(selected!=0)selected=0;
        else if(history.Count>0)source=history.Pop();
        hover=0;UpdateState();
    }
    void Confirm(){
        if(selected==0)return;
        Point p=Centre(Cell(source,selected));p.Offset(screen.Location);Target=p;
        DialogResult=DialogResult.OK;
    }
    protected override bool ProcessCmdKey(ref Message msg,Keys key){
        if((key & Keys.Modifiers)!=0)return base.ProcessCmdKey(ref msg,key);
        if(key==Keys.Escape){Close();return true;}
        int n=(int)key-(int)Keys.NumPad0;
        if(key>=Keys.D1 && key<=Keys.D9)n=(int)key-(int)Keys.D0;
        if(n>=1 && n<=9){selected=n;hover=0;UpdateState();return true;}
        if(key==Keys.Enter || key==Keys.Add || key==Keys.Oemplus || key==Keys.Subtract || key==Keys.OemMinus || key==Keys.Back){
            if((msg.LParam.ToInt64() & (1L<<30))==0){
                if(key==Keys.Enter)Confirm();
                else if(key==Keys.Add || key==Keys.Oemplus)Zoom();
                else Back();
            }
            return true;
        }
        return base.ProcessCmdKey(ref msg,key);
    }
    int Hit(Point p){for(int i=1;i<=9;i++)if(Cell(view,i).Contains(p))return i;return 0;}
    protected override void OnMouseClick(MouseEventArgs e){
        if(e.Button==MouseButtons.Right)Back();
        else if(e.Button==MouseButtons.Left){selected=Hit(e.Location);UpdateState();}
    }
    protected override void OnMouseMove(MouseEventArgs e){
        int n=Hit(e.Location);if(n!=hover){hover=n;Invalidate();}
    }
    protected override void OnMouseLeave(EventArgs e){hover=0;Invalidate();}
    protected override void OnPaint(PaintEventArgs e){
        Graphics g=e.Graphics;
        g.InterpolationMode=history.Count==0?InterpolationMode.HighQualityBilinear:InterpolationMode.NearestNeighbor;
        g.PixelOffsetMode=PixelOffsetMode.Half;
        g.DrawImage(shot,view,source,GraphicsUnit.Pixel);
        g.SmoothingMode=SmoothingMode.AntiAlias;
        using(Font font=GridKey.Face(23*scale,true))
        using(Pen edge=new Pen(Color.FromArgb(180,10,22,38),3*scale))
        using(Pen focus=new Pen(Color.DeepSkyBlue,4*scale))
        using(Brush dark=new SolidBrush(GridKey.Ink))
        using(Brush blue=new SolidBrush(GridKey.Blue))
        using(Brush shade=new SolidBrush(Color.FromArgb(68,8,15,29)))
        using(StringFormat fmt=new StringFormat{Alignment=StringAlignment.Center,LineAlignment=StringAlignment.Center}){
            for(int i=1;i<=9;i++){
                Rectangle r=Cell(view,i);
                if(selected!=0 && i!=selected)g.FillRectangle(shade,r);
                g.DrawRectangle(edge,r);g.DrawRectangle(Pens.White,r);
                bool active=i==selected;
                if(active || i==hover){
                    Rectangle b=r;b.Inflate(-3,-3);g.DrawRectangle(active?focus:Pens.White,b);
                }
                Point c=Centre(r);
                int d=(int)(40*scale);
                Rectangle badge=new Rectangle(c.X-d/2,c.Y-d-(int)(18*scale),d,d);
                g.FillEllipse(active?blue:dark,badge);g.DrawEllipse(Pens.White,badge);
                g.DrawString(i.ToString(),font,Brushes.White,badge,fmt);
                int radius=(int)(9*scale);
                Rectangle ring=new Rectangle(c.X-radius,c.Y-radius,2*radius,2*radius);
                g.DrawEllipse(edge,ring);g.DrawEllipse(active?focus:Pens.White,ring);
                g.FillEllipse(Brushes.Black,c.X-2,c.Y-2,5,5);
                g.FillEllipse(Brushes.White,c.X-1,c.Y-1,3,3);
            }
        }
    }
}


