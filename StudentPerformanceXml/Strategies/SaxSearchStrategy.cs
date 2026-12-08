using System.Xml;
using StudentPerformanceXml.Models;

namespace StudentPerformanceXml.Strategies;

public sealed class SaxSearchStrategy : IXmlSearchStrategy
{
    public string Name => "SAX API";

    public IReadOnlyList<Student> Search(string xmlPath, SearchCriteria c)
    {
        var result = new List<Student>();
        Student? current = null;

        using var reader = XmlReader.Create(xmlPath);
        while (reader.Read())
        {
            switch (reader.NodeType)
            {
                case XmlNodeType.Element when reader.Name == "Student":
                    {
                        current = ReadStudent(reader);
                        if (!MatchesStudent(current, c))
                            current = null;
                        else if (reader.IsEmptyElement)
                        {
                            AddIfMatches(current, c, result);
                            current = null;
                        }
                        break;
                    }
                case XmlNodeType.Element when reader.Name == "Discipline" && current is not null:
                    {
                        var discipline = ReadDiscipline(reader);
                        if (MatchesDiscipline(discipline, c))
                            current.Disciplines.Add(discipline);
                        break;
                    }
                case XmlNodeType.EndElement when reader.Name == "Student" && current is not null:
                    {
                        AddIfMatches(current, c, result);
                        current = null;
                        break;
                    }
            }
        }
        return result;
    }

    private static Student ReadStudent(XmlReader r) => new()
    {
        FullName = r.GetAttribute("FullName") ?? string.Empty,
        Faculty = r.GetAttribute("Faculty") ?? string.Empty,
        Department = r.GetAttribute("Department") ?? string.Empty,
        Course = r.GetAttribute("Course") ?? string.Empty,
        Group = r.GetAttribute("Group"),
        StudyForm = r.GetAttribute("StudyForm")
    };

    private static DisciplineResult ReadDiscipline(XmlReader r) => new()
    {
        Name = r.GetAttribute("Name") ?? string.Empty,
        Lecturer = r.GetAttribute("Lecturer"),
        Control = r.GetAttribute("Control") ?? string.Empty,
        Grade = int.TryParse(r.GetAttribute("Grade"), out var g) ? g : 0
    };

    private static bool MatchesStudent(Student s, SearchCriteria c) =>
        IsEqual(s.Faculty, c.Faculty)
        && IsEqual(s.Department, c.Department)
        && IsEqual(s.Course, c.Course)
        && IsEqual(s.Group, c.Group)
        && IsEqual(s.StudyForm, c.StudyForm)
        && (c.FullName is null || s.FullName.Contains(c.FullName, StringComparison.CurrentCultureIgnoreCase));

    private static bool MatchesDiscipline(DisciplineResult d, SearchCriteria c) =>
        (c.Discipline is null || d.Name == c.Discipline)
        && (c.MinGrade is null || d.Grade >= c.MinGrade)
        && (c.MaxGrade is null || d.Grade <= c.MaxGrade);

    private static bool IsEqual(string? actual, string? expected) =>
        expected is null || actual == expected;

    private static void AddIfMatches(Student s, SearchCriteria c, List<Student> result)
    {
        if (!c.HasDisciplineFilter || s.Disciplines.Count > 0)
            result.Add(s);
    }
}