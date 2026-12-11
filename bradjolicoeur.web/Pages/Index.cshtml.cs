using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using bradjolicoeur.core.blastcms;
using LazyCache;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace bradjolicoeur.web.Pages
{
    public class IndexModel : PageModel
    {
        private readonly IAppCache _appCache;
        private readonly IBlastCMSClient _blastcms;
        private readonly string _key;
        private readonly ILogger<IndexModel> _logger;

        public IndexModel(IBlastCMSClient blastcms, IAppCache appCache, IConfiguration configuration, ILogger<IndexModel> logger)
        {
            _appCache = appCache;
            _blastcms = blastcms;
            _key = configuration["BlastCMSContentKey"];
            _logger = logger;
        }

        public LandingPage HomePage { get; set; }
        public IEnumerable<BlogArticle> BlogArticles { get; set; }
        public LandingPage ConstraintLoop { get; private set; }
        public string ImageUrl { get => HomePage.HeroImageUrl; }

        public async Task OnGetAsync()
        {
            Func<Task<ContentResults>> showObjectFactory = () => GetContent();

            var contentTask = _appCache.GetOrAddAsync("home_page_content", showObjectFactory);
            var bookTask = GetConstraintLoopAsync();
            await Task.WhenAll(contentTask, bookTask);

            var content = await contentTask;
            HomePage = content.HomePage;
            BlogArticles = content.BlogArticles;
            ConstraintLoop = await bookTask;
        }

        private async Task<LandingPage> GetConstraintLoopAsync()
        {
            try
            {
                return await _appCache.GetOrAddAsync("the-constraint-loop-content", () =>
                    _blastcms.GetLandingPageBySlugAsync("the-constraint-loop", _key));
            }
            catch (ApiException ex)
            {
                _logger.LogWarning(ex, "Unable to load The Constraint Loop cover for the homepage.");
                return null;
            }
        }

        private class ContentResults
        {
            public IEnumerable<BlogArticle> BlogArticles { get; set; }
            public LandingPage HomePage { get; set; }
        }

        private async Task<ContentResults> GetContent()
        {
            var result = new ContentResults();

            var homePageTask = _blastcms.GetLandingPageBySlugAsync("home-page", _key);
            var article1Task = GetArticleSafeAsync("ai-agents-process-constraints");
            var article2Task = GetArticleSafeAsync("wolverine-vs-ai-agents-messaging-framework");
            var article3Task = GetArticleSafeAsync("disposable-code-architects-perspective");

            await Task.WhenAll(homePageTask, article1Task, article2Task, article3Task);

            result.HomePage = await homePageTask;
            result.BlogArticles = new List<BlogArticle>
                {
                    await article1Task,
                    await article2Task,
                    await article3Task
                }
                .Where(a => a != null)
                .ToList();

            return result;
        }

        private async Task<BlogArticle> GetArticleSafeAsync(string slug)
        {
            try
            {
                return await _blastcms.GetBlogArticleBySlugAsync(slug, _key);
            }
            catch (ApiException)
            {
                return null;
            }
        }
    }
}
