csharp ExcelRetriever\\ExcelRetriever.cs
using CopilotRagCache.Contracts;
using ClosedXML.Excel;
using System.Text;

[Retriever]
public class ExcelRetriever : IRetriever
{
    public string SourceName => "ExcelData";

    public async Task<IEnumerable<CodeContext>> RetrieveAsync(string query)
    {
        var dataPath = FindDataDirectory();
        if (dataPath == null)
        {
            Console.WriteLine("[ExcelRetriever] Data directory not found.");
            return Enumerable.Empty<CodeContext>();
        }

        var results = new List<CodeContext>();
        var xlsxFiles = Directory.GetFiles(dataPath, "*.xlsx", SearchOption.AllDirectories);
        var csvFiles = Directory.GetFiles(dataPath, "*.csv", SearchOption.AllDirectories);

        foreach (var file in xlsxFiles)
        {
            try
            {
                using var workbook = new XLWorkbook(file);
                foreach (var ws in workbook.Worksheets)
                {
                    foreach (var row in ws.RowsUsed())
                    {
                        var cells = row.CellsUsed().Select(c => c.GetString()).ToArray();
                        if (cells.Any(c => c.Contains(query, StringComparison.OrdinalIgnoreCase)))
                        {
                            var snippet = string.Join(" | ", cells);
                            results.Add(new CodeContext($"{Path.GetFileName(file)}::{ws.Name}", snippet));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ExcelRetriever] Failed to read {file}: {ex.Message}");
            }

            if (results.Count >= 5) break;
        }

        if (results.Count < 5)
        {
            foreach (var file in csvFiles)
            {
                try
                {
                    foreach (var line in File.ReadLines(file, Encoding.UTF8))
                    {
                        // naive CSV split; sufficient for simple exported sheets
                        var cells = line.Split(new[] { ',', ';', '\t' }, StringSplitOptions.None)
                                        .Select(c => c.Trim()).ToArray();
                        if (cells.Any(c => c.Contains(query, StringComparison.OrdinalIgnoreCase)))
                        {
                            var snippet = string.Join(" | ", cells);
                            results.Add(new CodeContext(Path.GetFileName(file), snippet));
                        }

                        if (results.Count >= 5) break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[ExcelRetriever] Failed to read CSV {file}: {ex.Message}");
                }

                if (results.Count >= 5) break;
            }
        }

        return results.Take(5);
    }

    private static string? FindDataDirectory()
    {
        // Start from the app base dir (where the app is running) and walk up to find a "Data" folder.
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir != null)
        {
            var candidate = Path.Combine(dir.FullName, "Data");
            if (Directory.Exists(candidate))
                return candidate;
            dir = dir.Parent;
        }

        // Fallback to current directory (useful for some dev scenarios)
        var cdCandidate = Path.Combine(Directory.GetCurrentDirectory(), "Data");
        if (Directory.Exists(cdCandidate))
            return cdCandidate;

        return null;
    }
}