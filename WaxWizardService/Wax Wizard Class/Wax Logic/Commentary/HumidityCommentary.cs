using WaxWizard_Service.Request;

namespace Wax_Wizard.Wax_Logic.Commentary
{

    public partial class CommentaryDetails
    {

        public string HumidityBasedCommentary(int randomComment, WaxServiceRequest request)
        {
            int humidityAtEventStart = (int)(request._weather.Forecast._periodLimits._upToEventStart._humidity.EndValue ?? 0);
            int tempAtEventStart = (int)(request._weather.Forecast._periodLimits._upToEventStart._temperature.EndValue ?? 0);

            if (humidityAtEventStart >= 0 && humidityAtEventStart < 40)
            {
                return randomComment switch
                {
                    1 => $"Low humidity can cause faster dehydration, as cold, dry air pulls moisture from your body and skin. Humidity will be at {humidityAtEventStart}%. The air is going to be super dry, which means the snow may be dry and powdery.",
                    2 => $"Humidity will be at {humidityAtEventStart}%. The air is going to be dry, which leads to a looser, lighter top layer of snow.",
                    _ => $"Humidity will be at {humidityAtEventStart}%. The air is dry, meaning there will not be enough moisture available to fight dry friction. In low-humidity conditions, using a harder wax is essential to reduce friction on dry snow."
                };
            }
            else if (humidityAtEventStart >= 40 && humidityAtEventStart < 65)
            {
                return randomComment switch
                {
                    1 => $"It will be moderately humid out with a humidity of {humidityAtEventStart}%. The snowpack may be denser and slightly stickier than if it were drier.",
                    2 => $"Humidity will be comfortable at {humidityAtEventStart}%. We are at a crossover point where the air mass is not overly dry or moist. The snow might start to feel slushy if temperatures are on the warmer side.",
                    _ => $"Humidity will be moderate at {humidityAtEventStart}%. The snow is more likely to have a slightly wetter consistency, providing good stability but making it more difficult to ski through."
                };
            }
            else if (humidityAtEventStart >= 65 && humidityAtEventStart < 85)
            {
                string highTempComment = tempAtEventStart > 27
                    ? $"The humidity and temperature readings are on the higher side, with humidity at {humidityAtEventStart}%. The snow will become wetter and stickier."
                    : $"Humidity is on the higher side at {humidityAtEventStart}%, but below freezing temperatures will keep most of the moisture in the snow.";

                string highTempGeneralComment = tempAtEventStart > 27
                    ? $"The temperature and humidity combination is trending towards wet conditions. With a humidity level of {humidityAtEventStart}%, expect to see some wet snow."
                    : $"Humidity will be {humidityAtEventStart}%, and with temperatures at or below freezing, snow conditions will be semi-dry as the temperature traps moisture in the snow.";

                return randomComment switch
                {
                    1 => highTempComment,
                    2 => tempAtEventStart > 27
                        ? $"We are getting into the range of high humidity at {humidityAtEventStart}%. Combined with temperatures at or above freezing, the snow may become sticky and slushy. Wet friction will slow you down if you do not use the right wax."
                        : $"We are getting into the range of high humidity at {humidityAtEventStart}%, but with temperatures below freezing, the snow will be sticky and slushy.",
                    _ => highTempGeneralComment
                };
            }
            else if (humidityAtEventStart >= 85 && humidityAtEventStart <= 100)
            {
                string aboveFreezingComment = $"It looks like there will be a lot of moisture in the snowpack, with temperatures at or above freezing and humidity at {humidityAtEventStart}%. The snow will likely be wet and possibly slushy.";
                string belowFreezingComment = $"High humidity conditions at {humidityAtEventStart}%. The air will be wet, and while the snowpack may be dry, compressing the snow will produce some wet friction.";

                return randomComment switch
                {
                    1 => tempAtEventStart > 27 ? aboveFreezingComment : belowFreezingComment,
                    2 => tempAtEventStart > 27
                        ? $"With temperatures at or above freezing and humidity at {humidityAtEventStart}%, the snowpack may become very wet and heavy."
                        : belowFreezingComment,
                    _ => tempAtEventStart > 27 ? aboveFreezingComment : belowFreezingComment
                };
            }
            else
            {
                return "Humidity not in range";
            }
        }


    }


}
