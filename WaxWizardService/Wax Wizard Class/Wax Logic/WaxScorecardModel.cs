using System;
using System.Collections;
using System.Reflection;
using Wax_Wizard.Model;

namespace Wax_Wizard_Class.Wax_Logic
{
    /// <summary>
    /// We will process the limit data to create a scorecard
    /// The scorecard will be used by the wax objects to set a recommendation
    /// This model is based on the Wax Logic document, these are the properties we need to know
    /// in order to select the right wax
    /// </summary>

    public class WaxScoreCardModel : IEnumerable<KeyValuePair<string, object>>
    {
        public WaxScoreCardModel()
        {

        }

        // to be set by caller
        public WaxScorecardResults _scorecardResults { get; set; } = new();

        public EventType eventType { get; set; } = new();
                
        public Discipline discipline{ get; set; } = new();

        public WaxRecTypeClass WaxRecReqType { get; set; } = new();

        public EventCompetitiveness EventCompetitiveness { get; set; } = new();

        public DryAir DryAir { get; set; } = new();

        public EventSize EventSizeGreaterThan500Skiers { get; set; } = new();

        public EnvironmentalContamination EnvironmentalFriction { get; set; } = new();

        public EventOnLake EventHeldOnLake { get; set; } = new();

        public ManMadeSnow ManMadeSnow { get; set; } = new();

        public TemperatureAtStart TempAtStart { get; set; } = new();

        public HumidityAtStart HumidityAtStart { get; set; } = new();

        public TemperatureSwing TempSwing { get; set; } = new();

        public SnowDuringEvent SnowDuringEvent { get; set; } = new();

        public Snow4HoursBeforeEvent Snow4HoursBeforeEvent { get; set; } = new();

        public Snow8to4HoursBeforeEvent Snow8to4HoursBeforeEvent { get; set; } = new();

        public Snow24to8HoursBeforeEvent Snow24to8HoursBeforeEvent { get; set; } = new();

        public Snow48to25HoursBeforeEvent Snow48to25HoursBeforeEvent { get; set; } = new();

        public Snow72to48HoursBeforeEvent Snow72to48HoursBeforeEvent { get; set; } =  new();

        public IcyTrack ChanceOfIcyTrack { get; set; } = new();

        public WarmestTempLast72Hours WarmestTemp72HoursBeforeEvent { get; set; } = new();

        public ChanceOfRain ChanceOfRainDuringEvent { get; set; } = new();

        public HighWindGust4HoursBeforeEvent ChanceOfHighWindGusts4BeforeEvent { get; set; } = new();

        public Wind8HoursBeforeEvent ChanceOfHighWindGusts8BeforeEvent { get; set; } = new();

        public ColdestTemp8HoursBeforeEvent ColdestTemp8HoursBeforeEvent { get; set; } = new();

        public EventUV PossibleUV { get; set; } = new();

        public ClearNight CloudlessNightBeforeEvent { get; set; } = new();
        
        public SustainedWindsUpToStart SustainedWindsUpToStart { get; set; } = new();

        public SkyCover Sky { get; set; } = new();

        // Local start time; null when unknown (the sun rules then assume a midday race).
        public TimeOnly? EventStart { get; set; }

        // Strength of the sun for the time of year, and whether the date fell outside the ski season.
        public Scorecard.Model.SunSeason Season { get; set; } = Scorecard.Model.SunSeason.Midwinter;
        public bool SeasonOutOfRange { get; set; }

        // How far the temperature falls from the start to its lowest point during the event (°F); null when unknown.
        public int? TempDropDuringEvent { get; set; }

        // The temperature at the end of the event window (4 hours after the start, °F); null when unknown.
        public int? TempAtEnd { get; set; }

        public IEnumerator<KeyValuePair<string, object>> GetEnumerator()
        {
            // Use reflection to get all properties of the class
            foreach (PropertyInfo property in GetType().GetProperties())
            {
                object value = property.GetValue(this) ?? "null";
                yield return new KeyValuePair<string, object>(property.Name, value);
            }
        }

        // Explicit interface implementation for non-generic IEnumerable
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

    }

    public class EventType
    {
        public EventTypes Value { get; set; }
        public string Description = "The system looks at the type of event and will make some adjustments based on this";
        public string Effect = "Different products and application methods";
        public int EffectScore = 100;
    }

