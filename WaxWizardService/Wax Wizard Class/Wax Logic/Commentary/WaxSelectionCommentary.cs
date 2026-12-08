using WaxWizard_Service.Helpers;
using Wax_Wizard.Wax_Logic.Commentary;
using WaxWizard_Service.Request;

namespace Wax_Wizard.Commentary
{
    // This class to contain all of the "color" commentary to go a long and explain the wax recommendation
    // This class to return a string with the commentary in it
    // Pass in the weather data and we process it and populate a Commentary String

    public class WaxSelectionCommentary
    {
        public WaxServiceRequest? _Request;
        public string? _commentary = "";
        public CommentaryDetails? _tempcommentary;
        private Conversion_Utilities? _utilities;

        public WaxSelectionCommentary()
        {
            _utilities = new();
            _tempcommentary = new();
        }


        public string BuildCommentary(WaxServiceRequest _Request)
        {
            // Call the individual commentary components to create a paragraph talking about the weather
            // condtions for the event day.

            _commentary = "";

            if (_tempcommentary != null && _utilities != null)
            {
                _commentary += " " + _tempcommentary?.TemperatureCommentary(_utilities.TripletRandomizer(), _Request);

                _commentary += " " + _tempcommentary?.HumidityBasedCommentary(_utilities.TripletRandomizer(), _Request);

                _commentary += " " + _tempcommentary?.WindBasedCommentary(_utilities.TripletRandomizer(), _Request);

                _commentary += " " + _tempcommentary?.WindChillCommentary(_utilities.TripletRandomizer(), _Request);

                _commentary += " " + _tempcommentary?.SkyCoverCommentary(_utilities.TripletRandomizer(), _Request);
            }

            return _commentary;
        }

    }
}

