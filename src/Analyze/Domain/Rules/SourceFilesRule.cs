namespace Analyze.Domain.Rules;

public class SourceFilesRule : IBuildRule
{
    public string Name => "Есть исходники .cs";

    public CheckResult Check(SourceBundle bundle)
    {
        int nonEmpty = 0;

        for (int idx = 0; idx < bundle.Sources.Count; idx++)
        {
            if (!string.IsNullOrWhiteSpace(bundle.Sources[idx].Text))
            {
                nonEmpty++;
            }
        }

        if (nonEmpty == 0)
        {
            return new CheckResult(Name, false, "Нет ни одного непустого файла .cs");
        }

        return new CheckResult(Name, true, $"Файлов .cs: {nonEmpty}");
    }
}
