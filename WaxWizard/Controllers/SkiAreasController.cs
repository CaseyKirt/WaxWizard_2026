using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WaxWizard.Data;
using WaxWizard.Models;
using WaxWizard.Helpers;
using Microsoft.AspNetCore.Authorization;
using WaxWizard.Repository;
using WaxWizard.Interfaces;
using WaxWizard.Data.Enum;

namespace WaxWizard.Controllers
{
    public class SkiAreasController : Controller
    {
        public readonly ApplicationDbContext _context;
        public readonly ISkiAreaRepository _skiAreaRepository;

        public SkiAreasController(ISkiAreaRepository skiAreaRepository, ApplicationDbContext context)
        {
            _context = context;

            _skiAreaRepository = skiAreaRepository;
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Index(string sortOrder, string currentFilter, string searchString, int? pageNumber)
        {

            ViewBag.Title = "Ski Areas";
            ViewBag.CurrentSort = sortOrder;
            ViewBag.CurrentFilter = searchString;

            return View(await _skiAreaRepository.GetSkiAreaPage(sortOrder, searchString, currentFilter, pageNumber ?? 1));

        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Details(int? SkiAreaId)
        {
            if (SkiAreaId == null)
            {
                return NotFound();
            }

            SkiAreas? _SAM = await _skiAreaRepository.Details(SkiAreaId);
            if (_SAM is null)
            {
                return NotFound();
            }

            return View(_SAM);

        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Create()
        {

            // Go to the database and pull back the values for ski area types since we are not
            // pulling from enums

            ViewBag.SkiAreasTypes = new SelectList(await _context.SkiAreasTypes.ToListAsync(), "Id", "Label");
            ViewBag.Title = "Create";

            return View();
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Edit(int? SkiAreaId)
        {
            ViewBag.SkiAreasTypes = new SelectList(await _context.SkiAreasTypes.ToListAsync(), "Id", "Label");
            ViewBag.Title = "Edit";

            SkiAreaViewModel _mySkiArea = await _skiAreaRepository.Edit(SkiAreaId);

            return View(_mySkiArea);
        }


 
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> Create([Bind("Id,Name,Address,City,State,Zip,Url,SkiAreaTypeID")] SkiAreas skiAreasModel)
       // public async Task<IActionResult> Create(SkiAreasModel skiAreasModel)
        {
            if (ModelState.IsValid)
            {
                skiAreasModel.CreateDate = DateTime.Now;
                await _skiAreaRepository.Create(skiAreasModel);
                return RedirectToAction(nameof(Index));
            }

            // if model is invalid then reset the UI and try again.
            ViewBag.SkiAreasTypes = new SelectList(await _context.SkiAreasTypes.ToListAsync(), "Id", "Label");
            ViewBag.Title = "Create";

            return View(skiAreasModel);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> Edit([Bind("SkiAreaId,Name,Address,City,State,Zip,Url,SkiAreaTypeID, CreateDate")] SkiAreaViewModel _skiAreaViewModel)
        {

         
             await _skiAreaRepository.EditUpdate(_skiAreaViewModel);
            
            ViewBag.SkiAreasTypes = new SelectList(await _context.SkiAreasTypes.ToListAsync(), "Id", "Label");
            ViewBag.Title = "Edit";

            return RedirectToAction("Details", "SkiAreas", new { SkiAreaId = _skiAreaViewModel.SkiAreaId.ToString() });
                       
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Delete(int SkiAreaId)
        {

            if (SkiAreaId.Equals(null))
            {
                return NotFound();
            }
            SkiAreaViewModel skiAreasViewModel = new();

            skiAreasViewModel = await _skiAreaRepository.Delete(SkiAreaId);

            return View(skiAreasViewModel);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> DeleteConfirmed(int SkiAreaId)
        {
             if (await _skiAreaRepository.DeleteConfirmed(SkiAreaId) == true)
            { return RedirectToAction(nameof(Index)); }
            else
            { return RedirectToAction("Index", "/SkiArea/"); }
        }


        private bool SkiAreasModelExists(int SkiAreaId)
        {
            return _context.SkiAreas.Any(e => e.SkiAreaId == SkiAreaId);
        }
    }
}
