using WaxWizard_Service.Request;
using WaxWizard_Service.Helpers;
using Weatherdata.Forecast;
using WaxRequest.Weather;

namespace WaxWizard_Service.WaxSelectionLogic
{
    public class SetEventWeather
    {  
        SetDewPoint? _dewpoint;
        SetIceAccumulation? _iceaccumulation;
        SetPrecipitationAmount? _precipitationAmount;
        SetRelativeHumidity? _relativehumidity;
        SetSkyCover? _setskycover;
        SetSnowFallAmount? _snowfallamount;
        SetTemperature? _temperature;
        SetWindChill? _setwinchill;
        SetWindDirection? _winddirection;
        SetWindGust? _windGust;
        SetWindSpeed? _windSpeed;
        SetProbabilityOfPrecipitation? _probabilityofprecipitation;

        public SetEventWeather(WaxServiceRequest _Request)
        {
            if (_Request.WXDebug == false)
            {
                _temperature = new SetTemperature(_Request);
                _relativehumidity = new SetRelativeHumidity(_Request);
                _windSpeed = new SetWindSpeed(_Request);
                _windGust = new SetWindGust(_Request);
                _setskycover = new SetSkyCover(_Request);
                _dewpoint = new SetDewPoint(_Request);
                _iceaccumulation = new SetIceAccumulation(_Request);
                _probabilityofprecipitation = new SetProbabilityOfPrecipitation(_Request);
                _precipitationAmount = new SetPrecipitationAmount(_Request);
                _snowfallamount = new SetSnowFallAmount(_Request);
                _setskycover = new SetSkyCover(_Request);
                _setwinchill = new SetWindChill(_Request);
                _winddirection = new SetWindDirection(_Request);

            }

            AnalyseWeather(_Request);

        }

        internal void AnalyseWeather(WaxServiceRequest _Request)
        {
            // This will control which WX analysis is to be run and what order. 
            // This sets the period limits / scorecard

            if (_Request.WXDebug == false)
            {
                _temperature?.SetTemperatures(_Request);
                _relativehumidity?.SetHumidity(_Request);
                _windSpeed?.WindSpeed(_Request);
                _windGust?.WindGust(_Request);
                _dewpoint?.SetDewPoints(_Request);
                _iceaccumulation?.SetIceAmounts(_Request);
                _probabilityofprecipitation?.SetPrecipitationData(_Request);
                _precipitationAmount?.SetPrecipitationAmountData(_Request);
                _snowfallamount?.SetSnowFallData(_Request);
                _setskycover?.SetSkyCoverData(_Request);
                _setwinchill?.SetWindChilllData(_Request);
                _winddirection?.SetWindDirectionData(_Request);
            }
            else if (_Request.WXDebug == true)

            {
                              
                _Request._weather.Forecast._periodLimits._Day1._temperature.PeriodMax = 20;
                _Request._weather.Forecast._periodLimits._Day2._temperature.PeriodMax = 20;
                _Request._weather.Forecast._periodLimits._Day3._temperature.PeriodMax = 20;
            }
        }

    }
}



          


               
     
    
 