    public class SustainedWindsUpToStart
    {
        public bool Value { get; set; }
        public string Description = "Constant winds for 6 hours before the event";
        public string Effect = "Can transform loose snow, but also blow snow into track, and move environmental contaminants into the track";
        public int EffectScore = 30;
    }
    public class Discipline
    {
        public RaceDisciplines Value { get; set; }
        public string Description = "What ski discipline is the wax for";
        public string Effect = "Different types of sliding sports can benefit from different waxes";
        public int EffectScore = 80;
    }

    public class WaxRecTypeClass
    {
        public WaxRecType Value { get; set; }  
        public string Description = "How much data should be returned to the requestor";
        public string Effect = "Different types of sliding sports can benefit from different waxes";
        public int EffectScore = 100;
    }

    public class EventCompetitiveness
    {
        public string Value { get; set; } = string.Empty;
        public string Description = "Is the skier racing or out for fun";
        public string Effect = "Different products will be recommended";
        public int EffectScore = 95;
    }

    public class DryAir
    {
        public bool Value { get; set; } = false;
        public string Description = "Is the humidity really low";
        public string Effect = "Electrostatic friction could be an issue, an additive may be required Moly / Graphite";
        public int EffectScore = 75;
    }

    public class EventSize
    {
        public bool Value { get; set; } = false;
        public string Description = "A large number of people going down the trail will cause the snow to be churned, loosening it up";
        public string Effect = "If you are in an early race stay at temp, later waves you might want to go up to a warmer wax";
        public int EffectScore = 40;
    }

    public class ClearNight
    {
        public bool Value { get; set; } = false;
        public string Description = "The snow may get colder than predicted";
        public string Effect = "Drop a wax level";
        public int EffectScore = 20;

    }

    public class EventOnLake
    {
        public bool Value { get; set; } = false;
        public string Description = "Lakes act as a heat sink and will keep snow slightly warmer than land, the water at 32 degrees heats the snow from below";
        public string Effect = "Stay at wax level";
        public int EffectScore = 20;

    }

    public class EnvironmentalContamination
    {
        public bool Value { get; set; } = false;
        public string Description = "Dirt and gravel at road crossings may contaminate the snow and if dirt gets stuck to wax will dramatically increase dry friction";
        public string Effect = "You may want to include an additive";
        public int EffectScore = 30;

    }

    public class EventUV
    {
        public bool Value { get; set; } = false;
        public string Description = "Is there a possibility that the sun's UV rays will be able to heat up the snowpack faster creating wet friction";
        public string Effect = "If skies are clear and temps around freezing go up one level";
        public int EffectScore = 20;

    }

    public class TemperatureAtStart
    {
        public int Value { get; set; } = 0;
        public string Description = "What will the temp be at event start";
        public string Effect = "The basis used to determine which base wax series to start with";
        public int EffectScore = 90;

    }

    public class ManMadeSnow
    {
        public bool Value { get; set; } = false;
        public string Description = "This type of snow is more like ice crystals than snow, and tends to generate dry friction";
        public string Effect = "Drop a wax series";
        public int EffectScore = 85;

    }

    public class HumidityAtStart
    {
        public int Value { get; set; } = 0;
        public string Description = "The humidity (%) in the period the event starts";
        public string Effect = "Higher humidity events can benefit from a wax with a high hydrophobic value";
        public int EffectScore = 80;

    }

    public class TemperatureSwing
    {
        public eTempTrend? Value { get; set; } = eTempTrend.stable;
        public string Description = "Will the temp change during the event require a different wax? This can be warmer or colder";
        public string Effect = "Drop a wax level or go up a wax level depending on which way the temperature is going";
        public int EffectScore = 80;

    }

    public static class SnowAmounts
    {
        // 1/8 inch or less of new snow is a trace: too little to change the wax.
        public const decimal Trace = 0.125m;

        // 2 inches or more falling during the race: the skis have to push and compact it as well as glide on it.
        public const decimal HeavyDuringRace = 2m;
    }

    public class SkyCover
    {
        public Scorecard.Model.SkyCondition Value { get; set; } = Scorecard.Model.SkyCondition.Overcast;
        public bool Shaded { get; set; } = false;
        public string Description = "How much sun reaches the snow. Sun warms the snow surface above the air temperature and rounds new crystals";
    }

