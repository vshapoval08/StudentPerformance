using System.Text;

namespace StudentPerformanceXml.Models;

public sealed class Student
{
    public string FullName { get; init; } = string.Empty;
    public string Faculty { get; init; } = string.Empty;
    public string Department { get; init; } = string.Empty;
    public string Course { get; init; } = string.Empty;
    public string? Group { get; init; }
    public string? StudyForm { get; init; }
    public List<DisciplineResult> Disciplines { get; } = new();

    public override string ToString()
    {
        var sb = new StringBuilder();
        sb.AppendLine($"ПІ: {FullName}");
        sb.AppendLine($"Факультет: {Faculty}");
        sb.AppendLine($"Кафедра: {Department}");
        sb.AppendLine($"Курс: {Course}");
        if (Group is not null) sb.AppendLine($"Група: {Group}");
        if (StudyForm is not null) sb.AppendLine($"Форма навчання: {StudyForm}");
        sb.AppendLine("Дисципліни:");
        foreach (var d in Disciplines)
            sb.AppendLine($"  • {d}");
        return sb.ToString();
    }
}