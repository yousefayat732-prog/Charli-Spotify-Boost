using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
internal static class GameWatch {
 static string[] names={"RocketLeague","VALORANT-Win64-Shipping"};
 static string helper=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"CharliSpotifyBoost.exe");
 static bool active, owns, stopRequested;
 static int misses;
 static bool Running(){foreach(string n in names){var ps=Process.GetProcessesByName(n);try{if(ps.Length>0)return true;}finally{foreach(var p in ps)p.Dispose();}}return false;}
 static bool Run(string mode){using(var p=Process.Start(new ProcessStartInfo(helper,mode){UseShellExecute=false,CreateNoWindow=true})){if(!p.WaitForExit(5000))return false;return p.ExitCode==0;}}
 static string state=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"CharliSpotifyBoost","window.state");
 static void Restore(){if(owns){if(Run("original"))owns=false;}}
 static void Tick(){if(stopRequested)return;bool game=Running();if(game){misses=0;if(!active){active=true;if(!File.Exists(state)&&Run("gaming")&&File.Exists(state))owns=true;}}else if(active&&++misses>=2){Restore();active=false;}else if(!active&&owns){Restore();}}
 [STAThread] static void Main(string[] args){
 if(args.Length==1&&args[0]=="--check"){Environment.ExitCode=Running()?0:2;return;}
 using(var mutex=new Mutex(false,@"Local\CharliSpotifyBoostGameWatch")){
 if(!mutex.WaitOne(0))return;
 try{
 if(!File.Exists(helper)){MessageBox.Show("CharliSpotifyBoost.exe fehlt.");return;}
 Application.EnableVisualStyles();
 using(var tray=new NotifyIcon(){Icon=SystemIcons.Application,Visible=true,Text="Charli Boost — Gaming-Erkennung"})
 using(var menu=new ContextMenuStrip())
 using(var timer=new System.Windows.Forms.Timer(){Interval=5000}){
 var status=new ToolStripMenuItem("Gaming-Erkennung aktiv"){Enabled=false}; menu.Items.Add(status);
 menu.Items.Add("Spotify wiederherstellen",null,(s,e)=>{try{Restore();}catch(Exception ex){MessageBox.Show(ex.Message);}});
 menu.Items.Add("Beenden",null,(s,e)=>{stopRequested=true;timer.Stop();Application.ExitThread();});tray.ContextMenuStrip=menu;
 timer.Tick+=(s,e)=>{try{Tick();status.Text=active?"Spiel erkannt":"Warte auf Spiel";}catch(Exception ex){timer.Stop();status.Text="Fehler — beendet";tray.ShowBalloonTip(3000,"Charli Boost",ex.Message,ToolTipIcon.Error);}};
 Application.ApplicationExit+=(s,e)=>{try{Restore();}catch{}};
 try{Tick();timer.Start();Application.Run();}finally{timer.Stop();try{Restore();}catch{}tray.Visible=false;}
 }
 }finally{mutex.ReleaseMutex();}
 }}
}