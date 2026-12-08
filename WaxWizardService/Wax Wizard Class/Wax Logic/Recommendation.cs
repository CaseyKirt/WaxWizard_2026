using Wax_Wizard.Wax_Logic;
using Wax_Wizard.Model;
using Wax_Wizard.Commentary;
using WaxWizard_Service.Request;
using Wax_Wizard_Class.Wax_Logic.Wax;
using Wax_Wizard_Class.Wax_Logic;
using WaxWizard_Service.Response;

namespace Wax_Wizard
{
    /// <summary>
    /// 
    /// The recommendation object should take in an object from the caller
    /// the object should then return a structure of all the results that the caller
    /// will need to render the recommendation(s). 
    ///
    /// The output will be a mix of formatted text, and HTML, and Analysis Commentary
    /// 
    /// The recommendation should output the following
    /// 
    /// This class assembles all of the data from Commentary, Wax Analysis(each wax), and itself
    ///
    /// Each wax has its own logic when run against weather and event data will determine if the wax
    /// is a good choice or not to use.
    ///
    /// Response RaceWaxRecommendationResults should contain everything to render page
    /// returns
    /// 
    /// 
    /// 
    /// <returns>EventWaxRecResults : This object contains all of the data for the UI</returns>
    /// </summary>

    /*
     8/10/2024 added confidence scoring model
     */
    /*
     11/6/2024 Rethink of the output structure

        Looking to provide request flexibility to the user while also show off all of the products we sell

        The new lens we are looking through will be the Wax Request Type and the fixed meaning of each of these

            Recreational = Low cost, easy to use 
            Amature      = Medium cost most likely a hard wax
            Pro          = Cost is no object, application method is no issue
     
        This will require an expansion to the WaxSelectionModel, we will create a recommendation for each of the Wax Request Types
        
        The interface will filter out what to display based off the users inputs and the confidence scores

        Each wax object will return a WaxRecRecord containing all of the wax's properties including confidence

        Each wax object will provided the Scorecard

      */


    public class Recommendation
    {
        public WaxServiceRequest _request; 
        public WaxScoreCardModel _waxscorecard;
        public WaxScorecard _waxscorecardmap;
        public WaxSelectionCommentary _commentary;
        public EventWaxRecResults _waxRec4UI;
        public WaxSelectionModel _waxselectmodel;

        public Recommendation(WaxServiceRequest _Request)
        {
            _request = _Request;
            _commentary = new WaxSelectionCommentary();
            _waxselectmodel = new();
            _waxscorecardmap = new WaxScorecard(_Request); // Initialize here
            _waxscorecard = new WaxScoreCardModel();
            _waxRec4UI = new EventWaxRecResults();
        }

        public EventWaxRecResults SetRecommendation(WaxServiceRequest _Request)
        {
            // place the output results into the scorecard object
            _waxscorecard = _waxscorecardmap.MapLimitsToScorecard();

            // place the output results into the request object
            _Request.SimulationResults = _waxscorecard._scorecardResults;

            // Skip mapping data to the output if this is a simulation
            if (_Request.GetWeatherdata == WaxServiceRequest.RetrieveWeatherData.live)
            {
                    // This is purely data required for the rendering of output
                    // Place this data into the view model

                if (_Request._location.Event == null || !_Request._location.Event.EventDateTime.HasValue)
                { throw new Exception("Time empty"); }

                if (_waxRec4UI._location.Event != null && _Request._location.Event.EventDateTime.HasValue)
                {
                    _waxRec4UI._location.Event.EventDateTime = _Request._location.Event?.EventDateTime.Value ?? DateTime.Now;
                }
                else
                {
                    // Handle the case where Event or EventDateTime is null
                    throw new Exception("Event or Event DateTime is missing");
                }

                //_waxRec4UI._location.Event.EventDateTime = _request._location?.Event?.EventDateTime ?? DateTime.MinValue;
                    _waxRec4UI.WaxRecType = _Request._typeofrequest;
                    _waxRec4UI._location.Name = _request._location?.Name;
                    _waxRec4UI._location.Event.Name = _request._location?.Event?.Name;
                    _waxRec4UI._location.Event.SubName = _request._location?.Event?.SubName;
                    _waxRec4UI._location.Event.DisciplineName = _request._location?.Event?.DisciplineName;
                    _waxRec4UI._location.Event.EventTypeName = _request._location?.Event?.EventTypeName;
                                  
            }

            // All levels of output now have the same amount of information in the return object
            // Interface to filter out what to show...

                SetRecreationalLevel();

                SetAmatureLevel();

                SetProLevel();
                      

            // Skip mapping data to the output if this is a simulation
            if (_Request.GetWeatherdata == WaxServiceRequest.RetrieveWeatherData.live)
            {
                _waxRec4UI.Commentary = _commentary.BuildCommentary(_Request);
            }


            return _waxRec4UI;
        }

      
        private void SetRecreationalLevel()
        {

            _waxRec4UI.Recreational.SeriesBasePrep = _waxselectmodel.Recreational.BasePrep.BasePrepWaxRec(_waxscorecard, WaxRecType.recreational);
            
            _waxRec4UI.Recreational.Series00 = _waxselectmodel.Recreational.Series00.Series00WaxRec(_waxscorecard, WaxRecType.recreational);

            _waxRec4UI.Recreational.Series10 = _waxselectmodel.Recreational.Series10.Series10WaxRec(_waxscorecard, WaxRecType.recreational);

            _waxRec4UI.Recreational.Series20 = _waxselectmodel.Recreational.Series20.Series20WaxRec(_waxscorecard, WaxRecType.recreational);

            _waxRec4UI.Recreational.Series30 = _waxselectmodel.Recreational.Series30.Series30WaxRec(_waxscorecard, WaxRecType.recreational);

            _waxRec4UI.Recreational.Series40 = _waxselectmodel.Recreational.Series40.Series40WaxRec(_waxscorecard, WaxRecType.recreational);

            _waxRec4UI.Recreational.Additive = _waxselectmodel.Recreational.Additive.AdditiveRec(_waxscorecard, WaxRecType.recreational);

        }

