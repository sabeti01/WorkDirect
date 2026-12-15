using System;
using System.IO;
using System.Drawing;
using System.Diagnostics;
using System.Management;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Win32;
using System.Reflection;
using System.Linq;
using System.Text;
using System.Runtime.InteropServices;
[assembly:AssemblyCompany("hosseinsabeti.ir")]
[assembly:AssemblyTitle("WorkDirect")]
[assembly:AssemblyVersion("1.1.0.0")]
[assembly:AssemblyDescription("Independent direct-mode launcher for ChatGPT on Windows")]

static class Launcher {
    const string Family = "OpenAI.Codex_2p2nqsd0c76g0";
    internal const string Flag = "--no-proxy-server";
    const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
    const string Entry = "WorkDirect";
    internal static readonly string Command = "\"" + Application.ExecutablePath + "\" --startup";
    [DllImport("kernel32.dll",CharSet=CharSet.Unicode,ExactSpelling=true)]
    static extern int GetPackagesByPackageFamily(string family, ref uint count, [Out] IntPtr[] names, ref uint length, IntPtr buffer);
    [DllImport("kernel32.dll",CharSet=CharSet.Unicode,ExactSpelling=true)]
    static extern int GetPackagePathByFullName(string name,ref uint length,StringBuilder path);

    internal static string Find() {
        uint count=0, size=0;
        if(GetPackagesByPackageFamily(Family,ref count,null,ref size,IntPtr.Zero)!=122 || count==0) return null;
        IntPtr buf=Marshal.AllocHGlobal(checked((int)size*2));
        try {
            var names=new IntPtr[count];
            if(GetPackagesByPackageFamily(Family,ref count,names,ref size,buf)!=0) return null;
            for(int i=0;i<count;i++) {
                string name=Marshal.PtrToStringUni(names[i]);
                uint n=0;
                if(GetPackagePathByFullName(name,ref n,null)!=122) continue;
                var path=new StringBuilder((int)n);
                if(GetPackagePathByFullName(name,ref n,path)!=0) continue;
                string exe=Path.Combine(path.ToString(),"app","ChatGPT.exe");
                if(File.Exists(exe)) return exe;
            }
        } finally { Marshal.FreeHGlobal(buf); }
        return null;
    }
    internal enum Mode { Missing, Ready, Normal, Direct, Unknown }
    internal static bool HasFlag(string line) {
        return line!=null && line.Split(' ','\t').Any(x=>x.Trim('"')==Flag);
    }
    internal static Mode Check(string exe) {
        if(exe==null) return Mode.Missing;
        int session=Process.GetCurrentProcess().SessionId;
        using(var query=new ManagementObjectSearcher("SELECT CommandLine, ExecutablePath FROM Win32_Process WHERE Name='ChatGPT.exe' AND SessionId="+session))
        using(var rows=query.Get()) {
            foreach(ManagementObject row in rows) {
                string cmd=row["CommandLine"] as string;
                if(String.IsNullOrEmpty(cmd)) return Mode.Unknown;
                if(cmd.Contains("--type=")) continue;
                if(!String.Equals(exe,row["ExecutablePath"] as string,StringComparison.OrdinalIgnoreCase)) return Mode.Unknown;
                return HasFlag(cmd)?Mode.Direct:Mode.Normal;
            }
        }
        return Mode.Ready;
    }
    internal static ProcessStartInfo Plan(string exe) {
        var info=new ProcessStartInfo(exe,Flag){UseShellExecute=false,WorkingDirectory=Path.GetDirectoryName(exe)};
        const string domains="localhost,127.0.0.1,::1,chatgpt.com,.chatgpt.com,openai.com,.openai.com";
        string previous=info.EnvironmentVariables["NO_PROXY"];
        info.EnvironmentVariables["NO_PROXY"]=String.IsNullOrEmpty(previous)?domains:previous+","+domains;
        return info;
    }
    internal static bool Legacy() {
        return File.Exists(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Startup),"ChatGPT Work - Direct.lnk"));
    }
    internal static string StartupCommand() {
        using(var k=Registry.CurrentUser.OpenSubKey(RunKey)) return k==null?null:k.GetValue(Entry) as string;
    }
    internal static void SetStartup(bool enable) {
        using(var k=Registry.CurrentUser.CreateSubKey(RunKey)) {
            object existing=k.GetValue(Entry);
            if(existing!=null && !Command.Equals(existing)) throw new InvalidOperationException();
            if(enable) k.SetValue(Entry,Command); else k.DeleteValue(Entry,false);
        }
    }
}

