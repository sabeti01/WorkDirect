using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Threading;
using Microsoft.Win32;

class Integration {
    static void Require(bool ok,string name){
        if(!ok)throw new Exception(name);
        Console.WriteLine("PASS "+name);
    }
    static int Main(string[] args){
        if(Launcher.HasFlag(Environment.CommandLine)){
            File.WriteAllText("result.txt",Environment.GetEnvironmentVariable("NO_PROXY"));
            return 0;
        }
        var dir=Path.Combine(Path.GetTempPath(),"WorkDirect test "+Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        string child=Path.Combine(dir,"Fixture.exe");
        string result=Path.Combine(dir,"result.txt");
        try{
            File.Copy(Application.ExecutablePath,child);
            Environment.SetEnvironmentVariable("NO_PROXY","example.invalid");
            var plan=Launcher.Plan(child);
            using(var p=Process.Start(plan)){
                Require(p.WaitForExit(10000) && p.ExitCode==0,"child process with spaces in path");
            }
            var value=File.ReadAllText(result);
            Require(value.StartsWith("example.invalid,") && value.EndsWith(".openai.com"),"preserve exclusions and append domains");
            Require(Environment.GetEnvironmentVariable("NO_PROXY")=="example.invalid","parent environment unchanged");
            Require(!Launcher.HasFlag("app --no-proxy-server=false"),"reject false positives");
            Require(Launcher.Command=="\""+Application.ExecutablePath+"\" --startup","quoted sign-in command");
            Require(Launcher.Check(null)==Launcher.Mode.Missing,"missing installation");
            return 0;
        }finally{
            if(File.Exists(result))File.Delete(result);
            if(File.Exists(child))File.Delete(child);
            Directory.Delete(dir,false);
        }
    }
}
