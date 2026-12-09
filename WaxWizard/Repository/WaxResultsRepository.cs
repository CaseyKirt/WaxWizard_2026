using Microsoft.EntityFrameworkCore;
using WaxWizard.Data;
using WaxWizard.Helpers;
using WaxWizard.Interfaces;
using WaxWizard.ViewModels;
using Wax_Wizard;
using WaxWizard.Models;
using WaxWizard_Service.Request;
using WaxWizard_Service.Response;
using System.Data;
 

namespace WaxWizard.Repository
{
    public class WaxResultsRepository : IWaxRecommendationResultsRepository
    {
        private readonly ApplicationDbContext _context;
        private IpAddressFromContext _ipAddressHelper;
        private HttpContext? _httpContext;
        private readonly DateOnly _defaultRaceDate = DateOnly.Parse("1/1/1970");
        private WaxRecommendationViewModel _WaxRecModel;  // Data to pass back to UI
        public WaxServiceRequest _request;  // Data for request
        public ServiceEntry _waxwizardservice; 
        public EventWaxRecResults Data4VM;         // Wax Recommendation Results
        private GeoLocateRepository _geolookupinDB;
        private  ResultsCacheRepository _resultscache;
        public GeoCode _geodata;
        private ResultsToViewModelMap _vmmapper;
        internal EventQueryViewModel _eventdataset;
        string _jsondata = string.Empty;
        public EventRequestLogModel _eventrequest;
        private GeoLocateRepository _georepo;


        public WaxResultsRepository(ApplicationDbContext context, IHttpContextAccessor? httpContextAccessor)
        {
            _request = new WaxServiceRequest();
            _WaxRecModel = new WaxRecommendationViewModel();
            _context = context;
            _ipAddressHelper = new IpAddressFromContext();
            _httpContext = httpContextAccessor?.HttpContext;
            _request = new WaxServiceRequest();
            _waxwizardservice = new ServiceEntry(_request);
            _geolookupinDB = new GeoLocateRepository(context);
            _geodata = new GeoCode();
            _resultscache = new ResultsCacheRepository(context);
            _vmmapper = new ResultsToViewModelMap();
            _eventdataset = new EventQueryViewModel();
            Data4VM = new EventWaxRecResults();
            _eventrequest = new EventRequestLogModel();
            _georepo = new GeoLocateRepository(context);
        }

        public async Task<WaxRecommendationViewModel> WaxRecByEventId(int EventId)
        {
            _request._location.Event ??= new global::WaxRequest.Event();
            _request._location.Event.EventId = EventId;

            // Copy the event display properties from the database into the return model
            // Gathers Long, Lat, Time Zone, WxStation, WxOffice
            _eventdataset = await QueryEventDataEventID(EventId)
                ?? throw new KeyNotFoundException($"No ski event with id {EventId}.");

            // map event display properties to objects (Weather, Wax Request, Return View Model)
              _vmmapper.MapEventData(_eventdataset, _request, _WaxRecModel);

            return await ProcessRequest();

        }

        public async Task<WaxRecommendationViewModel> WaxRecByCityState(string City, string State, string? SearchDate)
        {
            // This is called from the UI as an Ad - Hoc Query so there is no event associated with it
            // We need a location of City and State to pass to google to get the long lat
            // We need a date and time to parse the NWS data
            // We do need some additional data like Discipline(Alpine / Nordic)

            _request._adhocsearch = SearchDate ?? string.Empty;
            _request._location.City = City ?? "HAMEL"; 
            _request._location.State = State ?? "MN";

            // map event display properties to objects (Weather, Wax Request, Return View Model)
              _vmmapper.MapAdHocEventData(_eventdataset, _request, _WaxRecModel);

            return await ProcessRequest();

        }

        public async Task<WaxRecommendationViewModel> WaxRecByZipCode(string ZipCode, string SearchDate)
        {
            _request._adhocsearch = SearchDate ?? string.Empty;
            _request._location.Zip = ZipCode ?? "55340";
            
            // use the zip code to locate the city and state then run this as a city state query
            _geodata.ZipCode = _request._location.Zip;


            // Look up and see if we have Long Lat in our DB
            // must call this after we pass city & state to the WaxServiceRequest Object

            if (await _georepo.LookUpGeoDataByZipCode(_request) != true) 
            {
                { throw new Exception("There was an error looking up zip code data"); }
            }

            return await WaxRecByCityState(_request._location.City!, _request._location.State!, SearchDate);

        }
        

        public async Task<WaxServiceRequest> Debug(string City, string State, string? SearchDate)
        {
            // This is called from the UI as an Ad - Hoc Query so there is no event associated with it
            // We need a location of City and State to pass to google to get the long lat
            // We need a date and time to parse the NWS data
            // We do need some additional data like Discipline(Alpine / Nordic)

            // map event display properties to objects (Weather, Wax Request, Return View Model)
            _request._adhocsearch = SearchDate ?? string.Empty;
            _request._location.City = City ?? "HAMEL";
            _request._location.State = State ?? "MN";
            _request.WXDebug = false;

               _vmmapper.MapAdHocEventData(_eventdataset, _request, _WaxRecModel);

            return await ProcessRequestDebug();
        }


