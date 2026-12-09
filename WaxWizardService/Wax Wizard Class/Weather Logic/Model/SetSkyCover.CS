using System.ComponentModel.Design;
using Wax_Wizard.Model;
using WaxRequest.Weather;
using WaxWizard_Service.Helpers;
using WaxWizard_Service.Request;
using Weatherdata.Forecast;

namespace WaxWizard_Service.WaxSelectionLogic
{
    public class SetSkyCover : SetModelBase
    {
        public SetSkyCover(WaxServiceRequest _Request)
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
        public TimeOnly NightTimeStart = new TimeOnly(18,0);

        /// <summary>
        /// This is the head function that processes the precip data
        /// This controls the flow of data collection
        /// </summary>
        /// <param name="_Request"></param>
        public void SetSkyCoverData(WaxServiceRequest _Request)
        {
            // What is going to be the max temp 3 days before the race. 
            //  https://api.weather.gov/gridpoints/MPX/100,75

            foreach (ValueAtTimePercentage weather in _Request._weather.Forecast._properties._SkyCover) 
            {
                _datadate = DateOnly.FromDateTime(weather.ValidTime);
                _datatime = TimeOnly.FromDateTime(weather.ValidTime);

                if (_zzz !=null && _zzzperioddate == _datadate)
                {
                    // Day 3 Calculations
                    forecastday3null = false;
                    SkyCoverData(_Request, weather, _zzz._skycover);

                }
                else if (_yyy != null && _yyyperioddate == _datadate)
                {
                    // Day 2 Calculations
                    forecastday2null = false;
                    SkyCoverData(_Request, weather, _yyy._skycover);

                }
                else if (_xxx != null && _xxxperioddate == _datadate)
                {
                    // Day 1 Calculations
                    forecastday1null = false;

                    //Capture night before event sky conditions
                    if (_datatime >= NightTimeStart) 
                    { SkyCoverData(_Request, weather, _xxx._skycover, "NightTime"); }
                    else
                    { SkyCoverData(_Request, weather, _xxx._skycover); }

                }
                else if (_www != null && _wwwperioddate == _datadate && (_datatime >= _wwwperiodstarttime && _datatime <= _wwwperiodendtime))
                {
                    // Up to event start Calculations

                    SkyCoverData(_Request, weather, _www._skycover, "RaceStart");

                }
                else if (_vvv != null && _vvvperioddate == _datadate && (_datatime >= _vvvperiodstarttime && _datatime <= _vvvperiodendtime))
                {
                    // During event Calculations

                    SkyCoverData(_Request, weather, _vvv._skycover, "DuringRace");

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
                        SkyCoverDataObs(_Request, Observation, _zzz._skycover);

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
                        SkyCoverDataObs(_Request, Observation, _yyy._skycover);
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
                      
                        // Capture night before event sky conditions  6:00pm to 12:00am
                        if (_datatime >= NightTimeStart)
                        { SkyCoverDataObs(_Request, Observation, _xxx._skycover, "NightTime"); }
                        else
                        { SkyCoverDataObs(_Request, Observation, _xxx._skycover); }


                    }
                }

            }
 
        }
 
        /// <summary>
        /// Body function that does all of the work in setting the dew point
        /// </summary>
        /// <param name="_Request"></param>
        /// <param name="weather"></param>
        /// <param name="_period"></param>
        internal void SkyCoverData(WaxServiceRequest _Request, ValueAtTimePercentage weather, SkyCover _period, String? SpecialPeriod = null )
        {
            int? _value = 0;

            if (weather != null) 
            
            { _value = weather.Value; 
            // Set the end of period values
            // Last Period - The data is presented in acsending date and time from the moment the query
            // was run and going out 7 days, in an unknown number of periods
            _period.EndValue = _value;

             _period.PeriodCount++;
            _period.PeriodEndTime = weather.ValidTime;
            _period.prevValue = _value;

            }

            // What if the start time is in a period window
            // need to bring in last value

            if (_wwwperioddate == _datadate && _datatime == _eventStart)
            {
                _Request._weather.EventStart.SkyCover = _value;
            }
            else if (_wwwperioddate == _datadate && (_datatime >= _eventStart &&
                    _Request._weather.EventStart.SkyCover == 0))
            {
                _Request._weather.EventStart.SkyCover = (Int32)(_period.prevValue ?? 0.0);
            }

            // Populate the period start values
            if (_period.PeriodCount == 1)
            {
                if (weather != null) _period.PeriodStartTime = weather.ValidTime;
                _period.StartValue = _value;
                _period.PeriodMin = _value;
            }

            // total for  the average cloud cover
            _period.PeriodTotalAmt += _value;

            if (SpecialPeriod == "NightTime" && _value < 10)
            {
                // periods that have less than 10% sky cover
                _period.ClearNightPeriods++;
            }

            if (SpecialPeriod == "RaceStart" && _value < 10)
            {
                // periods that have less than 10% sky cover 
                _period.ClearSkyPeriodsBeforeRace++;
            }
            
            if (SpecialPeriod == "DuringRace" && _value < 10)
            {
               _period.ClearSkyPeriodsDuringRace++;
            }



            // Calculate the highest amount of cloud cover
            if (_period.PeriodMax < _value)
            { _period.PeriodMax = _value; }

            // Calculate the lowest amount of cloud cover in the period
            if (_period.PeriodMin > _value)
            { _period.PeriodMin = _value; }
 
            // Calculate the average
            _period.PeriodAve = (_period.PeriodTotalAmt ?? 0) / (_period.PeriodCount ?? 0);

            // Set the trend flag for period
            if (_period.StartValue < _period.EndValue)
            { _period.Trend = eTempTrend.rising; }

            else if (_period.StartValue > _period.EndValue)
            { _period.Trend = eTempTrend.sinking; }

            else
            { _period.Trend = eTempTrend.stable; }

        }

        internal void SkyCoverDataObs(WaxServiceRequest _Request, ObservationProperties weather, SkyCover _period, String? SpecialPeriod = null)
        {
            double? _value = weather.SkyCover ?? 0.0;

            // We are processing Observation data which is in a diffrent format than forecast
            // This data is stored as a period with one property & value per period
            // Last Period - The data is presented in acsending date and time from the moment the query
            // was run and going out 7 days, in an unknown number of periods
            _period.EndValue = _value;
            _period.PeriodCount = _period.PeriodCount + 1;
            _period.PeriodEndTime = weather.Period;

            // Populate the period start values
            if (_period.PeriodCount == 1)
            {
                _period.PeriodStartTime = weather.Period;
                _period.StartValue = _value;
                _period.PeriodMin = _value;
            }

                if (SpecialPeriod == "NightTime" && _value < 10)
                {
                    // periods that have less than 10% sky cover
                    _period.ClearNightPeriods++;
                }

                if (SpecialPeriod == "RaceStart" && _value < 10)
                {
                    // periods that have less than 10% sky cover 
                    _period.ClearSkyPeriodsBeforeRace++;
                }
                 
                if (SpecialPeriod == "DuringRace" && _value < 10)
                {
                        _period.ClearSkyPeriodsDuringRace++;
                }


            // total for  the average cloud cover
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
