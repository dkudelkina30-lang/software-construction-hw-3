using System.Text.RegularExpressions;

namespace Analyze.Domain.Rules;

public class EntryPointRule : IBuildRule
{
    private static readonly Regex MainMethod = new(@"static\s+(async\s+)?(void|int|Task|Task<int>)\s+Main\s*\(", RegexOptions.Compiled);

    public string Name => "Есть точка входа (Main / Program.cs)";

    public CheckResult Check(SourceBundle bundle)
    {
        for (int idx = 0; idx < bundle.Sources.Count; idx++)
        {
            var source = bundle.Sources[idx];

            if (MainMethod.IsMatch(source.Text))
            {
                return new CheckResult(Name, true, $"Метод Main в {source.Path}");
            }

            if (Path.GetFileName(source.Path) == "Program.cs" && !string.IsNullOrWhiteSpace(source.Text))
            {
                return new CheckResult(Name, true, $"Top-level Program.cs: {source.Path}");
            }
        }

        return new CheckResult(Name, false, "Не найден ни метод Main, ни Program.cs");
    }
}
