using System;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Reflection;

namespace Actape.Windows;

internal static class WindowsUpdateInstaller
{
    internal static void Start(string zip)
    {
        var root=Path.GetDirectoryName(zip)!;
        var stage=Path.Combine(root,"stage");
        ZipFile.ExtractToDirectory(zip,stage);
        var candidates=Directory.GetFiles(stage,"Actape.exe",SearchOption.AllDirectories);
        if(candidates.Length!=1)throw new InvalidOperationException("Expected one Actape.exe.");
        var target=Environment.ProcessPath ?? throw new InvalidOperationException("Cannot locate current executable.");
        if(!Path.GetFileName(target).Equals("Actape.exe",StringComparison.OrdinalIgnoreCase))throw new InvalidOperationException("Unsupported installation path.");
        var helper=Path.Combine(root,"apply.ps1");
        File.WriteAllText(helper, """
param([int]$Parent,[string]$Source,[string]$Target)
$ErrorActionPreference='Stop'
$backup=$Target+'.backup'
try{
 Wait-Process -Id $Parent -Timeout 45 -ErrorAction SilentlyContinue
 if(Get-Process -Id $Parent -ErrorAction SilentlyContinue){throw 'Actape is still running.'}
 Copy-Item -LiteralPath $Target -Destination $backup -Force
 try{
  Copy-Item -LiteralPath $Source -Destination $Target -Force
  $p=Start-Process -FilePath $Target -PassThru
  Start-Sleep -Seconds 3
  if($p.HasExited){throw 'New Actape process exited during startup.'}
 }catch{
  Copy-Item -LiteralPath $backup -Destination $Target -Force
  Start-Process -FilePath $Target
  throw
 }
}catch{
 Add-Type -AssemblyName System.Windows.Forms
 [void][System.Windows.Forms.MessageBox]::Show($_.Exception.Message,'Actape update failed')
}
""");
        var ps=new ProcessStartInfo("powershell.exe"){UseShellExecute=false,CreateNoWindow=true};
        foreach(var arg in new[]{"-NoProfile","-File",helper,"-Parent",Environment.ProcessId.ToString(),"-Source",candidates[0],"-Target",target})ps.ArgumentList.Add(arg);
        if(Process.Start(ps) is null)throw new InvalidOperationException("Unable to start upgrade helper.");
    }
}
