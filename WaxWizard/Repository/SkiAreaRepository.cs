using Microsoft.EntityFrameworkCore;
using WaxWizard.Data;
using WaxWizard.Interfaces;
using WaxWizard.Models;
using WaxWizard.Helpers;
using WaxWizard.Repository;
using NWS.WeatherDataService;
 



namespace WaxWizard.Repository
{
    public class SkiAreaRepository : ISkiAreaRepository
    {
        private readonly ApplicationDbContext _context;
        private GeoLocateRepository _georepo;

        public SkiAreaRepository(ApplicationDbContext context)
        {
            _context = context;
            _georepo = new GeoLocateRepository(context);
        }

        public async Task<PaginatedList<SkiAreas>> GetSkiAreaPage(string sortOrder, string searchString, string currentFilter, int pageNumber)
        {
            // Sort order which column to sort on
            // searchString = the name of the ski area to filter on
            // currentfilter = 

            int pageSize = 15;

            if (searchString != null)
            {
                pageNumber = 1;
            }
            else
            {
                searchString = currentFilter;
            }

            var skiAreas = from skiArea in _context.SkiAreas
                .Include(skiArea => skiArea.SkiAreaType)
                .Include(skiArea => skiArea.Events)
                           select skiArea;

            if (!String.IsNullOrEmpty(searchString))
            {
                skiAreas = skiAreas.Where(skiArea => skiArea.Name.Contains(searchString));
            }

            switch (sortOrder)
            {
                case "name":
                    skiAreas = skiAreas.OrderBy(skiArea => skiArea.Name);
                    break;

                case "name_desc":
                    skiAreas = skiAreas.OrderByDescending(skiArea => skiArea.Name);
                    break;

                case "state":
                    skiAreas = skiAreas.OrderBy(skiArea => skiArea.State);
                    break;

                case "state_desc":
                    skiAreas = skiAreas.OrderByDescending(skiArea => skiArea.State);
                    break;

                case "type":
                    skiAreas = skiAreas.OrderBy(skiArea => skiArea.SkiAreaType!.Name);
                    break;

                case "type_desc":
                    skiAreas = skiAreas.OrderByDescending(skiArea => skiArea.SkiAreaType!.Name);
                    break;

                case "eventsCount":
                    skiAreas = skiAreas.OrderBy(skiArea => skiArea.Events.Count);
                    break;

                case "eventsCount_desc":
                    skiAreas = skiAreas.OrderByDescending(skiArea => skiArea.Events.Count);
                    break;

                default:
                    skiAreas = skiAreas.OrderBy(skiArea => skiArea.SkiAreaId);
                    break;
            }

            return await PaginatedList<SkiAreas>.CreateAsync(skiAreas.AsNoTracking(), pageNumber, pageSize);
        }

        public async Task<SkiAreas?> Details(int? id)
        {

            if (id.Equals(null))
            {
                id = 1;
            }

            return (await _context.SkiAreas
                  .Include(skiArea => skiArea.SkiAreaType)
                  .Include(skiArea => skiArea.Events)
                  .ThenInclude(skiEvent => skiEvent.EventType)
                  .FirstOrDefaultAsync(m => m.SkiAreaId == id));

            // return (skiAreasModel);

        }

        public async Task<IEnumerable<SkiAreaTypes>> GetSkiAreaTypes()
        {
            return (await _context.SkiAreasTypes.ToListAsync());
        }

        public async Task<SkiAreaViewModel> Edit(int? id)
        {
            if (id == null)
            {
                id = 1;
            }

            SkiAreas? _skiarea = await Details(id);
            SkiAreaViewModel _savm = new SkiAreaViewModel();

            if (_skiarea != null)
            {
                _savm.SkiAreaId = _skiarea.SkiAreaId;
                _savm.Name = _skiarea.Name ?? "";
                _savm.Address = _skiarea.Address ?? "";
                _savm.City = _skiarea.City ?? "";
                _savm.State = _skiarea.State ?? "";
                _savm.Zip = _skiarea.Zip;
                _savm.Url = _skiarea.Url ?? "";
                _savm.SkiAreaType = _skiarea.SkiAreaType;
            }

            if (_skiarea?.CreateDate.HasValue == false)
            { _savm.CreateDate = DateTime.Now; }
            else { _savm.CreateDate = _skiarea?.CreateDate ??  DateTime.Now; }

            return (_savm);
        }


        public async Task<bool> EditUpdate(SkiAreaViewModel _skiarea)
        {
            SkiAreas _SAM = new();

            _SAM.SkiAreaId = _skiarea.SkiAreaId;
            _SAM.Name = _skiarea.Name;
            _SAM.Address = _skiarea.Address;
            _SAM.City = _skiarea.City;
            _SAM.State = _skiarea.State;
            _SAM.Zip = _skiarea.Zip;
            _SAM.Url = _skiarea.Url;
            _SAM.SkiAreaTypeID = _skiarea.SkiAreaTypeID;
            _SAM.CreateDate = _skiarea.CreateDate;

            _context.SkiAreas.Update(_SAM);

            // _context.Update(_skiarea);

            await _context.SaveChangesAsync();

            return true;

        }

        public async Task<bool> Create(SkiAreas skiAreasModel)
        {
            string _stationId = string.Empty;
            GeoCode _GeoCode = new();

            SkiAreaTypes _skiareatype = new SkiAreaTypes();


            _GeoCode.City = skiAreasModel.City ?? "Not Set";
            _GeoCode.StateNameShort = skiAreasModel.State ?? "Not Set";
            _GeoCode.ZipCode = skiAreasModel.Zip;

            // set the local wx station for this address
            await _georepo.LookUpGeoDataSkiAreaID(_GeoCode);

            skiAreasModel.WXStation = _GeoCode.WXStation ?? "Not Set";
            skiAreasModel.WXOffice = _GeoCode.WXOffice ?? "Not Set";
            if (_GeoCode.Longitude is null || _GeoCode.Latitude is null)
            {
                throw new InvalidOperationException($"Could not find coordinates for {skiAreasModel.City}, {skiAreasModel.State} {skiAreasModel.Zip}.");
            }
            skiAreasModel.Longitude = _GeoCode.Longitude.Value;
            skiAreasModel.Latitude = _GeoCode.Latitude.Value;
            skiAreasModel.TimeZone = _GeoCode.TimeZone;

            // set the country got a todo here
            skiAreasModel.Country = "USA";
            
            _context.Add(skiAreasModel);
            await _context.SaveChangesAsync();

            return true;


        }

        public async Task<SkiAreaViewModel> Delete(int id)
        {

            SkiAreaViewModel _skiareaviewmodel = new SkiAreaViewModel();

            _skiareaviewmodel = await Edit(id);

            return (_skiareaviewmodel);
        }

        public async Task<bool> DeleteConfirmed(int id)
        {

            var skiAreasModel = await _context.SkiAreas.FindAsync(id);
            if (skiAreasModel != null)
            {
                _context.SkiAreas.Remove(skiAreasModel);
            }

            await _context.SaveChangesAsync();

            return true;
        }


    }
}




