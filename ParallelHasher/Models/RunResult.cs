using System.Diagnostics;

namespace ParallelHasher.Models;

public class RunResult
{
    public required TimeSpan Elapsed { get; init; }
    public required IReadOnlyList<HashResult> Results { get; init; }
    
    public int TotalFiles => Results.Count;
    public int ErrorCount => Results.Count(x => x.Status == HashStatus.Error);

    public static RunResult From(Stopwatch sw, List<HashResult> results) => new()
    {
        Elapsed = sw.Elapsed,
        Results = results
    };
}