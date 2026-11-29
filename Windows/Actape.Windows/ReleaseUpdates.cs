using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;

namespace Actape.Windows;

internal sealed class ReleaseUpdates
{
    private readonly string repo;
    private readonly string title;
    private readonly Func<string, string> assetName;
    private readonly Func<bool> idle;
    private readonly Func<string, Task> install;
    private readonly DispatcherTimer timer;
    private bool busy;
    private string? notified;
    private static readonly HttpClient http = CreateClient();

    internal ReleaseUpdates(string repo, string title, Func<string,string> assetName, Func<bool> idle, Func<string,Task> install)
    {
        this.repo=repo; this.title=title; this.assetName=assetName; this.idle=idle; this.install=install;
        timer=new DispatcherTimer { Interval=TimeSpan.FromSeconds(10) };
        timer.Tick += async (_, _) => { timer.Interval=TimeSpan.FromHours(6); await CheckAsync(false); };
        timer.Start();
    }
    private static HttpClient CreateClient()
    {
        var client = new HttpClient { Timeout = TimeSpan.FromMinutes(3) };
        client.DefaultRequestHeaders.UserAgent.ParseAdd("RizetNgan-Updater/1.0");
        return client;
    }
    internal async Task CheckAsync(bool manual)
    {
        if (busy) return;
        busy=true;
        string? folder=null;
        bool accepted=false;
        try
        {
            var current=Assembly.GetEntryAssembly()?.GetName().Version ?? new Version(0,0,0);
            using var json=JsonDocument.Parse(await http.GetStringAsync("https://api.github.com/repos/"+repo+"/releases/latest"));
            var release=json.RootElement;
            var tag=release.GetProperty("tag_name").GetString() ?? "";
            if (release.GetProperty("draft").GetBoolean() || release.GetProperty("prerelease").GetBoolean() ||
                !Regex.IsMatch(tag, @"^v\d+\.\d+\.\d+$") || !Version.TryParse(tag[1..], out var version) ||
                version <= new Version(current.Major,current.Minor,Math.Max(current.Build,0)))
            { if(manual) System.Windows.MessageBox.Show("No newer stable release.",title); return; }
            string name=assetName(tag), prefix="https://github.com/"+repo+"/releases/download/"+tag+"/";
            var assets=release.GetProperty("assets").EnumerateArray().ToArray();
            if (!assets.Any(a=>a.GetProperty("name").GetString()==name && a.GetProperty("browser_download_url").GetString()==prefix+name) ||
                !assets.Any(a=>a.GetProperty("name").GetString()=="SHA256SUMS.txt" && a.GetProperty("browser_download_url").GetString()==prefix+"SHA256SUMS.txt"))
                throw new InvalidOperationException("Missing release assets.");
            if(!idle()){ if(manual) System.Windows.MessageBox.Show("Finish the current session before updating.",title); return; }
            if(!manual && notified==tag) return;
            notified=tag;
            if(System.Windows.MessageBox.Show("Version "+tag+" is available. Download and install it now? The application will close. Your settings are kept.",title,MessageBoxButton.YesNo,MessageBoxImage.Information)!=MessageBoxResult.Yes) return;
            accepted=true;
            folder=Path.Combine(Path.GetTempPath(),"RizetNganUpdate-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(folder);
            var lines=(await http.GetStringAsync(prefix+"SHA256SUMS.txt")).Split('\n');
            var entries=lines.Select(l=>Regex.Match(l.Trim(),@"^([a-fA-F0-9]{64})\s+\*?(.+)$")).Where(m=>m.Success && m.Groups[2].Value==name).ToArray();
            if(entries.Length!=1) throw new InvalidOperationException("Missing or ambiguous checksum.");
            var file=Path.Combine(folder,name);
            using(var response=await http.GetAsync(prefix+name,HttpCompletionOption.ResponseHeadersRead))
            {response.EnsureSuccessStatusCode();using var output=File.Create(file);await response.Content.CopyToAsync(output);}
            using(var input=File.OpenRead(file))
            {var actual=Convert.ToHexString(await SHA256.HashDataAsync(input)); if(!actual.Equals(entries[0].Groups[1].Value,StringComparison.OrdinalIgnoreCase)) throw new InvalidOperationException("Package checksum mismatch.");}
            if(!idle()) throw new InvalidOperationException("A new session started. Finish it and check again.");
            await install(file);
            folder=null; // Ownership transferred to the separate installer.
        }
        catch(Exception ex){if(manual||accepted) System.Windows.MessageBox.Show("Update failed: "+ex.Message,title,MessageBoxButton.OK,MessageBoxImage.Warning);}
        finally{if(folder!=null)try{Directory.Delete(folder,true);}catch{} busy=false;}
    }
}
