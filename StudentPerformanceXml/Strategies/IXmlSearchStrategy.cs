using StudentPerformanceXml.Models;

namespace StudentPerformanceXml.Strategies;

public interface IXmlSearchStrategy
{
    string Name { get; }
    IReadOnlyList<Student> Search(string xmlPath, SearchCriteria criteria);
}