using System.Runtime.CompilerServices;
using WaxWizard_Service.Request;
using WaxWizard_Service.WaxSelectionLogic;

namespace Wax_Wizard_Class.WeatherDataService


// This class wraps the logic for setting the wax selection logic

{
    public class SetWaxLogic
    {
        public SetEventWeather? _WeatherAnalysis;
        public SetWaxLogic()
        {
            
        }

        public void SetWaxLogicParameters(WaxServiceRequest _Request)
        {
            // Hand off the calculation to the weather analysis functions

            _WeatherAnalysis = new SetEventWeather(_Request);

        }

    }

}


