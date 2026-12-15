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
[assembly:AssemblyTitle("WorkDirect")]
[assembly:AssemblyVersion("1.0.0.0")]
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
    public SurfaceButton(){FlatStyle=FlatStyle.Flat;DoubleBuffered=true;Cursor=Cursors.Hand;}
    protected override void OnMouseEnter(EventArgs e){base.OnMouseEnter(e);hover=true;Invalidate();}
    protected override void OnMouseLeave(EventArgs e){base.OnMouseLeave(e);hover=false;Invalidate();}
    protected override void OnPaint(PaintEventArgs e){
        var g=e.Graphics;
        g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        g.Clear(dark?Color.FromArgb(13,60,65):Color.White);
        Color fill=primary?(Enabled?(hover?Color.FromArgb(0,93,76):Color.FromArgb(0,117,95)):Color.FromArgb(92,126,126)):
            dark?(hover?Color.FromArgb(58,87,98):Color.FromArgb(36,63,78)):
            (hover&&Enabled?Color.FromArgb(222,239,235):Color.FromArgb(237,242,244));
        using(var path=Round(new RectangleF(0,0,Width-1,Height-1),Height*.47f))
        using(var brush=new SolidBrush(fill)){
            g.FillPath(brush,path);
            if(Focused && ShowFocusCues)using(var pen=new Pen(Color.FromArgb(65,201,175),4))g.DrawPath(pen,path);
        }
        TextRenderer.DrawText(g,Text,Font,ClientRectangle,primary||dark?Color.White:Color.FromArgb(46,71,82),
            TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter|TextFormatFlags.NoPrefix|TextFormatFlags.SingleLine);
    }
}
sealed class PanelForm:Form {
    bool fa=System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName=="fa" || System.Globalization.CultureInfo.CurrentCulture.TwoLetterISOLanguageName=="fa";
    bool busy;
    readonly Label state=new Label(), detail=new Label(), note=new Label();
    readonly SurfaceButton go=new SurfaceButton{primary=true}, language=new SurfaceButton{dark=true}, startup=new SurfaceButton();
    readonly Color ink=Color.FromArgb(16,39,55), teal=Color.FromArgb(0,107,91);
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
    protected override void OnPaint(PaintEventArgs e){
        base.OnPaint(e);
        var g=e.Graphics;
        g.ScaleTransform(ClientSize.Width/476f,ClientSize.Height/510f);
        g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        using(var fill=new System.Drawing.Drawing2D.LinearGradientBrush(new Rectangle(0,0,476,126),ink,Color.FromArgb(12,65,68),10f))
            g.FillRectangle(fill,0,0,476,126);
        using(var wire=new Pen(Color.FromArgb(45,99,228,192),1.2f)){
            for(int i=0;i<8;i++)g.DrawBezier(wire,182,121+i*4,291,122-i*5,270,12+i*4,490,93+i*4);
        }
        using(var tile=SurfaceButton.Round(new RectangleF(28,27,48,48),26))
        using(var mint=new SolidBrush(Color.FromArgb(117,237,196)))g.FillPath(mint,tile);
        using(var p=new Pen(ink,4)){
            p.StartCap=p.EndCap=System.Drawing.Drawing2D.LineCap.Round;
            p.LineJoin=System.Drawing.Drawing2D.LineJoin.Round;
            g.DrawLines(p,new[]{new Point(38,45),new Point(45,60),new Point(52,46),new Point(59,60),new Point(66,41)});
        }
        using(var card=SurfaceButton.Round(new RectangleF(18,99,440,327),38)){
            g.FillPath(Brushes.White,card);
            using(var border=new Pen(Color.FromArgb(220,230,232)))g.DrawPath(border,card);
        }
        using(var line=new Pen(Color.FromArgb(225,234,236)))g.DrawLine(line,43,163,433,163);
    }
    public PanelForm(bool auto) {
        Text="WorkDirect"; Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        DoubleBuffered=true;
        AutoScaleDimensions=new SizeF(96,96); AutoScaleMode=AutoScaleMode.Dpi;
        ClientSize=new Size(476,510); FormBorderStyle=FormBorderStyle.FixedSingle;
        MaximizeBox=false;StartPosition=FormStartPosition.CenterScreen;BackColor=Color.FromArgb(242,246,247);
        var logo=new Label{Text="WorkDirect"};
        Add(logo,86,28,232,46,19,true);logo.ForeColor=Color.White;logo.Font=new Font("Segoe UI",18,FontStyle.Bold);
        Add(language,358,32,89,37,11);
        Add(section,39,112,397,43,11);section.ForeColor=teal;
        Add(state,39,173,397,48,19,true);
        Add(detail,39,221,397,72,11.5f); detail.ForeColor=Color.FromArgb(66,88,102);
        Add(go,40,303,396,51,13);
        Add(startup,40,364,396,43,11);
        Add(note,29,433,418,67,10);note.ForeColor=Color.FromArgb(70,91,104);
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
        language.Text=T("فارسی","English");
        section.Text=T("ChatGPT   /   Windows","تنظیمات اجرای چت‌جی‌پی‌تی");foreach(Label l in new[]{state,detail,note,section})l.RightToLeft=fa?RightToLeft.Yes:RightToLeft.No;
        state.Text=T("Checking ChatGPT…","در حال بررسی برنامه…");
        detail.Text=launch?T("If ChatGPT is open, finish your work and choose Quit. Waiting up to five minutes.","اگر برنامه باز است، کارتان را ذخیره کنید و Quit را بزنید. تا پنج دقیقه منتظر می‌مانیم."):"";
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
            startup.Text=old && cmd!=Launcher.Command?T("Direct shortcut already in Startup","میان‌بر قبلی در شروع ویندوز وجود دارد"):cmd==Launcher.Command?T("Disable launch at sign-in","لغو اجرا هنگام ورود به ویندوز"):cmd!=null?T("Another WorkDirect entry exists","ورودی دیگری از WorkDirect موجود است"):T("Launch at Windows sign-in","اجرا هنگام ورود به ویندوز");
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
