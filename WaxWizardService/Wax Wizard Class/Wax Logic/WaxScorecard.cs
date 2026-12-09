using WaxWizard_Service.Request;
using Wax_Wizard.Model;
using Scorecard.Model;
using Wax_Wizard_Class.Wax_Logic.Wax;
using Weatherdata.Dataset;
using Weatherdata.Forecast;

namespace Wax_Wizard_Class.Wax_Logic
{/// <summary>
/// The thought here is to black box the wax selection, the only thing passed to the wax objects should be the scorecard
/// This will allow us to insert our own scorecard into the process and see what the results would be.
/// This adds a new feature to the solution, a scratch pad idea allowing people to do what if scenarios against the model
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
            if (_request.GetWeatherdata == WaxServiceRequest.RetrieveWeatherData.live)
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
                _scorecard.ManMadeSnow.Value                    = _userdata.ManMadeSnow;
                _scorecard.Snow4HoursBeforeEvent.AmtSnow4HoursBeforeEvent           = _userdata.Snow4HoursBefore ;
                _scorecard.Snow8to4HoursBeforeEvent.AmtSnow8to4HoursBeforeEvent     = _userdata.Snow8to4HoursBefore;
                _scorecard.Snow24to8HoursBeforeEvent.AmtSnow24to8HoursBeforeEvent   = _userdata.Snow24to8HoursBefore;
                _scorecard.Snow48to25HoursBeforeEvent.AmtSnow48to25HoursBeforeEvent = _userdata.Snow48to25HoursBefore;
                _scorecard.Snow72to48HoursBeforeEvent.AmtSnow72to48HoursBeforeEvent = _userdata.Snow72to48HoursBefore;
                _scorecard.TempSwing.Value                                          = _userdata.TempSwing;
                _scorecard.ColdestTemp8HoursBeforeEvent.Value                       = _userdata.ColdestTemp8HoursBefore;
                _scorecard.Sky.Value                                                = _userdata.Sky;
                _scorecard.Sky.Shaded                                               = _userdata.ShadedCourse;
                _scorecard.EventStart                                               = _userdata.EventStartTime;
                _scorecard.Season = SunSeasons.For(_userdata.SimulationDate ?? DateOnly.FromDateTime(DateTime.Today), out bool simOutOfSeason);
                _scorecard.SeasonOutOfRange = simOutOfSeason;
                _scorecard.TempDropDuringEvent                                      = _userdata.Temperature - _userdata.TemperatureDuringEvent;
                _scorecard.TempAtEnd                                                = _userdata.TemperatureDuringEvent;
                _scorecard.WarmestTemp72HoursBeforeEvent.Value                      = _userdata.WarmestTemp72HoursBefore;
                _scorecard.SustainedWindsUpToStart.Value                            = _userdata.SustainedWind;
                _scorecard.ChanceOfHighWindGusts4BeforeEvent.Value                  = _userdata.WindGusts;
                _scorecard.CloudlessNightBeforeEvent.Value                          = _userdata.ClearNightBefore;
                _scorecard.ChanceOfRainDuringEvent.Value                            = _userdata.RainDuringEvent;
                _scorecard.ChanceOfIcyTrack.Value                                   = _userdata.IcyTrack;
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
            _scorecard.EventStart = _request._location.Event?.EventStartTime;
            _scorecard.Season = SunSeasons.For(_request._location.Event?.EventDate ?? DateOnly.FromDateTime(DateTime.Today), out bool liveOutOfSeason);
            _scorecard.SeasonOutOfRange = liveOutOfSeason;

        }

        public void MapCalculatedValues()
        {
            // calculated Values 
            _scorecard.TempAtStart.Value = (Int16)(_weather?.Forecast?._periodLimits?._upToEventStart?._temperature?.EndValue ?? 0);
            _scorecard.HumidityAtStart.Value = (Int32)(_weather?.Forecast._periodLimits._upToEventStart._humidity.EndValue ?? 0);
            // NWS forecast amounts arrive in millimetres; the scorecard works in inches of snow.
            // Snow during the event uses the forecast snowfall for the race, not total precipitation, so rain is not counted as snow.
            var limits = _weather?.Forecast?._periodLimits;
            // The last 8 hours and the race itself are summed hour by hour from the event start.
            // Without an event time or hourly data, fall back to the period totals (the last 8 hours then count once, as 0–4 h).
            var hourly = _weather?.Forecast?._properties?._SnowFallHourly;
            var eventStart = _request._location?.Event?.EventDateTime;
            if (eventStart is DateTime start && hourly is { Count: > 0 })
            {
                _scorecard.SnowDuringEvent.AmtSnowDuringEvent = SnowfallBetween(hourly, start, start.AddHours(4));
                _scorecard.Snow4HoursBeforeEvent.AmtSnow4HoursBeforeEvent = SnowfallBetween(hourly, start.AddHours(-4), start);
                _scorecard.Snow8to4HoursBeforeEvent.AmtSnow8to4HoursBeforeEvent = SnowfallBetween(hourly, start.AddHours(-8), start.AddHours(-4));
            }
            else
            {
                _scorecard.SnowDuringEvent.AmtSnowDuringEvent = MillimetresToInches(limits?._afterEventStart?._snowfallamount?.PeriodTotalAmt);
                _scorecard.Snow4HoursBeforeEvent.AmtSnow4HoursBeforeEvent = MillimetresToInches(limits?._upToEventStart?._snowfallamount?.PeriodTotalAmt);
                _scorecard.Snow8to4HoursBeforeEvent.AmtSnow8to4HoursBeforeEvent = 0;
            }
            _scorecard.Snow24to8HoursBeforeEvent.AmtSnow24to8HoursBeforeEvent = MillimetresToInches(limits?._Day1?._snowfallamount?.PeriodTotalAmt);
            _scorecard.Snow48to25HoursBeforeEvent.AmtSnow48to25HoursBeforeEvent = MillimetresToInches(limits?._Day2?._snowfallamount?.PeriodTotalAmt);
            _scorecard.Snow72to48HoursBeforeEvent.AmtSnow72to48HoursBeforeEvent = MillimetresToInches(limits?._Day3?._snowfallamount?.PeriodTotalAmt);
            _scorecard.TempSwing.Value = _weather?.Forecast?._periodLimits?._upToEventStart?._temperature.Trend ?? eTempTrend.stable;
            _scorecard.ColdestTemp8HoursBeforeEvent.Value = (Int32)(_weather?.Forecast._periodLimits._upToEventStart._temperature.PeriodMin ?? 0.0);
            var lowestDuringEvent = _weather?.Forecast?._periodLimits?._afterEventStart?._temperature?.PeriodMin;
            _scorecard.TempDropDuringEvent = lowestDuringEvent is null ? null : _scorecard.TempAtStart.Value - (int)lowestDuringEvent.Value;
            var endOfEvent = _weather?.Forecast?._periodLimits?._afterEventStart?._temperature?.EndValue;
            _scorecard.TempAtEnd = endOfEvent is null ? null : (int)Math.Round(endOfEvent.Value);


        }

        /// <summary>
        /// Inches of snow forecast from <paramref name="from"/> (inclusive) to <paramref name="to"/> (exclusive),
        /// summed from hourly snowfall in millimetres.
        /// </summary>
        public static decimal SnowfallBetween(IEnumerable<ValueAtTimeDouble> hourlyMm, DateTime from, DateTime to)
            => MillimetresToInches(hourlyMm.Where(h => h.ValidTime >= from && h.ValidTime < to).Sum(h => h.Value ?? 0));

        /// <summary>Forecast millimetres to inches, to the nearest thousandth; missing data is no snow.</summary>
        public static decimal MillimetresToInches(double? mm)
            => mm is null ? 0m : Math.Round((decimal)mm.Value / 25.4m, 3);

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

            // Average forecast cloud cover over the race, in the five meteorological sky categories.
            _scorecard.Sky.Value = SkyConditionText.FromCloudPercent(ForecastCloudCoverDuringRace());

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
            // Do we have 6 periods of wind gusts greater than 15mph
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

        /// <summary>
        /// Average forecast cloud cover (%) over the race. Falls back to the value at the start
        /// when the forecast has no periods after the start; null when there is no sky data at all.
        /// </summary>
        public double? ForecastCloudCoverDuringRace()
        {
            var during = _weather?.Forecast?._periodLimits?._afterEventStart?._skycover;
            if (during is not null && (during.PeriodCount ?? 0) > 0)
                return during.PeriodAve;

            return _weather?.Forecast?._periodLimits?._upToEventStart?._skycover?.EndValue;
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
            // We are considering relative humidity at or below 30% dry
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
            // If there is rain before the event and temps are declining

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

            // Picks the wax whose name is nearest the start temperature; ranges are in WaxDataBase.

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


        /// <summary>
        /// Turns the weighted vote total into a wax step: any colder total = one step colder (-1),
        /// 0 to +1 = stay at temp (0), +2 or more = warmer (+1).
        /// Two steps colder is never reached by votes alone; see <see cref="TwoStepsColder"/>.
        /// </summary>
        public static int BandVotes(int votes) => votes switch
        {
            <= -1 => -1,
            >= 2 => 1,
            _ => 0,
        };

        // How close to the bottom of its series the start temperature must be to count as "the lower edge" (°F).
        public const int LowerEdgeBand = 3;

        // How far the temperature must fall from the start during the event to count as a crash (°F, more than this).
        public const int TempCrashDegrees = 19;

        /// <summary>
        /// Two steps colder is deliberately rare. All three must hold:
        /// the start temperature sits on the lower edge of HS 20, 30 or 40 (within <see cref="LowerEdgeBand"/>°F of its bottom);
        /// the temperature crashes by more than <see cref="TempCrashDegrees"/>°F during the event;
        /// and at least one reason to go colder has nothing to do with temperature (snow, man-made snow, ice, wind, dry air, dirt).
        /// </summary>
        public static bool TwoStepsColder(int tempAtStart, WaxSeriesBase series, int? tempDrop, bool nonTempColderReason)
        {
            var ranges = new WaxDataBase();
            int? seriesMin = series switch
            {
                WaxSeriesBase.Twenty => ranges.HS20Min,
                WaxSeriesBase.Thirty => ranges.HS30Min,
                WaxSeriesBase.Forty => ranges.HS40Min,
                _ => null, // HS 00 and HS 10 have no series two steps colder
            };

            return seriesMin is not null
                && tempAtStart - seriesMin.Value <= LowerEdgeBand
                && (tempDrop ?? 0) > TempCrashDegrees
                && nonTempColderReason;
        }

        /// <summary>
        /// True when at least 2 hours of a 4-hour race starting at <paramref name="start"/> fall between 10:00 and 15:00.
        /// An unknown start time counts as midday.
        /// </summary>
        public static bool RaceInHighSun(TimeOnly? start)
        {
            if (start is null) return true;
            double s = start.Value.Hour + start.Value.Minute / 60.0;
            double overlap = Math.Min(s + 4, 15) - Math.Max(s, 10);
            return overlap >= 2;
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

            // Discipline, event type and request level are recorded for the results but aren't reasons:
            // none of them changes the pick, so listing them would only confuse the reader.
            _score.disciplines = _scorecard.discipline.Value;
            _score.eventType = _scorecard.eventType.Value;
            _score.waxrectype = _scorecard.WaxRecReqType.Value;

            _score.TempAtStart = _scorecard.TempAtStart.Value;
            _score.TempAtEnd = _scorecard.TempAtEnd;
                reasoningHandler.AddReasoning(Reasons,
                      _scorecard.TempAtStart.Value.ToString(),
                      _scorecard.TempAtStart.Description,
                      _scorecard.TempAtStart.Effect,
                      _scorecard.TempAtStart.EffectScore);

            if (_scorecard.HumidityAtStart.Value > 50)
            { _score.humiditymodifier++;
                reasoningHandler.AddReasoning(Reasons,
                                         _scorecard.HumidityAtStart.Value.ToString(),
                                         _scorecard.HumidityAtStart.Description,
                                         _scorecard.HumidityAtStart.Effect,
                                         _scorecard.HumidityAtStart.EffectScore);
            }


            if (_scorecard.DryAir.Value == true)
            {
                _score.additivemodifier++;
                _score.electrostaticmodifier++;
                reasoningHandler.AddReasoning(Reasons,
                      _scorecard.DryAir.Value.ToString(),
                      _scorecard.DryAir.Description,
                      _scorecard.DryAir.Effect,
                      _scorecard.DryAir.EffectScore);
            }
            if (_scorecard.EnvironmentalFriction.Value == true)
            { 
                _score.additivemodifier++;
                reasoningHandler.AddReasoning(Reasons,
                          _scorecard.EnvironmentalFriction.Value.ToString(),
                          _scorecard.EnvironmentalFriction.Description,
                          _scorecard.EnvironmentalFriction.Effect,
                          _scorecard.EnvironmentalFriction.EffectScore);
            }

            // ---- Banded scoring -------------------------------------------------------------
            // Each influence casts a weighted vote: negative = harder (colder) wax, positive = softer (warmer).
            // Strong colder reasons count 2, moderate ones 1, warmer reasons at most 1 each, because a cold wax
            // on warm snow is only slower while a warm wax on cold snow is a disaster. The total is then banded.
            int votes = 0;
            int temp = _scorecard.TempAtStart.Value;

            // Set when a colder vote comes from something other than temperature (snow, ice, wind, dry air...).
            bool nonTempColderReason = _scorecard.EnvironmentalFriction.Value;

            void Vote(int weight, string value, string description, string effect, int effectScore, bool temperatureReason = false, string? label = null)
            {
                votes += weight;
                if (weight < 0 && !temperatureReason) nonTempColderReason = true;
                Reasons.Add(new Reasoning(value, description, effect, effectScore)
                {
                    Kind = weight < 0 ? ReasonKind.Colder : ReasonKind.Warmer,
                    Weight = weight,
                    Label = label ?? description,
                });
            }

            // A factor that was looked at but did not change the pick: listed as "Also checked" on the results.
            void Note(string value, string description, string effect, int effectScore)
            {
                Reasons.Add(new Reasoning(value, description, effect, effectScore) { Kind = ReasonKind.Checked, Label = description });
            }

            // ---- Has new snow had a chance to transform? ---------------------------------------
            var sky = _scorecard.Sky.Value;
            bool shaded = _scorecard.Sky.Shaded;
            var season = _scorecard.Season;
            // Low early-season sun barely touches the snow; spring sun is strong enough that partly sunny counts as full sun.
            bool sunOnSnow = !shaded && sky.HasSun() && season != SunSeason.EarlySeason;
            bool fullSun = !shaded && (sky.IsSunny() || (season == SunSeason.Spring && sky.HasSun()));
            int fullSunMinTemp = season == SunSeason.Spring ? 18 : 22;
            bool fullSunTemp = temp >= fullSunMinTemp && temp <= 31;

            if (!shaded && sky.HasSun())
                Note(season.Label(), "Time of season",
                     _scorecard.SeasonOutOfRange
                         ? "Outside the ski season, so the sun is treated as midwinter strength"
                         : season switch
                         {
                             SunSeason.EarlySeason => "Low early-season sun has little effect on the snow",
                             SunSeason.Spring => "High spring sun softens the snow sooner and at colder temperatures",
                             _ => "Midwinter sun",
                         }, 50);

            if (_scorecard.WarmestTemp72HoursBeforeEvent.Value >= 34)
            {
                _score.transformedsnowmodifier++;
                Note(_scorecard.WarmestTemp72HoursBeforeEvent.Value + "°F",
                     "Warmest in the last 3 days",
                     "Above-freezing temperatures in the last 72 hours will have rounded off new snow",
                     _scorecard.WarmestTemp72HoursBeforeEvent.EffectScore);
            }

            if (sunOnSnow && temp >= 20)
            {
                _score.transformedsnowmodifier++;
                Note(sky.Label(), _scorecard.Sky.Description,
                     "Sun on the snow at 20°F or warmer rounds new crystals, so new snow is less abrasive", 70);
            }

            if (_scorecard.ColdestTemp8HoursBeforeEvent.Value <= -10)
            {
                _score.transformedsnowmodifier--;
                Note(_scorecard.ColdestTemp8HoursBeforeEvent.Value.ToString(),
                     _scorecard.ColdestTemp8HoursBeforeEvent.Description,
                     "Deep cold keeps snow crystals sharp; new snow will not transform",
                     _scorecard.ColdestTemp8HoursBeforeEvent.EffectScore);
            }

            bool snowTransforms = _score.transformedsnowmodifier > 0;

            // ---- New snow --------------------------------------------------------------------
            // Where the snow sits matters as much as when it fell. Groomers mill and pack the trail a few hours
            // before the start, so snow from 8–48 hours out is worked into the base and loses much of its bite.
            // Snow that falls after grooming (last 8 hours) or during the race sits loose on top, sharp and untouched.
            // Only the strongest snow window counts; they do not stack.
            bool freshOnTop = _scorecard.SnowDuringEvent.Value || _scorecard.Snow4HoursBeforeEvent.Value
                           || _scorecard.Snow8to4HoursBeforeEvent.Value;
            bool groomedIn = _scorecard.Snow24to8HoursBeforeEvent.Value || _scorecard.Snow48to25HoursBeforeEvent.Value;
            bool olderSnow = _scorecard.Snow72to48HoursBeforeEvent.Value;

            if (freshOnTop)
            {
                string amounts = $"{_scorecard.SnowDuringEvent.AmtSnowDuringEvent}\" during, "
                               + $"{_scorecard.Snow4HoursBeforeEvent.AmtSnow4HoursBeforeEvent}\" 0–4 h, "
                               + $"{_scorecard.Snow8to4HoursBeforeEvent.AmtSnow8to4HoursBeforeEvent}\" 4–8 h";
                bool heavyDuringRace = _scorecard.SnowDuringEvent.AmtSnowDuringEvent >= SnowAmounts.HeavyDuringRace;
                if (heavyDuringRace)
                    Vote(-2, amounts, "2 inches or more of snow during the race",
                         "Fresh snow keeps landing on the track faster than sun or warmth can round it off, and the skis have to push and compact it as well as glide: go harder, and expect a slower track whatever the wax", _scorecard.SnowDuringEvent.EffectScore, label: "heavy snow during the race");
                else if (snowTransforms)
                    Vote(-1, amounts, "New snow in the last 8 hours or during your ski",
                         "Loose new snow on top of the track, though warmth or sun is rounding it off: go one step harder", _scorecard.Snow4HoursBeforeEvent.EffectScore, label: "new snow on top of the track, though sun or warmth is rounding it off");
                else
                    Vote(-2, amounts, "New snow in the last 8 hours or during your ski",
                         "Loose, sharp crystals on top of the track are abrasive: go harder", _scorecard.Snow4HoursBeforeEvent.EffectScore, label: "fresh, sharp snow on top of the track");
            }
            else if (groomedIn)
            {
                string amounts = $"{_scorecard.Snow24to8HoursBeforeEvent.AmtSnow24to8HoursBeforeEvent}\" 8–24 h, "
                               + $"{_scorecard.Snow48to25HoursBeforeEvent.AmtSnow48to25HoursBeforeEvent}\" 24–48 h";
                if (snowTransforms)
                    Note(amounts, "Snow 8–48 hours ago",
                         "Packed by grooming or skiers, and warmth or sun has taken the edge off: no change", _scorecard.Snow24to8HoursBeforeEvent.EffectScore);
                else
                    Vote(-1, amounts, "Snow 8–48 hours ago",
                         "Grooming or skier traffic packs it down, but the crystals are still fairly sharp: lean harder", _scorecard.Snow24to8HoursBeforeEvent.EffectScore, label: "recent snow from the last two days");
            }
            else if (olderSnow && !snowTransforms && temp < 15)
            {
                Vote(-1, $"{_scorecard.Snow72to48HoursBeforeEvent.AmtSnow72to48HoursBeforeEvent}\" 48–72 h",
                     "New snow 48–72 hours old",
                     "Below 15°F with no sun or thaw, snow stays sharp for days even after grooming: lean harder", _scorecard.Snow72to48HoursBeforeEvent.EffectScore, label: "cold snow from 2–3 days ago that hasn't transformed");
            }
            else if (olderSnow)
            {
                Note($"{_scorecard.Snow72to48HoursBeforeEvent.AmtSnow72to48HoursBeforeEvent}\" 48–72 h", "Snow 2–3 days ago",
                     "It has had time to settle and round off: no change", 50);
            }
            else
            {
                Note("None", "New snow in the last 3 days",
                     "No sharp new crystals, just settled snow: no change", 50);
            }

            // ---- Other reasons to go colder --------------------------------------------------
            if (_scorecard.ManMadeSnow.Value)
                Vote(-2, "True", _scorecard.ManMadeSnow.Description, "Man-made snow is dense, icy and sharp: go harder", _scorecard.ManMadeSnow.EffectScore, label: "man-made snow");

            if (_scorecard.ChanceOfIcyTrack.Value)
                Vote(-2, "True", _scorecard.ChanceOfIcyTrack.Description, _scorecard.ChanceOfIcyTrack.Effect, _scorecard.ChanceOfIcyTrack.EffectScore, label: "an icy track");

            if (_scorecard.TempSwing.Value == eTempTrend.sinking)
                Vote(-1, "sinking", _scorecard.TempSwing.Description, "It cools from start to finish, and colder snow is firmer and sharper: go harder", _scorecard.TempSwing.EffectScore, temperatureReason: true, label: "a falling temperature");

            // Wind does not chill snow below the air temperature; its effect is mechanical. It breaks loose snow into
            // fine, packed, abrasive particles and drifts it across the track. Steady wind and gusts count once together,
            // and only when there is loose snow to move: fresh snow on top, or recent snow kept loose by cold below 15°F.
            bool windy = _scorecard.SustainedWindsUpToStart.Value || _scorecard.ChanceOfHighWindGusts4BeforeEvent.Value;
            string windValue = _scorecard.SustainedWindsUpToStart.Value && _scorecard.ChanceOfHighWindGusts4BeforeEvent.Value
                ? "Steady wind and gusts"
                : _scorecard.SustainedWindsUpToStart.Value ? "Steady wind" : "Gusts";
            bool looseSnowToMove = freshOnTop || (groomedIn && temp < 15);
            if (windy && looseSnowToMove)
                Vote(-1, windValue, "Wind moving loose new snow",
                     "Wind breaks loose snow into fine, packed, abrasive particles and drifts it across the track: go harder", 70, label: "wind moving loose snow");
            else if (!windy)
                Note("Light", "Wind", "Not strong enough to move snow around: no change", 50);
            else if (windy)
                Note(windValue, "Wind",
                     "No loose new snow for it to move. It may blow needles, twigs and dirt onto the track, so consider an additive", 50);


            if (!_scorecard.CloudlessNightBeforeEvent.Value)
                Note("Cloudy", "The night before",
                     "Clouds kept the snow from chilling below the air temperature overnight: no change", 50);

            if (!_scorecard.ChanceOfIcyTrack.Value)
                Note("No", "Icy track", "No thaw and refreeze in the last few days: no change", 50);

            if (_scorecard.CloudlessNightBeforeEvent.Value)
                Vote(-1, "True", _scorecard.CloudlessNightBeforeEvent.Description, _scorecard.CloudlessNightBeforeEvent.Effect, _scorecard.CloudlessNightBeforeEvent.EffectScore, temperatureReason: true, label: "a clear night before the race");

            // ---- Reasons to go warmer (each worth at most 1) ---------------------------------
            if (_scorecard.TempSwing.Value == eTempTrend.rising)
                Vote(+1, "rising", _scorecard.TempSwing.Description, "It warms from start to finish, and warmer snow turns wetter, which drags on a hard wax: go softer", _scorecard.TempSwing.EffectScore, label: "a rising temperature");

            if (_scorecard.TempSwing.Value == eTempTrend.stable)
                Note("Steady", "Temperature during your ski",
                     "No big change from start to finish, so the wax for the start temperature holds up: no change", 80);

            if (!_scorecard.ChanceOfRainDuringEvent.Value)
                Note("None", "Rain", "No rain in the forecast: no change", 50);

            if (_scorecard.ChanceOfRainDuringEvent.Value)
                Vote(+1, "True", _scorecard.ChanceOfRainDuringEvent.Description, _scorecard.ChanceOfRainDuringEvent.Effect, _scorecard.ChanceOfRainDuringEvent.EffectScore, label: "rain during the race");

            // Humidity: wax charts read "high humidity, pick the warmer wax; dry air, pick the colder one".
            // Moist air puts a thin water film on the crystals, so the snow behaves warmer than the thermometer says.
            int humidity = _scorecard.HumidityAtStart.Value;
            if (humidity >= 80)
                Vote(+1, humidity + "%", "High humidity (80% or more)",
                     "Moist air makes the snow behave warmer than the temperature: lean softer", 75, label: "high humidity");
            else if (humidity < 50)
                Vote(-1, humidity + "%", "Low humidity (under 50%)",
                     "Dry air keeps crystals sharp and the snow behaves colder than the temperature: lean harder", 70, label: "dry air");
            else
                Note(humidity + "%", "Humidity", "In the normal range, so the snow behaves like the temperature says: no change", 50);

            // The sun is strongest 10:00–15:00. It only pushes softer when at least half of the 4-hour race falls in that window.
            if (fullSun && fullSunTemp && season == SunSeason.EarlySeason)
                Note(sky.Label(), _scorecard.Sky.Description,
                     "Early-season sun is too low to soften the snow much", 60);
            else if (fullSun && fullSunTemp && !RaceInHighSun(_scorecard.EventStart))
                Note(sky.Label() + ", starts " + _scorecard.EventStart?.ToString("HH:mm"), _scorecard.Sky.Description,
                     "Most of the race is outside the 10:00–15:00 strong-sun window, so the sun will not soften the snow much", 60);
            else if (fullSun && fullSunTemp)
                Vote(+1, sky.Label(), _scorecard.Sky.Description,
                     season == SunSeason.Spring
                         ? "Strong spring sun warms the snow surface close to freezing, even from the high teens: go softer"
                         : "In the 20s full sun warms the snow surface close to freezing: go softer", 75, label: "strong sun");
            else if (shaded && sky.HasSun())
                Note(sky.Label(), _scorecard.Sky.Description, "The course is shaded, so the sun does not reach the snow", 50);
            else if (!sky.HasSun())
                Note(sky.Label(), "Sun", "Too cloudy for the sun to warm the snow: no change", 50);
            else if (!fullSun || !fullSunTemp)
                Note(sky.Label(), "Sun", "Not enough sun at this temperature to soften the snow: no change", 50);

            if (_scorecard.EventSizeGreaterThan500Skiers.Value && temp >= 25)
                Vote(+1, "True", _scorecard.EventSizeGreaterThan500Skiers.Description, _scorecard.EventSizeGreaterThan500Skiers.Effect, _scorecard.EventSizeGreaterThan500Skiers.EffectScore, label: "heavy skier traffic");

            // ---- Band the total -------------------------------------------------------------
            // A lone +1 is not enough to go softer; it takes +2. Any colder vote goes harder.
            _score.waxvotes = votes;
            _score.waxmodifier = BandVotes(votes);

            if (_score.waxmodifier < 0
                && TwoStepsColder(temp, _score.WaxSeriesToUse, _scorecard.TempDropDuringEvent, nonTempColderReason))
            {
                _score.waxmodifier = -2;
                Reasons.Add(new Reasoning($"{temp}°F, drops {_scorecard.TempDropDuringEvent}°F",
                    "Start on the lower edge of the series, a temperature crash and a non-temperature reason to go colder",
                    "By the end of the race the snow will be far colder and sharper than at the start: go two steps colder", 90)
                {
                    Kind = ReasonKind.Colder,
                    Label = $"a {_scorecard.TempDropDuringEvent}°F temperature crash from the bottom of the range",
                });
            }

            string verdict = _score.waxmodifier switch
            {
                <= -2 => "Go two steps colder",
                -1 => "Go one step colder",
                0 => "Stay with the wax for the temperature",
                _ => "Go one step warmer",
            };
            Reasons.Add(new Reasoning(votes.ToString(), "Total of the colder (-) and warmer (+) votes", verdict, 100)
            {
                Kind = ReasonKind.Total,
                Weight = votes,
            });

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
    
