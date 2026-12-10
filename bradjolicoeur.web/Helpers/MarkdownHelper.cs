using Markdig;
using System.Linq;
using System.Net;
using System.Text.RegularExpressions;

namespace bradjolicoeur.web.Helpers
{
    public static class MarkdownHelper
    {

        private static MarkdownPipeline pipeline;

        public static string Transform(string text)
        {
            if(pipeline == null)
            {
                pipeline = new MarkdownPipelineBuilder()
                    .UseAdvancedExtensions()
                    .Build();
            }

            return EnhanceTables(Markdown.ToHtml(text, pipeline));
        }

        private static readonly Regex TableRegex = new(@"<table>.*?</table>", RegexOptions.Singleline | RegexOptions.Compiled);
        private static readonly Regex HeaderRegex = new(@"<th[^>]*>(.*?)</th>", RegexOptions.Singleline | RegexOptions.Compiled);
        private static readonly Regex RowRegex = new(@"<tr>.*?</tr>", RegexOptions.Singleline | RegexOptions.Compiled);
        private static readonly Regex CellRegex = new(@"<td(?<attrs>[^>]*)>", RegexOptions.Compiled);
        private static readonly Regex TagRegex = new(@"<[^>]+>", RegexOptions.Compiled);

        // Adds data-label attributes (used by the mobile card layout) and a scroll wrapper to each table.
        private static string EnhanceTables(string html)
        {
            if (string.IsNullOrEmpty(html) || !html.Contains("<table>")) return html;

            return TableRegex.Replace(html, match =>
            {
                var table = match.Value;
                var headers = HeaderRegex.Matches(table).Cast<Match>()
                    .Select(h => WebUtility.HtmlEncode(WebUtility.HtmlDecode(TagRegex.Replace(h.Groups[1].Value, "").Trim())))
                    .ToList();

                table = RowRegex.Replace(table, row =>
                {
                    var i = 0;
                    return CellRegex.Replace(row.Value, cell =>
                    {
                        var label = i < headers.Count ? headers[i] : "";
                        i++;
                        return $"<td{cell.Groups["attrs"].Value} data-label=\"{label}\">";
                    });
                });

                return $"<div class=\"table-wrapper\">{table}</div>";
            });
        }

    }
}