sealed class SurfaceButton:Button {
    internal bool primary, dark;
    bool hover;
    internal static System.Drawing.Drawing2D.GraphicsPath Round(RectangleF r,float d){
        var path=new System.Drawing.Drawing2D.GraphicsPath();
        path.AddArc(r.X,r.Y,d,d,180,90);path.AddArc(r.Right-d,r.Y,d,d,270,90);
        path.AddArc(r.Right-d,r.Bottom-d,d,d,0,90);path.AddArc(r.X,r.Bottom-d,d,d,90,90);
        path.CloseFigure();return path;
    }
    public SurfaceButton(){FlatStyle=FlatStyle.Flat;BackColor=Color.Transparent;DoubleBuffered=true;Cursor=Cursors.Hand;}
    protected override void OnMouseEnter(EventArgs e){base.OnMouseEnter(e);hover=true;Invalidate();}
    protected override void OnMouseLeave(EventArgs e){base.OnMouseLeave(e);hover=false;Invalidate();}
    protected override void OnPaint(PaintEventArgs e){
        var g=e.Graphics;
        g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        if(!dark)g.Clear(Color.White);
        Color fill=primary?(Enabled?(hover?Color.FromArgb(35,69,123):Color.FromArgb(22,46,87)):Color.FromArgb(87,109,141)):
            dark?(hover?Color.White:Color.FromArgb(245,249,255)):
            (hover&&Enabled?Color.FromArgb(222,233,251):Color.FromArgb(239,244,251));
        using(var path=Round(new RectangleF(1,1,Width-3,Height-3),Height*.65f))
        using(var brush=new System.Drawing.Drawing2D.LinearGradientBrush(ClientRectangle,
              primary && Enabled?Color.FromArgb(54,91,151):fill,fill,75f)){
            g.FillPath(brush,path);
            using(var pen=new Pen(dark?Color.White:primary?fill:Color.FromArgb(216,226,240)))g.DrawPath(pen,path);
            if(Focused && ShowFocusCues)using(var pen=new Pen(Color.FromArgb(109,171,255),3))g.DrawPath(pen,path);
        }
        TextRenderer.DrawText(g,Text,Font,ClientRectangle,primary?Color.White:Color.FromArgb(34,58,98),
            TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter|TextFormatFlags.NoPrefix|TextFormatFlags.SingleLine);
    }
}
sealed class PanelForm:Form {
    bool fa=System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName=="fa" || System.Globalization.CultureInfo.CurrentCulture.TwoLetterISOLanguageName=="fa";
    bool busy;
    readonly Label state=new Label(), detail=new Label(), note=new Label();
    readonly SurfaceButton go=new SurfaceButton{primary=true}, language=new SurfaceButton{dark=true}, startup=new SurfaceButton();
    readonly Color ink=Color.FromArgb(19,39,73), accent=Color.FromArgb(51,85,141);
    readonly Label section=new Label();
    string T(string en,string ir){return fa?ir:en;}
    static string Typeface(params string[] names){
        foreach(var name in names)using(var f=new Font(name,10))if(f.Name==name)return name;
        return "Segoe UI";
    }
    readonly string titleFont=Typeface("Modam ExtraBold","Modam","Segoe UI");
    readonly string bodyFont=Typeface("Peyda Med","Peyda","Segoe UI");
    void Add(Control c,int x,int y,int w,int h,float size,bool bold=false) {
        c.SetBounds(x,y,w,h);
        c.Font=new Font(bold?titleFont:bodyFont,size,bold && titleFont=="Segoe UI"?FontStyle.Bold:FontStyle.Regular);
        c.ForeColor=ink;
        var label=c as Label;
        if(label!=null){label.BackColor=Color.Transparent;label.TextAlign=ContentAlignment.MiddleLeft;}
        Controls.Add(c);
    }
    readonly Label byline=new Label();
    readonly LinkLabel creator=new LinkLabel();
    // Offset bands follow the same curve as the surface catches the light.
    static void PaintGlass(Graphics g){
        using(var sky=new System.Drawing.Drawing2D.LinearGradientBrush(new Rectangle(0,0,476,232),Color.White,Color.White,17f)){
            sky.InterpolationColors=new System.Drawing.Drawing2D.ColorBlend {
                Positions=new float[]{0,.17f,.29f,.42f,.56f,.76f,.87f,1},
                Colors=new[]{0x94abc5,0xdbeafa,0xb6cbe2,0xe3f1ff,0xa0b7d2,0xe3f2ff,0xc0d4ed,0xe8f5ff}
                    .Select(x=>Color.FromArgb(x>>16,x>>8&255,x&255)).ToArray()
            };
            g.FillRectangle(sky,0,0,476,230);
        }
        // Each row describes a feathered highlight or shadow in the curved glass.
        int[,] bands={
            {-46,22,0x7190af,90},{-29,9,0xffffff,171},{-26,3,0xf4ffff,160},
            {-12,12,0x627c9f,95},{0,6,0xeaf9ff,228},{1,2,0xffffff,244},
            {12,14,0x445c7b,132},{23,5,0x769aca,170},{26,2,0xb4e3ff,208},
            {34,18,0x657e9e,101},{53,12,0xdbeeff,214},{55,3,0xffffff,255},
            {64,7,0x50709a,190},{78,22,0x8fa6c3,163},{99,12,0xe7fbff,241},
            {108,3,0xffffff,214},{116,9,0x7087aa,156},{142,24,0xa1b7df,205},
            {156,12,0xafd9ff,168},{165,10,0xc2ffff,192},{176,10,0xffedde,124},
            {188,12,0xf5cce6,144},{200,14,0xc5c5ee,122}
        };
        var saved=g.Save();
        g.SetClip(new Rectangle(0,0,476,230));
        for(int i=0;i<bands.GetLength(0);i++){
            int x=224+bands[i,0], width=bands[i,1], rgb=bands[i,2];
            for(int j=10;j>=1;j--){
                using(var pen=new Pen(Color.FromArgb(Math.Max(1,bands[i,3]*(12-j)/55),rgb>>16,rgb>>8&255,rgb&255),width*j*.24f))
                    g.DrawBezier(pen,x,-5,x+11,63,x+80,175,x+237,239);
            }
        }
        g.Restore(saved);
        using(var fade=new System.Drawing.Drawing2D.LinearGradientBrush(new Rectangle(0,110,476,121),Color.FromArgb(0,235,242,251),Color.FromArgb(235,242,251),90f))
            g.FillRectangle(fade,0,110,476,121);
    }
    protected override void OnPaint(PaintEventArgs e){
        base.OnPaint(e);
        var g=e.Graphics;
        g.ScaleTransform(ClientSize.Width/476f,ClientSize.Height/568f);
        g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        PaintGlass(g);
        using(var tile=SurfaceButton.Round(new RectangleF(30,40,52,52),30))
        using(var navy=new System.Drawing.Drawing2D.LinearGradientBrush(new Rectangle(30,40,52,52),Color.FromArgb(68,107,168),ink,60f))g.FillPath(navy,tile);
        using(var p=new Pen(Color.White,4)){
            p.StartCap=p.EndCap=System.Drawing.Drawing2D.LineCap.Round;
            p.LineJoin=System.Drawing.Drawing2D.LineJoin.Round;
            g.DrawLines(p,new[]{new Point(41,60),new Point(49,75),new Point(56,60),new Point(63,75),new Point(71,56)});
        }
        for(int i=8;i>0;i--)
            using(var path=SurfaceButton.Round(new RectangleF(18-i,126-i,440+2*i,329+2*i),50))
            using(var shadow=new SolidBrush(Color.FromArgb(4,45,73,125)))g.FillPath(shadow,path);
        using(var card=SurfaceButton.Round(new RectangleF(18,121,440,329),48)){
            using(var glass=new SolidBrush(Color.FromArgb(243,255,255,255)))g.FillPath(glass,card);
            g.DrawPath(Pens.White,card);
        }
        using(var line=new Pen(Color.FromArgb(219,229,242)))g.DrawLine(line,41,182,435,182);
    }
    public PanelForm(bool auto) {
        Text="WorkDirect"; Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        DoubleBuffered=true;
        AutoScaleDimensions=new SizeF(96,96); AutoScaleMode=AutoScaleMode.Dpi;
        ClientSize=new Size(476,568); FormBorderStyle=FormBorderStyle.FixedSingle;
        MaximizeBox=false;StartPosition=FormStartPosition.CenterScreen;BackColor=Color.FromArgb(235,242,251);
        var logo=new Label{Text="WorkDirect"};
        Add(logo,91,33,238,44,19,true);logo.Font=new Font("Segoe UI",19,FontStyle.Bold);
        var version=new Label{Text="WINDOWS     /     V1.1.0"};
        Add(version,96,72,200,22,9);version.Font=new Font("Segoe UI",8,FontStyle.Bold);
        Add(language,358,46,89,39,11);
        Add(section,39,131,397,43,11);section.ForeColor=accent;
        Add(state,39,189,397,48,19,true);
        Add(detail,39,238,397,74,11.5f); detail.ForeColor=Color.FromArgb(63,83,115);
        Add(go,39,322,398,53,13);
        Add(startup,39,383,398,47,11);
        Add(note,30,458,416,60,10);note.ForeColor=Color.FromArgb(64,84,114);
        Add(byline,31,521,181,31,10);byline.ForeColor=accent;
        Add(creator,218,521,226,31,10);
        creator.Text="hosseinsabeti.ir";creator.LinkColor=ink;creator.TextAlign=ContentAlignment.MiddleRight;
        creator.Font=new Font("Segoe UI",10,FontStyle.Bold);
        creator.LinkBehavior=LinkBehavior.HoverUnderline;
        creator.LinkClicked+=delegate{
            try{Process.Start(new ProcessStartInfo("https://hosseinsabeti.ir/"){UseShellExecute=true});}
            catch{MessageBox.Show("https://hosseinsabeti.ir/");}
        };
        AcceptButton=go;
        language.Click+=delegate{fa=!fa;RefreshState(false,false);};
        go.Click+=delegate{RefreshState(true,false);};
        startup.Click+=delegate{
            try {Launcher.SetStartup(Launcher.StartupCommand()!=Launcher.Command);}
            catch {MessageBox.Show(T("Could not change startup. Check the existing WorkDirect entry.","تنظیم شروع خودکار انجام نشد. ورودی قبلی را بررسی کنید."));}
            RefreshState(false,false);
        };
        Shown+=delegate{RefreshState(auto,auto);};
    }
    async void RefreshState(bool launch,bool auto) {
        if(busy)return;
        busy=true;
        go.Enabled=startup.Enabled=language.Enabled=false;
        if(launch)startup.Text=T("Checking startup…","بررسی اجرای خودکار…");
        language.Text=T("فارسی","English");
        byline.Text=T("Created by","سازنده");int edge=ClientSize.Width*31/476;byline.Left=fa?ClientSize.Width-edge-byline.Width:edge;byline.TextAlign=fa?ContentAlignment.MiddleRight:ContentAlignment.MiddleLeft;
        creator.Left=fa?edge:ClientSize.Width-edge-creator.Width;creator.TextAlign=fa?ContentAlignment.MiddleLeft:ContentAlignment.MiddleRight;
        section.Text=T("ChatGPT launch status","وضعیت اجرای چت‌جی‌پی‌تی");foreach(Label l in new[]{state,detail,note,section})l.RightToLeft=fa?RightToLeft.Yes:RightToLeft.No;
        state.Text=T("Checking ChatGPT…","در حال بررسی برنامه…");
        detail.Text=launch?T("If ChatGPT is open, finish your work and choose Quit. Waiting up to five minutes.","کارتان را ذخیره کنید و از منوی برنامه گزینهٔ خروج را بزنید. تا پنج دقیقه منتظر می‌مانیم."):"";
        go.Text=T("Please wait","لطفاً صبر کنید");
        note.Text=T("Direct mode skips the system proxy where supported. Services may see your IP. Connectivity can vary.","در حالت مستقیم ممکن است سرویس‌ها آدرس IP شما را ببینند. تنظیمات پروکسی ویندوز تغییر نمی‌کند.");
        try {
            string exe=await Task.Run(()=>Launcher.Find());
            var mode=await Task.Run(()=>Launcher.Check(exe));
            var sw=Stopwatch.StartNew();
            while(launch && mode==Launcher.Mode.Normal && sw.Elapsed.TotalMinutes<5){
                await Task.Delay(2000); if(IsDisposed)return;
                mode=await Task.Run(()=>Launcher.Check(exe));
            }
            if(launch && mode==Launcher.Mode.Ready && !IsDisposed) {
                state.Text=T("Starting ChatGPT…","در حال اجرای برنامه…");detail.Text="";
                using(var p=Process.Start(Launcher.Plan(exe))){}
                for(int i=0;i<20;i++){
                    await Task.Delay(750);if(IsDisposed)return;
                    mode=await Task.Run(()=>Launcher.Check(exe));
                    if(mode==Launcher.Mode.Direct)break;
                }
            }
            go.Text=T("Check again","بررسی دوباره");
            switch(mode){
                case Launcher.Mode.Direct:
                    if(auto){Close();return;}
                    state.Text=T("Direct launch detected","اجرای مستقیم تأیید شد");
                    detail.Text=T("Send a new message in Work to check connectivity. You can close this window.","برای بررسی اتصال، یک پیام در Work بفرستید. می‌توانید این پنجره را ببندید.");break;
                case Launcher.Mode.Normal:
                    state.Text=T("ChatGPT is open","برنامه باز است");
                    detail.Text=T("Click below, then choose Quit in ChatGPT within five minutes. Close this window to cancel.","دکمهٔ زیر را بزنید و تا پنج دقیقه از منوی ChatGPT گزینهٔ Quit را انتخاب کنید. برای لغو، این پنجره را ببندید.");
                    go.Text=T("Wait for Quit and launch direct","انتظار برای خروج و اجرای مستقیم");break;
                case Launcher.Mode.Ready:
                    state.Text=launch?T("Launch unconfirmed","اجرا تأیید نشد"):T("Ready to launch","آمادهٔ اجرا");
                    detail.Text=T("Opens the installed Windows app. Only the new process and its children receive the connection options.","برنامهٔ نصب‌شده با تنظیمات اتصال مستقیم باز می‌شود. تنظیمات ویندوز تغییر نمی‌کند.");
                    go.Text=T("Launch ChatGPT directly","اجرای مستقیم ChatGPT");break;
                case Launcher.Mode.Missing:
                    state.Text=T("App not found","برنامه پیدا نشد");
                    detail.Text=T("Install or update the supported ChatGPT Windows app, then check again.","نسخهٔ سازگار برنامهٔ ویندوز ChatGPT را نصب یا به‌روز کنید و دوباره بررسی کنید.");break;
                default: throw new InvalidOperationException();
            }
            bool old=Launcher.Legacy();
            string cmd=Launcher.StartupCommand();
            startup.Enabled=cmd==Launcher.Command || (!old && cmd==null);
            startup.Text=old && cmd!=Launcher.Command?T("Direct shortcut already in Startup","میان‌بر اجرای مستقیم در ویندوز ثبت شده"):cmd==Launcher.Command?T("Disable launch at sign-in","لغو اجرا هنگام ورود به ویندوز"):cmd!=null?T("Another WorkDirect entry exists","ورودی دیگری از WorkDirect موجود است"):T("Launch at Windows sign-in","اجرا هنگام ورود به ویندوز");
        } catch {
            state.Text=T("Could not verify launch","امکان تأیید اجرا وجود ندارد");
            detail.Text=T("Check ChatGPT and Windows process access. No running app was forced to close.","وضعیت برنامه و دسترسی ویندوز را بررسی کنید. هیچ برنامه‌ای به اجبار بسته نشد.");
            go.Text=T("Try again","تلاش دوباره");
        } finally {if(!IsDisposed){go.Enabled=language.Enabled=true;}busy=false;}
    }
    [STAThread] static int Main(string[] args) {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        if(args.Length==1 && args[0]=="--self-test"){
            string before=Environment.GetEnvironmentVariable("NO_PROXY");
            var p=Launcher.Plan(Application.ExecutablePath);
            if(!Launcher.HasFlag("app --no-proxy-server") || Launcher.HasFlag("app --no-proxy-server-fake") ||
               Launcher.Check(null)!=Launcher.Mode.Missing || p.UseShellExecute || p.Arguments!=Launcher.Flag ||
               !p.EnvironmentVariables["NO_PROXY"].Contains(".chatgpt.com") || Environment.GetEnvironmentVariable("NO_PROXY")!=before)return 1;
            return 0;
        }
        if(args.Length==1 && args[0]=="--status")return 10+(int)Launcher.Check(Launcher.Find());
        bool first;
        using(var mutex=new Mutex(true,@"Local\WorkDirect.SingleInstance.v1",out first)){
            if(!first)return 0;
            Application.Run(new PanelForm(args.Length==1 && args[0]=="--startup"));
        }
        return 0;
    }
}
