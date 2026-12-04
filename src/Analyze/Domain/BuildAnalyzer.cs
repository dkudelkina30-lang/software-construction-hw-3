namespace Analyze.Domain;

public class BuildAnalyzer
{
    private readonly List<IBuildRule> _rules;

    public BuildAnalyzer(IEnumerable<IBuildRule> rules)
    {
        _rules = rules.ToList();

        if (_rules.Count == 0)
        {
            throw new DomainException("Не задано ни одного правила проверки");
        }
    }

    public List<CheckResult> Analyze(SubmittedFile file)
    {
        var bundle = SourceBundle.From(file);
        var results = new List<CheckResult>();

        for (int idx = 0; idx < _rules.Count; idx++)
        {
            results.Add(_rules[idx].Check(bundle));
        }

        return results;
    }
}
