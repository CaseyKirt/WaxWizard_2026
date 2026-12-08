using WaxWizard_Service.Request;
using Wax_Wizard.Model;
using Scorecard.Model;
using Wax_Wizard_Class.Wax_Logic.Wax;
using Weatherdata.Dataset;

namespace Wax_Wizard_Class.Wax_Logic
{/// <summary>
/// The thought here is to black box the wax selection, the only thing passed to the wax objects shoud be the scorecard
/// This will allow us to insert our own scorecard into the process and see what the results would be.
/// This adds a new feature to the solution, a scratch pad idea allowing people to do what if senarios against the model
/// </summary>
/// 


    public class WaxScorecard : WaxDataBase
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
            if (_request.GetWeatherdata == WaxServiceRequest.RetriveWeatherData.live)
            {
                // Values from _results
                MapPassedValues();

                // Values from _results.weather
                MapCalculatedValues();

                // logic applied to passed in and weather Values
                RunCalculations();
            }
            else
            {
                MapManualValues();

            }

            // run through the scorecard data and produce metrics for the wax logic to chew on
            _scorecard._scorecardResults = ProcessResults();

            return _scorecard;
        }

        public void MapManualValues()
            {
            ScorecardManualModel _userdata = _request.SimulationData;
                // This is the data passed in from the debug / manual rec page

                _scorecard.eventType.Value                      = _userdata.EventType;
                _scorecard.discipline.Value                     = _userdata.Discipline;
                _scorecard.WaxRecReqType.Value                  = _userdata.RecType;
                _scorecard.TempAtStart.Value                    = _userdata.Temperature;
                _scorecard.HumidityAtStart.Value                = _userdata.Humidity;
                _scorecard.SnowDuringEvent.AmtSnowDuringEvent   = _userdata.SnowDuringEvent;
                _scorecard.EnvironmentalFriction.Value          = _userdata.EnvironmentalFriction;
                _scorecard.EventSizeGreaterThan500Skiers.Value  = _userdata.EventSize;
                _scorecard.ManMadeSnow.Value                    = false;
                _scorecard.Snow4HoursBeforeEvent.AmtSnow4HoursBeforeEvent           = _userdata.Snow4HoursBefore ;
                _scorecard.Snow8to4HoursBeforeEvent.AmtSnow8to4HoursBeforeEvent     = _userdata.Snow8to4HoursBefore;
                _scorecard.Snow24to8HoursBeforeEvent.AmtSnow24to8HoursBeforeEvent   = _userdata.Snow24to8HoursBefore;
                _scorecard.Snow48to25HoursBeforeEvent.AmtSnow48to25HoursBeforeEvent = _userdata.Snow48to25HoursBefore;
                _scorecard.Snow72to48HoursBeforeEvent.AmtSnow72to48HoursBeforeEvent = _userdata.Snow72to48HoursBefore;
                _scorecard.TempSwing.Value                                          = _userdata.TempSwing;
                _scorecard.ColdestTemp8HoursBeforeEvent.Value                       = _userdata.ColdestTemp8HoursBefore;
                _scorecard.EventCompetitiveness.Value = "Low";
                _scorecard.EventHeldOnLake.Value = false;
        }


        public void MapPassedValues()
        {
            // Non calculated Values must be passed in from database / user
            _scorecard.eventType.Value = _request._location.Event?.EventType ?? EventTypes.CrossCountry;
            _scorecard.discipline.Value = _request._location.Event?.Discipline ?? RaceDisciplines.Nordic;
            _scorecard.WaxRecReqType.Value = _request._typeofrequest;
            _scorecard.EnvironmentalFriction.Value = false;
            _scorecard.EventHeldOnLake.Value = false;
            _scorecard.EventCompetitiveness.Value = "Low";
            _scorecard.EventSizeGreaterThan500Skiers.Value = false;
            _scorecard.ManMadeSnow.Value = false;

        }

        public void MapCalculatedValues()
        {
            // calculated Values 
            _scorecard.TempAtStart.Value = (Int16)(_weather?.Forecast?._periodLimits?._upToEventStart?._temperature?.EndValue ?? 0);
            _scorecard.HumidityAtStart.Value = (Int32)(_weather?.Forecast._periodLimits._upToEventStart._humidity.EndValue ?? 0);
            _scorecard.SnowDuringEvent.AmtSnowDuringEvent = (Int32)(_weather?.Forecast._periodLimits._afterEventStart._precipitationamount.EndValue ?? 0);
            _scorecard.Snow4HoursBeforeEvent.AmtSnow4HoursBeforeEvent = (Int32)(_weather?.Forecast._periodLimits._upToEventStart._snowfallamount.EndValue ?? 0);
            _scorecard.Snow8to4HoursBeforeEvent.AmtSnow8to4HoursBeforeEvent = (Int32)(_weather?.Forecast._periodLimits._upToEventStart._snowfallamount.EndValue ?? 0);
            _scorecard.Snow24to8HoursBeforeEvent.AmtSnow24to8HoursBeforeEvent = (Int32)(_weather?.Forecast._periodLimits._Day1._snowfallamount.PeriodTotalAmt ?? 0);
            _scorecard.Snow48to25HoursBeforeEvent.AmtSnow48to25HoursBeforeEvent = (Int32)(_weather?.Forecast._periodLimits._Day2._snowfallamount.PeriodTotalAmt ?? 0);
            _scorecard.Snow72to48HoursBeforeEvent.AmtSnow72to48HoursBeforeEvent = (Int32)(_weather?.Forecast._periodLimits._Day3._snowfallamount.PeriodTotalAmt ?? 0);
            _scorecard.TempSwing.Value = _weather?.Forecast?._periodLimits?._upToEventStart?._temperature.Trend ?? eTempTrend.stable;
            _scorecard.ColdestTemp8HoursBeforeEvent.Value = (Int32)(_weather?.Forecast._periodLimits._upToEventStart._temperature.PeriodMin ?? 0.0);


        }

        public void RunCalculations()
        {

            _scorecard.ChanceOfHighWindGusts4BeforeEvent.Value = CalcWindGusts4HoursBeforeEvent();
            _scorecard.ChanceOfIcyTrack.Value = CalcChanceOfIcyTrack();
            _scorecard.ChanceOfRainDuringEvent.Value = CalcChanceOfRainDuringEvent();
            _scorecard.CloudlessNightBeforeEvent.Value = CalcCloudlessNightBeforeEvent();
            _scorecard.DryAir.Value = CalcDryAir();
            _scorecard.PossibleUV.Value = CalcPossibleUV();
            _scorecard.SustainedWindsUpToStart.Value = CalcSustainedWindsUpToStart();
            _scorecard.WarmestTemp72HoursBeforeEvent.Value = CalcWarmestTemp72HoursBeforeEvent();
            _scorecard.ChanceOfHighWindGusts8BeforeEvent.Value = CalcWindGusts8HoursBeforeEvent();

        }

        public int CalcWarmestTemp72HoursBeforeEvent()
        {
            int _retval;
            // Run through the max temps and return

            _retval = (Int32)(_weather.Forecast._periodLimits._Day3._temperature.PeriodMax ?? 0.0) ;

            if (_retval < (Int32)(_weather.Forecast._periodLimits._Day2._temperature.PeriodMax ?? 0.0))
            { _retval = (Int32)(_weather.Forecast._periodLimits._Day2._temperature.PeriodMax ?? 0.0); }

            if (_retval < (Int32)(_weather.Forecast._periodLimits._Day1._temperature.PeriodMax ?? 0.0))
            { _retval = (Int32)(_weather.Forecast._periodLimits._Day1._temperature.PeriodMax ?? 0.0); }

            if (_retval < (Int32)(_weather.Forecast._periodLimits._upToEventStart._temperature.PeriodMax ?? 0.0))
            { _retval = (Int32)(_weather.Forecast._periodLimits._upToEventStart._temperature.PeriodMax ?? 0.0); }

            return _retval;

        }

        public int CalcColdestTemp8HoursBeforeEvent()
        {

            int _retval = 0;
            // Run through the max temps and return

            if (_retval < (Int32)(_weather.Forecast._periodLimits._upToEventStart._temperature.PeriodMin ?? 0.0))
            { _retval = (Int32)(_weather.Forecast._periodLimits._upToEventStart._temperature.PeriodMax ?? 0.0); }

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

            if (_scorecard.TempAtStart.Value > HS0Min && _scorecard.TempAtStart.Value < HS0Max)
            { _retval =  WaxSeriesBase.Zero; }
            
            if (_scorecard.TempAtStart.Value >= HS10Min && _scorecard.TempAtStart.Value < HS10Max)
            { _retval= WaxSeriesBase.Ten; }

            if (_scorecard.TempAtStart.Value >= HS20Min && _scorecard.TempAtStart.Value < HS20Max)
            { _retval= WaxSeriesBase.Twenty; }

            if (_scorecard.TempAtStart.Value >= HS30Min && _scorecard.TempAtStart.Value < HS30Max)
            { _retval = WaxSeriesBase.Thirty; }

            if (_scorecard.TempAtStart.Value >= HS40Min)
            { _retval = WaxSeriesBase.Forty; }

            return _retval;
        }


        public WaxScorecardResults ProcessResults()
        {
            // Evaluate the score card results to determine a few things

            // subtract to go down a level of wax
            // add to go up a level of wax

            WaxScorecardResults _score = new WaxScorecardResults();

            ReasoningHandler reasoningHandler = new ReasoningHandler();
          
            IList<Reasoning> Reasons = new List<Reasoning>();

            _score.WaxSeriesToUse = WaxTempRange();

            _score.disciplines = _scorecard.discipline.Value;
            reasoningHandler.AddReasoning(Reasons,
                      _scorecard.discipline.Value.ToString(),
                      _scorecard.discipline.Description,
                      _scorecard.discipline.Effect,
                      _scorecard.discipline.EffectScore);
                      _score.waxmodifiertotalscore += _scorecard.discipline.EffectScore;


            _score.eventType = _scorecard.eventType.Value;
            reasoningHandler.AddReasoning(Reasons,
                      _scorecard.eventType.Value.ToString(),
                      _scorecard.eventType.Description,
                      _scorecard.eventType.Effect,
                      _scorecard.eventType.EffectScore);
                      _score.waxmodifiertotalscore += _scorecard.eventType.EffectScore;


            _score.waxrectype = _scorecard.WaxRecReqType.Value;
            reasoningHandler.AddReasoning(Reasons,
                      _scorecard.WaxRecReqType.Value.ToString(),
                      _scorecard.WaxRecReqType.Description,
                      _scorecard.WaxRecReqType.Effect,
                      _scorecard.WaxRecReqType.EffectScore);
                      _score.waxmodifiertotalscore += _scorecard.WaxRecReqType.EffectScore;

            _score.TempAtStart = _scorecard.TempAtStart.Value;
                reasoningHandler.AddReasoning(Reasons,
                      _scorecard.TempAtStart.Value.ToString(),
                      _scorecard.TempAtStart.Description,
                      _scorecard.TempAtStart.Effect,
                      _scorecard.TempAtStart.EffectScore);
                      _score.waxmodifiertotalscore += _scorecard.TempAtStart.EffectScore;

            if (_scorecard.HumidityAtStart.Value > 50)
            { _score.humiditymodifier++;
              _score.waxmodifiertotalscore += _scorecard.HumidityAtStart.EffectScore;
                reasoningHandler.AddReasoning(Reasons,
                                         _scorecard.HumidityAtStart.Value.ToString(),
                                         _scorecard.HumidityAtStart.Description,
                                         _scorecard.HumidityAtStart.Effect,
                                         _scorecard.HumidityAtStart.EffectScore);
            }


            if (_scorecard.SnowDuringEvent.Value == true)
            { _score.waxmodifier--;
              _score.waxmodifiertotalscore += _scorecard.SnowDuringEvent.EffectScore;
                reasoningHandler.AddReasoning(Reasons,
                                          _scorecard.SnowDuringEvent.Value.ToString(),
                                          _scorecard.SnowDuringEvent.Description,
                                          _scorecard.SnowDuringEvent.Effect,
                                          _scorecard.SnowDuringEvent.EffectScore);
            }

            if (_scorecard.SustainedWindsUpToStart.Value == true)
            { _score.waxmodifier--;
              _score.waxmodifiertotalscore += _scorecard.SustainedWindsUpToStart.EffectScore;
                reasoningHandler.AddReasoning(Reasons,
                                  _scorecard.SustainedWindsUpToStart.Value.ToString(),
                                  _scorecard.SustainedWindsUpToStart.Description,
                                  _scorecard.SustainedWindsUpToStart.Effect,
                                  _scorecard.SustainedWindsUpToStart.EffectScore);
            }

            if (_scorecard.eventType.Value == EventTypes.Aerial)
            { }
            if (_scorecard.eventType.Value == EventTypes.AlpineCombined)
            { }
            if (_scorecard.eventType.Value == EventTypes.BankedSlalom)
            { }
            if (_scorecard.eventType.Value == EventTypes.Biathlon)
            { }
            if (_scorecard.eventType.Value == EventTypes.BigAir)
            { }
            if (_scorecard.eventType.Value == EventTypes.Classic)
            { }
            if (_scorecard.eventType.Value == EventTypes.Combined)
            { }
            if (_scorecard.eventType.Value == EventTypes.Downhill)
            { }
            if (_scorecard.eventType.Value == EventTypes.Freeriding)
            { }
            if (_scorecard.eventType.Value == EventTypes.Freeskiing)
            { }
            if (_scorecard.eventType.Value == EventTypes.GiantSlalom)
            { }
            if (_scorecard.eventType.Value == EventTypes.HalfPipe)
            { }
            if (_scorecard.eventType.Value == EventTypes.Marathon)
            { }
            if (_scorecard.eventType.Value == EventTypes.Mogul)
            { }
            if (_scorecard.eventType.Value == EventTypes.CrossCountry)
            { }
            if (_scorecard.eventType.Value == EventTypes.Parallel)
            { }
            if (_scorecard.eventType.Value == EventTypes.Park)
            { }
            if (_scorecard.eventType.Value == EventTypes.RailJam)
            { }
            if (_scorecard.eventType.Value == EventTypes.Skate)
            { }
            if (_scorecard.eventType.Value == EventTypes.SkiBallet)
            { }
            if (_scorecard.eventType.Value == EventTypes.Skijoring)
            { }
            if (_scorecard.eventType.Value == EventTypes.Slalom)
            { }
            if (_scorecard.eventType.Value == EventTypes.Slopestyle)
            { }
            if (_scorecard.eventType.Value == EventTypes.SnowboardCross)
            { }
            if (_scorecard.eventType.Value == EventTypes.SuperG)
            { }
            if (_scorecard.eventType.Value == EventTypes.TeamEvent)
            { }
            if (_scorecard.eventType.Value == EventTypes.TeamSnowboardCross)
            { }
            if (_scorecard.eventType.Value == EventTypes.Telemark)
            { }

            if (_scorecard.discipline.Value == RaceDisciplines.Nordic)
            { }

            if (_scorecard.discipline.Value == RaceDisciplines.Alpine)
            { }

            if (_scorecard.discipline.Value == RaceDisciplines.SkiJump)
            { }

            if (_scorecard.discipline.Value == RaceDisciplines.Snowboard)
            { }

            if (_scorecard.WaxRecReqType.Value == WaxRecType.amateur)
            { }

            if (_scorecard.WaxRecReqType.Value == WaxRecType.recreational)
            { }

            if (_scorecard.WaxRecReqType.Value == WaxRecType.pro)
            { }

            if (_scorecard.EventCompetitiveness.Value == "Easy")
            { }

            if (_scorecard.DryAir.Value == true)
            {
                _score.additivemodifier++;
                _score.electrostaticmodifier++;
                _score.waxmodifiertotalscore += _scorecard.DryAir.EffectScore;
                reasoningHandler.AddReasoning(Reasons,
                      _scorecard.DryAir.Value.ToString(),
                      _scorecard.DryAir.Description,
                      _scorecard.DryAir.Effect,
                      _scorecard.DryAir.EffectScore);
            }

            if (_scorecard.EventSizeGreaterThan500Skiers.Value == true && _scorecard.TempAtStart.Value >= 25)
            {
                _score.waxmodifier++;
                _score.waxmodifiertotalscore += _scorecard.EventSizeGreaterThan500Skiers.EffectScore;
                reasoningHandler.AddReasoning(Reasons,
                      _scorecard.EventSizeGreaterThan500Skiers.Value.ToString(),
                      _scorecard.EventSizeGreaterThan500Skiers.Description,
                      _scorecard.EventSizeGreaterThan500Skiers.Effect,
                      _scorecard.EventSizeGreaterThan500Skiers.EffectScore);
            }

            if (_scorecard.CloudlessNightBeforeEvent.Value == true)
            {
                _score.waxmodifier--;
                _score.waxmodifiertotalscore += _scorecard.CloudlessNightBeforeEvent.EffectScore;
                reasoningHandler.AddReasoning(Reasons,
                          _scorecard.CloudlessNightBeforeEvent.Value.ToString(),
                          _scorecard.CloudlessNightBeforeEvent.Description,
                          _scorecard.CloudlessNightBeforeEvent.Effect,
                          _scorecard.CloudlessNightBeforeEvent.EffectScore);
            }

            if (_scorecard.EventHeldOnLake.Value == true)
            {}

            if (_scorecard.EnvironmentalFriction.Value == true)
            { 
                _score.additivemodifier++;
                _score.waxmodifiertotalscore += _scorecard.EnvironmentalFriction.EffectScore;
                reasoningHandler.AddReasoning(Reasons,
                          _scorecard.EnvironmentalFriction.Value.ToString(),
                          _scorecard.EnvironmentalFriction.Description,
                          _scorecard.EnvironmentalFriction.Effect,
                          _scorecard.EnvironmentalFriction.EffectScore);
            }

            if (_scorecard.PossibleUV.Value == true && _scorecard.TempAtStart.Value >= 25)
            { 
                _score.waxmodifier++;
                _score.waxmodifiertotalscore += _scorecard.PossibleUV.EffectScore;
                reasoningHandler.AddReasoning(Reasons,
                          _scorecard.PossibleUV.Value.ToString(),
                          _scorecard.PossibleUV.Description,
                          _scorecard.PossibleUV.Effect,
                          _scorecard.PossibleUV.EffectScore);
            }

            if (_scorecard.ManMadeSnow.Value == true)
            { 
                _score.waxmodifier--;
                _score.waxmodifiertotalscore += _scorecard.ManMadeSnow.EffectScore;
                reasoningHandler.AddReasoning(Reasons,
                          _scorecard.ManMadeSnow.Value.ToString(),
                          _scorecard.ManMadeSnow.Description,
                          _scorecard.ManMadeSnow.Effect,
                          _scorecard.ManMadeSnow.EffectScore);
            }

            if (_scorecard.TempSwing.Value == eTempTrend.sinking)
            { 
                _score.waxmodifier--;
                _score.waxmodifiertotalscore += _scorecard.TempSwing.EffectScore;
                reasoningHandler.AddReasoning(Reasons,
                          _scorecard.TempSwing.Value?.ToString() ?? "Unknown",
                          _scorecard.TempSwing.Description,
                          "Go down a wax level as the temp is decreasing enough during the event to call for this",
                          _scorecard.TempSwing.EffectScore);
            }

            if (_scorecard.TempSwing.Value == eTempTrend.rising)
            { 
                _score.waxmodifier++;
                _score.waxmodifiertotalscore += _scorecard.TempSwing.EffectScore;
                reasoningHandler.AddReasoning(Reasons,
                              _scorecard.TempSwing.Value?.ToString() ?? "Unknown",
                              _scorecard.TempSwing.Description,
                              "Go up a wax level as the temp is increasing enough during the event to call for this",
                              _scorecard.TempSwing.EffectScore);
            }

            if (_scorecard.TempSwing.Value == eTempTrend.stable)
            {
                _score.waxmodifiertotalscore += _scorecard.TempSwing.EffectScore;
                reasoningHandler.AddReasoning(Reasons,
                          _scorecard.TempSwing.Value?.ToString() ?? "Unknown",
                          "Will the temperature change significantly during the event",
                          "With no real big change in the temp the wax should stay at temp",
                          80);
            }
      
            if (_scorecard.ChanceOfRainDuringEvent.Value == true)
            { 
                _score.waxmodifier++;
                _score.waxmodifiertotalscore += _scorecard.ChanceOfRainDuringEvent.EffectScore;
                reasoningHandler.AddReasoning(Reasons,
                              _scorecard.ChanceOfRainDuringEvent.Value.ToString(),
                              _scorecard.ChanceOfRainDuringEvent.Description,
                              _scorecard.ChanceOfRainDuringEvent.Effect,
                              _scorecard.ChanceOfRainDuringEvent.EffectScore);
            }

            if (_scorecard.ChanceOfIcyTrack.Value == true)
            { 
                _score.waxmodifier--;
                _score.waxmodifiertotalscore += _scorecard.ChanceOfIcyTrack.EffectScore;
                reasoningHandler.AddReasoning(Reasons,
                              _scorecard.ChanceOfIcyTrack.Value.ToString(),
                              _scorecard.ChanceOfIcyTrack.Description,
                              _scorecard.ChanceOfIcyTrack.Effect,
                              _scorecard.ChanceOfIcyTrack.EffectScore);
            }

            if (_scorecard.Snow4HoursBeforeEvent.Value == true)
            { 
                _score.waxmodifier--;
                _score.waxmodifiertotalscore += _scorecard.Snow4HoursBeforeEvent.EffectScore;
                reasoningHandler.AddReasoning(Reasons,
                              _scorecard.Snow4HoursBeforeEvent.Value.ToString(),
                              _scorecard.Snow4HoursBeforeEvent.Description,
                              _scorecard.Snow4HoursBeforeEvent.Effect,
                              _scorecard.Snow4HoursBeforeEvent.EffectScore);
            }

            if (_scorecard.Snow8to4HoursBeforeEvent.Value == true)
            { 
                _score.waxmodifier--;
                _score.waxmodifiertotalscore += _scorecard.Snow8to4HoursBeforeEvent.EffectScore;
                reasoningHandler.AddReasoning(Reasons,
                              _scorecard.Snow8to4HoursBeforeEvent.Value.ToString(),
                              _scorecard.Snow8to4HoursBeforeEvent.Description,
                              _scorecard.Snow8to4HoursBeforeEvent.Effect,
                              _scorecard.Snow8to4HoursBeforeEvent.EffectScore);
            }

            if (_scorecard.Snow24to8HoursBeforeEvent.Value == true)
            { 
                _score.waxmodifier--;
                _score.waxmodifiertotalscore += _scorecard.Snow24to8HoursBeforeEvent.EffectScore;
                reasoningHandler.AddReasoning(Reasons,
                              _scorecard.Snow24to8HoursBeforeEvent.Value.ToString(),
                              _scorecard.Snow24to8HoursBeforeEvent.Description,
                              _scorecard.Snow24to8HoursBeforeEvent.Effect,
                              _scorecard.Snow24to8HoursBeforeEvent.EffectScore);
            }

            if (_scorecard.Snow48to25HoursBeforeEvent.Value == true)
            {
                _score.waxmodifiertotalscore += _scorecard.Snow48to25HoursBeforeEvent.EffectScore;
                reasoningHandler.AddReasoning(Reasons,
                          _scorecard.Snow48to25HoursBeforeEvent.Value.ToString(),
                          _scorecard.Snow48to25HoursBeforeEvent.Description,
                          _scorecard.Snow48to25HoursBeforeEvent.Effect,
                          _scorecard.Snow48to25HoursBeforeEvent.EffectScore);
            }

            if (_scorecard.Snow72to48HoursBeforeEvent.Value == true)
           {
                _score.waxmodifiertotalscore += _scorecard.Snow72to48HoursBeforeEvent.EffectScore;
                reasoningHandler.AddReasoning(Reasons,
                              _scorecard.Snow72to48HoursBeforeEvent.Value.ToString(),
                              _scorecard.Snow72to48HoursBeforeEvent.Description,
                              _scorecard.Snow72to48HoursBeforeEvent.Effect,
                              _scorecard.Snow72to48HoursBeforeEvent.EffectScore);
            }

            if (_scorecard.ChanceOfHighWindGusts4BeforeEvent.Value == true)
            { 
                _score.waxmodifier--;
                _score.waxmodifiertotalscore += _scorecard.ChanceOfHighWindGusts4BeforeEvent.EffectScore;
                reasoningHandler.AddReasoning(Reasons,
                              _scorecard.ChanceOfHighWindGusts4BeforeEvent.Value.ToString(),
                              _scorecard.ChanceOfHighWindGusts4BeforeEvent.Description,
                              _scorecard.ChanceOfHighWindGusts4BeforeEvent.Effect,
                              _scorecard.ChanceOfHighWindGusts4BeforeEvent.EffectScore);
            }

            if (_scorecard.WarmestTemp72HoursBeforeEvent.Value >= 34)
            { 
                _score.transformedsnowmodifier++;
                _score.waxmodifiertotalscore += _scorecard.WarmestTemp72HoursBeforeEvent.EffectScore;
                reasoningHandler.AddReasoning(Reasons,
                              _scorecard.WarmestTemp72HoursBeforeEvent.Value.ToString(),
                              _scorecard.WarmestTemp72HoursBeforeEvent.Description,
                              _scorecard.WarmestTemp72HoursBeforeEvent.Effect,
                              _scorecard.WarmestTemp72HoursBeforeEvent.EffectScore);
            }

            if (_scorecard.ColdestTemp8HoursBeforeEvent.Value <= -10)
            { 
                _score.transformedsnowmodifier--;
                _score.waxmodifiertotalscore += _scorecard.ColdestTemp8HoursBeforeEvent.EffectScore;
                reasoningHandler.AddReasoning(Reasons,
                              _scorecard.ColdestTemp8HoursBeforeEvent.Value.ToString(),
                              _scorecard.ColdestTemp8HoursBeforeEvent.Description,
                              _scorecard.ColdestTemp8HoursBeforeEvent.Effect,
                              _scorecard.ColdestTemp8HoursBeforeEvent.EffectScore);
            }

            _score.Reasons = Reasons;

            return _score;



        }

    }



    public class ReasoningHandler
    {

        // This method will create and add a new Reasoning object to the Reasons list
        public void AddReasoning(IList<Reasoning> Reasons, string _Value, string _description, string _effect, int _score)
        {
            var reasoning = new Reasoning(_Value, _description, _effect, _score);
            Reasons.Add(reasoning); // Add the new reasoning object to the list
        }
    }
}
    