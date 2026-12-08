using FastWax_Wax_Wizard;
using NWS.Model;
using System.IdentityModel.Tokens.Jwt;
using Wax_Wizard_Class.Model;
using System.Data;

namespace WaxWizard.Helpers
{
    public class DeserializeNWSData
    {

        public DeserializeNWSData()
        {
            
        }

        static WeatherWaxForecastModel CreateForecastObject(NWSDataRoot _forecastHourly)
        {
            MapNWSDataToWeatherWaxForecastModel _mapNWSData;

            _mapNWSData = new MapNWSDataToWeatherWaxForecastModel();

            
            DataTable _forecastDataTable = new DataTable();
                      
            // Take the data from the object and map to a dataset
            // Could we do an ilist here?
            _forecastDataTable = _mapNWSData.MapToDataTable(_forecastHourly);


            // Establish NWS Data Analysis object
            // This will loop through the forecast and evaluate and set values used to run logic. 

            EvaluateWaxData NWSDataAnalysis = new EvaluateWaxData();

            // Expect this Module to return a structured class
            // Run through the NWS data and set wax selection properties
            return NWSDataAnalysis.EvaluateDataToSelectWaxes(ref NWSdataTable, ref myEvent);

        }

    }
}
