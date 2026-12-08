using Wax_Wizard.Model;
using WaxRequest.Weather;
using WaxWizard_Service.Helpers;
using WaxWizard_Service.Request;
using Weatherdata.Forecast;

namespace WaxWizard_Service.WaxSelectionLogic
{
    public class SetRelativeHumidity : SetModelBase
    {
     
        public SetRelativeHumidity(WaxServiceRequest _Request)
        {

            Util = new Conversion_Utilities();
            _eventDate = _Request._location.Event?.EventDate ?? DateOnly.FromDateTime(DateTime.Now);
            _eventStart = _Request._location.Event?.EventStartTime ?? new TimeOnly(12, 00, 00);



            // create accessors into object

            _vvv = _Request._weather.Forecast._periodLimits._afterEventStart;
            _www = _Request._weather.Forecast._periodLimits._upToEventStart;
            _xxx = _Request._weather.Forecast._periodLimits._Day1;
            _yyy = _Request._weather.Forecast._periodLimits._Day2;
            _zzz = _Request._weather.Forecast._periodLimits._Day3;

            // create dates  all start times are midnight 00:00

            // After event starts
            _vvvperioddate = _eventDate;
            _vvvperiodstarttime = _eventStart;
            _vvvperiodendtime = _eventStart.AddHours(4);

            // Up to event start
            _wwwperioddate = _eventDate;
            _wwwperiodendtime = _eventStart;


            // Days before event
            _zzzperioddate = _eventDate.AddDays(-3);
            _yyyperioddate = _eventDate.AddDays(-2);
            _xxxperioddate = _eventDate.AddDays(-1);

        }

        /// <summary>
        /// This is the head function that processes the humidity data
        /// This controls the flow of data collection
        /// </summary>
        /// <param name="_Request"></param>
        public void SetHumidity(WaxServiceRequest _Request)
        {
            // What is going to be the max temp 3 days before the race. 
            //  https://api.weather.gov/gridpoints/MPX/100,75

            foreach (ValueAtTimePercentage weather in _Request._weather.Forecast._properties._Humidity)
            {
                _datadate = DateOnly.FromDateTime(weather.ValidTime);
                _datatime = TimeOnly.FromDateTime(weather.ValidTime);

                if (_zzz != null && _zzzperioddate == _datadate)
                {
                    // Day 3 Calculations
                    forecastday3null = false;
                    HumidityData(_Request, weather, _zzz._humidity);

                }
                else if (_yyy != null && _yyyperioddate == _datadate)
                {
                    // Day 2 Calculations
                    forecastday2null = false;
                    HumidityData(_Request, weather, _yyy._humidity);

                }
                else if (_xxx != null && _xxxperioddate == _datadate)
                {
                    // Day 1 Calculations
                    forecastday1null = false;
                    HumidityData(_Request, weather, _xxx._humidity);

                }
                else if (_www != null && _wwwperioddate == _datadate && (_datatime >= _wwwperiodstarttime && _datatime <= _wwwperiodendtime))
                {
                    // Up to event start Calculations

                    HumidityData(_Request, weather, _www._humidity);

                }
                else if (_vvv != null && _vvvperioddate == _datadate && (_datatime >= _vvvperiodstarttime && _datatime <= _vvvperiodendtime))
                {
                    // During event Calculations

                    HumidityData(_Request, weather, _vvv._humidity);

                }

            }
          
            
            
            if (forecastday3null == true)
            {
                foreach (ObservationProperties Observation in _Request._weather.Observation)
                {
                    _datadate = DateOnly.FromDateTime(Observation.Period);
                    _datatime = TimeOnly.FromDateTime(Observation.Period);

                    if (_zzz != null && _zzzperioddate == _datadate)
                    {
                        // Day 3 Calculations
                        forecastday3null = false;
                        HumidityDataObs(_Request, Observation, _zzz._humidity);

                    }
                }

            }

            if (forecastday2null == true)
            {
                foreach (ObservationProperties Observation in _Request._weather.Observation)
                {
                    _datadate = DateOnly.FromDateTime(Observation.Period);
                    _datatime = TimeOnly.FromDateTime(Observation.Period);

                    if (_yyy != null && _yyyperioddate == _datadate)
                    {
                        // Day 2 Calculations
                        forecastday2null = false;
                        HumidityDataObs(_Request, Observation, _yyy._humidity);
                    }
                }

            }

            if (forecastday1null == true)
            {
                foreach (ObservationProperties Observation in _Request._weather.Observation)
                {
                    _datadate = DateOnly.FromDateTime(Observation.Period);
                    _datatime = TimeOnly.FromDateTime(Observation.Period);

                    if (_xxx != null && _xxxperioddate == _datadate)
                    {
                        // Day 1 Calculations
                        forecastday1null = false;
                        HumidityDataObs(_Request, Observation, _xxx._humidity);
                    }
                }

            }


        }

