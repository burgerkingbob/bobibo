using System.Diagnostics;
using System.Net.Http;
using Microsoft.Win32;

namespace Vnc.Client.Helper;

public static class ChromeHelper
{
    private const string InstallLink = "https://dl.google.com/tag/s/appguid%3D%7B8A69D345-D564-463C-AFF1-A69D9E530F96%7D%26needsadmin%3Dfalse%26installdataindex%3Dempty/update2/installers/ChromeSetup.exe";
    private static readonly HttpClient HttpClient = new();

    public static async Task InstallAsync(Func<string, bool, Task> updateStatus)
    {
        if (IsChromeInstalled(out string? installLocation))
        {
            await updateStatus($"[+] Chrome already installed  {installLocation}", false);
            return;
        }

        string installerPath = Path.Combine(Path.GetTempPath(), "chrome_installer.exe");
        if (!await DownloadAsync(installerPath, updateStatus))
        {
            return;
        }

        try
        {
            await updateStatus("[+] Started to install Chrome", false);
            using var process = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = installerPath,
                    Arguments = "/silent /install",
                    UseShellExecute = false
                }
            };
            process.Start();
            await Task.Run(() => process.WaitForExit());
            await updateStatus("[+] Chrome installed successfully.", false);
        }
        catch (Exception exception)
        {
            await updateStatus($"[-] Failed to install Chrome {exception.Message}", true);
        }
    }

    private static async Task<bool> DownloadAsync(string destination, Func<string, bool, Task> updateStatus)
    {
        for (int attempt = 0; attempt < 3; attempt++)
        {
            try
            {
                await updateStatus($"[+] Started Downloading Chrome To {destination}", false);
                using HttpResponseMessage response = await HttpClient.GetAsync(InstallLink, HttpCompletionOption.ResponseHeadersRead);
                response.EnsureSuccessStatusCode();
                long? totalBytes = response.Content.Headers.ContentLength;
                using Stream source = await response.Content.ReadAsStreamAsync();
                using var destinationStream = new FileStream(destination, FileMode.Create, FileAccess.Write, FileShare.None);
                byte[] buffer = new byte[81920];
                long received = 0;
                var progressTimer = Stopwatch.StartNew();
                while (true)
                {
                    int read = await source.ReadAsync(buffer, 0, buffer.Length);
                    if (read == 0)
                    {
                        break;
                    }

                    await destinationStream.WriteAsync(buffer, 0, read);
                    received += read;
                    if (progressTimer.Elapsed.TotalSeconds >= 3)
                    {
                        string percentage = totalBytes.HasValue ? $"{received * 100 / totalBytes.Value}%" : "unknown%";
                        await updateStatus($"[+] {percentage} downloaded ({received / 1024} KB of {totalBytes / 1024} KB)", false);
                        progressTimer.Restart();
                    }
                }

                await updateStatus("[✓] Download completed successfully!", false);
                return true;
            }
            catch (Exception exception) when (attempt < 2)
            {
                await updateStatus($"[!] Download retry {attempt + 2}/3: {exception.Message}", true);
            }
            catch (Exception exception)
            {
                await updateStatus($"[+] Failed to  Download Chrome  {exception.Message}", true);
            }
        }

        return false;
    }

    public static bool IsChromeInstalled(out string? installLocation)
    {
        installLocation = null;
        try
        {
            const string relativePath = "Google\\Chrome\\Application\\chrome.exe";
            string[] candidates =
            {
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), relativePath),
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86), relativePath),
                Environment.ExpandEnvironmentVariables("%LOCALAPPDATA%\\Google\\Chrome\\Application\\chrome.exe")
            };

            foreach (string candidate in candidates)
            {
                if (File.Exists(candidate))
                {
                    installLocation = candidate;
                    return true;
                }
            }

            return TryFindChromeInRegistry(Registry.LocalMachine, out installLocation) ||
                   TryFindChromeInRegistry(Registry.CurrentUser, out installLocation);
        }
        catch
        {
            return false;
        }
    }

    private static bool TryFindChromeInRegistry(RegistryKey rootKey, out string? installLocation)
    {
        installLocation = null;
        try
        {
            using RegistryKey? uninstallKey = rootKey.OpenSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Uninstall");
            if (uninstallKey == null)
            {
                return false;
            }

            foreach (string name in uninstallKey.GetSubKeyNames())
            {
                using RegistryKey? applicationKey = uninstallKey.OpenSubKey(name);
                if (applicationKey?.GetValue("DisplayName") is string displayName && displayName.Contains("Google Chrome"))
                {
                    installLocation = string.Empty;
                    return true;
                }
            }
        }
        catch
        {
        }

        return false;
    }
}
