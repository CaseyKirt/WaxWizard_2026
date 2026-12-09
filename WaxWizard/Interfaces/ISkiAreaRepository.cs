using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WaxWizard.Data.Enum;
using WaxWizard.Helpers;
using WaxWizard.Models;
using WaxWizard.Repository;


namespace WaxWizard.Interfaces
{
    public interface ISkiAreaRepository
    {
        Task<PaginatedList<SkiAreas>> GetSkiAreaPage(string sortOrder, string searchString, string currentFilter, int pageNumber);

        Task<SkiAreas?> Details(int? id);

        Task<IEnumerable<SkiAreaTypes>> GetSkiAreaTypes();

        Task<SkiAreaViewModel> Edit(int? id);

        Task<bool> EditUpdate(SkiAreaViewModel skiArea);
       
        Task<bool> Create(SkiAreas skiAreasModel);

        Task<SkiAreaViewModel> Delete(int id);

        Task<bool> DeleteConfirmed(int id);
 
    }
}
