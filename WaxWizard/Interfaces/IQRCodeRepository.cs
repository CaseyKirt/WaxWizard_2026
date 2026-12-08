using WaxWizard.ViewModels;

namespace WaxWizard.Interfaces
{
    public interface IQRCodeRepository
    {
        Task<string> BuildQRCode(qrOutputType type, int Id);
    }
}
