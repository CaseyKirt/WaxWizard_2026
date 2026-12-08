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
        public IActionResult Index()
        {
            PopulateSelectLists();

            return View("~/Views/Simulation/Simulator.cshtml");
        }


        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> RunSimulation(int EventType, int Discipline, int RecType,

        int Temperature, int Humidity, bool EnvironmentalFriction, 
        
        int TemperatureDuringEvent, bool EventSize,bool ManMadeSnow, 
        
        int SnowDuringEvent, int Snow4HoursBefore,int Snow8to4HoursBefore,

        int Snow24to8HoursBefore, int Snow48to25HoursBefore, int Snow72to48HoursBefore, 
        
        int TempSwing, int ColdestTemp8HoursBefore)

        {
            ScorecardManualModel _model = new ScorecardManualModel();

            if (ModelState.IsValid)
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
                       .Select(x => new { Id = (int)x, Name = x.ToString() }), "Id", "Name");
        }

        

    }
}
