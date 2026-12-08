using WaxWizard.Helpers;
using WaxWizard.Models;
using WaxWizard.ViewModels;

namespace WaxWizard.Interfaces
{
    public interface ISkiEventRepository
    {

        Task<IEnumerable<SkiEvents>> GetEventsListAsync(int? id);
        Task<IEnumerable<SkiEvents>> GetEventsListAsync();
        Task<SkiEvents> GetEventDetails(int id);

        Task<SkiEvents> GetEventToEdit(int id);

        Task<SkiEvents> GetEventToDelete(int id);

        Task<bool>UpdateEventData(SkiEvents _skieventmodel);

        Task<bool> SaveEventCreateData(SkiEvents _skieventmodel);

        Task<bool> DeleteEvent(int id);

        Task<PaginatedList<SkiEvents>> GetSkiEventsPage(string sortOrder, string searchString, string currentFilter, int pageNumber);



    }


}
