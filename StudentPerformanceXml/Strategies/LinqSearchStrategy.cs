using System.Xml.Linq;
using StudentPerformanceXml.Models;

namespace StudentPerformanceXml.Strategies;

public sealed class LinqSearchStrategy : IXmlSearchStrategy
{
    public string Name => "LINQ to XML";

    public IReadOnlyList<Student> Search(string xmlPath, SearchCriteria c)
    {
        var doc = XDocument.Load(xmlPath);

        var query =
            from s in doc.Descendants("Student")
            where Matches(s, "Faculty", c.Faculty)
               && Matches(s, "Department", c.Department)
               && Matches(s, "Course", c.Course)
               && Matches(s, "Group", c.Group)
               && Matches(s, "StudyForm", c.StudyForm)
               && ContainsName(s, c.FullName)
            let disciplines =
                (from d in s.Elements("Discipline")
                 let grade = (int?)d.Attribute("Grade") ?? 0
                 where (c.Discipline is null || (string?)d.Attribute("Name") == c.Discipline)
                    && (c.MinGrade is null || grade >= c.MinGrade)
                    && (c.MaxGrade is null || grade <= c.MaxGrade)
                 select ToDiscipline(d)).ToList()
            where !c.HasDisciplineFilter || disciplines.Count > 0
            select ToStudent(s, disciplines);

        return query.ToList();
    }

    private static bool Matches(XElement e, string attribute, string? expected) =>
        expected is null || (string?)e.Attribute(attribute) == expected;

    private static bool ContainsName(XElement e, string? keyword) =>
        keyword is null ||
        ((string?)e.Attribute("FullName"))?.Contains(keyword, StringComparison.CurrentCultureIgnoreCase) == true;

    private static DisciplineResult ToDiscipline(XElement d) => new()
    {
        Name = (string?)d.Attribute("Name") ?? string.Empty,
        Lecturer = (string?)d.Attribute("Lecturer"),
        Control = (string?)d.Attribute("Control") ?? string.Empty,
        Grade = (int?)d.Attribute("Grade") ?? 0
    };

    private static Student ToStudent(XElement s, List<DisciplineResult> disciplines)
    {
        var student = new Student
        {
            FullName = (string?)s.Attribute("FullName") ?? string.Empty,
            Faculty = (string?)s.Attribute("Faculty") ?? string.Empty,
            Department = (string?)s.Attribute("Department") ?? string.Empty,
            Course = (string?)s.Attribute("Course") ?? string.Empty,
            Group = (string?)s.Attribute("Group"),
            StudyForm = (string?)s.Attribute("StudyForm")
        };
        student.Disciplines.AddRange(disciplines);
        return student;
    }
}