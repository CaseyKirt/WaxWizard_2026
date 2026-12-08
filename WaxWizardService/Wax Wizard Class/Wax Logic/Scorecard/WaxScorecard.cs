using System.Reflection;
using Wax_Wizard.Model;
using Wax_Wizard_Class.Wax_Logic.Wax;
using WaxWizard_Service.Request;
using Weatherdata.Dataset;

namespace Wax_Wizard_Class.Wax_Logic
{
    public enum WaxSeriesBase { Zero, Ten, Twenty, Thirty, Forty };

    public class WaxScorecard : WaxTempsBase
    {
        private WeatherDataset _weather;
        private WaxScoreCardModel _scorecard;
        private WaxServiceRequest _request;
       

        public WaxScorecard(WaxServiceRequest _Request)
        {
            _request = _Request;
            _weather = _request._weather;
            _scorecard = new WaxScoreCardModel();


        }

        public WaxScoreCardModel MapLimitsToScorecard()
        {
            // Non calculated values must be passed in from database / user
            _scorecard.eventType.value = _request._location.Event.EventType;
            _scorecard.discipline.value = _request._location.Event.Discipline;
            _scorecard.WaxRecReqType.value = _request._typeofrequest;
            _scorecard.EnvironmentalFriction.value = false;
            _scorecard.EventHeldOnLake.value = false;
            _scorecard.EventCompetitiveness.value = "Low";
            _scorecard.EventSizeGreaterThan500Skiers.value = false;
            _scorecard.ManMadeSnow.value = false;

            // calculated values 
            _scorecard.TempAtStart.value = (Int32)_weather.Forecast._periodLimits._upToEventStart._temperature.EndValue.Value;
            _scorecard.HumidityAtStart.value = (Int32)_weather.Forecast._periodLimits._upToEventStart._humidity.EndValue.Value;
            _scorecard.SnowDuringEvent.AmtSnowDuringEvent = (Int32)_weather.Forecast._periodLimits._afterEventStart._precipitationamount.EndValue.Value;
            _scorecard.Snow4HoursBeforeEvent.AmtSnow4HoursBeforeEvent = (Int32)_weather.Forecast._periodLimits._upToEventStart._snowfallamount.EndValue.Value;
            _scorecard.Snow8to4HoursBeforeEvent.AmtSnow8to4HoursBeforeEvent = (Int32)_weather.Forecast._periodLimits._upToEventStart._snowfallamount.EndValue.Value;
            _scorecard.Snow24to8HoursBeforeEvent.AmtSnow24to8HoursBeforeEvent = (Int32)_weather.Forecast._periodLimits._Day1._snowfallamount.PeriodTotalAmt.Value;
            _scorecard.Snow48to25HoursBeforeEvent.AmtSnow48to25HoursBeforeEvent = (Int32)_weather.Forecast._periodLimits._Day2._snowfallamount.PeriodTotalAmt.Value;
            _scorecard.Snow72to48HoursBeforeEvent.AmtSnow72to48HoursBeforeEvent = (Int32)_weather.Forecast._periodLimits._Day3._snowfallamount.PeriodTotalAmt.Value;
            _scorecard.ChanceOfHighWindGusts4BeforeEvent.value = CalcWindGusts4HoursBeforeEvent();
            _scorecard.ChanceOfIcyTrack.value = CalcChanceOfIcyTrack();
            _scorecard.ChanceOfRainDuringEvent.value = CalcChanceOfRainDuringEvent();
            _scorecard.CloudlessNightBeforeEvent.value = CalcCloudlessNightBeforeEvent();
            _scorecard.ColdestTemp8HoursBeforeEvent.value = (Int32)_weather.Forecast._periodLimits._upToEventStart._temperature.PeriodMin.Value;
            _scorecard.DryAir.value = CalcDryAir();
            _scorecard.PossibleUV.value = CalcPossibleUV();
            _scorecard.TempSwing.value = _weather.Forecast._periodLimits._upToEventStart._temperature.Trend.Value;
            _scorecard.SustainedWindsUpToStart.value = CalcSustainedWindsUpToStart();
            _scorecard.WarmestTemp72HoursBeforeEvent.value = CalcWarmestTemp72HoursBeforeEvent();
            _scorecard.ChanceOfHighWindGusts8BeforeEvent.value = CalcWindGusts8HoursBeforeEvent();

            // run through the scorecard data and produce metrics for the wax logic to chew on
            _scorecard._scorecardResults = ProcessResults();

            return _scorecard;
        }


