using System;
using System.Collections;
using System.Reflection;
using Wax_Wizard.Model;

namespace Wax_Wizard_Class.Wax_Logic
{
    /// <summary>
    /// We will process the limit data to create a scorecard
    /// The scorecard will be used by the wax objects to set a recommendation
    /// This modle is based on the Wax Logic document, these are the propertys we need to know
    /// in order to select the right wax
    /// </summary>

    public class WaxScoreCardModel : IEnumerable<KeyValuePair<string, object>>
    {
        public WaxScoreCardModel()
        {

        }

        // to be set by caller
        public WaxScorecardResults _scorecardResults;

        public EventType eventType = new EventType();

        public Discipline discipline = new Discipline();

        public WaxRecTypeClass WaxRecReqType = new WaxRecTypeClass();

        public EventCompetitiveness EventCompetitiveness = new EventCompetitiveness();

        public DryAir DryAir = new DryAir();

        public EventSize EventSizeGreaterThan500Skiers = new EventSize();

        public EnvironmentalContamination EnvironmentalFriction = new EnvironmentalContamination();

        public EventOnLake EventHeldOnLake = new EventOnLake();

        public ManMadeSnow ManMadeSnow = new ManMadeSnow();

        public TemperatureAtStart TempAtStart = new TemperatureAtStart();

        public HumidityAtStart HumidityAtStart = new HumidityAtStart();

        public TemperatureSwing TempSwing = new TemperatureSwing();

        public SnowDuringEvent SnowDuringEvent = new SnowDuringEvent();

        public Snow4HoursBeforeEvent Snow4HoursBeforeEvent = new Snow4HoursBeforeEvent();

        public Snow8to4HoursBeforeEvent Snow8to4HoursBeforeEvent = new Snow8to4HoursBeforeEvent();

        public Snow24to8HoursBeforeEvent Snow24to8HoursBeforeEvent = new Snow24to8HoursBeforeEvent();

        public Snow48to25HoursBeforeEvent Snow48to25HoursBeforeEvent = new Snow48to25HoursBeforeEvent();

        public Snow72to48HoursBeforeEvent Snow72to48HoursBeforeEvent =  new Snow72to48HoursBeforeEvent();

        public IcyTrack ChanceOfIcyTrack = new IcyTrack();

        public WarmestTempLast72Hours WarmestTemp72HoursBeforeEvent = new WarmestTempLast72Hours();

        public ChanceOfRain ChanceOfRainDuringEvent = new ChanceOfRain();

        public HighWindGust4HoursBeforeEvent ChanceOfHighWindGusts4BeforeEvent = new HighWindGust4HoursBeforeEvent();

        public Wind8HoursBeforeEvent ChanceOfHighWindGusts8BeforeEvent = new Wind8HoursBeforeEvent();

        public ColdestTemp8HoursBeforeEvent ColdestTemp8HoursBeforeEvent = new ColdestTemp8HoursBeforeEvent();

        public EventUV PossibleUV = new EventUV();

        public ClearNight CloudlessNightBeforeEvent = new ClearNight();
        
        public SustainedWindsUpToStart SustainedWindsUpToStart = new SustainedWindsUpToStart(); 

