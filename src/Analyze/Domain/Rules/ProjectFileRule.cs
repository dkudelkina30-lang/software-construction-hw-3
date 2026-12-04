namespace Analyze.Domain.Rules;

public class ProjectFileRule : IBuildRule
{
    public string Name => "Есть файл проекта (.csproj / .sln)";

    public CheckResult Check(SourceBundle bundle)
    {
        if (!bundle.IsArchive)
        {
            return new CheckResult(Name, true, "Одиночный файл, проект не требуется");
        }

        for (int idx = 0; idx < bundle.Paths.Count; idx++)
        {
            string path = bundle.Paths[idx];

            if (path.EndsWith(".csproj", StringComparison.OrdinalIgnoreCase) || path.EndsWith(".sln", StringComparison.OrdinalIgnoreCase))
            {
                return new CheckResult(Name, true, $"Найден {path}");
            }
        }

        return new CheckResult(Name, false, "В архиве нет .csproj или .sln");
    }
}
