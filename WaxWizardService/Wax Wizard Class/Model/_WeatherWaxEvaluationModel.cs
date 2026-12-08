
//namespace WaxRequest
//{
//    public class WeatherWaxEvaluationModel
//    {
 
//        public int prevRaceTemp = -100;
//        public int PrevWindDirection = 0;
//        public int PrevWindSpeed = 0;
//        public int PrevWindGustSpeed = 0;
//        public int PrevSkyCover = 0;
//        public int prevRaceHumidity = 0;
 

//        public int Day0PeriodMaxTemp = -100;
//        public DateOnly Date0DaysBeforeRace;
//        public int MaxTemp0DaysBeforeRace { get; set; } //Race Day
//        public int MinTemp0DaysBeforeRace { get; set; } //Race Day
//        public int HoursAboveFreezing0DaysBeforeRace { get; set; } //Race Day
//        public decimal AmtSnow0DaysBeforeRace { get; set; } // Race Day

//        public string? ObservedCloudCover { get; set; }

//        public bool? NewSnow { get; set; } = false;

//        public int WindChillAtRaceStart { get; set; } // Race Day Only

//        public int TempAtRaceStart;
//        public int? TempAtStart { get; set; }

//        public int MaxTempDuringRace;
//        public int HumidityAtRaceStart { get; set; }
//        public int WindSpeedAtRaceStart { get; set; }
//        public int WindDirectionAtRaceStart { get; set; }
//        public int WindGustSpeedAtRaceStart { get; set; }
//        public int SkyCoverAtRaceStart { get; set; }


//        public int? TempFourHoursAfterStart { get; set; }

//        public decimal AmtSnowDuringRace { get; set; } // Race Day

//        public int MaxHumidityDuringRace = 0;
//        public int MinTempDuringRace { get; set; } //Race Day
//        public int HoursAboveFreezingDuringRace { get; set; } //Race Day

//        public int WindChillDuringRace { get; set; }
        
  








//        //
//        // 3 days before race values
//        //
//        public int Day3PeriodMaxTemp = -100;
//        public int Day3PeriodMinTemp = 100;
//        public DateOnly Date3DaysBeforeRace;
//        public int MaxTemp3DaysBeforeRace { get; set; }
//        public int MinTemp3DaysBeforeRace { get; set; }
//        public int HoursAboveFreezing3DaysBeforeRace { get; set; }
//        public decimal AmtSnow3DaysBeforeRace { get; set; }


//        //
//        // 2 days before race values
//        //
//        public int Day2PeriodMaxTemp = -100;
//        public int Day2PeriodMinTemp = 100;
//        public DateOnly Date2DaysBeforeRace;
//        public int MaxTemp2DaysBeforeRace { get; set; }
//        public int MinTemp2DaysBeforeRace { get; set; }
//        public int HoursAboveFreezing2DaysBeforeRace { get; set; }

//        public decimal AmtSnow2DaysBeforeRace { get; set; }

//        //
//        // 1 days before race values
//        //
//        public int Day1PeriodMaxTemp = -100;
//        public int Day1PeriodMinTemp = 100;
//        public DateOnly Date1DaysBeforeRace;
//        public int MaxTemp1DaysBeforeRace { get; set; }
//        public int MinTemp1DaysBeforeRace { get; set; }
//        public int HoursAboveFreezing1DaysBeforeRace { get; set; }
//        public decimal AmtSnow1DaysBeforeRace { get; set; }
//        public int WindSpeedAve1DaysBeforeRace { get; set; }
//        public int WindSpeedAve1DaysBeforeRaceCount { get; set; }
//        public int WindGustAve1DaysBeforeRace { get; set; }

//        public int WindGustAve1DaysBeforeRaceCount { get; set; }



         
      
      
//        public SkyCoverOptions SkyConditionEnum { get; set; }

//        public string SkyCoverInWords
//        {
//            get
//            {
//                switch (SkyCoverAtRaceStart)
//                {
//                    case >= 0 and < 10:
//                        SkyConditionEnum = SkyCoverOptions.Clear;
//                        return SkyCoverInWords = "clear";

//                    case >= 10 and < 30:
//                        SkyConditionEnum = SkyCoverOptions.MostlySunny;
//                        return SkyCoverInWords = "mostly sunny";

//                    case >= 30 and < 50:
//                        SkyConditionEnum = SkyCoverOptions.PartlyCloudy;
//                        return SkyCoverInWords = "partly cloudy";

