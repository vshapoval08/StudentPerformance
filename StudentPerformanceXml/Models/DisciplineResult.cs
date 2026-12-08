namespace StudentPerformanceXml.Models;

public sealed class DisciplineResult
{
    public string Name { get; init; } = string.Empty;
    public string? Lecturer { get; init; }
    public string Control { get; init; } = string.Empty;
    public int Grade { get; init; }

    public override string ToString()
    {
        var lecturer = Lecturer is null ? string.Empty : $", викладач: {Lecturer}";
        return $"{Name} ({Control}{lecturer}) — {Grade}";
    }
}