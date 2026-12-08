using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WaxWizard.Interfaces;
using WaxWizard.Repository;
using WaxWizard.ViewModels;

namespace WaxWizard.Controllers
{
    public class QRCodeController : Controller
    {
        private readonly IQRCodeRepository qrCodeRepository;
        private readonly QRCodeModel qrCodeModel;

        public QRCodeController(IQRCodeRepository iqrcoderepository)
        {
            qrCodeRepository = iqrcoderepository;
            qrCodeModel = new QRCodeModel();    
        }
        

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Index( qrOutputType type, int id)
        {


           qrCodeModel.QRImage = await qrCodeRepository.BuildQRCode(type, id);

            return View("~/views/SkiShop/QRCode.cshtml", qrCodeModel);
        }



    }


}



