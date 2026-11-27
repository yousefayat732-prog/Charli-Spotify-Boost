using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;

internal static class CharliBoost {
    [DllImport("user32.dll")] static extern bool IsIconic(IntPtr h);
    [DllImport("user32.dll")] static extern bool IsZoomed(IntPtr h);
    [DllImport("user32.dll")] static extern bool IsWindow(IntPtr h);
    [DllImport("user32.dll")] static extern bool ShowWindowAsync(IntPtr h, int command);
    static readonly string State = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "CharliSpotifyBoost", "window.state");
    static Process Window() { return Process.GetProcessesByName("Spotify").FirstOrDefault(p => p.MainWindowHandle != IntPtr.Zero); }
    static bool WaitState(IntPtr h, bool minimized) {
        for(int i=0;i<20;i++) { if(!IsWindow(h)) return false; if(IsIconic(h)==minimized) return true; Thread.Sleep(50); }
        return false;
    }
    static int Minimize() {
        var p=Window(); if(p==null) { Console.WriteLine("Spotify window not found."); return 2; }
        var h=p.MainWindowHandle;
        if(IsIconic(h)) { Console.WriteLine("Already minimized; no changes."); return 0; }
        Directory.CreateDirectory(Path.GetDirectoryName(State));
        File.WriteAllLines(State,new[]{p.Id.ToString(),p.StartTime.ToUniversalTime().Ticks.ToString(),h.ToInt64().ToString(),IsZoomed(h)?"1":"0"});
        ShowWindowAsync(h,7);
        if(!WaitState(h,true)) { File.Delete(State); Console.WriteLine("Minimization not confirmed."); return 3; }
        Console.WriteLine("Spotify minimized. No helper remains active."); return 0;
    }
    static int Restore() {
        if(!File.Exists(State)) { Console.WriteLine("No window change owned by Charli Boost."); return 0; }
        var s=File.ReadAllLines(State); var p=Window();
        if(s.Length!=4 || p==null || p.Id.ToString()!=s[0] || p.StartTime.ToUniversalTime().Ticks.ToString()!=s[1] || p.MainWindowHandle.ToInt64().ToString()!=s[2]) {
            File.Delete(State); Console.WriteLine("Old window state discarded; no other windows changed."); return 0;
        }
        var h=p.MainWindowHandle;
        if(IsIconic(h)) { ShowWindowAsync(h,9); if(!WaitState(h,false)) { Console.WriteLine("Restore failed. State retained."); return 3; } if(s[3]=="1") ShowWindowAsync(h,3); }
        File.Delete(State); Console.WriteLine("Original window state restored."); return 0;
    }
    static int Benchmark() {
        var before=Process.GetProcessesByName("Spotify").ToDictionary(p=>p.Id,p=>p.TotalProcessorTime.TotalSeconds);
        var watch=Stopwatch.StartNew(); Thread.Sleep(10000);
        var after=Process.GetProcessesByName("Spotify"); watch.Stop();
        if(after.Length==0 || after.Any(p=>!before.ContainsKey(p.Id)) || after.Length!=before.Count) { Console.WriteLine("Spotify process set changed; repeat measurement."); return 3; }
        double cpu=100*after.Sum(p=>p.TotalProcessorTime.TotalSeconds-before[p.Id])/watch.Elapsed.TotalSeconds/Environment.ProcessorCount;
        Console.WriteLine("CPU: {0:F3}% | private: {1:F1} MiB | working set sum: {2:F1} MiB | processes: {3}",cpu,after.Sum(p=>p.PrivateMemorySize64)/1048576.0,after.Sum(p=>p.WorkingSet64)/1048576.0,after.Length);
        return 0;
    }
    static int Main(string[] args) {
        try {
            string mode=args.Length==0?"menu":args[0].ToLowerInvariant();
            if(mode=="menu") {
                Console.WriteLine("CHARLI SPOTIFY BOOST 1.0 - LIGHTCORE\n1 Original / Restore\n2 Smart Balanced (unchanged)\n3 Gaming (minimize)\n4 Ultra Eco (minimize)\n5 Benchmark (10 s)\n6 Game check (once)\n0 Exit");
                string choice=Console.ReadLine();
                mode=choice=="1"?"original":choice=="2"?"balanced":choice=="3"?"gaming":choice=="4"?"eco":choice=="5"?"benchmark":choice=="6"?"game-check":"exit";
            }
            using(var guard=new Mutex(false,@"Local\CharliSpotifyBoost")) {
                if(!guard.WaitOne(0)) { Console.WriteLine("Another operation is running."); return 4; }
                try {
                    int result;
                    switch(mode) {
                        case "original": case "balanced": result=Restore(); break;
                        case "gaming": case "eco": result=Minimize(); break;
                        case "benchmark": result=Benchmark(); break;
                        case "game-check": result=(Process.GetProcessesByName("RocketLeague").Length>0 || Process.GetProcessesByName("VALORANT-Win64-Shipping").Length>0)?Minimize():Restore(); break;
                        case "exit": result=0; break;
                        default: Console.WriteLine("Unknown mode."); result=1; break;
                    }
                    if(args.Length==0) { Console.WriteLine("Press Enter to close."); Console.ReadLine(); }
                    return result;
                } finally { guard.ReleaseMutex(); }
            }
        } catch(Exception e) { Console.Error.WriteLine(e.Message); return 1; }
    }
}