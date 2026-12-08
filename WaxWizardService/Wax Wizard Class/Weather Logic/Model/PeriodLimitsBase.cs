using System.ComponentModel.DataAnnotations;
using System.Xml.Linq;
using Wax_Wizard.Model;
namespace WaxRequest.Weather
{
    public class PeriodLimitsBase
    {
       
        public PeriodLimitsBase()
        {
            PrecipitationTrack = new List<TrackPeriodPrecipitation>();
        }
        public DateTime PeriodStartTime { get; set; }
        public DateTime PeriodEndTime { get; set; }
        public int? PeriodCount { get; set; } = 0;
        public Double? PeriodMax { get; set; } = 0;
        public Double? PeriodMin { get; set; } = 0;
        public Double? PeriodAve { get; set; } = 0;
        public Double? PeriodTotalAmt { get; set; } = 0;
        public Double? HoursAboveFreezing { get; set; } = 0;
        public Double? StartValue { get; set; } = 0;
        public Double? EndValue { get; set; } = 0;
        public eTempTrend? Trend { get; set; } = null;
        public double? prevValue { get; set; } = 0;
        public IList<TrackPeriodPrecipitation> PrecipitationTrack { get; set; }

    }


    public class TrackPeriodPrecipitation
    {
        public PrecipitationType _type;
        public PrecipitationPeriod _period;
        public int _amount = 0;
    }

    public enum SkyCoverOptions
    {

        Clear,
        MostlySunny,
        PartlyCloudy,
        Cloudy,
        MostlyCloudy,
        Overcast

    }

    public enum PrecipitationType
    {
        [Display(Name = @"Rain")] Rain = 0,
        [Display(Name = @"Snow")] Snow = 1,
        [Display(Name = @"Sleet")] Sleet = 2,
        [Display(Name = @"Hail")] Hail = 3,
        [Display(Name = @"Graupel")] Graupel = 4
    }

    public enum PrecipitationPeriod
    // Period 0 through Period 3  P0P3
    // Basically four hour chunks

    {
        [Display(Name = @"0-3")] P0P3 = 0,
        [Display(Name = @"4-8")] P4P8 = 1,
        [Display(Name = @"9-13")] P9P13 = 2,
        [Display(Name = @"14-18")] P14P18 = 3,
        [Display(Name = @"19-23")] P19P23 = 4
    }
} 
