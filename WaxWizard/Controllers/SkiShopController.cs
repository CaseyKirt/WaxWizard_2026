using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WaxWizard.Data;
using WaxWizard.Models;
using WaxWizard.Repository;
using WaxWizard.Helpers;
using WaxWizard.Interfaces;
using Microsoft.AspNetCore.Authorization;

namespace WaxWizard.Controllers
{
 
    public class SkiShopController : Controller
    {
        private SkiShopRepository skiShopRepository;
        private readonly ApplicationDbContext _context;
        private readonly States _states;

        public SkiShopController(ApplicationDbContext context)
        {
            _context = context;
            skiShopRepository = new SkiShopRepository(_context);
            _states = new States();
        }

        // GET: SkiShop
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Index(string sortOrder, string currentFilter, string searchString, int? pageNumber)
        {

            ViewBag.Title = "Ski Shops";
            ViewBag.CurrentSort = sortOrder;
            ViewBag.CurrentFilter = searchString;

            var skiShops = await skiShopRepository.GetListAsync(sortOrder, searchString, currentFilter, pageNumber ?? 1);
            
            return View(skiShops);

        }


        // GET: SkiShop/Details/5
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Details(int? id)
        {

            setviewbag();

            ViewBag.Title = "Create";

            var skiShops = await skiShopRepository.GetShopByIDAsync(id ?? 0);

           return View(skiShops);
        }

        // GET: SkiShop/Create
        [Authorize]
        [HttpGet]
        public IActionResult Create()
        {
            setviewbag();

            return View();
        }


        // POST: SkiShop/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
 
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        
        public async Task<IActionResult> Create([Bind("ShopId,CreateDate,ShopName,Type,Address1,Address2," +
            "                                         City,StateShort,Zip,Country,Phonenumber,EmailAddress," +
            "                                         Url,Latitude,Longitude,LogoImageData,EventDistance")] SkiShop skiShopModel)
        {
            setviewbag();

            if (skiShopModel.LogoImageData != null && skiShopModel.LogoImageData.Length > 0)
            {
                using (var memoryStream = new MemoryStream())
                {
                    await skiShopModel.LogoImageData.CopyToAsync(memoryStream);
                    skiShopModel.LogoImage = memoryStream.ToArray();
                    skiShopModel.LogoImageContentType = skiShopModel.LogoImageData.ContentType; // Save content type
                }
            }

            if (ModelState.IsValid)
            {
                if (await skiShopRepository.CreateSkiShop(skiShopModel) == true)
                {
                    return RedirectToAction(nameof(Index));
                }
            }
            return View(skiShopModel);
        }

        // GET: SkiShop/Edit/5
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
           
            setviewbag();


            var skiShopModel = await skiShopRepository.GetShopByIDForEdit(id ?? 0);
            
            if (skiShopModel == null)
            {
                throw new Exception("No id supplied for edit operation");
            }
            
            return View(skiShopModel);
        }

 
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        
        public async Task<IActionResult> Edit([Bind("ShopId,CreateDate,ShopName,Type,Address1,Address2," +
                                                    "City,StateShort,Zip,Country,Phonenumber,EmailAddress," +
                                                    "Url,Latitude,Longitude,LogoImageData, EventDistance")] SkiShop skiShopModel)
        {
            setviewbag();

            if (skiShopModel.ShopId == 0)
            {
                throw new Exception("Id was not passed to Edit function");
            }
            if (skiShopModel.LogoImageData != null && skiShopModel.LogoImageData.Length > 0)
            {
                using (var memoryStream = new MemoryStream())
                {
                    await skiShopModel.LogoImageData.CopyToAsync(memoryStream);
                    skiShopModel.LogoImage = memoryStream.ToArray();
                    skiShopModel.LogoImageContentType = skiShopModel.LogoImageData.ContentType; // Save content type
                }
            }

            if (ModelState.IsValid)
            {
                try
                {
                    await skiShopRepository.UpdateRecord(skiShopModel);
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!skiShopRepository.SkiShopModelExists(skiShopModel.ShopId))
                    {
                        throw new Exception("Database Error");
                    }
                    else
                    {
                        throw new Exception("Database Error");
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(skiShopModel);
        }

        // GET: SkiShop/Delete/5
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                throw new Exception("Id not supplied to delete operation");
            }
            
             var skiShopModel = await skiShopRepository.DeleteRecord(id ?? 0);

            if (skiShopModel == null)
            {
                throw new Exception("Record not found");
            }

            skiShopModel.ShopId = id ?? 0;

            return View(skiShopModel);
        }

        // POST: SkiShop/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize]
        
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (await skiShopRepository.DeleteConfirmed(id))
            {
                return RedirectToAction(nameof(Index));
            }
            else
            {
                throw new Exception("Delete operation failed");
            }

        }

        private void setviewbag()
        {
            // Convert ShopTypes enum to a list of select items
            ViewBag.SkiShopTypes = new SelectList(Enum.GetValues(typeof(ShopTypes)).Cast<ShopTypes>());
            ViewBag.States = _states.StatesListAllShortName();  
        }
 
    }
}
