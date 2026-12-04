namespace Analyze.Domain;

public interface IBuildRule
{
    string Name { get; }
    CheckResult Check(SourceBundle bundle);
}
