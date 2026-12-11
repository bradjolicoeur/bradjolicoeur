using System;
using System.Linq;
using System.Net;
using System.Text.RegularExpressions;
using HtmlAgilityPack;

namespace bradjolicoeur.web.Helpers
{
    public class ArticleContent
    {
        private const int WordsPerMinute = 225;

        public string Html { get; private set; }
        public int ReadingMinutes { get; private set; }

        public static ArticleContent FromMarkdown(string markdown)
        {
            var html = MarkdownHelper.Transform(markdown);
            var document = new HtmlDocument();
            document.LoadHtml(html);

            var text = string.Join(" ", document.DocumentNode.DescendantsAndSelf()
                .Where(node => node.NodeType == HtmlNodeType.Text &&
                    !node.Ancestors().Any(parent => parent.Name == "script" || parent.Name == "style"))
                .Select(node => WebUtility.HtmlDecode(node.InnerText)));
            var wordCount = Regex.Matches(text, @"\S+").Count;

            var changed = false;
            foreach (var image in document.DocumentNode.Descendants("img"))
            {
                if (image.Attributes["loading"] != null) continue;
                image.SetAttributeValue("loading", "lazy");
                changed = true;
            }

            return new ArticleContent
            {
                Html = changed ? document.DocumentNode.OuterHtml : html,
                ReadingMinutes = (int)Math.Ceiling((double)wordCount / WordsPerMinute)
            };
        }
    }
}
