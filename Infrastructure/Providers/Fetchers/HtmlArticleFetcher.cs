using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HtmlAgilityPack;
using NewsAgent.Application.Abstractions;
using SmartReader;

namespace NewsAgent.Infrastructure.Providers.Fetchers
{
    public sealed class HtmlArticleFetcher : IArticleFetcher
    {
        public async Task<(string Title, string Text, DateTime? PublishedAtUtc, string Domain)>
            FetchAsync(Uri url, CancellationToken ct)
        {
            var reader = new Reader(url.ToString());
            var article = await reader.GetArticleAsync();
            var title = article.Title ?? url.ToString();
            var text = article.TextContent ?? string.Empty;

            DateTime? pub = null;
            try
            {
                // Fallback: busca meta og:article:published_time si SmartReader no lo saca
                var web = new HtmlWeb();
                var doc = await web.LoadFromWebAsync(url.ToString());
                var node = doc.DocumentNode.SelectSingleNode("//meta[@property='article:published_time' or @name='date' or @property='og:published_time']");
                var content = node?.GetAttributeValue("content", null);
                if (DateTime.TryParse(content, out var dt))
                    pub = DateTime.SpecifyKind(dt, DateTimeKind.Utc);
            }
            catch { /* no crítico */ }

            return (title, text, pub, url.Host);
        }
    }
}