        private void SetAmatureLevel()
        {

            _waxRec4UI.Amature.SeriesBasePrep = _waxselectmodel.Amature.BasePrep.BasePrepWaxRec(_waxscorecard, WaxRecType.amateur);

            _waxRec4UI.Amature.Series00 = _waxselectmodel.Amature.Series00.Series00WaxRec(_waxscorecard, WaxRecType.amateur);

            _waxRec4UI.Amature.Series10 = _waxselectmodel.Amature.Series10.Series10WaxRec(_waxscorecard, WaxRecType.amateur);

            _waxRec4UI.Amature.Series20 = _waxselectmodel.Amature.Series20.Series20WaxRec(_waxscorecard, WaxRecType.amateur);

            _waxRec4UI.Amature.Series30 = _waxselectmodel.Amature.Series30.Series30WaxRec(_waxscorecard, WaxRecType.amateur);

            _waxRec4UI.Amature.Series40 = _waxselectmodel.Amature.Series40.Series40WaxRec(_waxscorecard, WaxRecType.amateur);

            _waxRec4UI.Amature.Additive = _waxselectmodel.Amature.Additive.AdditiveRec(_waxscorecard, WaxRecType.amateur);

        }
        private void SetProLevel()
        {

            _waxRec4UI.Pro.SeriesBasePrep = _waxselectmodel.Pro.BasePrep.BasePrepWaxRec(_waxscorecard, WaxRecType.pro);

            _waxRec4UI.Pro.Series00 = _waxselectmodel.Pro.Series00.Series00WaxRec(_waxscorecard, WaxRecType.pro);

            _waxRec4UI.Pro.Series10 = _waxselectmodel.Pro.Series10.Series10WaxRec(_waxscorecard, WaxRecType.pro);

            _waxRec4UI.Pro.Series20 = _waxselectmodel.Pro.Series20.Series20WaxRec(_waxscorecard, WaxRecType.pro);

            _waxRec4UI.Pro.Series30 = _waxselectmodel.Pro.Series30.Series30WaxRec(_waxscorecard, WaxRecType.pro);

            _waxRec4UI.Pro.Series40 = _waxselectmodel.Pro.Series40.Series40WaxRec(_waxscorecard, WaxRecType.pro);

            _waxRec4UI.Pro.Additive = _waxselectmodel.Pro.Additive.AdditiveRec(_waxscorecard, WaxRecType.pro);

            // Base prep is always used, so it stays at 100%. The glide waxes share one 100% between them:
            // each shows its share of how sure we are, rather than separate scores that can add up past 100.
            ShareConfidence(_waxRec4UI.Pro.Series00, _waxRec4UI.Pro.Series10, _waxRec4UI.Pro.Series20,
                _waxRec4UI.Pro.Series30, _waxRec4UI.Pro.Series40);
            _waxRec4UI.Pro.SeriesBasePrep.Confidence = 100;
        }

        /// <summary>
        /// Scales the waxes' confidence so together they total exactly 100 (largest remainder rounding).
        /// Leaves them unchanged when none of them scored.
        /// </summary>
        public static void ShareConfidence(params WaxRecRecord?[] waxes)
        {
            var scored = waxes.Where(x => x is not null).Select(x => x!).ToList();
            var total = scored.Sum(x => Math.Max(0, x.Confidence ?? 0));
            if (total <= 0) return;

            var shares = scored.Select(x => Math.Max(0, x.Confidence ?? 0) * 100.0 / total).ToList();
            var rounded = shares.Select(x => (int)Math.Floor(x)).ToList();
            var left = 100 - rounded.Sum();
            foreach (var i in Enumerable.Range(0, shares.Count).OrderByDescending(i => shares[i] - rounded[i]).Take(left))
                rounded[i]++;
            for (var i = 0; i < scored.Count; i++) scored[i].Confidence = rounded[i];
        }


    }


}

 
 