        public int CalcWarmestTemp72HoursBeforeEvent()
        {
            int _retval = 0;
            // Run through the max temps and return

            _retval = (Int32)_weather.Forecast._periodLimits._Day3._temperature.PeriodMax.Value;

            if (_retval < (Int32)_weather.Forecast._periodLimits._Day2._temperature.PeriodMax.Value)
            { _retval = (Int32)_weather.Forecast._periodLimits._Day2._temperature.PeriodMax.Value; }

            if (_retval < (Int32)_weather.Forecast._periodLimits._Day1._temperature.PeriodMax.Value)
            { _retval = (Int32)_weather.Forecast._periodLimits._Day1._temperature.PeriodMax.Value; }

            if (_retval < (Int32)_weather.Forecast._periodLimits._upToEventStart._temperature.PeriodMax.Value)
            { _retval = (Int32)_weather.Forecast._periodLimits._upToEventStart._temperature.PeriodMax.Value; }

            return _retval;

        }

        public int CalcColdestTemp8HoursBeforeEvent()
        {

            int _retval = 0;
            // Run through the max temps and return

            if (_retval < (Int32)_weather.Forecast._periodLimits._upToEventStart._temperature.PeriodMin.Value)
            { _retval = (Int32)_weather.Forecast._periodLimits._upToEventStart._temperature.PeriodMax.Value; }

            return _retval;



        }

        public bool CalcWindGusts4HoursBeforeEvent()
        {
            // Do we have 2 periods of wind gusts greater than 15mph
            if (_weather.Forecast._periodLimits._upToEventStart._windGust.PeriodCount >= 2
                && _weather.Forecast._periodLimits._upToEventStart._windGust.PeriodMax > 15)
            {
                return true;
            }
            return false;
        }
        public bool CalcWindGusts8HoursBeforeEvent()
        {
            // Do we have 8 periods of wind gusts greater than 15mph
            if (_weather.Forecast._periodLimits._upToEventStart._windGust.PeriodCount >= 6
                && _weather.Forecast._periodLimits._upToEventStart._windGust.PeriodMax > 15)
            {
                return true;
            }
            return false;
        }

        public bool CalcSustainedWindsUpToStart()
        {

            // Do we have 6 periods of wind data with winds greater than 9mph
            if (_weather.Forecast._periodLimits._upToEventStart._windGust.PeriodCount >= 6
                && _weather.Forecast._periodLimits._upToEventStart._windGust.PeriodMax > 9)
            {
                return true;
            }
            return false;

        }

        public bool CalcPossibleUV()
        {
            // Do we have 6 periods of wind data with winds greater than 9mph
            if (_weather.Forecast._periodLimits._upToEventStart._skycover.PeriodTotalAmt >= 5
                && _weather.Forecast._periodLimits._afterEventStart._skycover.PeriodTotalAmt >= 2)
            {
                return true;
            }
            return false;




        }

        public bool CalcCloudlessNightBeforeEvent()
        {
            // Do we have periods the night before the event
            // Night is 6:00 PM to 12:00 AM (6 periods)
            // Will a event start before 8:00 am? So we could have 8 periods 12:01 AM to 8:00 AM 

            if (_weather.Forecast._periodLimits._Day1._skycover.ClearNightPeriods > 4
                && _weather.Forecast._periodLimits._upToEventStart._skycover.ClearSkyPeriodsBeforeRace >= 5)
            {
                return true;
            }
            return false;

        }

        public bool CalcDryAir()
        {
            // We are considering Realative Humidity at or below 30% dry
            // Is the average humidity for the periods at or below 30%

            if (_weather.Forecast._periodLimits._Day1._humidity.PeriodAve <= 30
                && _weather.Forecast._periodLimits._upToEventStart._humidity.PeriodAve <= 30)
            {
                return true;
            }

            return false;

        }

