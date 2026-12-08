
using Microsoft.EntityFrameworkCore;
using WaxWizard.Data;
using WaxWizard.Helpers;
using WaxWizard.Interfaces;
using WaxWizard.Models;
using WaxWizard.ViewModels;

namespace WaxWizard.Repository
{
    public class SkiEventRepository : ISkiEventRepository
    {
        private readonly ApplicationDbContext _context;

        public SkiEventRepository(ApplicationDbContext context)
        {
            _context = context;
        }


        public async Task<IEnumerable<SkiEvents>> GetEventsListAsync(int? Days)
            // return a list of all events
            // pass in an int that will limit the results to be from today to a point in the future
        {
            int _days = 0;

            if (Days == 0 || Days == null) 
            { _days = 9; } //default view window
            else 
            { _days = Days.GetValueOrDefault(); }

            DateOnly _startdateonly = DateOnly.FromDateTime(DateTime.UtcNow);
            DateOnly _enddateonly = _startdateonly.AddDays(_days);                            
          
            var applicationDbContext = _context.SkiEvents.Include(s => s.EventDiscipline)
                                                              .Include(s => s.EventType)
                                                              .Include(s => s.SkiArea)
                                                              .OrderBy(s=> s.Date)
                                                              .Where(s => s.Date >= _startdateonly && s.Date <= _enddateonly);

            return await applicationDbContext.ToListAsync();

        }

        public async Task<IEnumerable<SkiEvents>> GetEventsListAsync()
        // return a list of all events
        // pass in an int that will limit the results to be from today to a point in the future
        {
            int _days = 9;//default view window
            
            DateOnly _startdateonly = DateOnly.FromDateTime(DateTime.UtcNow);
            DateOnly _enddateonly = _startdateonly.AddDays(_days);

            var applicationDbContext = _context.SkiEvents.Include(s => s.EventDiscipline)
                                                              .Include(s => s.EventType)
                                                              .Include(s => s.SkiArea)
                                                              .OrderByDescending(s => s.Date)
                                                              .Where(s => s.Date >= _startdateonly && s.Date <= _enddateonly);

            return await applicationDbContext.ToListAsync();

        }

        public async Task<SkiEvents> GetEventDetails(int id)
        {
            SkiEvents? _skiEventsModel = new SkiEvents();

            _skiEventsModel = await _context.SkiEvents
                .Include(s => s.EventDiscipline)
                .Include(s => s.EventType)
                .Include(s => s.SkiArea)
                .FirstOrDefaultAsync(m => m.EventId == id);

            if (_skiEventsModel != null)
            { return (_skiEventsModel); }
            else
            { throw new Exception("Return object is null"); }
           
        }

        public async Task<SkiEvents> GetEventToEdit(int id)
        {
            return (await GetEventDetails(id));
        }

        public async Task<SkiEvents> GetEventToDelete(int id)
        {
            return (await GetEventDetails(id));
        }

        public async Task<bool> UpdateEventData(SkiEvents _skieventmodel)
        {
            _context.Update(_skieventmodel);
             await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> SaveEventCreateData(SkiEvents _skieventmodel)
        {
            _skieventmodel.EventGuid = Guid.NewGuid();
            _context.Add(_skieventmodel);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteEvent(int id)
        {
            var skiEventsModel = await _context.SkiEvents.FindAsync(id);
            if (skiEventsModel != null)
            {
                _context.SkiEvents.Remove(skiEventsModel);
            }

            await _context.SaveChangesAsync();
            
            return true;
        }

        public async Task<PaginatedList<SkiEvents>> GetSkiEventsPage(string sortOrder, string searchString, string currentFilter, int pageNumber)
        {
            // Sort order which column to sort on
            // searchString = the name of the ski area to filter on
            // currentfilter = 

            int pageSize = 15  ;

            if (searchString != null)
            {
                pageNumber = 1;
            }
            else
            {
                searchString = currentFilter;
            }

            
            //var _skievents = from skiEvent in _context.SkiEventsModel
            //                 select skiEvent;

            var _skievents = from skiArea in _context.SkiEvents
                            .Include(skiArea => skiArea.SkiArea)
                            .Include(skiArea => skiArea.EventDiscipline)
                            .Include(SkiArea => SkiArea.EventType)
                            select skiArea;
             

            if (!String.IsNullOrEmpty(searchString))
            {
                _skievents = _skievents.Where(_skievents => _skievents.Name.Contains(searchString));

            }

            switch (sortOrder)
            {
                case "name":
                    _skievents = _skievents.OrderBy(_skievents => _skievents.Name);
                    break;

                case "name_desc":
                    _skievents = _skievents.OrderByDescending(_skievents => _skievents.Name);
                    break;

                default:
                    _skievents = _skievents.OrderBy(_skievents => _skievents.Date);
                    break;
            }

            return await PaginatedList<SkiEvents>.CreateAsync(_skievents.AsNoTracking(), pageNumber, pageSize);
        }

         

    }
}
