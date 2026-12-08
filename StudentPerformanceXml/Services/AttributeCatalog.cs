using System.Xml.Linq;

namespace StudentPerformanceXml.Services;

public sealed class AttributeCatalog
{
    public IReadOnlyList<string> Faculties { get; private init; } = [];
    public IReadOnlyList<string> Departments { get; private init; } = [];
    public IReadOnlyList<string> Courses { get; private init; } = [];
    public IReadOnlyList<string> Groups { get; private init; } = [];
    public IReadOnlyList<string> StudyForms { get; private init; } = [];
    public IReadOnlyList<string> Disciplines { get; private init; } = [];

    public static AttributeCatalog Load(string xmlPath)
    {
        var doc = XDocument.Load(xmlPath);
        var students = doc.Descendants("Student").ToList();

        return new AttributeCatalog
        {
            Faculties = DistinctValues(students, "Faculty"),
            Departments = DistinctValues(students, "Department"),
            Courses = DistinctValues(students, "Course"),
            Groups = DistinctValues(students, "Group"),
            StudyForms = DistinctValues(students, "StudyForm"),
            Disciplines = DistinctValues(doc.Descendants("Discipline"), "Name")
        };
    }

    private static List<string> DistinctValues(IEnumerable<XElement> elements, string attribute) =>
        elements
            .Select(e => (string?)e.Attribute(attribute))
            .OfType<string>()
            .Distinct()
            .OrderBy(v => v)
            .ToList();
}