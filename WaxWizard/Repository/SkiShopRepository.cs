using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WaxWizard.Data;
using WaxWizard.Helpers;
using WaxWizard.Interfaces;
using WaxWizard.Models;

namespace WaxWizard.Repository
{
    public class SkiShopRepository : ISkiShopRepository
    {
        private readonly ApplicationDbContext _context;
        private GeoLocateRepository _georepo;

        public SkiShopRepository(ApplicationDbContext context)
        {
            _context = context;
            _georepo = new GeoLocateRepository(context);
        }

        public async Task<List<SkiShop>> GetListAsync(string sortOrder, string searchString, string currentFilter, int pageNumber)
        {

            int pageSize = 15;

            if (searchString != null)
            {
                pageNumber = 1;
            }
            else
            {
                searchString = currentFilter;
            }


            //var skiShops = await _context.SkiShop.ToListAsync();
            //return skiShops;



            var skiShops = from SkiShop in _context.SkiShop
                           select SkiShop;

            if (!String.IsNullOrEmpty(searchString))
            {
                skiShops = skiShops.Where(skiShops => skiShops.ShopName.Contains(searchString));
            }

            switch (sortOrder)
            {
                case "name":
                    skiShops = skiShops.OrderBy(skiShops => skiShops.ShopName);
                    break;

                case "name_desc":
                    skiShops = skiShops.OrderByDescending(skiShops => skiShops.ShopName);
                    break;

                case "state":
                    skiShops = skiShops.OrderBy(skiShops => skiShops.StateShort);
                    break;
                case "state_desc":
                    skiShops = skiShops.OrderByDescending(skiShops => skiShops.StateShort);
                    break;
                              
                default:
                    skiShops = skiShops.OrderBy(skiShops => skiShops.ShopId);
                    break;
            }

            return await PaginatedList<SkiShop>.CreateAsync(skiShops.AsNoTracking(), pageNumber, pageSize);

        }

        public async Task<SkiShop> GetShopByIDAsync(int id)
        {
       
            var skiShopModel = await _context.SkiShop
                .FirstOrDefaultAsync(m => m.ShopId == id);

            if (skiShopModel != null)
            {
                return skiShopModel;
            }
            else
            {
                throw new Exception("Shop Id Not Found");
            }

        }

        public async Task<Boolean> CreateSkiShop(SkiShop skiShopModel)
        {
            // set default values in the model
            skiShopModel.CreateDate = DateTime.Now;
            skiShopModel.ShopIdGuid = Guid.NewGuid();

            GeoCode _GeoCode = new();

                _GeoCode.City = skiShopModel.City ?? "Not Set";
                _GeoCode.StateNameShort = skiShopModel.StateShort ?? "Not Set";
                _GeoCode.ZipCode = skiShopModel.Zip ?? "Not Set";

                await _georepo.LookUpGeoDataSkiAreaID(_GeoCode);
                skiShopModel.Longitude = _GeoCode.Longitude;   // stays null if the address lookup failed
                skiShopModel.Latitude = _GeoCode.Latitude;

            _context.Add(skiShopModel);
                await _context.SaveChangesAsync();
                return true;   
            
        }

        public async Task<SkiShop> GetShopByIDForEdit(int id)
        { 
            var skiShopModel = await _context.SkiShop.FindAsync(id);

            if (skiShopModel != null)
            {
                return skiShopModel;
            }
            else
            {
                throw new Exception("No ID supplied for Edit operation");
            }
        }

        public async Task<bool> UpdateRecord(SkiShop skiShopModel)
        {
            _context.Update(skiShopModel);
            await _context.SaveChangesAsync();
            return true;    
        }

        public async Task<SkiShop?> DeleteRecord(int Id)
        {
            var skiShopModel = await _context.SkiShop
            .FirstOrDefaultAsync(m => m.ShopId == Id);

            return skiShopModel;
        }

        public async Task<bool> DeleteConfirmed(int Id)
        {
            var skiShopModel = await _context.SkiShop.FindAsync(Id);
            if (skiShopModel != null)
            {
                _context.SkiShop.Remove(skiShopModel);
            }

            await _context.SaveChangesAsync();

            return true;

        }

        public bool SkiShopModelExists(int id)
        {
            return _context.SkiShop.Any(e => e.ShopId == id);
        }
    }
}
