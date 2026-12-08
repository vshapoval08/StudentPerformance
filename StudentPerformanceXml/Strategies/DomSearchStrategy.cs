using System.Xml;
using StudentPerformanceXml.Models;

namespace StudentPerformanceXml.Strategies;

public sealed class DomSearchStrategy : IXmlSearchStrategy
{
    private const string Upper = "ABCDEFGHIJKLMNOPQRSTUVWXYZАБВГҐДЕЄЖЗИІЇЙКЛМНОПРСТУФХЦЧШЩЬЮЯ";
    private const string Lower = "abcdefghijklmnopqrstuvwxyzабвгґдеєжзиіїйклмнопрстуфхцчшщьюя";

    public string Name => "DOM API";

    public string LastXPath { get; private set; } = string.Empty;

    public IReadOnlyList<Student> Search(string xmlPath, SearchCriteria c)
    {
        var doc = new XmlDocument();
        doc.Load(xmlPath);

        var disciplinePredicate = BuildDisciplinePredicate(c);
        LastXPath = BuildStudentXPath(c, disciplinePredicate);

        var result = new List<Student>();
        foreach (XmlElement s in doc.SelectNodes(LastXPath)!)
        {
            var student = ToStudent(s);
            foreach (XmlElement d in s.SelectNodes("Discipline" + disciplinePredicate)!)
                student.Disciplines.Add(ToDiscipline(d));
            result.Add(student);
        }
        return result;
    }

    private static string BuildStudentXPath(SearchCriteria c, string disciplinePredicate)
    {
        var conditions = new List<string>();
        AddEquals(conditions, "Faculty", c.Faculty);
        AddEquals(conditions, "Department", c.Department);
        AddEquals(conditions, "Course", c.Course);
        AddEquals(conditions, "Group", c.Group);
        AddEquals(conditions, "StudyForm", c.StudyForm);

        if (c.FullName is not null)
            conditions.Add($"contains(translate(@FullName, '{Upper}', '{Lower}'), {Literal(c.FullName.ToLowerInvariant())})");

        if (c.HasDisciplineFilter)
            conditions.Add("Discipline" + disciplinePredicate);

        return conditions.Count == 0
            ? "//Student"
            : $"//Student[{string.Join(" and ", conditions)}]";
    }

    private static string BuildDisciplinePredicate(SearchCriteria c)
    {
        var conditions = new List<string>();
        if (c.Discipline is not null) conditions.Add($"@Name = {Literal(c.Discipline)}");
        if (c.MinGrade is not null) conditions.Add($"@Grade >= {c.MinGrade}");
        if (c.MaxGrade is not null) conditions.Add($"@Grade <= {c.MaxGrade}");

        return conditions.Count == 0 ? string.Empty : $"[{string.Join(" and ", conditions)}]";
    }

    private static void AddEquals(List<string> conditions, string attribute, string? value)
    {
        if (value is not null)
            conditions.Add($"@{attribute} = {Literal(value)}");
    }

    private static string Literal(string value)
    {
        if (!value.Contains('\'')) return $"'{value}'";
        if (!value.Contains('"')) return $"\"{value}\"";
        var parts = value.Split('\'').Select(p => $"'{p}'");
        return $"concat({string.Join(", \"'\", ", parts)})";
    }

    private static string? Optional(XmlElement e, string attribute) =>
        e.HasAttribute(attribute) ? e.GetAttribute(attribute) : null;

    private static Student ToStudent(XmlElement s) => new()
    {
        FullName = s.GetAttribute("FullName"),
        Faculty = s.GetAttribute("Faculty"),
        Department = s.GetAttribute("Department"),
        Course = s.GetAttribute("Course"),
        Group = Optional(s, "Group"),
        StudyForm = Optional(s, "StudyForm")
    };

    private static DisciplineResult ToDiscipline(XmlElement d) => new()
    {
        Name = d.GetAttribute("Name"),
        Lecturer = Optional(d, "Lecturer"),
        Control = d.GetAttribute("Control"),
        Grade = int.TryParse(d.GetAttribute("Grade"), out var g) ? g : 0
    };
}