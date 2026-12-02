using System.Diagnostics;

namespace Vnc.Client.Helper;

public static class DirectoryCopier
{
    public static void DeepCopyInternal(DirectoryInfo directory, string destinationDir, Func<string, bool, Task> updateStatus)
    {
        Directory.CreateDirectory(destinationDir);
        int seconds = 0;
        Parallel.ForEach(Directory.GetDirectories(directory.FullName, "*", SearchOption.AllDirectories), path =>
        {
            Directory.CreateDirectory(path.Replace(directory.FullName, destinationDir));
        });

        FileInfo[] files = directory.GetFiles("*.*", SearchOption.AllDirectories);
        int copiedFiles = 0;
        var progressTimer = Stopwatch.StartNew();
        var options = new ParallelOptions
        {
            MaxDegreeOfParallelism = Math.Max(2, Environment.ProcessorCount / 2)
        };

        Parallel.ForEach(files, options, sourceFile =>
        {
            try
            {
                string destinationPath = sourceFile.FullName.Replace(directory.FullName, destinationDir);
                if (!File.Exists(destinationPath) || new FileInfo(destinationPath).LastWriteTime < sourceFile.LastWriteTime)
                {
                    CopyLockedFile(sourceFile.FullName, destinationPath);
                }
            }
            catch
            {
            }
            finally
            {
                double percentage = Math.Round((double)Interlocked.Increment(ref copiedFiles) / files.Length * 100, 2);
                if (progressTimer.Elapsed.TotalSeconds >= 3)
                {
                    seconds += 3;
                    _ = updateStatus($"[+] Copying from {directory.FullName} to {destinationDir} is {percentage}%", false);
                    progressTimer.Restart();
                }
            }
        });

        string elapsed = seconds > 60 ? $"{seconds / 60}M" : $"{seconds}S";
        _ = updateStatus($"[+] copied {directory.FullName} to {destinationDir} in {elapsed}", false);
    }

    public static bool CopyLockedFile(string sourcePath, string destinationPath)
    {
        try
        {
            using var source = new FileStream(sourcePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            using var destination = new FileStream(destinationPath, FileMode.Create, FileAccess.Write, FileShare.None);
            source.CopyTo(destination);
            return true;
        }
        catch
        {
            return false;
        }
    }
}
