
using Azure.Core;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.EntityFrameworkCore;
using System.Data;
using WaxWizard.Data;
using WaxWizard.Interfaces;
using WaxWizard.Models;
using WaxWizard.ViewModels;
using WaxWizard_Service.Request;


namespace WaxWizard.Repository
{


    public class WizardRepository : IWizardRepository
    {
        private readonly ApplicationDbContext _context;
        private EventRequestLogModel _eventRequestLogModel;
        private EventListViewModel _viewModel7Day;
        private List<EventListViewModel> _returnModel;
        private WaxResultsRepository _recommendationResultsRepository ;
        private DistanceFromRepository _distanceFromRepository ;


        public WizardRepository(ApplicationDbContext context, IHttpContextAccessor? httpContextAccessor)
        {
            _context = context;
            _eventRequestLogModel = new EventRequestLogModel();
            _viewModel7Day = new EventListViewModel();
            _returnModel = new List<EventListViewModel>();
            _recommendationResultsRepository = new WaxResultsRepository(context, httpContextAccessor);
            _distanceFromRepository = new();
        }


        /*
         * Return the next 7 days of events from today to the caller as a list of type SkiEvent
         */
        public async Task<IEnumerable<EventListViewModel>> GetEventList7Days()
        {

            int _days = 7;
            // Get the current date and calculate the end date (both as DateTime)
        
            DateOnly _startdate = DateOnly.FromDateTime(DateTime.UtcNow);
            DateOnly _enddate = _startdate.AddDays(_days);

            // Query the database asynchronously, using DateTime instead of DateOnly
            var DbResults = await _context.SkiEvents
                .Include(s => s.EventDiscipline)
                .Include(a => a.EventType)
                .Include(s => s.SkiArea)
                .ThenInclude(f => f.SkiAreaType)
                .OrderBy(s => s.Date)
                .Where(s => s.Date >= _startdate && s.Date <= _enddate)
                .ToListAsync();

            var _returnModel = new List<EventListViewModel>();

            // Loop through the database results and populate the view model
            foreach (var item in DbResults)
            {
                var _viewModel7Day = new EventListViewModel
                {
                    // Ski Area Data
                    Name = item.SkiArea?.Name.ToString() ?? "Not Set",
                    Address = item.SkiArea?.Address ?? "ZZ".ToString(),
                    City = item.SkiArea?.City ?? "",
                    State = item.SkiArea?.State ?? "",
                    Zip = item.SkiArea?.Zip ?? "",
                    Url = item.SkiArea?.Url ?? "",
                    SkiAreaTypeName = item.SkiArea?.SkiAreaType?.Name ?? "",

                    // Ski Event Data
                    EventId = item.EventId,
                    EventName = item.Name,
                    EventSubName = item.SubName,
                    EventTypeName = item.EventType?.Label ?? "",
                    EventDisciplineName = item.EventDiscipline?.Name ?? "",
                    Date = item.Date,
                    StartTime = item.StartTime,
                    Comments = item.Comments
                };

                // Add the view model instance to the return model list
                _returnModel.Add(_viewModel7Day);
            }

            return _returnModel;

        }

