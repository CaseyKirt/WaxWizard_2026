using Microsoft.AspNetCore.Mvc;
using WaxWizard.Interfaces;
using WaxWizard.Models;
using WaxWizard.Repository;
using WaxWizard.ViewModels;

namespace WaxWizard.Controllers
{
   [Route("api/[controller]")]
   [ApiController]
    public class EventList7DayController : Controller
    {
        private readonly IEventList7DayRepository _eventList7DayRepository;
        // no dbcontext required since it is in the repository

        public EventList7DayController(IEventList7DayRepository eventList7DayRepository) 
        {
            _eventList7DayRepository = eventList7DayRepository;
        }

        [HttpGet]
        [ProducesResponseType(200, Type = typeof(IEnumerable<EventListViewModel>))]

        public IActionResult GetEventList7Day()
        {

            var EventList7DayViewModel = _eventList7DayRepository.GetEventList7Days();

            if (!ModelState.IsValid)
            { return BadRequest(ModelState); }
            else { return Ok(EventList7DayViewModel); }
                   
        }

    }
}