        public IEnumerator<KeyValuePair<string, object>> GetEnumerator()
        {
            // Use reflection to get all properties of the class
            foreach (PropertyInfo property in GetType().GetProperties())
            {
                object value = property.GetValue(this);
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
        public EventTypes value { get; set; }
        public string Description = "Is this an Alpine or Nordic Event";
        public string Effect = "Different products and application methods";
        public int EffectScore = 100;
    }

    public class SustainedWindsUpToStart
    {
        public bool value { get; set; }
        public string Description = "Constant winds for 6 hours before event";
        public string Effect = "Can transform loose snow, but also blow snow into track, and move environmental contaminates into the track";
        public int EffectScore = 30;
    }
    public class Discipline
    {
        public RaceDisciplines value { get; set; }
        public string Description = "What type of snow sport do you need wax for";
        public string Effect = "Different types of sliding sports can benefit from diffrent waxes";
        public int EffectScore = 80;
    }

    public class WaxRecTypeClass
    {
        public WaxRecType value { get; set; }  
        public string Description = "What kind of plank you going to strap to your feet";
        public string Effect = "Different types of sliding sports can benefit from diffrent waxes";
        public int EffectScore = 100;
    }

    public class EventCompetitiveness
    {
        public string value { get; set; } = string.Empty;
        public string Description = "Is skier racing or out for fun";
        public string Effect = "Different products will be recommended";
        public int EffectScore = 95;
    }

    public class DryAir
    {
        public bool value { get; set; } = false;
        public string Description = "Is the humidity really low";
        public string Effect = "Electrostatic friction could be an issue, an additive may be required Moly / Graphite";
        public int EffectScore = 75;
    }

    public class EventSize
    {
        public bool value { get; set; } = false;
        public string Description = "A large number of people going down the trail will cause the snow to be churned, loosening it up";
        public string Effect = "If you are in an early race stay at temp, later waves you might want to go up to a warmer wax";
        public int EffectScore = 40;
    }

    public class ClearNight
    {
        public bool value { get; set; } = false;
        public string Description = "The snow may get colder than predicted";
        public string Effect = "Drop a wax level";
        public int EffectScore = 20;

    }

    public class EventOnLake
    {
        public bool value { get; set; } = false;
        public string Description = "Lakes act as a heat sink and will keep snow slightly warmer than land, the water at 32 degrees heats the snow from below";
        public string Effect = "Stay at wax level";
        public int EffectScore = 20;

    }

    public class EnvironmentalContamination
    {
        public bool value { get; set; } = false;
        public string Description = "Dirt, gravel may contaminate road crossings and if dirt gets stuck to wax will dramatically increase dry friction";
        public string Effect = "You may want to include an additive";
        public int EffectScore = 30;

    }

    public class EventUV
    {
        public bool value { get; set; } = false;
        public string Description = "Is there a possibility that the suns UV rays be able to heat up the snowpack faster creating wet friction";
        public string Effect = "If sky’s are clear and temps around freezing go up one level";
        public int EffectScore = 20;

    }

    public class TemperatureAtStart
    {
        public int value { get; set; } = 0;
        public string Description = "What will the temp be at event start";
        public string Effect = "The basis used to determine which base wax series to start with";
        public int EffectScore = 90;

    }

    public class ManMadeSnow
    {
        public bool value { get; set; } = false;
        public string Description = "This type of snow is more like ice crystals than snow, and tend to generate dry friction";
        public string Effect = "Drop a wax series";
        public int EffectScore = 85;

    }

    public class HumidityAtStart
    {
        public int value { get; set; } = 0;
        public string Description = "The % of humidity in the period the event starts";
        public string Effect = "Higher humidity events can benefit from a wax with a high hydrophobic value";
        public int EffectScore = 80;

    }

    public class TemperatureSwing
    {
        public eTempTrend? value { get; set; } = eTempTrend.stable;
        public string Description = "Will the temp change during an event require a different wax this can be warmer or colder";
        public string Effect = "Drop a wax level or go up a wax level depending on which way the temperature is going";
        public int EffectScore = 80;

    }

    public class SnowDuringEvent
    {
        public bool value { get { return AmtSnowDuringEvent > 0; } }
        public int AmtSnowDuringEvent { get; set; } = 0;
        public string Description = "During the event period how much snow will fall";
        public string Effect = "Drop a wax level due to the increase in friction";
        public int EffectScore = 80;

    }

    public class ChanceOfRain
    {
        public bool value { get; set; } = false;
        public string Description = "This will make the snows wet friction increase significantly";
        public string Effect = "Go up a wax level";
        public int EffectScore = 70;

    }

    public class IcyTrack
    {
        public bool value { get; set; } = false;
        public string Description = "In an 8 hour window, with the event start in the middle will the temps get over and then below freezing";
        public string Effect = "Drop a wax level due to the increase in friction";
        public int EffectScore = 80;

    }

    public class Snow4HoursBeforeEvent
    {
        public bool value {get { return AmtSnow4HoursBeforeEvent > 0; } }
        public int AmtSnow4HoursBeforeEvent { get; set; } = 0;
        public string Description = "Will there be new snow 4 hours before event";
        public string Effect = "Drop a wax level due to the increase in friction";
        public int EffectScore = 80;
    }

    public class Snow8to4HoursBeforeEvent
    {
        public bool value { get { return AmtSnow8to4HoursBeforeEvent > 0; } }
        public int AmtSnow8to4HoursBeforeEvent { get; set; } = 0;
        public string Description = " Groomers like to groom the trail for an event with enough time for it to sit and setup for a few hours before the event. " +
                " Snow that falls during this grooming time will sit on the hard pack trail below and cause dry friction";
        public string Effect = "Drop a wax level due to the increase in friction";
        public int EffectScore = 60;
    }
    
    public class Snow24to8HoursBeforeEvent
    {
        public bool value { get { return AmtSnow24to8HoursBeforeEvent > 0; } }
        public int AmtSnow24to8HoursBeforeEvent { get; set; } = 0;
        public string Description = " Snow at this time will be incorporated into the trail and will most likely be untransformed";
        public string Effect = "Drop a wax level if there was new snow 24 hours before event";
        public int EffectScore = 70;
    }

    public class Snow48to25HoursBeforeEvent
    {
        public bool value { get { return AmtSnow48to25HoursBeforeEvent > 0; } }
        public int AmtSnow48to25HoursBeforeEvent { get; set; } = 0;
        public string escription = "Unless there are other factors, like high winds, or lots of sun this snow will remain sharp and increase dry friction";
        public string Effect = "Drop a wax level due to the increase in friction";
        public int EffectScore = 30;
    }
 
    public class Snow72to48HoursBeforeEvent
    {
        public bool value { get { return AmtSnow72to48HoursBeforeEvent > 0; } }
        public int AmtSnow72to48HoursBeforeEvent { get; set; } = 0;
        public string Description = "This is enough time for the sharpness of the snow to lessen and reduce the amount of dry friction";
        public string Effect = "Stay at temp level";
        public int EffectScore = 30;
    }
 
    public class ColdestTemp8HoursBeforeEvent
    {
        public int value { get; set; } = 0;
        public string Description = "The snow can act as heat sink and may remain colder than air many hours later. Remember the ski sees the snow temps not the air temp.";
        public string Effect = "If the temp was 15 degrees colder a step down in wax may be called for";
        public int EffectScore = 50;
        // 40  20

        // -3 13

    }

    public class HighWindGust4HoursBeforeEvent
    {
        public bool value { get; set; } = false;
        public string Description = "This may blow environmental contaminates on to trail, pine needles, sticks, leaf’s";
        public string Effect = "Stay at wax temp level but use additive";
        public int EffectScore = 65;

    }

    public class Wind8HoursBeforeEvent
    {
        public bool value { get; set; } = false;
        public string Description = "What is the wind speed 0 to 8 hours before event and is it a sustained 8 MPH or higher";
        public string Effect = "Drop a wax level if there was new snow 24 hours before event";
        public int EffectScore = 70;

    }

    public class WarmestTempLast72Hours
    {
        public int value { get; set; } = 0;
        public string Description = "Warmest temperature 0-72 hours before the event, did we get over the freezing mark";
        public string Effect = "Warm temps will transform the snow";
        public int EffectScore = 75;

    }


}