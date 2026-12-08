using WaxWizard.Models;
using WaxWizard.ViewModels;

namespace WaxWizard.Interfaces
{
    public interface IReportingRepository
    {

        IEnumerable<ReportingViewModel.EventQuery> GetEventQueries();


    }
}