//                    case >= 50 and < 70:
//                        SkyConditionEnum = SkyCoverOptions.Cloudy;
//                        return SkyCoverInWords = "cloudy";

//                    case >= 70 and < 90:
//                        SkyConditionEnum = SkyCoverOptions.MostlyCloudy;
//                        return SkyCoverInWords = "mostly cloudy";

//                    case >= 90 and <= 100:
//                        SkyConditionEnum = SkyCoverOptions.Overcast;
//                        return SkyCoverInWords = "overcast";
//                }
//                return SkyCoverInWords;
//            }
//            set { }
//        }

//        public enum SkyCoverOptions
//        {

//            Clear,
//            MostlySunny,
//            PartlyCloudy,
//            Cloudy,
//            MostlyCloudy,
//            Overcast

//        }

//        public string WindDirectionInWords
//        {
//            get
//            {
//                switch (WindDirectionAtRaceStart)
//                {
//                    case >= 350 or < 15:
//                        return WindDirectionInWords = "North";
//                    case >= 15 and < 45:
//                        return WindDirectionInWords = "North, North East";
//                    case >= 45 and < 75:
//                        return WindDirectionInWords = "North East";
//                    case >= 75 and < 105:
//                        return WindDirectionInWords = "East";
//                    case >= 105 and < 135:
//                        return WindDirectionInWords = "South East";
//                    case >= 135 and < 165:
//                        return WindDirectionInWords = "South, South East";
//                    case >= 165 and < 195:
//                        return WindDirectionInWords = "South";
//                    case >= 195 and < 225:
//                        return WindDirectionInWords = "South West";
//                    case >= 225 and < 255:
//                        return WindDirectionInWords = "West, South West";
//                    case >= 255 and < 285:
//                        return WindDirectionInWords = "West";
//                    case >= 285 and < 315:
//                        return WindDirectionInWords = "North West";
//                    case >= 315 and < 350:
//                        return WindDirectionInWords = "North, North West";

//                }

//            }
//            set { }
//        }

//        public string ChanceInWords
//        {
//            get
//            {
//                switch (SkyCoverAtRaceStart)
//                {
//                    case >= 0 and < 30:
//                        return ChanceInWords = "no chance";
//                    case >= 30 and < 50:
//                        return ChanceInWords = "slight chance";
//                    case >= 30 and < 60:
//                        return ChanceInWords = "chance";
//                    case >= 60 and < 80:
//                        return ChanceInWords = "likely";
//                    case >= 80 and <= 100:
//                        return ChanceInWords = "definie";

//                }
//                return SkyCoverInWords;
//            }
//            set { }
//        }

//        public int PrecipitationIntensity { get; set; } // Not implemented in data model, no access to data yet...

//        public string PrecipitationIntensityInWords
//        {
//            get
//            {
//                switch (PrecipitationIntensity)
//                {
//                    case >= 0 and < 30:
//                        return PrecipitationIntensityInWords = "no chance";
//                    case >= 30 and < 50:
//                        return PrecipitationIntensityInWords = "slight chance";
//                    case >= 30 and < 60:
//                        return PrecipitationIntensityInWords = "chance";
//                    case >= 60 and < 80:
//                        return PrecipitationIntensityInWords = "likely";
//                    case >= 80 and <= 100:
//                        return PrecipitationIntensityInWords = "definie";

//                }
//                return PrecipitationIntensityInWords;
//            }
//            set { }
//        }

//        public int EventTempTrend()
//        {
//            // What is the temp doing during the race ?
//            // 0 = constant
//            // negative return value getting colder
//            // positive return value getting warmer
//            // Return value is the units of change
//            return TempAtRaceStart - MaxTempDuringRace;
//        }
        
//        public eTempTrend TempTrend
//        {
//            get
//            {
//                if (TempAtStart == null || TempFourHoursAfterStart == null)
//                { return eTempTrend.stable; }

//                if (TempAtStart > TempFourHoursAfterStart && TempAtStart - TempFourHoursAfterStart >= 8)
//                { return eTempTrend.sinking; }
//                else if (TempAtStart < TempFourHoursAfterStart && TempFourHoursAfterStart - TempAtStart >= 8)
//                { return eTempTrend.rising; }
//                else
//                { return eTempTrend.stable; }
//            }
//            set { }
//        }
//    }

//}

