using System.Buffers.Text;
using System.ComponentModel.DataAnnotations.Schema;

namespace WaxWizard.ViewModels
{
    public class QRCodeModel
    {

        public string Name {  get; set; }=string.Empty;

        public string Date {  get; set; }=string.Empty;

        public string QRImage { get; set; } =string.Empty;  
                
    }

   public enum qrOutputType
    { 
    Skishop,
    Skievent,
    Skiarea
    }
}
