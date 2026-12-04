using System.IO.Compression;
using System.Text;

namespace Analyze.Domain;

public record SourceEntry(string Path, string Text);

public class SourceBundle
{
    public SubmittedFile File { get; }
    public bool IsArchive { get; }
    public bool IsCorrupted { get; }
    public List<string> Paths { get; }
    public List<SourceEntry> Sources { get; }

    private SourceBundle(SubmittedFile file, bool isArchive, bool isCorrupted, List<string> paths, List<SourceEntry> sources)
    {
        File = file;
        IsArchive = isArchive;
        IsCorrupted = isCorrupted;
        Paths = paths;
        Sources = sources;
    }

    public static SourceBundle From(SubmittedFile file)
    {
        if (file.Extension == ".cs")
        {
            var text = Encoding.UTF8.GetString(file.Content);
            return new SourceBundle(file, false, false, new List<string> { file.FileName }, new List<SourceEntry> { new(file.FileName, text) });
        }

        if (file.Extension != ".zip")
        {
            return new SourceBundle(file, false, false, new List<string> { file.FileName }, new List<SourceEntry>());
        }

        try
        {
            using var archive = new ZipArchive(new MemoryStream(file.Content), ZipArchiveMode.Read);
            var paths = new List<string>();
            var sources = new List<SourceEntry>();

            for (int idx = 0; idx < archive.Entries.Count; idx++)
            {
                var entry = archive.Entries[idx];
                string path = entry.FullName.Replace('\\', '/');

                if (path.EndsWith("/") || IsBuildOutput(path))
                {
                    continue;
                }

                paths.Add(path);

                if (path.EndsWith(".cs", StringComparison.OrdinalIgnoreCase))
                {
                    using var reader = new StreamReader(entry.Open(), Encoding.UTF8);
                    sources.Add(new SourceEntry(path, reader.ReadToEnd()));
                }
            }

            return new SourceBundle(file, true, false, paths, sources);
        }
        catch (InvalidDataException)
        {
            return new SourceBundle(file, true, true, new List<string>(), new List<SourceEntry>());
        }
    }

    private static bool IsBuildOutput(string path)
    {
        return path.StartsWith("bin/") || path.StartsWith("obj/") || path.Contains("/bin/") || path.Contains("/obj/");
    }
}
