using StudentPerformanceXml.Models;
using StudentPerformanceXml.Strategies;

namespace StudentPerformanceXml.Services;

public sealed class XmlSearchContext
{
    private IXmlSearchStrategy _strategy;

    public XmlSearchContext(IXmlSearchStrategy strategy) => _strategy = strategy;

    public string StrategyName => _strategy.Name;

    public void SetStrategy(IXmlSearchStrategy strategy) => _strategy = strategy;

    public IReadOnlyList<Student> Search(string xmlPath, SearchCriteria criteria) =>
        _strategy.Search(xmlPath, criteria);
}