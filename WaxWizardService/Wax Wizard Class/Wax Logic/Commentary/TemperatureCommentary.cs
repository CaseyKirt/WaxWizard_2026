using WaxWizard_Service.Request;

namespace Wax_Wizard.Wax_Logic.Commentary
{ 
    public partial class CommentaryDetails
    {

        public string TemperatureCommentary(int randomComment, WaxServiceRequest request)
        {
            int tempAtEventStart = (int)(request._weather.Forecast._periodLimits._upToEventStart._temperature.EndValue ?? 0);

            if (tempAtEventStart < -20)
            {
                switch (randomComment)
                {
                    case 1:
                        return $"It looks like the temps are dangerously cold, {tempAtEventStart} °F. Be safe out there and bundle up!";
                    case 2:
                        return $"Frostbite Risk: At {tempAtEventStart} °F, exposed skin can develop frostbite in as little as 10 minutes due to the extreme cold and wind chill factor. Proper protective clothing is essential.";
                    default:
                        return $"Prolonged exposure to {tempAtEventStart} °F can quickly lead to hypothermia. Without proper clothing, hypothermia can occur in less than 15 minutes, leading to confusion, exhaustion, and potentially life-threatening conditions.";
                }
            }
            else if (tempAtEventStart >= -20 && tempAtEventStart < 0)
            {
                return randomComment switch
                {
                    1 => $"It looks like the temps are dangerously cold, {tempAtEventStart} °F. Be safe out there and bundle up!",
                    2 => $"Frostbite Risk: At {tempAtEventStart} °F, exposed skin can develop frostbite in as little as 10 minutes. Proper protective clothing is essential.",
                    _ => $"Prolonged exposure to {tempAtEventStart} °F can lead to hypothermia. Without proper clothing, hypothermia can occur in less than 15 minutes."
                };
            }
            else if (tempAtEventStart >= 0 && tempAtEventStart < 14)
            {
                return randomComment switch
                {
                    1 => $"It looks like the temps are dangerously cold, {tempAtEventStart} °F. Be safe out there and bundle up!",
                    2 => $"Looks like it will be cold out there, with a temperature of {tempAtEventStart} °F.",
                    _ => $"A nice, colder day is on tap, temperatures look to be around {tempAtEventStart} °F."
                };
            }
            else if (tempAtEventStart >= 15 && tempAtEventStart < 26)
            {
                return randomComment switch
                {
                    1 => $"It looks like a great temperature to get outside, {tempAtEventStart} °F.",
                    2 => $"Looks like it will be cool out there, with a temperature of {tempAtEventStart} °F.",
                    _ => $"A nice cool day is on tap, temperatures look to be around {tempAtEventStart} °F."
                };
            }
            else if (tempAtEventStart >= 26 && tempAtEventStart < 35)
            {
                return randomComment switch
                {
                    1 => $"It looks like the temperature will be in the speed zone, {tempAtEventStart} °F. High enough to get the right amount of moisture out of the snow.",
                    2 => $"Looks like it will be warm out there, with a temperature of {tempAtEventStart} °F.",
                    _ => $"A nice day is on tap, temperatures look to be around {tempAtEventStart} °F."
                };
            }
            else if (tempAtEventStart >= 36 && tempAtEventStart < 40)
            {
                return randomComment switch
                {
                    1 => $"Temperature will be on the high side at {tempAtEventStart} °F. A great day to go skiing!",
                    2 => $"Looks like it will be warm out there, with a temperature of {tempAtEventStart} °F.",
                    _ => $"A nice warm day is on tap, temperatures look to be around {tempAtEventStart} °F."
                };
            }
            else if (tempAtEventStart >= 40 && tempAtEventStart < 150)
            {
                return randomComment switch
                {
                    1 => $"It is going to be really warm out there. Expect to see temps around {tempAtEventStart} °F. At these temps, the snow will become wet, slushy, and sticky, which can slow you down and make skiing more challenging. Fight against reduced glide efficiency with a warm weather wax.",
                    2 => $"High temps are forecast, with temps at {tempAtEventStart} °F. Proper ski waxing will be crucial to maintain performance. Warm weather waxes will reduce friction on slushy snow, helping to maintain speed.",
                    _ => $"Overheating alert! Temperatures above {tempAtEventStart} °F can cause excessive sweating. Wear breathable layers that can be easily removed as needed."
                };
            }
            else
            {
                return "Temperature not in range";
            }
        }


    }
}
