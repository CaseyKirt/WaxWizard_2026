 
using Wax_Wizard.Model;
using Wax_Wizard_Class.Wax_Logic;
using Wax_Wizard_Class.Wax_Logic.Wax;
using WaxRequest.Weather;
using WaxWizard_Service.Request;

namespace Wax_Wizard.Wax_Logic
{
    public class BasePrep : WaxDataBase
    {

        // Values that are to be evaluated to select the wax
        private WaxScorecardResults _score = new WaxScorecardResults();

        // marketing values that are associated with the waxes
        private WaxProperties myWaxProperties = new WaxProperties();

        // return object
        private WaxRecRecord myWaxRecord = new WaxRecRecord();


        public BasePrep()
        {
        }

        public WaxRecRecord BasePrepWaxRec(WaxScoreCardModel _Scorecard, WaxRecType waxrectype)
        // Prototype method to see if the wax series should have all of the logic to render itself
        {
           // Set flag for caller to inform them there is data present in the results
            myWaxRecord.ContainsData = true;
            _waxrectype = waxrectype;
            // Confidence is set now populate which wax to use
            SetWaxToUse();

            return myWaxRecord;
        }

        void SetWaxToUse()
        { 
                myWaxRecord.Confidence = 100;
                myWaxProperties.Set_BasePrep_Properties(myWaxRecord);
        }

       

    }
}