        /// <summary>
        /// Body function that does all of the work in setting the humidity data
        /// </summary>
        /// <param name="_Request"></param>
        /// <param name="weather"></param>
        /// <param name="_period"></param>
        internal void HumidityData(WaxServiceRequest _Request, ValueAtTimePercentage weather, Humidity _period)
        {
            int? _value = 0;

            if (weather != null) { _value = weather.Value; }

            // Counter to calculate the average later on
            _period.EndValue = _value;
            _period.PeriodCount ++;
            _period.PeriodEndTime = (weather?.ValidTime ?? DateTime.Now);
            _period.prevValue = _value;

            // What if the start time is in a period window
            // need to bring in last value

            if (_wwwperioddate == _datadate && _datatime == _eventStart)
            {
                _Request._weather.EventStart.RelativeHumidity = _value;
            }
            else if (_wwwperioddate == _datadate && (_datatime >= _eventStart &&
                    _Request._weather.EventStart.RelativeHumidity == 0))
            {
                _Request._weather.EventStart.RelativeHumidity = (Int32)(_period.prevValue ?? 0);
            }


            // Populate the initial values for the calculation
            if (_period.PeriodCount == 1)
            {   
                _period.PeriodStartTime = weather?.ValidTime ?? DateTime.Now;
                _period.PeriodCount = _value;
                _period.PeriodMin = _value;
            }
            
            // Calculate the highest temp in the period
            if (_period.PeriodCount < _value)
            { _period.PeriodCount = _value; }

            // Calculate the lowest temp in the period
            if (_period.PeriodCount > _value)
            { _period.PeriodCount = _value; }
        
            // Calculate the number of hours above zero degrees.
            if (_value >= 50)
            { _period.PeriodCount ++; }

            if (_value >= 75)
            { _period.PeriodCount ++; }
 
            // A counter for the average calculation
            _period.PeriodTotalAmt += _value;

            // Calculate the average
            _period.PeriodAve = _period.PeriodTotalAmt / _period.PeriodCount;

            // End value of humidity
            _period.EndValue = _value;
            _period.PeriodEndTime = weather?.ValidTime ?? DateTime.Now;

            // Set the trend flag for period
            if (_period.StartValue < _period.EndValue)
            { _period.Trend = eTempTrend.rising; }

            else if (_period.StartValue > _period.EndValue)
            { _period.Trend = eTempTrend.sinking; }

            else
            { _period.Trend = eTempTrend.stable; }

        }

        internal void HumidityDataObs(WaxServiceRequest _Request, ObservationProperties weather, Humidity _period)
        {
            double? _value = weather.RelativeHumidity ?? 0.0;

            // We are processing Observation data which is in a diffrent format than forecast
            // This data is stored as a period with one property & value per period
            // Last Period - The data is presented in acsending date and time from the moment the query
            // was run and going out 7 days, in an unknown number of periods
            _period.EndValue = _value;
            _period.PeriodCount ++;
            _period.PeriodEndTime = weather.Period;

            // Populate the period start values
            if (_period.PeriodCount == 1)
            {
                _period.PeriodStartTime = weather.Period;
                _period.StartValue = _value;
                _period.PeriodMin = _value;
            }

            // Collect all of the values for the period and store in Total
            // Will divide by number of periods at the end of this loop to calc the ave
            _period.PeriodTotalAmt += _value;

            // Calculate the highest dew point in the period
            if (_period.PeriodMax < _value)
            { _period.PeriodMax = _value; }

            // Calculate the lowest temp in the period
            if (_period.PeriodMin > _value)
            { _period.PeriodMin = _value; }


            // Calculate the average
            _period.PeriodAve = _period.PeriodTotalAmt / _period.PeriodCount;

            // Set the trend flag for period
            if (_period.StartValue < _period.EndValue)
            { _period.Trend = eTempTrend.rising; }

            else if (_period.StartValue > _period.EndValue)
            { _period.Trend = eTempTrend.sinking; }

            else
            { _period.Trend = eTempTrend.stable; }

        }

    }
}
