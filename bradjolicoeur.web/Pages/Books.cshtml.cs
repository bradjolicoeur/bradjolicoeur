using System.Threading.Tasks;
using bradjolicoeur.core.blastcms;
using LazyCache;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace bradjolicoeur.web.Pages
{
    public class BooksModel : PageModel
    {
        private readonly IBlastCMSClient _blastcms;
        private readonly IAppCache _appCache;
        private readonly string _key;
        private readonly ILogger<BooksModel> _logger;

        public BooksModel(IBlastCMSClient blastcms, IAppCache appCache, IConfiguration configuration, ILogger<BooksModel> logger)
        {
            _blastcms = blastcms;
            _appCache = appCache;
            _key = configuration["BlastCMSContentKey"];
            _logger = logger;
        }

        public LandingPage Broadaxe { get; private set; }
        public LandingPage ConstraintLoop { get; private set; }
        public LandingPage BearPond { get; private set; }

        public async Task OnGetAsync()
        {
            var broadaxe = _appCache.GetOrAddAsync("the-broadaxe-and-the-altar-content", async () =>
                await _blastcms.GetLandingPageBySlugAsync("the-broadaxe-and-the-altar", _key));
            var constraintLoop = _appCache.GetOrAddAsync("the-constraint-loop-content", async () =>
                await _blastcms.GetLandingPageBySlugAsync("the-constraint-loop", _key));
            var bearPond = GetBearPondAsync();

            await Task.WhenAll(broadaxe, constraintLoop, bearPond);
            Broadaxe = await broadaxe;
            ConstraintLoop = await constraintLoop;
            BearPond = await bearPond;
        }

        private async Task<LandingPage> GetBearPondAsync()
        {
            try
            {
                return await _appCache.GetOrAddAsync("bear-pond-listing", () =>
                    _blastcms.GetLandingPageBySlugAsync("the-last-summer-at-bear-pond", _key));
            }
            catch (ApiException ex) when (ex.StatusCode == 404)
            {
                _logger.LogWarning("The Bear Pond landing page was not found in the CMS; omitting it from the Books listing.");
                return null;
            }
        }
    }
}
