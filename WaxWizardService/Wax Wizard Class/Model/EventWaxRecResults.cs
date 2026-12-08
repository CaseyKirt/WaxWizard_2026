using WaxWizard_Service.Request;
using Wax_Wizard.Model;
using WaxRequest;
using Wax_Wizard_Class.Model;
 

namespace WaxWizard_Service.Response
{
    public class EventWaxRecResults : Event_Location
    {
        // This class is to contain all of the elements required to render html page
        // The Pro level response requires everything

        public string Commentary { get; set; } = "";

        public WaxRecType WaxRecType { get; set; } = WaxRecType.amateur;

        public ResponseData Pro;

        public ResponseData Amature;

        public ResponseData Recreational;

       public EventWaxRecResults()
        {
            Pro = new();

            Amature = new();

            Recreational = new();
        }


    }

    public class ResponseData
    {
        public WaxRecRecord SeriesBasePrep { get; set; }

        public WaxRecRecord Series00 { get; set; }

        public WaxRecRecord Series10 { get; set; }

        public WaxRecRecord Series20 { get; set; }

        public WaxRecRecord Series30 { get; set; }

        public WaxRecRecord Series40 { get; set; }

        public WaxRecRecord Additive { get; set; }

        public ResponseData()

        {
            SeriesBasePrep = new();
            Series00 = new();
            Series10 = new();
            Series20 = new();
            Series30 = new();
            Series40 = new();
            Additive = new();
        }
    }

}
