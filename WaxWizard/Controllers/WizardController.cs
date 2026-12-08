using Elfie.Serialization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Mono.TextTemplating;
using System.Reflection.Emit;
using WaxWizard.Data;
using WaxWizard.Helpers;
using WaxWizard.Interfaces;
using WaxWizard.Models;
using WaxWizard.Repository;
using WaxWizard.ViewModels;
using WaxWizard_Service.Request;

namespace WaxWizard.Controllers
{
    public class WizardController : Controller
    {
        public readonly ApplicationDbContext _context;
        public readonly IWizardRepository _wizardrepository;
        private readonly States _statesDropdownHelper;
        private readonly SearchInputSanitation _inputSanitation;
        private WaxRecommendationViewModel _recommendationViewModel;
        private IEnumerable<EventListViewModel> _model7Day;
        private WaxServiceRequest waxServiceRequest;
        

        public WizardController(IWizardRepository wizardRepository, ApplicationDbContext context)
        {
            _context = context;

            _wizardrepository = wizardRepository;

            _statesDropdownHelper = new States();

            _inputSanitation = new SearchInputSanitation();

            _recommendationViewModel = new WaxRecommendationViewModel();
            
            waxServiceRequest = new WaxServiceRequest();

            // Create collection to put page data into
            _model7Day = new List<EventListViewModel>();
        }

        
        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> EmailSignUp(string? FirstName, string? LastName, string EmailAddress, [FromServices] IConfiguration configuration)
        {
            bool retval = false;

            if (string.IsNullOrEmpty(EmailAddress))
            {
                ViewBag.ErrorMessage2 = "Please enter a email address.";

                ViewBag.FirstName = FirstName;
                ViewBag.LastName = LastName;
                ViewBag.EmailAddress = EmailAddress;
                // Error return to page
                return await ReturntoPage();
            }

            MailChimpRepository mailChimpAPI = new (configuration);
            MailChimpNewsletterModel model = new ();
            model.FirstName = FirstName ?? string.Empty;    
            model.LastName = LastName ?? string.Empty;
            model.EmailAddress = EmailAddress;

            retval = await mailChimpAPI.MailChimpAdd(model);

            if (retval == false)
            {
                // Populate the view with data
                ViewBag.ErrorMessage2 = "Error connecting to newsletter api";

            }
            // Build drop down for view
            ViewBag.States = _statesDropdownHelper.SnowStatesListShortName();
            
            return View("~/Views/Wizard/EventList.cshtml", await _wizardrepository.GetEventList7Days());

        }

        [AllowAnonymous]
        [HttpGet]
        [Route("Wizard/ShopEventList")] // Optional route if default routing is not used
        public async Task<IActionResult> ShopEventList(Guid ShopGuid)
        {
            // Build drop down for view
            ViewBag.States = _statesDropdownHelper.SnowStatesListShortName();
 
            var shopdetails = await _wizardrepository.GetShopDetails(ShopGuid); 

            ViewBag.ShopName = shopdetails?.ShopName ?? "Not Set";

            IEnumerable<EventListViewModel> shopEventList = await _wizardrepository.GetShopEventList(ShopGuid);

            if (shopEventList == null)
            {
                return NotFound("No data found for the provided ShopGuid.");
            }

            // Populate the view with data
            return View("ShopList", shopEventList);

        }


        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> EventList()
        {
            // Build drop down for view
            ViewBag.States = _statesDropdownHelper.SnowStatesListShortName();
            // Populate the view with data
            return View("~/Views/Wizard/EventList.cshtml", await _wizardrepository.GetEventList7Days());

        }

        [AllowAnonymous]
        [HttpGet]
        public  Task<IActionResult> RenderCustomWaxReccomendationInput()
        {
            // Build drop down for view
            ViewBag.States = _statesDropdownHelper.SnowStatesListShortName();
            // Populate the view with data
            return Task.FromResult<IActionResult>(View("~/Views/WaxRecommendation/CustomRecommendation.cshtml"));
        }


        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> EventWaxRecommendation(int EventId)
        {

            _recommendationViewModel = await _wizardrepository.WaxRecommendationByEventId(EventId);

            return View(_recommendationViewModel);

        }