        public bool CalcChanceOfRainDuringEvent()
        {
            // If the temp is above 32 lets call it rain

            if (_weather.Forecast._periodLimits._afterEventStart._temperature.PeriodAve > 32
                && _weather.Forecast._periodLimits._afterEventStart._precipitationamount.PeriodAve > 0)
            {
                return true;
            }
            return false;
        }

        public bool CalcChanceOfIcyTrack()
        {
            // If there is rain before the event and temps are delcining

            if (_weather.Forecast._periodLimits._upToEventStart._temperature.PeriodAve > 32
                && _weather.Forecast._periodLimits._upToEventStart._temperature.PeriodAve < 36
                && _weather.Forecast._periodLimits._upToEventStart._precipitationamount.PeriodAve > 0
                && _weather.Forecast._periodLimits._upToEventStart._temperature.Trend == eTempTrend.sinking)
            {
                return true;
            }
            return false;

        }

        public WaxSeriesBase WaxTempRange()
        {
            WaxSeriesBase _retval = new WaxSeriesBase();

            //HS 0      -30 - 8             //HS 10     -10 - 15
            //HS 20     12 - 28            //HS 30     24 - 34
            //HS 40     30 - 40            //UNI       10 -40

            if (_scorecard.TempAtStart.value > HS0Min && _scorecard.TempAtStart.value < HS0Max)
            { _retval =  WaxSeriesBase.Zero; }
            
            if (_scorecard.TempAtStart.value >= HS10Min && _scorecard.TempAtStart.value < HS10Max)
            { _retval= WaxSeriesBase.Ten; }

            if (_scorecard.TempAtStart.value >= HS20Min && _scorecard.TempAtStart.value < HS20Max)
            { _retval= WaxSeriesBase.Twenty; }

            if (_scorecard.TempAtStart.value >= HS30Min && _scorecard.TempAtStart.value < HS30Max)
            { _retval = WaxSeriesBase.Thirty; }

            if (_scorecard.TempAtStart.value >= HS40Min)
            { _retval = WaxSeriesBase.Forty; }

            return _retval;
        }


