using System.IO;

namespace BookFair.Core.Utils;

public static class DataPath
{
    public static string GetDataDirectory()
    {
        DirectoryInfo? directory = new DirectoryInfo(
            AppContext.BaseDirectory);

        while (directory != null)
        {
            if (File.Exists(Path.Combine(
                directory.FullName, "BookFair.sln")))
            {
                string dataDirectory = Path.Combine(
                    directory.FullName, "Data");

                Directory.CreateDirectory(dataDirectory);

                return dataDirectory;
            }

            directory = directory.Parent;
        }

        throw new DirectoryNotFoundException(
            "Nije pronađen BookFair.sln.");
    }
}