        public async Task<IEnumerable<EventListViewModel>> GetShopEventList(Guid ShopGuid)
        {

            int _days = 60;
            int _distance = 75; // in miles

            // Get the current date and calculate the end date (both as DateTime)

            DateOnly _startdate = DateOnly.FromDateTime(DateTime.UtcNow);
            DateOnly _enddate = _startdate.AddDays(_days);

            // Get Long Lat for shop

            var shopdata = await (from skiShop in _context.SkiShop
                                  where skiShop.ShopIdGuid == ShopGuid
                                  select skiShop).FirstOrDefaultAsync();
             
            // Query the database asynchronously, using DateTime instead of DateOnly
            var DbResults = await _context.SkiEvents
                .Include(s => s.EventDiscipline)
                .Include(a => a.EventType)
                .Include(s => s.SkiArea)
                .ThenInclude(f => f.SkiAreaType)
                .OrderBy(s => s.Date)
                .Where(s => s.Date >= _startdate && s.Date <= _enddate)
                .ToListAsync();

            var _returnModel = new List<EventListViewModel>();
            int _calculateddistance = 0;

            
            // Loop through the database results and populate the view model
            foreach (var item in DbResults)
            {
                if (item.SkiArea?.Latitude != 0 && item.SkiArea?.Longitude != 0)
                {
                    _calculateddistance = (int)DistanceFromRepository.CalculateDistance(shopdata?.Latitude ?? 0, shopdata?.Longitude ?? 0,
                                                                                        item.SkiArea?.Latitude ?? 0, item.SkiArea?.Longitude ?? 0);

                    if (_calculateddistance <= _distance)
                    {
                        var _viewModel = new EventListViewModel
                        {
                           
                            // Ski Area Data
                            Name = item.SkiArea?.Name.ToString() ?? "Not Set",
                            Address = item.SkiArea?.Address?.ToString() ?? "Not Set",
                            City = item.SkiArea?.City ?? "Not Set",
                            State = item.SkiArea?.State ?? "ZZ",
                            Zip = item.SkiArea?.Zip ?? "Not Set",
                            Url = item.SkiArea?.Url ?? "Not Set",
                            SkiAreaTypeName = item.SkiArea?.SkiAreaType?.Name ?? "Not Set",

                            // Ski Event Data
                            EventId = item.EventId,
                            EventName = item.Name,
                            EventSubName = item.SubName,
                            EventTypeName = item.EventType?.Label ?? "",
                            EventDisciplineName = item.EventDiscipline?.Name ?? "",
                            Date = item.Date,
                            StartTime = item.StartTime,
                            Comments = item.Comments
                        };

                         // Add the view model instance to the return model list
                         _returnModel.Add(_viewModel);

                    }

                }
               
            }

            return _returnModel;

        }

        public async Task<SkiShop?> GetShopDetails(Guid ShopGuid)
        {


            var shopdata = await (from skiShop in _context.SkiShop
                                  where skiShop.ShopIdGuid == ShopGuid
                                  select skiShop).FirstOrDefaultAsync();

            if (shopdata == null)
            {
                throw new Exception("Ski Shop not Found");
            }

            return shopdata;
        }




        public async Task<WaxRecommendationViewModel> WaxRecommendationByEventId(int EventId)
        {
                        
            WaxRecommendationViewModel _results;

            _results = await _recommendationResultsRepository.WaxRecByEventId(EventId);

            return (_results);

        }

        public async Task<WaxRecommendationViewModel> WaxRecommendationByZipCode(string ZipCode, string SearchDate)
        {

            WaxRecommendationViewModel _results;

            _results = await _recommendationResultsRepository.WaxRecByZipCode(ZipCode, SearchDate);

            return (_results);

        }

        public async Task<WaxRecommendationViewModel> WaxRecommendationByCityState(string City, string State, string SearchDate)
        {

            WaxRecommendationViewModel _results;

            _results = await _recommendationResultsRepository.WaxRecByCityState(City, State, SearchDate);

            return (_results);


        }


        public async Task<WaxServiceRequest> WaxRecByCityStateDebug(string City, string State, string SearchDate)
        {

            return (await _recommendationResultsRepository.Debug(City, State, SearchDate));


        }

        public Task<bool> ZipCodeExist(string zipCode) =>
            _context.GeoCode.AnyAsync(E => E.ZipCode == zipCode);

        public async Task<bool> CityStateExist(string _city, string _state)
        {
            var GeoData = await _context.GeoCode
                                 .Where(E => E.City.ToUpper() == _city
                                  && E.StateNameShort.ToUpper() == _state
                                  ).FirstOrDefaultAsync();

            if (GeoData != null)
            {
                return true;
            }
            else 
            {
                return false;
            }

        }

    }
}
