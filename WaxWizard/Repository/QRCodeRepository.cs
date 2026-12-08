using Microsoft.EntityFrameworkCore;
 
using WaxWizard.Data;
using WaxWizard.Interfaces;
using WaxWizard.Models;
 
using QRCoder;
using WaxWizard.ViewModels;

namespace WaxWizard.Repository
{
    public class QRCodeRepository : IQRCodeRepository
    {
        public qrOutputType outputtype;
        private int id;
        private readonly ApplicationDbContext _context;

        public QRCodeRepository(ApplicationDbContext context)
        {
            _context = context;
        }



        public async Task<string> BuildQRCode(qrOutputType type, int Id)
        { 
            string URL = string.Empty;
            Guid? guid = Guid.Empty;
            string retval = string.Empty;
            URL = "https://waxwizard.skifastwax.com/Wizard/ShopEventList?ShopGuid=";

            switch (outputtype)
            {
                case qrOutputType.Skishop:
                    guid = await GetShopGUID(Id);
                    break;
                case qrOutputType.Skievent:
                    guid = await GetEventGUID(Id);
                    break;
                case qrOutputType.Skiarea:
                    guid = await GetSkiAreaGUID(Id);
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }

            URL += guid.ToString();

           retval = await GenerateQRCode(URL);

            return retval;

        }



        private async Task<string> GenerateQRCode(string URL)
        {
            {
                if (string.IsNullOrEmpty(URL))
                {
                    throw new Exception("URL for QR is null");
                }

                return await Task.Run(() =>
                {
                    string retval;

                    // Create the QR code and convert it to a Base64 string
                    using (QRCodeGenerator qrGenerator = new QRCodeGenerator())
                    {
                        QRCodeData qrCodeData = qrGenerator.CreateQrCode(URL, QRCodeGenerator.ECCLevel.Q);

                        // Use PngByteQRCode to create a QR code in PNG format as a byte array
                        using (PngByteQRCode qrCode = new PngByteQRCode(qrCodeData))
                        {
                            byte[] qrCodeImage = qrCode.GetGraphic(20); // Generate the PNG QR code as a byte array

                            // Convert the byte array to a Base64 string
                            string base64Image = Convert.ToBase64String(qrCodeImage);
                            retval = $"data:image/png;base64,{base64Image}";
                        }
                    }

                    return retval;
                });
            }

        }


        private async Task<Guid?> GetShopGUID(int id)
        {
            var skiShopModel = await _context.SkiShop
           .FirstOrDefaultAsync(m => m.ShopId == id);

            if (skiShopModel == null)
            {
                throw new Exception("Ski Shop not Found");
            }

            return skiShopModel.ShopIdGuid;
        }

        private async Task<Guid?> GetEventGUID(int id)
        {
            var skiEventModel = await _context.SkiEvents
           .FirstOrDefaultAsync(m => m.EventId == id);

            if (skiEventModel == null)
            {
                throw new Exception("Event not Found");
            }

            return skiEventModel.EventGuid;
        }

        private async Task<Guid?> GetSkiAreaGUID(int id)
        {
            var skiAreaModel = await _context.SkiAreas
           .FirstOrDefaultAsync(m => m.SkiAreaId == id);

            if (skiAreaModel == null)
            {
                throw new Exception("Ski Area not Found");
            }

            return skiAreaModel.SkiAreaGuid;
        }


    }



}

   