using System;
using System.Linq;
using System.Threading.Tasks;
using bradjolicoeur.core.blastcms;
using LazyCache;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Configuration;

namespace bradjolicoeur.web.Pages
{
    public class TheLastSummerAtBearPondModel : PageModel
    {
        private readonly IBlastCMSClient _cms;
        private readonly IAppCache _cache;
        private readonly string _key;

        public TheLastSummerAtBearPondModel(IBlastCMSClient cms, IAppCache cache, IConfiguration configuration)
        {
            _cms = cms;
            _cache = cache;
            _key = configuration["BlastCMSContentKey"];
        }

        public LandingPage PageData { get; private set; }
        public ContentBlock Tagline { get; private set; }
        public ContentBlock Setting { get; private set; }
        public ContentBlock Story { get; private set; }
        public ContentBlock Interlude { get; private set; }
        public ContentBlock Author { get; private set; }

        public async Task OnGetAsync()
        {
            var content = await _cache.GetOrAddAsync("bear-pond-page-v2", LoadContentAsync, TimeSpan.FromMinutes(20));
            PageData = content.Page;
            Tagline = content.Tagline;
            Setting = content.Setting;
            Story = content.Story;
            Interlude = content.Interlude;
            Author = content.Author;
        }

        private async Task<BookContent> LoadContentAsync()
        {
            var page = _cms.GetLandingPageBySlugAsync("the-last-summer-at-bear-pond", _key);
            var group = _cms.GetContentBlockByGroupAsync("bear-pond", _key);
            await Task.WhenAll(page, group);
            var blocks = group.Result?.Data ?? throw new InvalidOperationException("The Bear Pond CMS content group is missing.");
            var tagline = blocks.SingleOrDefault(block => block.Slug == "bear-pond-tagline");
            var setting = blocks.SingleOrDefault(block => block.Slug == "bear-pond-setting");
            var story = blocks.SingleOrDefault(block => block.Slug == "bear-pond-story-intro");
            var interlude = blocks.SingleOrDefault(block => block.Slug == "bear-pond-interlude");
            var author = blocks.SingleOrDefault(block => block.Slug == "bear-pond-author");

            if (page.Result == null || tagline == null || setting == null || story == null ||
                interlude == null || author == null ||
                string.IsNullOrWhiteSpace(page.Result.HeroTitle) || string.IsNullOrWhiteSpace(page.Result.Body) ||
                string.IsNullOrWhiteSpace(page.Result.HeroImageUrl) || string.IsNullOrWhiteSpace(tagline.Body) ||
                string.IsNullOrWhiteSpace(setting.Title) || string.IsNullOrWhiteSpace(setting.Body) ||
                string.IsNullOrWhiteSpace(story.Title) || string.IsNullOrWhiteSpace(story.Body) ||
                string.IsNullOrWhiteSpace(interlude.Title) || string.IsNullOrWhiteSpace(author.Title) ||
                string.IsNullOrWhiteSpace(interlude.Body) || string.IsNullOrWhiteSpace(author.Body))
            {
                throw new InvalidOperationException("The Bear Pond landing page or one of its required CMS content blocks is missing content.");
            }

            return new BookContent(page.Result, tagline, setting, story, interlude, author);
        }

        private record BookContent(LandingPage Page, ContentBlock Tagline, ContentBlock Setting,
            ContentBlock Story, ContentBlock Interlude, ContentBlock Author);
    }
}
