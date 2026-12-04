namespace Analyze.Domain.Rules;

public class ExtensionRule : IBuildRule
{
    private static readonly string[] Allowed = { ".zip", ".cs" };

    public string Name => "Допустимый формат (.zip, .cs)";

    public CheckResult Check(SourceBundle bundle)
    {
        string ext = bundle.File.Extension;

        for (int idx = 0; idx < Allowed.Length; idx++)
        {
            if (Allowed[idx] == ext)
            {
                return new CheckResult(Name, true, $"Формат {ext}");
            }
        }

        return new CheckResult(Name, false, $"Формат \"{(ext == "" ? "без расширения" : ext)}\" не поддерживается");
    }
}
