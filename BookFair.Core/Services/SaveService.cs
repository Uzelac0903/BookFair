using System.IO;

namespace BookFair.Core.Services;

public static class SaveService
{
    // DAO već upisuje svaku potvrđenu izmenu. Ovde tražimo da sistem
    // dovrši upis na disk bez ponovne serijalizacije podataka iz tabela.
    public static int FlushCsvFiles(string dataDirectory)
    {
        int count = 0;
        foreach (string path in Directory.EnumerateFiles(dataDirectory, "*.csv"))
        {
            using var file = new FileStream(path, FileMode.Open, FileAccess.Write, FileShare.Read);
            file.Flush(flushToDisk: true);
            count++;
        }
        return count;
    }
}
