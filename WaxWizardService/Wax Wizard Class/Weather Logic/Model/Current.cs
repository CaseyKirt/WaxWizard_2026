using System.Reflection.Metadata.Ecma335;
using Wax_Wizard.Model;

namespace WaxRequest.Weather
{
     
    /// <summary>
    /// The weather now at a specific location
    /// </summary>
    public class Current
    {
        public Current()
        {
            
        }

        public int? WindSpeed { get; set; }
        public int? WindGust { get; set; }
        public int? WindDirection { get; set; }
        public int? Humidity { get;set; }
        public int? Temperature { get; set; }
        public int? WindChill { get; set; }
        public int? SkyCover { get; set; }
        public int PrecipitationIntensity { get; set; } // Not implemented in data model, no access to data yet...
        
        
        public string SkyCoverInWords
    {
        get
        {
            switch (SkyCover)
            {
                case >= 0 and < 10:
                    SkyConditionEnum = SkyCoverOptions.Clear;
                    return SkyCoverInWords = "clear";

                case >= 10 and < 30:
                    SkyConditionEnum = SkyCoverOptions.MostlySunny;
                    return SkyCoverInWords = "mostly sunny";

                case >= 30 and < 50:
                    SkyConditionEnum = SkyCoverOptions.PartlyCloudy;
                    return SkyCoverInWords = "partly cloudy";

                case >= 50 and < 70:
                    SkyConditionEnum = SkyCoverOptions.Cloudy;
                    return SkyCoverInWords = "cloudy";

                case >= 70 and < 90:
                    SkyConditionEnum = SkyCoverOptions.MostlyCloudy;
                    return SkyCoverInWords = "mostly cloudy";

                case >= 90 and <= 100:
                    SkyConditionEnum = SkyCoverOptions.Overcast;
                    return SkyCoverInWords = "overcast";
            }
            return SkyCoverInWords;
        }
        set { }
    }
        public string WindDirectionInWords
    {
        get
        {
            switch (WindDirection)
            {
                case >= 350 or < 15:
                    return WindDirectionInWords = "North";
                case >= 15 and < 45:
                    return WindDirectionInWords = "North, North East";
                case >= 45 and < 75:
                    return WindDirectionInWords = "North East";
                case >= 75 and < 105:
                    return WindDirectionInWords = "East";
                case >= 105 and < 135:
                    return WindDirectionInWords = "South East";
                case >= 135 and < 165:
                    return WindDirectionInWords = "South, South East";
                case >= 165 and < 195:
                    return WindDirectionInWords = "South";
                case >= 195 and < 225:
                    return WindDirectionInWords = "South West";
                case >= 225 and < 255:
                    return WindDirectionInWords = "West, South West";
                case >= 255 and < 285:
                    return WindDirectionInWords = "West";
                case >= 285 and < 315:
                    return WindDirectionInWords = "North West";
                case >= 315 and < 350:
                    return WindDirectionInWords = "North, North West";
                    default: return WindDirectionInWords;
            }

        }
        set { }
    }
        public string ChanceInWords
        {
            get
            {
                switch (SkyCover)
                {
                    case >= 0 and < 30:
                        return ChanceInWords = "no chance";
                    case >= 30 and < 50:
                        return ChanceInWords = "slight chance";
                    case >= 30 and < 60:
                        return ChanceInWords = "chance";
                    case >= 60 and < 80:
                        return ChanceInWords = "likely";
                    case >= 80 and <= 100:
                        return ChanceInWords = "definie";

                }
                return SkyCoverInWords;
            }
            set { }
        } 
        public string PrecipitationIntensityInWords
            {
                get
                {
                    switch (PrecipitationIntensity)
                    {
                        case >= 0 and < 30:
                            return PrecipitationIntensityInWords = "no chance";
                        case >= 30 and < 50:
                            return PrecipitationIntensityInWords = "slight chance";
                        case >= 30 and < 60:
                            return PrecipitationIntensityInWords = "chance";
                        case >= 60 and < 80:
                            return PrecipitationIntensityInWords = "likely";
                        case >= 80 and <= 100:
                            return PrecipitationIntensityInWords = "definie";

                    }
                    return PrecipitationIntensityInWords;
                }
                set { }
            }
        
        
        public SkyCoverOptions SkyConditionEnum { get; set; }
        public enum SkyCoverOptions
            {

                Clear,
                MostlySunny,
                PartlyCloudy,
                Cloudy,
                MostlyCloudy,
                Overcast

            }
 
    }





}
