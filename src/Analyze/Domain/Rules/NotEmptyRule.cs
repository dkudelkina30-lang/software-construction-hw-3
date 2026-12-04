namespace Analyze.Domain.Rules;

public class NotEmptyRule : IBuildRule
{
    public string Name => "Файл не пустой";

    public CheckResult Check(SourceBundle bundle)
    {
        if (bundle.File.Content.Length == 0)
        {
            return new CheckResult(Name, false, "Файл пустой (0 байт)");
        }

        return new CheckResult(Name, true, $"Размер {bundle.File.Content.Length} байт");
    }
}
