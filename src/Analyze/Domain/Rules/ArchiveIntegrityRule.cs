namespace Analyze.Domain.Rules;

public class ArchiveIntegrityRule : IBuildRule
{
    public string Name => "Архив читается";

    public CheckResult Check(SourceBundle bundle)
    {
        if (!bundle.IsArchive)
        {
            return new CheckResult(Name, true, "Не архив, проверка не требуется");
        }

        if (bundle.IsCorrupted)
        {
            return new CheckResult(Name, false, "Архив повреждён или это не zip");
        }

        if (bundle.Paths.Count == 0)
        {
            return new CheckResult(Name, false, "Архив пустой");
        }

        return new CheckResult(Name, true, $"Файлов в архиве: {bundle.Paths.Count}");
    }
}
