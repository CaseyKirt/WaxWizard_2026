using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WaxWizard.Data;
using WaxWizard.Interfaces;
using WaxWizard.Models;


namespace WaxWizard.Controllers
{
    public class SkiEventsController : Controller
    {
        private readonly ApplicationDbContext _context;
  
        public ISkiEventRepository _skiEventsRepository;

        public SkiEventsController(ISkiEventRepository SkiEventRepository, ApplicationDbContext context)
        {
            _context = context;
            _skiEventsRepository = SkiEventRepository;
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Index(string sortOrder, string currentFilter, string searchString, int? pageNumber)
        {

            ViewBag.Title = "Ski Events";
            ViewBag.CurrentSort = sortOrder;
            ViewBag.CurrentFilter = searchString;

            return View(await _skiEventsRepository.GetSkiEventsPage(sortOrder, searchString, currentFilter, pageNumber ?? 1));

        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
           return View(await _skiEventsRepository.GetEventDetails(id));      
        }

        [Authorize]
        [HttpGet]
        public IActionResult Create()
        {
           //build out select lists from look up tables
           ViewData["EventDisciplineId"] = new SelectList(_context.EventDisciplines, "Id", "Label");
           ViewData["EventTypeId"] = new SelectList(_context.EventTypes, "Id", "Label");
           ViewData["SkiAreaId"] = HttpContext.Request.Query["SkiAreaId"].ToString();

           return View();
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Edit(int EventId)
        {
            SkiEvents _skieventsmodel = new SkiEvents();
            _skieventsmodel = await _skiEventsRepository.GetEventToEdit(EventId);

            //build out select lists from look up tables
            ViewData["EventDisciplineId"] = new SelectList(_context.EventDisciplines, "Id", "Label", _skieventsmodel.EventDisciplineId);
            ViewData["EventTypeId"] = new SelectList(_context.EventTypes, "Id", "Label", _skieventsmodel.EventTypeId);
            ViewData["SkiAreaId"] = new SelectList(_context.SkiAreas, "Id", "Name", _skieventsmodel.SkiAreaId);

            return View(_skieventsmodel);
        }


        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Delete(int EventId)
        {
            SkiEvents _skieventsmodel = new SkiEvents();
            _skieventsmodel = await _skiEventsRepository.GetEventToDelete(EventId);
            return View(_skieventsmodel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> Edit(SkiEvents skiEventsModel)
        {
            await _skiEventsRepository.UpdateEventData(skiEventsModel);
            return RedirectToAction("Details", "SkiAreas", new { SkiAreaId = skiEventsModel.SkiAreaId.ToString() });
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> DeleteConfirmed(SkiEvents skiEventsModel)
        {
            await _skiEventsRepository.DeleteEvent(skiEventsModel.EventId);
            return RedirectToAction("Details", "SkiAreas", new { SkiAreaId = skiEventsModel.SkiAreaId.ToString()});
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> Create(SkiEvents skiEventsModel)
        {
            skiEventsModel.CreateDate = DateTime.Now;
            await _skiEventsRepository.SaveEventCreateData(skiEventsModel);
            return RedirectToAction("Details", "SkiAreas",new { SkiAreaId = skiEventsModel.SkiAreaId.ToString() });
        }

        private bool SkiEventsModelExists(int id)
        {
            return _context.SkiEvents.Any(e => e.SkiAreaId == id);
        }
    }
}
