using System.Linq;
using Wax_Wizard.Model;
using WaxRequest.Weather;
using WaxWizard_Service.Helpers;
using WaxWizard_Service.Request;
using Weatherdata.Forecast;

namespace WaxWizard_Service.WaxSelectionLogic
{
    public class SetPrecipitationAmount : SetModelBase
    {
        public SetPrecipitationAmount(WaxServiceRequest _Request)
        {

            Util = new();
            _eventDate = _Request._location.Event?.EventDate ?? DateOnly.FromDateTime(DateTime.Now);
            _eventStart = _Request._location.Event?.EventStartTime ?? new TimeOnly(12, 00, 00);

            _pertype = new PrecipitationPeriod();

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
        /// This is the head function that processes the precip data
        /// This controls the flow of data collection
        /// </summary>
        /// <param name="_Request"></param>
        public void SetPrecipitationAmountData(WaxServiceRequest _Request)
        {
            // What is going to be the max temp 3 days before the race. 
            //  https://api.weather.gov/gridpoints/MPX/100,75

            foreach (ValueAtTimeDouble weather in _Request._weather.Forecast._properties._QuantitativePrecipitation)
            {
                _datadate = DateOnly.FromDateTime(weather.ValidTime);
                _datatime = TimeOnly.FromDateTime(weather.ValidTime);

                if (_zzz != null && _zzzperioddate == _datadate)
                {
                    // Day 3 Calculations
                    forecastday3null = false;
                    PrecipitationData(_Request, weather, _zzz._precipitationamount);

                }
                else if (_yyy !=null && _yyyperioddate == _datadate)
                {
                    // Day 2 Calculations
                    forecastday2null = false;
                    PrecipitationData(_Request, weather, _yyy._precipitationamount);

                }
                else if (_xxx != null && _xxxperioddate == _datadate)
                {
                    // Day 1 Calculations
                    forecastday1null = false;
                    PrecipitationData(_Request, weather, _xxx._precipitationamount);

                }
                else if (_www != null && _wwwperioddate == _datadate && (_datatime >= _wwwperiodstarttime && _datatime <= _wwwperiodendtime))
                {
                    // Up to event start Calculations

                    PrecipitationData(_Request, weather, _www._precipitationamount);

                }
                else if (_vvv != null && _vvvperioddate == _datadate && (_datatime >= _vvvperiodstarttime && _datatime <= _vvvperiodendtime))
                {
                    // During event Calculations

                    PrecipitationData(_Request, weather, _vvv._precipitationamount);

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
                        PrecipitationDataObs(Observation, _zzz._precipitationamount);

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
                        PrecipitationDataObs(Observation, _yyy._precipitationamount);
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
                        PrecipitationDataObs(Observation, _xxx._precipitationamount);
                    }
                }

            }
        }


        /// <summary>
        /// Body function that does all of the work in setting the ice acumulation
        /// </summary>
        /// <param name="_Request"></param>
        /// <param name="weather"></param>
        /// <param name="_period"></param>
        internal void PrecipitationData(WaxServiceRequest _Request, ValueAtTimeDouble weather, PrecipitationAmount _period)
        {
            double? _value = 0;

            if (weather != null) { _value = weather.Value; }

            // Set the end of period values
            // Last Period - The data is presented in acsending date and time from the moment the query
            // was run and going out 7 days, in an unknown number of periods

            _period.EndValue = _value;
            _period.PeriodCount = _period.PeriodCount + 1;
            _period.PeriodEndTime = weather?.ValidTime ?? DateTime.Now;

            // Populate the period start values
            if (_period.PeriodCount == 1)
            {
                _period.PeriodStartTime =weather?.ValidTime ?? DateTime.Now;
                _period.StartValue = _value;
                _period.PeriodMin = _value;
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

            // Set the trend flag for temps
            if (_period.StartValue < _period.EndValue)
            { _period.Trend = eTempTrend.rising; }

            else if (_period.StartValue > _period.EndValue)
            { _period.Trend = eTempTrend.sinking; }

            else
            { _period.Trend = eTempTrend.stable; }

            if (weather?.Value >= 0)
            {
                // We have precipitation to track
                // Create track obj
                TrackPeriodPrecipitation _track = new();

                // _datadate is the precipitation loop < we are in a period >
                // loop through the temps to see if we have a match 

                foreach (ValueAtTimeDouble Temp in _Request._weather.Forecast._properties._QuantitativePrecipitation)
                {
                    // Isolate the temp period time value
                    DateTime _perioddatetime = DateTime.Parse(weather.ValidTime.ToString());
                    DateOnly _perioddate = DateOnly.FromDateTime(weather.ValidTime);
                    TimeOnly _periodtime = TimeOnly.FromDateTime(weather.ValidTime);

                    // Which period are we in
                    if (Util != null)
                    { _pertype = Util.TimeToPeriod(_periodtime); }


                    if (_datadate == _perioddate && _datatime == _periodtime && (Int32)weather.Value > 0)

                    {
                        _track._period = _pertype;
                        _track._amount = (Int32)weather.Value;

                        if (Temp.Value < 32)
                        {
                            // Set the tracking values
                            _track._type = PrecipitationType.Snow;
                        }
                        else
                        { 
                            _track._type = PrecipitationType.Rain; 
                        }
                    }
                }

                // Add the tracking to the forecast object
                _period.PrecipitationTrack.Add(_track);
                
            }

        }


        internal void PrecipitationDataObs(ObservationProperties weather, PrecipitationAmount _period)
        {
            double? _value = weather.PrecipitationAmount ?? 0.0;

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

            // Collect all of the values for the period and store in the Dew Point Ave Total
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
