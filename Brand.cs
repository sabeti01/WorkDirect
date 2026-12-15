using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
class Brand {
  static void Main(){
    using(var b=new Bitmap(64,64))
    using(var g=Graphics.FromImage(b)){
      g.SmoothingMode=SmoothingMode.AntiAlias;
      using(var bg=new SolidBrush(Color.FromArgb(29,56,100)))g.FillEllipse(bg,1,1,62,62);
      using(var p=new Pen(Color.White,5)){
        p.StartCap=p.EndCap=LineCap.Round;p.LineJoin=LineJoin.Round;
        g.DrawLines(p,new[]{new Point(13,23),new Point(22,44),new Point(32,25),new Point(41,44),new Point(51,19)});
      }
      using(var icon=Icon.FromHandle(b.GetHicon()))
      using(var f=File.Create("bin/WorkDirect.ico"))icon.Save(f);
    }
  }
}
