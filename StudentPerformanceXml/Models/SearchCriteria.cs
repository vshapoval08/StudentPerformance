namespace StudentPerformanceXml.Models;

public sealed class SearchCriteria
{
    public string? FullName { get; set; }
    public string? Faculty { get; set; }
    public string? Department { get; set; }
    public string? Course { get; set; }
    public string? Group { get; set; }
    public string? StudyForm { get; set; }

    public string? Discipline { get; set; }
    public int? MinGrade { get; set; }
    public int? MaxGrade { get; set; }

    public bool HasDisciplineFilter =>
        Discipline is not null || MinGrade is not null || MaxGrade is not null;
}