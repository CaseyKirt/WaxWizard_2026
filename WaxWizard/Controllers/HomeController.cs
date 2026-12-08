using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using WaxWizard.Helpers;
using System.Diagnostics;
using WaxWizard.Models;
using Microsoft.AspNetCore.Authorization;
using WaxWizard.ViewModels;
using WaxWizard.Interfaces;


namespace WaxWizard.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IReportingRepository _reportingRepository;

        public HomeController(ILogger<HomeController> logger, IReportingRepository reportingRepository)
        {
            _logger = logger;
            _reportingRepository = reportingRepository;
        }


        [AllowAnonymous]
        public IActionResult Index()
        {
            LoginViewModel? model;
            List<string>? errors;
            if (TempData["LoginModel"] != null)
            {
                model = JsonSerializer.Deserialize<LoginViewModel>(TempData["LoginModel"]!.ToString()!, JsonDefaults.Options);

                if (TempData["LoginErrors"] != null)
                {
                    var loginErrors = TempData["LoginErrors"] as string;
                    if (loginErrors != null)
                    {
                        errors = JsonSerializer.Deserialize<List<string>>(loginErrors, JsonDefaults.Options);
                        if (errors != null)
                        {
                            foreach (var error in errors)
                            {
                                ModelState.AddModelError(string.Empty, error);
                            }
                        }
                    }
                }

                return View(model);
            }

            return View();
        }


        [Authorize]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        [Authorize]
        public IActionResult UsageReport7Day()
        {

            IEnumerable<ReportingViewModel.EventQuery> _results;

            _results = _reportingRepository.GetEventQueries();

            return View("~/Views/Reporting/7DayQuery.cshtml", _results);

            //return RedirectToAction("Details", "", new { SkiAreaId = skiEventsModel.SkiAreaId.ToString() });
        }

    }
}
