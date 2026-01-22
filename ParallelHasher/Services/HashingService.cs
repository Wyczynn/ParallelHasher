using System.Collections.Concurrent;
using System.Diagnostics;
using System.IO;
using System.Security.Cryptography;
using System.Security.Policy;
using ParallelHasher.Models;

namespace ParallelHasher.Services;

public class HashingService
{
    public List<string> GetFiles(string folderPath, bool recursive, string pattern = "*.*")
    {
        if (string.IsNullOrWhiteSpace(folderPath))
            throw new ArgumentException("Folder path is empty");

        if (!Directory.Exists(folderPath))
            throw new DirectoryNotFoundException($"Folder does not exist: {folderPath}");

        return EnumerateFiles(folderPath, pattern, recursive).ToList();
    }

    private IEnumerable<string> EnumerateFiles(string folderPath, string pattern, bool recursive)
    {
        var directories = new Stack<string>();
        directories.Push(folderPath);

        while (directories.Count > 0)
        {
            var currentDir = directories.Pop();

            IEnumerable<string> files;
            try
            {
                files = Directory.EnumerateFiles(currentDir, pattern, SearchOption.TopDirectoryOnly);
            }
            catch
            {
                continue; // skip inaccessible directories.
            }

            foreach (var file in files)
                yield return file;

            if (!recursive)
                continue;

            IEnumerable<string> subDirectories;
            try
            {
                subDirectories = Directory.EnumerateDirectories(currentDir, pattern, SearchOption.TopDirectoryOnly);
            }
            catch
            {
                continue;
            }

            foreach (var subDirectory in subDirectories)
                directories.Push(subDirectory);
        }
    }

    public HashResult HashFileSha256(string filePath)
    {
        try
        {
            var fileInfo = new FileInfo(filePath);

            using var stream = new FileStream(
                filePath,
                FileMode.Open,
                FileAccess.Read,
                FileShare.ReadWrite
            );

            using var sha = SHA256.Create();
            var hash = sha.ComputeHash(stream);
            var hashHex = Convert.ToHexString(hash);

            return HashResult.Ok(filePath, fileInfo.Length, hashHex);
        }
        catch (Exception e)
        {
            return HashResult.Error(filePath, e.Message);
        }
    }


    public Task<RunResult> RunSequentialAsync(
        IReadOnlyList<string> files,
        IProgress<ProgressInfo> progress = null,
        CancellationToken cancellationToken = default
    )
    {
        return Task.Run(() =>
        {
            var sw = Stopwatch.StartNew();
            var results = new List<HashResult>(files.Count);

            for (int i = 0; i < files.Count; i++)
            {
                cancellationToken.ThrowIfCancellationRequested();

                var path = files[i];
                var r = HashFileSha256(path);
                results.Add(r);

                progress?.Report(new ProgressInfo
                {
                    Processed = i + 1,
                    Total = files.Count,
                    CurrentFile = path
                });
            }

            sw.Stop();
            return RunResult.From(sw, results);
        }, cancellationToken);
    }

    public Task<RunResult> RunParallelAsync(
        IReadOnlyList<string> files,
        int maxParallel,
        IProgress<ProgressInfo>? progress = null,
        CancellationToken cancellationToken = default
    )
    {
        if(maxParallel <= 0)
            maxParallel = Environment.ProcessorCount;
        
        return Task.Run(() =>
        {
            var sw = Stopwatch.StartNew();

            var bag = new ConcurrentBag<HashResult>();
            int processed = 0;

            var options = new ParallelOptions
            {
                MaxDegreeOfParallelism = maxParallel,
                CancellationToken = cancellationToken
            };

            Parallel.ForEach(files, options, filePath =>
            {
                options.CancellationToken.ThrowIfCancellationRequested();

                var r = HashFileSha256(filePath);
                bag.Add(r);

                var done = Interlocked.Increment(ref processed);
                progress?.Report(new ProgressInfo
                {
                    Processed = done,
                    Total = files.Count,
                    CurrentFile = filePath
                });
            });
            
            sw.Stop();

            var results = bag.OrderBy(r => r.FilePath, StringComparer.OrdinalIgnoreCase).ToList();
            
            return RunResult.From(sw, results);
        }, cancellationToken);
    }
}