        public async Task<IActionResult> CustomWaxRecommendation(string? City, string? State, string? SearchDate, string? ZipCode)
        {
            if (City == "DEBUG" && ZipCode == "55331")
            {
                // Jump to the debug controller to handle this
                return RedirectToAction("WaxRecDebug", "Debug", new {city ="Hamel", state = "MN", SearchDate= SearchDate });
            }

            if (SearchDate == null)
            {
                ViewBag.ErrorMessage = "Please enter a date to create a recommendation for.";

                ViewBag.City = City;
                ViewBag.State = State;
                ViewBag.Zip = ZipCode;
                // Error return to page
                return await ReturntoPage();
            }


            // Limit the search data to today and the next 7 days
            if (DateOnly.FromDateTime(DateTime.Parse(SearchDate.ToString())) < DateOnly.FromDateTime(DateTime.Now) ||
                DateOnly.FromDateTime(DateTime.Parse(SearchDate.ToString())) > DateOnly.FromDateTime(DateTime.Now.AddDays(7)))
            {
                ViewBag.ErrorMessage = "Please enter a date from "+ DateTime.Now.ToShortDateString() + " to " + DateTime.Now.AddDays(7).ToShortDateString();
                ViewBag.City = City;
                ViewBag.State = State;
                ViewBag.Zip = ZipCode;
                ViewBag.SearchDate = SearchDate;
                // Error return to page
                return await ReturntoPage();
            }


            if ((City == null) && (State == null) && (ZipCode == null)) 
            {
                // All inputs are blank 
                // Alert user to error
                ViewBag.ErrorMessage = "Please enter City and a State or a Zip Code to lookup.";
             
                // Error return to page
                // Populate the view with data
                return await ReturntoPage();

            }
            else if ((City == null) | (State == null) && (ZipCode == null))
            {
                // All city or state and zip code are blank 
                // Alert user to error
                ViewBag.City = City;
                ViewBag.State = State;
                ViewBag.Zip = ZipCode;
                ViewBag.SearchDate = SearchDate;
                ViewBag.ErrorMessage = "Please enter City and a State or a Zip Code to lookup.";
                // Error return to page
                // Populate the view with data
                return await ReturntoPage();

            }
            else if ((City != null) && (State != null))
            {
                // City and State have values 
                if (_inputSanitation.StringSanitation(City).sucsess == true)
                {
                    // There are some inconsistancies with two word city names
                    // Saint Paul == St. Paul
                    // Normalize the saints

                    City = _inputSanitation.StringSanitation(City)._cityname;

                    // No need to sanitize the state since it is a select list 
                    // State would fail validation since it is only 2 letters

                    //City has passed validation and we can pass it along to the Wax Recommendation 
                    if (await _wizardrepository.CityStateExist(City, State) == true)
                    {
                        // Proceed with creating wax recommendation
                        _recommendationViewModel = await _wizardrepository.WaxRecommendationByCityState(City, State, SearchDate);
                        return View("~/Views/Wizard/EventWaxRecommendation.cshtml", _recommendationViewModel);
                    }
                    else
                    {
                        // City and state do not exist in the GeoCode database
                        ViewBag.City = City;
                        ViewBag.State = State;
                        ViewBag.Zip = ZipCode;
                        ViewBag.SearchDate = SearchDate;
                        ViewBag.ErrorMessage = "Sorry we could not locate a city and state with the data supplied.";
                        return await ReturntoPage();
                    }
                }

                // Problem with the user entered data
                // Alert user to error
                ViewBag.City = City;
                ViewBag.State = State;
                ViewBag.Zip = ZipCode;
                ViewBag.SearchDate = SearchDate;
                ViewBag.ErrorMessage = _inputSanitation.StringSanitation(City).errormsg;
                // Populate the view with data
                return await ReturntoPage();
            }
            else if( ZipCode != null)
            {
                // Zip code will take priority over city and state if they all exist
                // city and state are blank must be a zip code entered
                // city and stare are prefered over Zip so this is why we check Zip last

                if (_inputSanitation.ZipCodeSanitation(ZipCode).sucsess == true)
                {
                    if (!await _wizardrepository.ZipCodeExist(ZipCode))
                    {
                        ViewBag.Zip = ZipCode;
                        ViewBag.SearchDate = SearchDate;
                        ViewBag.ErrorMessage = "Sorry, we could not find that zip code. Please check it or search by city and state.";
                        return await ReturntoPage();
                    }

                    _recommendationViewModel = await _wizardrepository.WaxRecommendationByZipCode(ZipCode, SearchDate);

                    return View("~/Views/Wizard/EventWaxRecommendation.cshtml", _recommendationViewModel);
                }
                
                // Problem with the user entered data
                // Alert user to error
                ViewBag.ErrorMessage = _inputSanitation.ZipCodeSanitation(ZipCode).errormsg;
                // Populate the view with data
                return await ReturntoPage();
            }

            // Should not hit this but in case 
            ViewBag.ErrorMessage = "You must enter City and State or a Zip Code.";
            return await ReturntoPage();
        }


        private async Task<IActionResult> ReturntoPage()
        {
            // Build drop down for view
            ViewBag.States = _statesDropdownHelper.SnowStatesListShortName();

            // Populate the view with data
            _model7Day = await _wizardrepository.GetEventList7Days();

            return View("~/Views/Wizard/EventList.cshtml", _model7Day);

        }
    
    }

}