using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Wax_Wizard.Model;
using Scorecard.Model;
using WaxWizard.Data;
using WaxWizard.Repository;
using WaxWizard.ViewModels;

namespace WaxWizard.Controllers
{

    [Route("Simulation")]
    public class SimulationController : Controller
    {
        public readonly ApplicationDbContext _context;

        public SimulationController(ApplicationDbContext context) 
        { 
        _context = context;
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult Index([FromQuery] ScorecardManualModel? inputs)
        {
            PopulateSelectLists();

            // "Adjust inputs" on the results page comes back here with the last run's values in the query string.
            // A first visit starts from a cold, dry day: 5°F, 70% humidity, no new snow.
            var model = Request.Query.Count > 0 && inputs is not null
                ? inputs
                : new ScorecardManualModel { Temperature = 5, TemperatureDuringEvent = 5, Humidity = 70, WarmestTemp72HoursBefore = 10 };
            ModelState.Clear();
            return View("~/Views/Simulation/Simulator.cshtml", model);
        }


        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> RunSimulation(int EventType, int Discipline, int RecType,

        int Temperature, int Humidity, bool EnvironmentalFriction, 
        
        int TemperatureDuringEvent, bool EventSize,bool ManMadeSnow, 
        
        decimal SnowDuringEvent, decimal Snow4HoursBefore, decimal Snow8to4HoursBefore,

        decimal Snow24to8HoursBefore, decimal Snow48to25HoursBefore, decimal Snow72to48HoursBefore, 
        
        int TempSwing, int ColdestTemp8HoursBefore, int Sky, bool ShadedCourse, TimeOnly? EventStartTime,
        int? WarmestTemp72HoursBefore, bool SustainedWind, bool WindGusts, bool ClearNightBefore, bool RainDuringEvent, bool IcyTrack)

        {
            ScorecardManualModel _model = new ScorecardManualModel();

            // Fill the model even when validation fails, so the form comes back with what was typed.
            {
                _model.Temperature = Temperature;
                _model.Humidity = Humidity;
                _model.EnvironmentalFriction = EnvironmentalFriction;
                _model.Discipline = (RaceDisciplines)Discipline;
                _model.EventType = (EventTypes)EventType;
                _model.RecType = (WaxRecType)RecType;
                _model.TemperatureDuringEvent = TemperatureDuringEvent;
                _model.EventSize = EventSize;
                _model.ManMadeSnow = ManMadeSnow;
                _model.SnowDuringEvent = SnowDuringEvent;
                _model.Snow4HoursBefore = Snow4HoursBefore;
                _model.Snow8to4HoursBefore = Snow8to4HoursBefore;
                _model.Snow24to8HoursBefore = Snow24to8HoursBefore;
                _model.Snow48to25HoursBefore = Snow48to25HoursBefore;
                _model.Snow72to48HoursBefore = Snow72to48HoursBefore;
                _model.ColdestTemp8HoursBefore = ColdestTemp8HoursBefore;
                _model.Sky = Enum.IsDefined(typeof(SkyCondition), Sky) ? (SkyCondition)Sky : SkyCondition.Overcast;
                _model.ShadedCourse = ShadedCourse;
                _model.EventStartTime = EventStartTime ?? new TimeOnly(10, 0);
                _model.WarmestTemp72HoursBefore = WarmestTemp72HoursBefore ?? Math.Max(Temperature, TemperatureDuringEvent);
                _model.SustainedWind = SustainedWind;
                _model.WindGusts = WindGusts;
                _model.ClearNightBefore = ClearNightBefore;
                _model.RainDuringEvent = RainDuringEvent;
                _model.IcyTrack = IcyTrack;

                if (Temperature == TemperatureDuringEvent)
                    { _model.TempSwing = eTempTrend.stable; }
                else if (Temperature < TemperatureDuringEvent)
                    { _model.TempSwing = eTempTrend.rising; }
                else
                    { _model.TempSwing = eTempTrend.sinking; }
                                
                ViewBag.ScorecardManualModel = _model;
            }

            if (!ModelState.IsValid)
            {
                // Repopulate SelectLists if validation fails
                PopulateSelectLists();

                // Return the form with validation errors and the input model
                return View("~/Views/Simulation/Simulator.cshtml", _model);
            }

            SimulationRepository simulationRepository = new SimulationRepository();
            
            WaxRecommendationViewModel _results;

            _results = await simulationRepository.WaxRecSimulation(_model);
 
            return View("~/Views/Simulation/Response.cshtml", _results);
        }


        private void PopulateSelectLists()
        {
            
            ViewBag.EventType = new SelectList(Enum.GetValues(typeof(Wax_Wizard.Model.EventTypes))
                       .Cast<Wax_Wizard.Model.EventTypes>()
                       .Select(x => new { Id = (int)x, Name = x.ToString() }), "Id", "Name");


            ViewBag.Discipline = new SelectList(Enum.GetValues(typeof(RaceDisciplines))
                       .Cast<RaceDisciplines>()
                       .Select(x => new { Id = (int)x, Name = x.ToString() }), "Id", "Name");


            ViewBag.RecTypes = new SelectList(Enum.GetValues(typeof(WaxRecType))
                       .Cast<WaxRecType>()
                       .Select(x => new { Id = (int)x, Name = Capitalize(x.ToString()) }), "Id", "Name");

            ViewBag.Sky = new SelectList(Enum.GetValues<SkyCondition>()
                       .Select(x => new { Id = (int)x, Name = x.Label() }), "Id", "Name");
        }

        // The enum names are lower case (recreational, amateur, pro); show them as "Recreational" etc.
        private static string Capitalize(string name) =>
            name.Length == 0 ? name : char.ToUpperInvariant(name[0]) + name[1..];

        

    }
}
