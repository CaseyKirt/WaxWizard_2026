using WaxWizard_Service.Request;
using WaxWizard_Service.Helpers;
using Weatherdata.Forecast;
using WaxRequest.Weather;
using Wax_Wizard.Model;

namespace WaxWizard_Service.WaxSelectionLogic
{
    public class SetTemperature : SetModelBase
    {
  
        public SetTemperature(WaxServiceRequest _Request)
        {
            Util = new Conversion_Utilities();
            _eventDate = _Request._location.Event?.EventDate ?? DateOnly.FromDateTime(DateTime.Now);
            _eventStart = _Request._location.Event?.EventStartTime ?? new TimeOnly(12, 00, 00);

            // create accessors into objects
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
        /// This is the head function that processes the temerature data
        /// This controls the flow of data collection
        /// </summary>
        /// <param name="_Request"></param>
        public void SetTemperatures(WaxServiceRequest _Request)
        {
            // What is going to be the max temp 3 days before the race. 
            //  https://api.weather.gov/gridpoints/MPX/100,75

            // We will go through the weather data and pick out the Min Max Values for a period.
            // Some values will be added together to create the total amount

            foreach (ValueAtTimeDouble weather in _Request._weather.Forecast._properties._Temperature)
            {
                _datadate = DateOnly.FromDateTime(weather.ValidTime);
                _datatime = TimeOnly.FromDateTime(weather.ValidTime);

                if (_zzz != null && _zzzperioddate == _datadate)
                {
                    // Day 3 Calculations
                    forecastday3null = false;
                    TemeratureData(_Request, weather, _zzz._temperature);

                }
                else if (_yyy !=null && _yyyperioddate == _datadate)
                {
                    // Day 2 Calculations
                    forecastday2null = false;
                    TemeratureData(_Request, weather, _yyy._temperature);

                }
                else if (_xxx !=null && _xxxperioddate == _datadate)
                {
                    // Day 1 Calculations
                    forecastday1null = false;
                    TemeratureData(_Request, weather, _xxx._temperature);

                }
                else if (_www !=null && _wwwperioddate == _datadate && (_datatime >= _wwwperiodstarttime && _datatime <= _wwwperiodendtime))
                {
                    // Up to event start Calculations
                    // We are not guarnteed that we will have a temp period on the event hour.
                    // If one exists we will use it otherwise the last temp in the loop will be used

                    TemeratureData(_Request, weather, _www._temperature);

                }
                else if (_vvv != null && _vvvperioddate == _datadate && (_datatime >= _vvvperiodstarttime && _datatime <= _vvvperiodendtime))
                {
                    // During event Calculations

                    TemeratureData(_Request, weather, _vvv._temperature);

                }

            }

            if (forecastday3null == true)
            {
                foreach (ObservationProperties Observation in _Request._weather.Observation)
                {
                    _datadate = DateOnly.FromDateTime(Observation.Period);
                    _datatime = TimeOnly.FromDateTime(Observation.Period);

                    if (_zzz !=null && _zzzperioddate == _datadate)
                    {
                        // Day 3 Calculations
                        forecastday3null = false;
                        TemeratureDataObs(Observation, _zzz._temperature);

                    }
                }

            }

            if (forecastday2null == true)
            {
                foreach (ObservationProperties Observation in _Request._weather.Observation)
                {
                    _datadate = DateOnly.FromDateTime(Observation.Period);
                    _datatime = TimeOnly.FromDateTime(Observation.Period);

                    if (_yyy !=null && _yyyperioddate == _datadate)
                    {
                        // Day 2 Calculations
                        forecastday2null = false;
                        TemeratureDataObs(Observation, _yyy._temperature);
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
                        TemeratureDataObs(Observation, _xxx._temperature);
                    }
                }

            }


        }

        /// <summary>
        /// Body function that does all of the work in setting the temperatures
        /// </summary>
        /// <param name="_Request"></param>
        /// <param name="weather"></param>
        /// <param name="_period"></param>
        internal void TemeratureData(WaxServiceRequest _Request, ValueAtTimeDouble weather, Temperature _period)
            {
                        Double? _value = 0;

                        if (weather != null) { _value = weather.Value; }

                        // Set the end of period values
                        // Last Period - The data is presented in acsending date and time from the moment the query
                        // was run and going out 7 days, in an unknown number of periods
                        _period.EndValue = _value;
                        _period.PeriodCount ++;
                        _period.PeriodEndTime = weather?.ValidTime ?? DateTime.Now;
                        _period.prevValue = _value;

            // What if the start time is in a period window
            // need to bring in last value

                        if (_www != null && _wwwperioddate == _datadate && _datatime == _eventStart)
                        {
                                _Request._weather.EventStart.Temperature = _value;
                                _Request._weather.EventStart.Period = _datadate.ToDateTime(_datatime);
                        }
                        else if (_wwwperioddate == _datadate && (_datatime >= _eventStart && 
                                _Request._weather.EventStart.Temperature == 0))
                        {
                                _Request._weather.EventStart.Temperature = _period.prevValue;
                                _Request._weather.EventStart.Period = _datadate.ToDateTime(_datatime);
                        }


                        // Populate the period start values
                        if (_period.PeriodCount == 1)
                        {
                            _period.PeriodStartTime = (weather?.ValidTime ?? DateTime.Now);
                            _period.StartValue = _value;
                        }

                        // Collect all of the values for the period and store in the Dew Point Ave Total
                        // Will divide by number of periods at the end of this loop to calc the ave
                        _period.PeriodTotalAmt += _value;


                        // Calculate the highest dew point in the period
                        if (_period.PeriodMax < _value)
                        { _period.PeriodMax = _value; }

                        // Calculate the lowest temp in the period
                        if (_period.PeriodMin > _value)
                        { _period.PeriodMin = _value; }

                        // Calculate the number of hours above zero degrees.
                        if (_value > 32)
                        { _period.HoursAboveFreezing ++;}

                        // Calculate the average
                        _period.PeriodAve = (_period.PeriodTotalAmt ?? 0 )/ _period.PeriodCount;

                        // Set the trend flag for period
                        if (_period.StartValue < _period.EndValue)
                        { _period.Trend = eTempTrend.rising; }

                        else if (_period.StartValue > _period.EndValue)
                        { _period.Trend = eTempTrend.sinking; }

                        else
                        { _period.Trend = eTempTrend.stable; }

        }


        static void TemeratureDataObs(ObservationProperties weather, Temperature _period)
            {
                    double? _value = weather.Temperature ?? 0.0;

                    // We are processing Observation data which is in a diffrent format than forecast
                    // This data is stored as a period with one property & value per period
                    // Last Period - The data is presented in acsending date and time from the moment the query
                    // was run and going out 7 days, in an unknown number of periods
                    _period.EndValue        = _value;
                    _period.PeriodCount++;
                    _period.PeriodEndTime   = weather.Period;

                    // Populate the period start values
                    if (_period.PeriodCount == 1)
                    {
                        _period.PeriodStartTime = weather.Period;
                        _period.StartValue      = _value;
                        _period.PeriodMin       = _value;
                    }

                    // Collect all of the values for the period and store in the Dew Point Ave Total
                    // Will divide by number of periods at the end of this loop to calc the ave
                    _period.PeriodTotalAmt += _value;

                    // Calculate the highest dew point in the period
                    if (_period.PeriodMax < _value)
                    { _period.PeriodMax = _value; }

                    // Calculate the lowest temp in the period
                    if (_period.PeriodMin > _value)
                    { _period.PeriodMin = _value; }

                    // Calculate the number of hours above zero degrees.
                    if (_value > 32)
                    { _period.HoursAboveFreezing ++; }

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
