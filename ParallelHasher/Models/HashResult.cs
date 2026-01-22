namespace ParallelHasher.Models;

public enum HashStatus
{
    Ok,
    Error
}

public class HashResult
{
    public string FilePath { get; init; }
    public long FileSize { get; init; }
    public string? Hash { get; init; }
    public HashStatus Status { get; init; }
    public string? ErrorMessage { get; init; }
    
    public string FileName => System.IO.Path.GetFileName(FilePath);

    public static HashResult Ok(string path, long size, string hash) => new()
    {
        FilePath = path,
        FileSize = size,
        Hash = hash,
        Status = HashStatus.Ok,
        ErrorMessage = null,
    };

    public static HashResult Error(string path, string msg) => new()
    {
        FilePath = path,
        FileSize = 0,
        Hash = string.Empty,
        Status = HashStatus.Error,
        ErrorMessage = msg,
    };
}