using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using HtmlAgilityPack;

class Program
{
    static async Task Main(string[] args)
    {
        string testUrl = "https://docs.google.com/document/d/e/2PACX-1vRPzbNQcx5UriHSbZ-9vmsTow_R6RRe7eyAU60xIF9Dlz-vaHiHNO2TKgDi7jy4ZpTpNqM7EvEcfr_p/pub";
        await DecodeSecretMessage(testUrl);
    }

    public static async Task DecodeSecretMessage(string dataUrl)
    {
        try
        {
            // Load HTML document directly from URL
            var web = new HtmlWeb();
            var doc = await web.LoadFromWebAsync(dataUrl);

            // Parse the data directly from the document
            var coordinates = ParseCoordinates(doc);

            // Build and print the grid
            PrintGrid(coordinates);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    private static List<(int x, string character, int y)> ParseCoordinates(HtmlDocument doc)
    {
        var coordinates = new List<(int x, string character, int y)>();

        var rows = doc.DocumentNode.SelectNodes("//tr");
        if (rows == null) return coordinates;

        Dictionary<string, int> headerIndices = null;

        foreach (var row in rows)
        {
            var cells = row.SelectNodes(".//td | .//th");
            if (cells == null) continue;

            if (headerIndices == null)
            {
                headerIndices = GetHeaderIndices(cells);
                continue;
            }

            if (!headerIndices.ContainsKey("x") || !headerIndices.ContainsKey("character") || !headerIndices.ContainsKey("y"))
                continue;

            if (cells.Count <= Math.Max(Math.Max(headerIndices["x"], headerIndices["character"]), headerIndices["y"]))
                continue;

            string xText = ExtractCellContent(cells[headerIndices["x"]].InnerText);
            string characterText = ExtractCellContent(cells[headerIndices["character"]].InnerText);
            string yText = ExtractCellContent(cells[headerIndices["y"]].InnerText);

            if (int.TryParse(xText, out int x) &&
                int.TryParse(yText, out int y) &&
                !string.IsNullOrWhiteSpace(characterText))
            {
                coordinates.Add((x, characterText, y));
            }
        }

        return coordinates;
    }

    private static Dictionary<string, int> GetHeaderIndices(HtmlNodeCollection cells)
    {
        var indices = new Dictionary<string, int>();

        for (int i = 0; i < cells.Count; i++)
        {
            string headerText = ExtractCellContent(cells[i].InnerText).ToLowerInvariant();

            if (headerText.Contains("x-coordinate") || headerText.Contains("x"))
                indices["x"] = i;
            else if (headerText.Contains("character") || headerText.Contains("char"))
                indices["character"] = i;
            else if (headerText.Contains("y-coordinate") || headerText.Contains("y"))
                indices["y"] = i;
        }

        return indices;
    }


    private static bool IsHeaderRow(HtmlNode row)
    {
        var cells = row.SelectNodes(".//td | .//th");
        return cells != null &&
               cells.Any(cell =>
               {
                   string text = ExtractCellContent(cell.InnerText).ToLowerInvariant();
                   return text.Contains("x-coordinate") || text.Contains("character") || text.Contains("y-coordinate");
               });
    }

    private static string ExtractCellContent(string cellText)
    {
        return System.Net.WebUtility.HtmlDecode(cellText?.Trim() ?? "");
    }

    private static void PrintGrid(List<(int x, string character, int y)> coordinates)
    {
        if (coordinates.Count == 0)
        {
            Console.WriteLine("No coordinates found.");
            return;
        }

        int minX = int.MaxValue, maxX = int.MinValue;
        int minY = int.MaxValue, maxY = int.MinValue;
        
        foreach (var (x, character, y) in coordinates)
        {
            minX = Math.Min(minX, x);
            maxX = Math.Max(maxX, x);
            minY = Math.Min(minY, y);
            maxY = Math.Max(maxY, y);
        }
        
        int width = maxX - minX + 1;
        int height = maxY - minY + 1;
        char[,] grid = new char[height, width];
        
        for (int i = 0; i < height; i++)
        {
            for (int j = 0; j < width; j++)
            {
                grid[i, j] = ' ';
            }
        }
        
        foreach (var (x, character, y) in coordinates)
        {
            int gridX = x - minX;
            int gridY = y - minY;
            grid[gridY, gridX] = character[0];
        }
        
        for (int row = 0; row < height; row++)
        {
            for (int col = 0; col < width; col++)
            {
                Console.Write(grid[row, col]);
            }
            Console.WriteLine();
        }
    }
}