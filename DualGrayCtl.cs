using System;
using System.Linq;
using System.Runtime.InteropServices;
using System.Web.Script.Serialization;

// CLI for the running DualGray tray. No network, shell evaluation or file IPC.
class Controller {
 [DllImport("user32.dll",CharSet=CharSet.Unicode)]
 static extern IntPtr FindWindow(string cls,string title);
 [DllImport("user32.dll")]
 static extern IntPtr SendMessageTimeout(IntPtr window,uint msg,IntPtr op,IntPtr target,
                                        uint flags,uint ms,out IntPtr reply);
 static readonly string[] modes={"normal","soft","gray","invert","gray-soft","reading"};
 static readonly string[] errors={"incompatible_tray","bad_request","missing_or_ambiguous_display",
   "nvapi_unavailable","magnification_unavailable","apply_failed","rollback_failed","tray_error"};
 static IntPtr window;
 static int Call(int op,int target){
  IntPtr result;
  if(SendMessageTimeout(window,0x8051,(IntPtr)op,(IntPtr)target,2,4000,out result)==IntPtr.Zero)
   throw new Exception("timeout_check_status");
  return result.ToInt32();
 }
 static string Error(int code){
  return code<=0&&code>-errors.Length?errors[-code]:"invalid_response";
 }
 static int Print(object value,int exit){
  Console.WriteLine(new JavaScriptSerializer().Serialize(value));
  return exit;
 }
 static int Fail(string error,int exit){return Print(new{ok=false,error},exit);}
 static int Main(string[] args){
  try{return Run(args);}catch(Exception e){return Fail(e.Message=="timeout_check_status"?e.Message:"client_error",3);}
 }
 static int Run(string[] args){
  var a=args.Where(x=>x!="--json").ToArray();
  var usage="status | diagnose | set --display primary|secondary --mode "+String.Join("|",modes)+" | reset --display primary|secondary [--json]";
  if(a.Length==1&&(a[0]=="--help"||a[0]=="help"))return Print(new{ok=true,usage},0);
  bool read=a.Length==1&&(a[0]=="status"||a[0]=="diagnose");
  int target=-1,desired=-1;
  if(!read){
   bool reset=a.Length==3&&a[0]=="reset";
   if(!(reset||(a.Length==5&&a[0]=="set"&&a[3]=="--mode"))||a[1]!="--display")return Fail(usage,2);
   target=Array.IndexOf(new[]{"primary","secondary"},a[2]);
   desired=reset?0:Array.IndexOf(modes,a[4]);
   if(target<0||desired<0)return Fail(usage,2);
  }
  window=FindWindow(null,"DualGrayTray_7BF9");
  if(window==IntPtr.Zero)return Fail("tray_not_running",3);
  int info=Call(0,0);
  if((info&0xffff0000)!=0x110000)return Fail("incompatible_tray",3);
  if(!read){
   int result=Call(2+desired,target);
   if(result<=0)return Fail(Error(result),4);
   if((result&255)!=desired+1)return Fail("readback_mismatch",4);
  }
  bool? mag=a[0]=="diagnose"?(bool?)(Call(8,0)==1):null;
  var displays=new[]{"primary","secondary"}.Select((name,i)=>{
   int x=Call(1,i);
   return new{display=name,mode=x>0?modes[(x&255)-1]:null,
    vibrance=x>0?(int?)(x>>16):null,soft_edge=x>0?(int?)((x>>8)&255):null,
    error=x>0?null:Error(x)};
  }).ToArray();
  bool ok=read?displays.Any(d=>d.error==null)&&mag!=false:displays[target].mode==modes[desired];
  return Print(new{ok,version="1.1.0",display_count=info&255,hotkey_registered=(info&256)!=0,
    magnification_initialized=mag,displays},ok?0:4);
 }
}
