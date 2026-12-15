using System;
using System.Windows.Forms;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Threading;
class Gray : NativeWindow {
 [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
 [DllImport("nvapi64.dll",CallingConvention=CallingConvention.Cdecl)] static extern IntPtr nvapi_QueryInterface(uint id);
 [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate int Init();
 [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate int Lookup(string s,out IntPtr h);
 [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate int Dvc(IntPtr h,uint id,[In,Out] int[] data);
 [DllImport("user32.dll")] static extern bool RegisterHotKey(IntPtr w,int id,uint mods,uint key);
 [DllImport("user32.dll")] static extern bool UnregisterHotKey(IntPtr w,int id);
 [DllImport("user32.dll")] static extern bool SetProcessDpiAwarenessContext(IntPtr mode);
 [DllImport("user32.dll")] static extern bool DestroyIcon(IntPtr h);
 [DllImport("user32.dll",CharSet=CharSet.Unicode)] static extern IntPtr FindWindow(string c,string t);
 [DllImport("user32.dll")] static extern bool PostMessage(IntPtr h,int msg,IntPtr a,IntPtr b);
 const string title="DualGrayTray_7BF9";
 static T Api<T>(uint id) where T:class {return (T)(object)Marshal.GetDelegateForFunctionPointer(nvapi_QueryInterface(id),typeof(T));}
 static void Check(int n){if(n!=0)throw new Exception("NVIDIA 驱动返回错误 "+n);}
 class Display {
  IntPtr h; int[] a=new int[5]; string path;
  public Display(Screen s){
   Check(Api<Lookup>(0x35c29134)(s.DeviceName,out h));
   a[0]=65556; Check(Api<Dvc>(0xe45002d)(h,0,a));
   if(a[2]!=0 || a[3]!=100)throw new Exception("不支持此屏幕的色彩范围");
   path=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,Path.GetFileName(s.DeviceName)+".txt");
  }
  public int Level {get{return a[1];}}
  public bool IsGray { get{return a[1]==0;} }
  public void Set(bool gray){
   if(gray==IsGray)return;
   int n=a[4];
   if(gray)File.WriteAllText(path,a[1].ToString());
   else if(File.Exists(path)) n=int.Parse(File.ReadAllText(path));
   a[1]=gray?0:Math.Max(1,Math.Min(100,n));
   Check(Api<Dvc>(0x4a82c2b1)(h,0,a));
   int target=a[1]; Check(Api<Dvc>(0xe45002d)(h,0,a));
   if(a[1]!=target)throw new Exception("显卡未应用设置");
  }
 }
 [DllImport("Magnification.dll")] static extern bool MagInitialize();
 [DllImport("Magnification.dll")] static extern bool MagUninitialize();
 [DllImport("Magnification.dll")] static extern bool MagSetWindowSource(IntPtr w,Rect r);
 [DllImport("Magnification.dll")] static extern bool MagSetColorEffect(IntPtr w,float[] effect);
 [DllImport("user32.dll",CharSet=CharSet.Unicode)] static extern IntPtr CreateWindowEx(int ex,string cls,string name,int style,int x,int y,int width,int height,IntPtr parent,IntPtr menu,IntPtr instance,IntPtr param);
 [DllImport("user32.dll")] static extern bool SetLayeredWindowAttributes(IntPtr w,uint key,byte alpha,uint flags);
 [DllImport("user32.dll")] static extern bool SetWindowPos(IntPtr w,IntPtr after,int x,int y,int width,int height,uint flags);
 [StructLayout(LayoutKind.Sequential)] struct Rect {public int l,t,r,b;}
 class Filter : NativeWindow, IDisposable {
  System.Windows.Forms.Timer refresh=new System.Windows.Forms.Timer{Interval=32}; 
  IntPtr m;
  public bool Inverted,Soft;
  public void Update(bool inverted,bool soft,int depth){
   float edge=soft?depth/255f:0;
   float scale=(inverted?-1:1)*(1-2*edge), offset=inverted?1-edge:edge;
   float[] matrix={scale,0,0,0,0, 0,scale,0,0,0, 0,0,scale,0,0, 0,0,0,1,0, offset,offset,offset,0,1};
   if(!MagSetColorEffect(m,matrix))throw new Exception("无法更新屏幕滤镜");
   Inverted=inverted; Soft=soft;
  }
  public void Open(Screen s,bool inverted,bool soft,int depth){
   Rectangle r=s.Bounds; r.Height+=2;
   CreateHandle(new CreateParams{Caption="DualGray.Invert."+s.DeviceName,Style=unchecked((int)0x80000000),ExStyle=0x080800a8,X=r.X,Y=r.Y,Width=r.Width,Height=r.Height});
   m=CreateWindowEx(0,"Magnifier",null,0x50000000,0,0,r.Width,r.Height,Handle,IntPtr.Zero,IntPtr.Zero,IntPtr.Zero);
   Update(inverted,soft,depth);
   if(m==IntPtr.Zero||!SetLayeredWindowAttributes(Handle,0,255,2)||
     !MagSetWindowSource(m,new Rect{l=r.Left,t=r.Top,r=r.Right,b=r.Bottom})||
     !SetWindowPos(Handle,(IntPtr)(-1),r.X,r.Y,r.Width,r.Height,0x50))
    throw new Exception("无法启用此屏幕的滤镜");
   SetWindowPos(m,IntPtr.Zero,0,0,r.Width,r.Height,0x14);
   IntPtr hud=IntPtr.Zero;
   refresh.Tick+=(o,e)=>{
    if(s.Primary){
     IntPtr dt=FindWindow("CEF-OSC-WIDGET","NVIDIA GeForce Overlay DT");
     if(dt!=IntPtr.Zero&&IsWindowVisible(dt)&&(GetWindowLong(dt,-20)&8)!=0){
      if(hud!=dt){hud=dt;MagSetWindowFilterList(m,0,1,new[]{hud});SetWindowPos(Handle,hud,0,0,0,0,0x13);}
     }else hud=IntPtr.Zero;
    }
    MagSetWindowSource(m,new Rect{l=r.Left,t=r.Top,r=r.Right,b=r.Bottom});};
   refresh.Start();
  }
  public void Dispose(){refresh.Dispose();if(Handle!=IntPtr.Zero)DestroyHandle();}
 }
 [DllImport("user32.dll")] static extern bool IsWindowVisible(IntPtr w);
 [DllImport("user32.dll")] static extern int GetWindowLong(IntPtr w,int i);
 [DllImport("Magnification.dll")] static extern bool MagSetWindowFilterList(IntPtr w,int mode,int count,IntPtr[] handles);
 bool magReady;
 Dictionary<string,Filter> layers=new Dictionary<string,Filter>();
 void Clear(string name){
  Filter n;
  if(layers.TryGetValue(name,out n)){n.Dispose();layers.Remove(name);}
 }
 void ClearAll(){foreach(var key in layers.Keys.ToArray())Clear(key);}
 int depth=40;
 void SetFilter(Screen s,bool inv,bool soft){
  if(!inv&&!soft){Clear(s.DeviceName);return;}
  Filter n;
  if(layers.TryGetValue(s.DeviceName,out n)){n.Update(inv,soft,depth);return;}
  if(!magReady)magReady=MagInitialize();
  if(!magReady)throw new Exception("无法初始化系统滤镜组件");
  n=new Filter();
  try{n.Open(s,inv,soft,depth);layers.Add(s.DeviceName,n);}catch{n.Dispose();throw;}
 }
 void Strength(int value){
  try{
   foreach(var f in layers.Values.Where(f=>f.Soft))f.Update(f.Inverted,true,value);
   depth=value;File.WriteAllText("strength.txt",value.ToString());
  }catch(Exception e){tray.ShowBalloonTip(3000,"双屏黑白",e.Message,ToolTipIcon.Warning);}
 }
 NotifyIcon tray=new NotifyIcon();
 ContextMenuStrip menu=new ContextMenuStrip();
 void Apply(int id){
  if(id==0||id==3)ClearAll();
  foreach(Screen s in Screen.AllScreens){
   if(((id==1||id==4||id==6)&&!s.Primary)||((id==2||id==5||id==7)&&s.Primary))continue;
   try{
    Filter f;layers.TryGetValue(s.DeviceName,out f);
    bool soft=f!=null&&f.Soft, inv=f!=null&&f.Inverted;
    if(id>=6){SetFilter(s,inv,!soft);continue;}
    var d=new Display(s);
    if(id>=4){
     if(!inv&&!d.IsGray){tray.ShowBalloonTip(2500,"双屏黑白","请先开启黑白模式",ToolTipIcon.Info);continue;}
     SetFilter(s,!inv,soft);
    }else{
     if(inv)SetFilter(s,false,soft);
     d.Set(id==3||(id!=0&&!d.IsGray));
    }
   }
   catch(Exception e){tray.ShowBalloonTip(4000,"双屏黑白",e.Message,ToolTipIcon.Warning);}
  }
 }
 static Form panel;
 bool registered;
 [DllImport("user32.dll")] static extern bool SetForegroundWindow(IntPtr h);
 [DllImport("user32.dll")] static extern uint GetDpiForWindow(IntPtr h);
 [DllImport("shcore.dll")] static extern int GetDpiForMonitor(IntPtr m,int type,out uint x,out uint y);
 [DllImport("user32.dll")] static extern IntPtr MonitorFromPoint(Point p,int flags);
 void Show(){
  if(panel!=null&&!panel.IsDisposed){panel.Close();return;}
  var p=Cursor.Position;
  var a=Screen.FromPoint(p).WorkingArea;
  uint dx,dy;GetDpiForMonitor(MonitorFromPoint(p,2),0,out dx,out dy);
  float scale=dx>0?dx/96f:1;
  Func<int,int> px=v=>(int)Math.Round(v*scale);
  var f=new Form{Text="双屏滤镜",FormBorderStyle=FormBorderStyle.None,ShowInTaskbar=false,TopMost=true,
    KeyPreview=true,AutoScaleMode=AutoScaleMode.None,StartPosition=FormStartPosition.Manual,
    BackColor=Color.FromArgb(30,33,38),ClientSize=new Size(px(438),px(324))};
  panel=f;
  f.Location=new Point(Math.Max(a.Left,Math.Min(a.Right-f.Width,p.X-f.Width/2)),Math.Max(a.Top,Math.Min(a.Bottom-f.Height,p.Y-px(118))));
  var white=Color.FromArgb(239,242,246);var muted=Color.FromArgb(177,185,198);
  var idle=Color.FromArgb(52,57,66);var on=Color.FromArgb(162,226,206);
  Func<int,int,int,int,Rectangle> rect=(x,y,w,h)=>new Rectangle(px(x),px(y),px(w),px(h));
  Func<int,Font> font=n=>new Font("Microsoft YaHei UI",px(n),FontStyle.Regular,GraphicsUnit.Pixel);
  Action<string,int,int,int,int> label=(t,x,y,w,n)=>{
   var l=new Label{Text=t,Bounds=rect(x,y,w,32),ForeColor=n>=16?white:muted,Font=font(n),TextAlign=ContentAlignment.MiddleLeft};
   f.Controls.Add(l);
  };
  Func<string,int,int,int,int,Button> button=(t,x,y,w,h)=>{
   var b=new Button{Text=t,Bounds=rect(x,y,w,h),Font=font(14),FlatStyle=FlatStyle.Flat,BackColor=idle,ForeColor=white,Cursor=Cursors.Hand,UseVisualStyleBackColor=false};
   b.FlatAppearance.BorderSize=0;f.Controls.Add(b);return b;
  };
  label("双屏滤镜",22,14,115,20);
  label("Ctrl + Alt + 1",274,15,105,13);
  button("×",385,14,32,32).Click+=(o,e)=>f.Close();
  var buttons=new Dictionary<int,Button>();
  var names=new[]{"黑白","反色","柔和"};
  var strengths=new[]{"轻柔","适中","更柔和"};
  int[] values={24,40,56};
  Action<Button,bool,string> paint=(b,active,text)=>{
   b.BackColor=active?on:idle;b.ForeColor=active?Color.FromArgb(17,43,38):white;
   b.Text=(active?"✓  ":"")+text;
  };
  Action sync=()=>{
   for(int row=0;row<2;row++){
    var screen=Screen.AllScreens.FirstOrDefault(s=>s.Primary==(row==0));
    Filter layer=null;bool gray=false;
    if(screen!=null){
     layers.TryGetValue(screen.DeviceName,out layer);
     try{gray=new Display(screen).IsGray;}catch{screen=null;}
    }
    for(int col=0;col<3;col++){
     var b=buttons[new[]{1,4,6}[col]+row];
     var active=col==0?gray:layer!=null&&(col==1?layer.Inverted:layer.Soft);
     b.Enabled=screen!=null&&(col!=1||gray||active);
     paint(b,active,names[col]);
    }
   }
   for(int i=0;i<3;i++)paint(buttons[values[i]],depth==values[i],strengths[i]);
   SetWindowPos(f.Handle,(IntPtr)(-1),0,0,0,0,0x13);
  };
  for(int row=0;row<3;row++){
   int y=65+row*52;
   label(new[]{"主屏","副屏","柔和强度"}[row],22,y+3,80,row==2?14:16);
   for(int col=0;col<3;col++){
    int id=row==2?values[col]:new[]{1,4,6}[col]+row;
    var b=button("",103+107*col,y,99,39);buttons[id]=b;
    b.Click+=(o,e)=>{if(id>=24)Strength(id);else Apply(id);sync();};
   }
  }
  label("反色需先开启黑白，柔和强度两屏共用。",22,213,400,13);
  button("两屏黑白",22,260,191,42).Click+=(o,e)=>{Apply(3);sync();};
  button("全部还原",225,260,191,42).Click+=(o,e)=>{Apply(0);sync();};
  f.Paint+=(o,e)=>{e.Graphics.DrawRectangle(Pens.DimGray,0,0,f.Width-1,f.Height-1);};
  f.KeyDown+=(o,e)=>{if(e.KeyCode==Keys.Escape)f.Close();};
  f.FormClosed+=(o,e)=>{panel=null;};
  f.Deactivate+=(o,e)=>{if(f.Visible)f.BeginInvoke((Action)(()=>{if(!f.IsDisposed&&!f.ContainsFocus)f.Close();}));};
  f.Show();sync();SetForegroundWindow(f.Handle);f.Activate();
 }
 Gray(){
  int saved;
  if(File.Exists("strength.txt")&&int.TryParse(File.ReadAllText("strength.txt"),out saved)&&new[]{24,40,56}.Contains(saved))depth=saved;
  Check(Api<Init>(0x150e828)());
  CreateHandle(new CreateParams{Caption=title});
  registered=RegisterHotKey(Handle,101,0x4003,49);
  using(var b=new Bitmap(32,32))using(var g=Graphics.FromImage(b)){
   g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
   g.FillEllipse(Brushes.White,1,1,30,30);g.FillPie(Brushes.Black,3,3,26,26,90,180);
   g.DrawEllipse(Pens.DimGray,1,1,29,29);
   IntPtr h=b.GetHicon();tray.Icon=(Icon)Icon.FromHandle(h).Clone();DestroyIcon(h);
  }
  tray.Text=registered?"双屏滤镜   Ctrl + Alt + 1":"双屏滤镜   快捷键被占用";
  menu.Items.Add("打开滤镜面板",null,(o,e)=>Show());
  menu.Items.Add("恢复彩色并退出",null,(o,e)=>Application.ExitThread());
  tray.ContextMenuStrip=menu;
  tray.MouseClick+=(o,e)=>{if(e.Button==MouseButtons.Left)Show();};tray.Visible=true;
  Application.ThreadExit+=(o,e)=>{Apply(0);if(magReady)MagUninitialize();tray.Dispose();UnregisterHotKey(Handle,101);DestroyHandle();};
  File.WriteAllText("hotkeys.log","Ctrl+Alt+1="+registered);
  if(Environment.GetCommandLineArgs().Contains("--resume-soft-invert")){
   foreach(var s in Screen.AllScreens)if(new Display(s).IsGray)SetFilter(s,true,true);
  }
 }
 // Same-session RPC. Only integer commands and replies cross the window boundary.
 // 0: readiness, 1: read mode, 2..7: set mode, 8: initialize magnification.
 // Targets: 0 primary, 1 unique secondary. Error codes are negative.
 int Request(int op,int target){
  if(op==0)return 0x110000|(registered?256:0)|Math.Min(Screen.AllScreens.Length,255);
  if(op==8){
   if(!magReady)magReady=MagInitialize();
   return magReady?1:-4;
  }
  if(op<1||op>7||target<0||target>1)return -1;
  var screens=Screen.AllScreens.Where(x=>x.Primary==(target==0)).ToArray();
  if(screens.Length!=1)return -2;
  var s=screens[0];
  Display d;
  try{d=new Display(s);}catch{return -3;}
  Filter layer;
  layers.TryGetValue(s.DeviceName,out layer);
  bool inv=layer!=null&&layer.Inverted, soft=layer!=null&&layer.Soft;
  int mode=inv?(soft?5:3):(d.IsGray?(soft?4:2):(soft?1:0));
  if(op==1)return 1+mode+(depth<<8)+(d.Level<<16);
  int desired=op-2;
  if(mode!=desired){
   bool wasGray=d.IsGray;
   try{
    d.Set(desired>=2);
    SetFilter(s,desired==3||desired==5,desired==1||desired>=4);
   }catch{
    try{new Display(s).Set(wasGray);SetFilter(s,inv,soft);}catch{return -6;}
    return -5;
   }
   if(panel!=null&&!panel.IsDisposed)panel.Close();
  }
  return Request(1,target);
 }

 protected override void WndProc(ref Message m){
  if(m.Msg==0x8051){
   try{m.Result=(IntPtr)Request(m.WParam.ToInt32(),m.LParam.ToInt32());}catch{m.Result=(IntPtr)(-7);}
   return;
  }
  if(m.Msg==0x312&&m.WParam.ToInt32()==101)Show();
  else if(m.Msg==0x7e){ClearAll();base.WndProc(ref m);}
  else if(m.Msg==0x8050)Show();
  else if(m.Msg==0x11){Apply(0);m.Result=(IntPtr)1;}
  else base.WndProc(ref m);
 }
 [STAThread]static void Main(){
  bool first;
  using(var mutex=new Mutex(true,title,out first)){
   if(!first){PostMessage(FindWindow(null,title),0x8050,IntPtr.Zero,IntPtr.Zero);return;}
   Directory.SetCurrentDirectory(AppDomain.CurrentDomain.BaseDirectory);
   SetProcessDpiAwarenessContext((IntPtr)(-4));Application.EnableVisualStyles();
   try{var app=new Gray();Application.Run();GC.KeepAlive(app);}
   catch(Exception e){MessageBox.Show(e.Message,"双屏黑白");}
  }
 }
}
