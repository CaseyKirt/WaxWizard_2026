using WaxWizard.Models;

namespace WaxWizard.Interfaces
{
    public interface ISkiShopRepository
    {
        
        Task<List<SkiShop>> GetListAsync(string sortOrder, string searchString, string currentFilter, int pageNumber);

        Task<SkiShop> GetShopByIDAsync(int id);

        Task<Boolean> CreateSkiShop(SkiShop skiShopModel);
        
        Task<SkiShop> GetShopByIDForEdit(int id);

        Task<bool> UpdateRecord(SkiShop model);
        
        Task<SkiShop?> DeleteRecord(int Id);
        
        Task<bool> DeleteConfirmed(int Id);
    }
}
