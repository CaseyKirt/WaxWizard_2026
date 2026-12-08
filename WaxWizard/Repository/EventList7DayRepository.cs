using Microsoft.EntityFrameworkCore;
using WaxWizard.Data;
using WaxWizard.Interfaces;
using WaxWizard.Models;
using WaxWizard.ViewModels;

namespace WaxWizard.Repository
{
    public class EventList7DayRepository : IEventList7DayRepository
    {
        private readonly ApplicationDbContext _context;

        public EventList7DayRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        /*
         * Return the next 7 days of events from today to the caller as a list of type SkiEvent
         */
        public IEnumerable<EventListViewModel> GetEventList7Days()
        {
           int _days = 7;
 
            DateOnly _startdateonly = DateOnly.FromDateTime(DateTime.UtcNow);
            DateOnly _enddateonly = _startdateonly.AddDays(_days);

            EventListViewModel _viewModel = new EventListViewModel();
            List<EventListViewModel> _returnModel = new List<EventListViewModel>();

            var DbResults =  _context.SkiEvents.Include(s => s.EventDiscipline)
                      .Include(A => A.EventType)
                      .Include(s => s.SkiArea)
                      .ThenInclude(f => f.SkiAreaType)
                      .OrderBy(s => s.Date)
                      .Where(s => s.Date >= _startdateonly && s.Date <= _enddateonly).ToList();
            
            int i = 0;

            foreach (var item in DbResults)
            {
                _viewModel = new EventListViewModel();

                // Ski Area Data
                _viewModel.Name = item.SkiArea.Name.ToString();
                _viewModel.Address = item.SkiArea.Address.ToString();
                _viewModel.City = item.SkiArea.City;
                _viewModel.State = item.SkiArea.State;
                _viewModel.Zip = item.SkiArea.Zip;
                _viewModel.Url = item.SkiArea.Url;
                _viewModel.SkiAreaTypeName = item.SkiArea.SkiAreaTypeName;

                // Ski Event Data
                _viewModel.EventId = item.EventId;
                _viewModel.EventName = item.Name;
                _viewModel.EventSubName = item.SubName;
                _viewModel.EventTypeName = item.EventTypeName;
                _viewModel.EventTypeName = _context.EventTypes.Select(t => t.Label).ToString();

                //_context.EventTypes, "Id", "Label"

                _viewModel.EventDisciplineName = item.EventDisciplineName;
                _viewModel.Date = item.Date;
                _viewModel.StartTime = item.StartTime;
                _viewModel.Comments = item.Comments;

                // Add data to list
                _returnModel.Add(_viewModel);

                i++;
            }
                        
          
            return ((IEnumerable<EventListViewModel>)_returnModel);

        }


    }
}
