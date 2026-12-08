using System.Xml;
using System.Xml.Linq;
using System.Xml.Xsl;
using StudentPerformanceXml.Models;

namespace StudentPerformanceXml.Services;

public static class HtmlTransformer
{
    public static void Transform(IReadOnlyList<Student> students, string xslPath, string htmlPath)
    {
        var xslt = new XslCompiledTransform();
        xslt.Load(xslPath);

        var doc = ToXml(students);
        using var reader = doc.CreateReader();
        using var writer = XmlWriter.Create(htmlPath, xslt.OutputSettings);
        xslt.Transform(reader, writer);
    }

    public static XDocument ToXml(IEnumerable<Student> students) =>
        new(new XElement("Performance",
            students.Select(s => new XElement("Student",
                new XAttribute("FullName", s.FullName),
                new XAttribute("Faculty", s.Faculty),
                new XAttribute("Department", s.Department),
                new XAttribute("Course", s.Course),
                s.Group is null ? null : new XAttribute("Group", s.Group),
                s.StudyForm is null ? null : new XAttribute("StudyForm", s.StudyForm),
                s.Disciplines.Select(d => new XElement("Discipline",
                    new XAttribute("Name", d.Name),
                    d.Lecturer is null ? null : new XAttribute("Lecturer", d.Lecturer),
                    new XAttribute("Control", d.Control),
                    new XAttribute("Grade", d.Grade)))))));
}