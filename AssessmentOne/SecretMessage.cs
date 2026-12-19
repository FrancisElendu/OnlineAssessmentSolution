using HtmlAgilityPack;
using System.Text;

namespace AssessmentOne
{
    public static class SecretMessage
    {
        private static readonly HttpClient HttpClient = new();

        public static async Task PrintGridAsync(string url)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(url);

            var html = await HttpClient.GetStringAsync(url);

            var document = new HtmlDocument();
            document.LoadHtml(html);

            var rows = document.DocumentNode.SelectNodes("//table//tr")
                ?? throw new InvalidOperationException("No data table found.");

            var grid = new Dictionary<(int X, int Y), string>();

            int maxX = 0;
            int maxY = 0;

            foreach (var row in rows)
            {
                var cells = row.SelectNodes("./th|./td");

                if (cells == null || cells.Count < 3)
                    continue;

                var xText = HtmlEntity.DeEntitize(cells[0].InnerText).Trim();
                var character = HtmlEntity.DeEntitize(cells[1].InnerText).Trim();
                var yText = HtmlEntity.DeEntitize(cells[2].InnerText).Trim();

                if (!int.TryParse(xText, out int x) ||
                    !int.TryParse(yText, out int y) ||
                    character.Length == 0)
                    continue;

                grid[(x, y)] = character;

                maxX = Math.Max(maxX, x);
                maxY = Math.Max(maxY, y);
            }

            Console.OutputEncoding = Encoding.UTF8;

            for (int y = maxY; y >= 0; y--)
            {
                var line = new StringBuilder();

                for (int x = 0; x <= maxX; x++)
                {
                    line.Append(grid.TryGetValue((x, y), out var character)
                        ? character
                        : " ");
                }

                Console.WriteLine(line);
            }
        }

    }
}
