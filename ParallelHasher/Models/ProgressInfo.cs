namespace ParallelHasher.Models;

public class ProgressInfo
{
    public int Processed { get; init; }
    public int Total { get; init; }
    public string? CurrentFile { get; init; }
    
    public double PercentComplete => Total <= 0 ? 0 :  (double)Processed / Total * 100f;
}