    public class SnowDuringEvent
    {
        public bool Value { get { return AmtSnowDuringEvent > SnowAmounts.Trace; } }
        public decimal AmtSnowDuringEvent { get; set; } = 0;
        public string Description = "During the event period how much snow will fall";
        public string Effect = "Drop a wax level due to the increase in friction";
        public int EffectScore = 80;

    }

    public class ChanceOfRain
    {
        public bool Value { get; set; } = false;
        public string Description = "This will make the snow's wet friction increase significantly";
        public string Effect = "Go up a wax level";
        public int EffectScore = 70;

    }

    public class IcyTrack
    {
        public bool Value { get; set; } = false;
        public string Description = "In an 8 hour window, with the event start in the middle, will the temps get over and then below freezing";
        public string Effect = "Drop a wax level due to the increase in friction";
        public int EffectScore = 80;

    }

    public class Snow4HoursBeforeEvent
    {
        public bool Value { get { return AmtSnow4HoursBeforeEvent > SnowAmounts.Trace; } }
        public decimal AmtSnow4HoursBeforeEvent { get; set; } = 0;
        public string Description = "Will there be new snow 4 hours before the event";
        public string Effect = "Drop a wax level due to the increase in friction";
        public int EffectScore = 80;
    }

    public class Snow8to4HoursBeforeEvent
    {
        public bool Value { get { return AmtSnow8to4HoursBeforeEvent > SnowAmounts.Trace; } }
        public decimal AmtSnow8to4HoursBeforeEvent { get; set; } = 0;
        public string Description = "Groomers like to groom the trail for an event with enough time for it to sit and set up for a few hours before the event. " +
                " Snow that falls during this grooming time will sit on the hard pack trail below and cause dry friction";
        public string Effect = "Drop a wax level due to the increase in friction";
        public int EffectScore = 60;
    }
    
    public class Snow24to8HoursBeforeEvent
    {
        public bool Value { get { return AmtSnow24to8HoursBeforeEvent > SnowAmounts.Trace; } }
        public decimal AmtSnow24to8HoursBeforeEvent { get; set; } = 0;
        public string Description = "Snow at this time will be incorporated into the trail and will most likely be untransformed";
        public string Effect = "Drop a wax level if there was new snow 24 hours before the event";
        public int EffectScore = 70;
    }

    public class Snow48to25HoursBeforeEvent
    {
        public bool Value { get { return AmtSnow48to25HoursBeforeEvent > SnowAmounts.Trace; } }
        public decimal AmtSnow48to25HoursBeforeEvent { get; set; } = 0;
        public string Description = "Unless there are other factors, like high winds, or lots of sun this snow will remain sharp and increase dry friction";
        public string Effect = "Drop a wax level due to the increase in friction";
        public int EffectScore = 30;
    }
 
    public class Snow72to48HoursBeforeEvent
    {
        public bool Value { get { return AmtSnow72to48HoursBeforeEvent > SnowAmounts.Trace; } }
        public decimal AmtSnow72to48HoursBeforeEvent { get; set; } = 0;
        public string Description = "This is enough time for the sharpness of the snow to lessen and reduce the amount of dry friction";
        public string Effect = "Stay at temp level";
        public int EffectScore = 30;
    }
 
    public class ColdestTemp8HoursBeforeEvent
    {
        public int Value { get; set; } = 0;
        public string Description = "The snow can act as a heat sink and may remain colder than air many hours later. Remember the ski sees the snow temperature not the air temp.";
        public string Effect = "If the temp was 15 degrees colder a step down in wax may be called for";
        public int EffectScore = 50;
        
    }

    public class HighWindGust4HoursBeforeEvent
    {
        public bool Value { get; set; } = false;
        public string Description = "This may blow environmental contaminants onto the trail: pine needles, sticks, leaves";
        public string Effect = "Stay at wax temp level but use additive";
        public int EffectScore = 65;

    }

    public class Wind8HoursBeforeEvent
    {
        public bool Value { get; set; } = false;
        public string Description = "What is the wind speed 0 to 8 hours before event and is it a sustained 8 MPH or higher";
        public string Effect = "Drop a wax level if there was new snow 24 hours before the event";
        public int EffectScore = 70;

    }

    public class WarmestTempLast72Hours
    {
        public int Value { get; set; } = 0;
        public string Description = "Warmest temperature 0-72 hours before the event, did we get over the freezing mark";
        public string Effect = "Warm temps will transform the snow";
        public int EffectScore = 75;

    }


}