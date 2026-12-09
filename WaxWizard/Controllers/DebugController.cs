using Microsoft.AspNetCore.Mvc;
using WaxWizard.Data;
using Microsoft.AspNetCore.Authorization;
using WaxWizard.Interfaces;
using WaxWizard.ViewModels;
using WaxWizard.Helpers;
using WaxWizard.Repository;
using WaxWizard_Service.Request;

namespace WaxWizard.Controllers
{
    public class DebugController : Controller
    {

        public readonly ApplicationDbContext _context;
        public readonly IWizardRepository _wizardrepository;
        private readonly States _statesDropdownHelper;
        private readonly SearchInputSanitation _inputSanitation;
        private WaxRecommendationViewModel _recommendationViewModel;
        private ResultsCacheRepository _cache;

        private WaxServiceRequest waxServiceRequest;

        public DebugController(IWizardRepository wizardRepository, ApplicationDbContext context)
        {
            _context = context;

            _wizardrepository = wizardRepository;

            _statesDropdownHelper = new States();

            _inputSanitation = new SearchInputSanitation();

            _recommendationViewModel = new WaxRecommendationViewModel();

            waxServiceRequest = new WaxServiceRequest();
            
            _cache = new ResultsCacheRepository(context);
        }

        
        public async Task<IActionResult> WaxRecDebug(string? City, string? State, string? SearchDate)
        {

            if (string.IsNullOrEmpty(SearchDate)) return BadRequest("SearchDate is required.");

            waxServiceRequest = await _wizardrepository.WaxRecByCityStateDebug(City ?? "Hamel", State ?? "MN", Uri.UnescapeDataString(SearchDate));

            waxServiceRequest.WXDebug = false;

            return View("~/Views/Wizard/debug/ModelDump.cshtml", waxServiceRequest);

        }

        public async Task<IActionResult> PeriodLimits(string? City, string? State, string? SearchDate)
        {

            if (string.IsNullOrEmpty(SearchDate)) return BadRequest("SearchDate is required.");

            waxServiceRequest = await _wizardrepository.WaxRecByCityStateDebug(City ?? "Hamel", State ?? "MN", Uri.UnescapeDataString(SearchDate));

            return View("~/Views/Wizard/Debug/ModelLimits.cshtml", waxServiceRequest);

        }

        public async Task<IActionResult> Observations(string? City, string? State, string? SearchDate)
        {

            if (string.IsNullOrEmpty(SearchDate)) return BadRequest("SearchDate is required.");

            waxServiceRequest = await _wizardrepository.WaxRecByCityStateDebug(City ?? "Hamel", State ?? "MN", Uri.UnescapeDataString(SearchDate));

            return View("~/Views/Wizard/Debug/Observations.cshtml", waxServiceRequest);

        }

        public async Task<IActionResult> CacheStatus()
        {
            return View("~/Views/Wizard/Debug/CacheStatus.cshtml", await _cache.CacheStatus());

        }

    }
}