        public async Task<WaxRecommendationViewModel> ProcessRequest()
        {
            // Log the request, push a bunch of data from the view model into the EventLogModel
            if (await SaveRequestParameters() != true)
            { throw new Exception("There was an error logging request"); }

            // Check Cache here 
            if (await GetFromCache(_request) == true)
            {
                // Cache Hit Returned Cached Model Data. The cache is keyed to the hour, so the
                // saved page may be for 9:00 when 9:15 was asked: show the time actually asked for.
                if (_request._location.Event?.EventStartTime is TimeOnly askedStart)
                {
                    _WaxRecModel.EventTime = askedStart.ToString("h:mm tt");
                }
                return _WaxRecModel;
            }

            // Look up and see if we have Long Lat in our DB
            // must call this after we pass city & state to the WaxServiceRequest Object
            
            if(await _georepo.LookUpGeoDataByCityState(_request) != true)
            {
                { throw new Exception("There was an error looking up Latitude and Longitude data"); }
            }


            // Office and Station should be set in the object by now. 
            // Hand off processing to Wax Wizard Service
            Data4VM = await _waxwizardservice.CreateRecomendation(_request);

            // Map wax recommendation to the return view model                      
            _vmmapper.MapWaxData(Data4VM, _WaxRecModel);

            // Map weather data to the return view model
            _vmmapper.MapWeatherData(_request, _WaxRecModel);

            // The scorecard (votes and reasons) drives the verdict line on the results page
            _WaxRecModel.ScorecardResults = _request.SimulationResults;

            //cache results for an hour
            await AddToCache();

            // View Model Data
            return _WaxRecModel;


        }

        public async Task<WaxServiceRequest> ProcessRequestDebug()
        {
            // Log the request, push a bunch of data from the view model into the EventLogModel
            if (await SaveRequestParameters() != true)
            { throw new Exception("There was an error logging request"); }


            // Look up and see if we have Long Lat in our DB
            // must call this after we pass city & state to the WaxServiceRequest Object

            if (await _georepo.LookUpGeoDataByCityState(_request) != true) 
            {
                { throw new Exception("There was an error looking up Latitude and Longitude data"); }
            }

            // Hand off processing to Wax Wizard Service
            Data4VM = await _waxwizardservice.CreateRecomendation(_request);

            // Map wax recommendation to the return view model                      
            _vmmapper.MapWaxData(Data4VM, _WaxRecModel);

            // Map weather data to the return view model
            _vmmapper.MapWeatherData(_request, _WaxRecModel);

            //cache results for an hour
            await AddToCache();
            
            // Return object so we can dump it to text in debug windows
            // We are really just validating the weather data
            return _request;
        
        }


        public async Task<EventQueryViewModel?> QueryEventDataEventID(int EventId)
        {
            var eventModel = await _context.SkiEvents
          .Include(s => s.EventDiscipline)
          .Include(a => a.EventType)
          .Include(s => s.SkiArea)
          .ThenInclude(f => f!.SkiAreaType)
          .Where(s => s.EventId == EventId)
          // This projection runs as SQL: a missing SkiArea/Discipline/Type gives nulls, not a crash,
          // so the ! operators below only quiet the compiler.
          .Select(e => new EventQueryViewModel()
          {
              SkiAreaName = e.SkiArea!.Name,
              EventID = e.EventId,
              EventName = e.Name,
              EventNameSub = e.SubName,
              SkiAreaCity = e.SkiArea!.City ?? "",
              SkiAreaState = e.SkiArea!.State ?? "",
              EventDiscipline = e.EventDiscipline!.Name,  // Assuming EventDiscipline has a Name property
              EventTypeName = e.EventType!.Name,         // Assuming EventType has a Name property
              EventDate = e.Date,
              EventTime = e.StartTime,
              SkiAreaTimeZone = e.SkiArea!.TimeZone,
              WXStation = e.SkiArea!.WXStation,
              Latitude = e.SkiArea!.Latitude,
              Longitude = e.SkiArea!.Longitude,
              WXOffice = e.SkiArea!.WXOffice
            })
          .FirstOrDefaultAsync();

            return eventModel;

        }

        private async Task<bool> SaveRequestParameters()
        {
            _eventrequest.IPAddress     = _ipAddressHelper.GetClientIpAddress(_httpContext);
            _eventrequest.SkiAreaName   = _request._location?.Name?.ToString() ?? "";
            _eventrequest.EventName     = _request._location?.Event?.Name?.ToString() ?? "";
            _eventrequest.SubName       = _request._location?.Event?.SubName?.ToString() ?? "";
            _eventrequest.EventDate     = _request._location?.Event?.EventDate ?? DateOnly.FromDateTime(DateTime.Now);        //.Value Property: Directly accesses the value of a nullable type if it is not null.
            _eventrequest.EventTime     = _request._location?.Event?.EventStartTime ?? new TimeOnly(12,0,0);
            _eventrequest.EventID       = (Int32)(_request._location?.Event?.EventId ?? 0);

            await _context.AddAsync(_eventrequest);
            await _context.SaveChangesAsync();

            return true;
        }

        private async Task AddToCache()
        {
            _jsondata = System.Text.Json.JsonSerializer.Serialize(_WaxRecModel, WaxWizard.Helpers.JsonDefaults.Options);

            await _resultscache.CacheJsonData(_request, _jsondata);

        }

        private async Task<bool> GetFromCache(WaxServiceRequest _request)
        { 
        
            string _jsonfromcache = string.Empty;

            _jsonfromcache = await _resultscache.QueryCache(_request);

            if (_jsonfromcache == "NOTFOUND")
            {
                return false;
            }
            else
            {
                var cached = System.Text.Json.JsonSerializer.Deserialize<WaxRecommendationViewModel>(_jsonfromcache, WaxWizard.Helpers.JsonDefaults.Options);
                if (cached is null) return false;   // unreadable cache row: treat as a miss

                _WaxRecModel = cached;
                return true;
            }
             
        }

    }
}