        public WaxScorecardResults ProcessResults()
        {
            // Evaluate the score card results to determine a few things

            // subtract to go down a level of wax
            // add to go up a level of wax

            WaxScorecardResults _score = new WaxScorecardResults();

            _score.WaxSeriesToUse = WaxTempRange();

            _score.disciplines = _scorecard.discipline.value;

            _score.eventType = _scorecard.eventType.value;

            _score.waxrectype = _scorecard.WaxRecReqType.value;

            if (_scorecard.HumidityAtStart.value > 50)
            { _score.humiditymodifier++; }

            if (_scorecard.SnowDuringEvent.value == true)
            { _score.waxmodifier--; }

            if (_scorecard.SustainedWindsUpToStart.value == true)
            { _score.waxmodifier--; }

            if (_scorecard.eventType.value == EventTypes.Aerial)
            { }
            if (_scorecard.eventType.value == EventTypes.AlpineCombined)
            { }
            if (_scorecard.eventType.value == EventTypes.BankedSlalom)
            { }
            if (_scorecard.eventType.value == EventTypes.Biathlon)
            { }
            if (_scorecard.eventType.value == EventTypes.BigAir)
            { }
            if (_scorecard.eventType.value == EventTypes.Classic)
            { }
            if (_scorecard.eventType.value == EventTypes.Combined)
            { }
            if (_scorecard.eventType.value == EventTypes.Downhill)
            { }
            if (_scorecard.eventType.value == EventTypes.Freeriding)
            { }
            if (_scorecard.eventType.value == EventTypes.Freeskiing)
            { }
            if (_scorecard.eventType.value == EventTypes.GiantSlalom)
            { }
            if (_scorecard.eventType.value == EventTypes.HalfPipe)
            { }
            if (_scorecard.eventType.value == EventTypes.Marathon)
            { }
            if (_scorecard.eventType.value == EventTypes.Mogul)
            { }
            if (_scorecard.eventType.value == EventTypes.Nordic)
            { }
            if (_scorecard.eventType.value == EventTypes.Parallel)
            { }
            if (_scorecard.eventType.value == EventTypes.Park)
            { }
            if (_scorecard.eventType.value == EventTypes.RailJam)
            { }
            if (_scorecard.eventType.value == EventTypes.Skate)
            { }
            if (_scorecard.eventType.value == EventTypes.SkiBallet)
            { }
            if (_scorecard.eventType.value == EventTypes.Skijoring)
            { }
            if (_scorecard.eventType.value == EventTypes.Slalom)
            { }
            if (_scorecard.eventType.value == EventTypes.Slopestyle)
            { }
            if (_scorecard.eventType.value == EventTypes.SnowboardCross)
            { }
            if (_scorecard.eventType.value == EventTypes.SuperG)
            { }
            if (_scorecard.eventType.value == EventTypes.TeamEvent)
            { }
            if (_scorecard.eventType.value == EventTypes.TeamSnowboardCross)
            { }
            if (_scorecard.eventType.value == EventTypes.Telemark)
            { }

            if (_scorecard.discipline.value == RaceDisciplines.Nordic)
            { }

            if (_scorecard.discipline.value == RaceDisciplines.Alpine)
            { }

            if (_scorecard.discipline.value == RaceDisciplines.SkiJump)
            { }

            if (_scorecard.discipline.value == RaceDisciplines.Snowboard)
            { }

            if (_scorecard.WaxRecReqType.value == WaxRecType.amateur)
            { }

            if (_scorecard.WaxRecReqType.value == WaxRecType.recrational)
            { }

            if (_scorecard.WaxRecReqType.value == WaxRecType.pro)
            { }

            if (_scorecard.EventCompetitiveness.value == "Easy")
            { }

            if (_scorecard.DryAir.value == true)
            {
                _score.additivemodifier++;
                _score.electrostaticmodifier++;
            }

            if (_scorecard.EventSizeGreaterThan500Skiers.value == true && _scorecard.TempAtStart.value >= 25)
            { _score.waxmodifier++; }

            if (_scorecard.CloudlessNightBeforeEvent.value == true)
            { _score.waxmodifier--; }

            if (_scorecard.EventHeldOnLake.value == true)
            {}

            if (_scorecard.EnvironmentalFriction.value == true)
            {
                _score.additivemodifier++;
            }

            if (_scorecard.PossibleUV.value == true && _scorecard.TempAtStart.value >= 25)
            { _score.waxmodifier++; }

            if (_scorecard.ManMadeSnow.value == true)
            { _score.waxmodifier--; }

            if (_scorecard.TempSwing.value == eTempTrend.sinking)
            { _score.waxmodifier--; }

            if (_scorecard.TempSwing.value == eTempTrend.rising)
            { _score.waxmodifier++; }

            if (_scorecard.TempSwing.value == eTempTrend.stable)
            { }
      
            if (_scorecard.ChanceOfRainDuringEvent.value == true)
            { _score.waxmodifier++; }

            if (_scorecard.ChanceOfIcyTrack.value == true)
            { _score.waxmodifier--; }

            if (_scorecard.Snow4HoursBeforeEvent.value == true)
            { _score.waxmodifier--; }

            if (_scorecard.Snow8to4HoursBeforeEvent.value == true)
            { _score.waxmodifier--; }

            if (_scorecard.Snow24to8HoursBeforeEvent.value == true)
            { _score.waxmodifier--; }

            if (_scorecard.Snow48to25HoursBeforeEvent.value == true)
            { }

            if (_scorecard.Snow72to48HoursBeforeEvent.value == true)
            { }

            if (_scorecard.ChanceOfHighWindGusts4BeforeEvent.value == true)
            { _score.waxmodifier--; }

            if (_scorecard.WarmestTemp72HoursBeforeEvent.value >= 34)
            { _score.transformedsnowmodifier++; }

            if (_scorecard.ColdestTemp8HoursBeforeEvent.value <= -10)
            { _score.transformedsnowmodifier--; }

            return _score;

        }

    }
}
    