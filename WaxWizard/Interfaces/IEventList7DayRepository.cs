using WaxWizard.Models;
using WaxWizard.ViewModels;

namespace WaxWizard.Interfaces
{
    public interface IEventList7DayRepository

    { 
        //
        //  Define the public interface endpoint to be accessable via the api
        //

        IEnumerable<EventListViewModel> GetEventList7Days();
    

    
    }



}
