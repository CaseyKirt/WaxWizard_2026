using Wax_Wizard.Model;
using Wax_Wizard_Class.Wax_Logic;
using Wax_Wizard_Class.Wax_Logic.Wax;
using WaxRequest.Weather;
using WaxWizard_Service.Request;



namespace Wax_Wizard
{
    public class Series00Wax : WaxDataBase
    {
        // Values that are to be evaluated to select the wax
        private WaxScorecardResults _score = new WaxScorecardResults();

        // marketing values that are associated with the waxes
        private WaxProperties myWaxProperties = new WaxProperties();

        // return object
        private WaxRecRecord myWaxRecord = new WaxRecRecord();

        int _min = 0;
        int _max = 0;
        WaxSeriesBase WaxSeries = WaxSeriesBase.Zero;
        WaxSeriesBase WaxSeriesAbove = WaxSeriesBase.Ten;
        WaxSeriesBase WaxSeriesBelow = WaxSeriesBase.Zero;
        WaxSeriesBase? WaxSeriesTwoAbove = WaxSeriesBase.Twenty;
 

        public Series00Wax()
        {
            _min = HS0Min;
            _max = HS0Max;

        }

        public WaxRecRecord Series00WaxRec(WaxScoreCardModel _Scorecard, WaxRecType waxrectype )
        // Prototype method to see if the wax series should have all of the logic to render itself
        {

            _score = _Scorecard._scorecardResults;
            _waxrectype = waxrectype;
            TempAtStart = _score.TempAtStart;
            StayAtTemp = _score.waxmodifier;
            SetConfidence();

            SetWaxToUse();

            return myWaxRecord;

        }

        void SetWaxToUse()
        {
            // Set a default wax for the series, this will change if we are the right wax for the event...
            myWaxProperties.Set_HS0_Properties(myWaxRecord);


            if (_score.disciplines == RaceDisciplines.Alpine | _score.disciplines == RaceDisciplines.Snowboard)
            {
                switch (_waxrectype)
                {
                    case WaxRecType.recreational:
                        myWaxProperties.Set_Alpine_Cold_Properties(myWaxRecord);
                        break;

                    case WaxRecType.amateur:
                        myWaxProperties.Set_HS0_Properties(myWaxRecord);
                        break;

                    case WaxRecType.pro:
                        if (_score.humiditymodifier > 0)
                        { myWaxProperties.Set_Thunderbolt0_Properties(myWaxRecord); }        // race wax }
                        else
                        { myWaxProperties.Set_HS0_Properties(myWaxRecord); }       // midlevel race wax
                        break;
                }

            }
            else if
                (_score.disciplines == RaceDisciplines.Nordic)
            {
                switch (_waxrectype)
                {
                    case WaxRecType.recreational:
                        myWaxProperties.Set_HS10_Properties(myWaxRecord);
                        break;

                    case WaxRecType.amateur:
                        myWaxProperties.Set_HS0_Properties(myWaxRecord);
                        break;

                    case WaxRecType.pro:
                        if (_score.humiditymodifier > 0)
                        { myWaxProperties.Set_Thunderbolt0_Properties(myWaxRecord); }        // race wax }
                        else
                        { myWaxProperties.Set_HS0_Properties(myWaxRecord); }       // midlevel race wax
                        break;
                }

            }
            else  // Ski Jump always go cold
            {
                switch (_waxrectype)
                {
                    case WaxRecType.recreational:
                        myWaxProperties.Set_HS0_Properties(myWaxRecord);
                        break;

                    case WaxRecType.amateur:
                        myWaxProperties.Set_Thunderbolt0_Properties(myWaxRecord);
                        break;

                    case WaxRecType.pro:
                        myWaxProperties.Set_Thunderbolt0_Properties(myWaxRecord);
                        break;
                }

            }
         }


        private void SetConfidence()
        {
            // set default value, update it if we are the right wax
            myWaxRecord.Confidence = 0;

            if (TempAtStart >= _min && TempAtStart <= _max && _score.WaxSeriesToUse == WaxSeries && StayAtTemp == 0)
            {
                // Set flag for caller to inform them there is data present in the results
                myWaxRecord.ContainsData = true;

                // Confidence values mapped based on difference from _min
                int[] confidenceLevels = Series0confidenceLevels;
                int index = TempAtStart - _min;

                if (TempAtStart <= 0) { myWaxRecord.Confidence = confidenceLevels[0]; }
                if (TempAtStart == 1) { myWaxRecord.Confidence = confidenceLevels[1]; }
                if (TempAtStart == 2) { myWaxRecord.Confidence = confidenceLevels[2]; }
                if (TempAtStart == 3) { myWaxRecord.Confidence = confidenceLevels[3]; }
                if (TempAtStart == 4) { myWaxRecord.Confidence = confidenceLevels[3]; }

            }

            if (_score.WaxSeriesToUse == WaxSeriesAbove && StayAtTemp < 0)
            {
                // We are dropping down from a warmer wax to this wax
                // Set flag for caller to inform them there is data present in the results
                myWaxRecord.ContainsData = true;

                { myWaxRecord.Confidence = 90; }
            }

            if (_score.WaxSeriesToUse == WaxSeriesBelow && StayAtTemp > 0)
            {
                // We are coming up from a coler wax to use this wax
                // Set flag for caller to inform them there is data present in the results
                myWaxRecord.ContainsData = true;

                { myWaxRecord.Confidence = 80; }
            }

            if (TempAtStart >= _min && TempAtStart <= _max && _score.WaxSeriesToUse == WaxSeries && StayAtTemp < 0)
            {
                // Other factors are telling us this is not the wax to use and to go with a colder wax 
                // Set flag for caller to inform them there is data present in the results
                myWaxRecord.ContainsData = true;

                { myWaxRecord.Confidence = 10; }
            }



            // Two steps colder (waxmodifier -2 or lower): the series two below the temperature's series leads,
            // the series one below stays as the fallback, and the temperature's own series drops out.
            // The coldest series (00) is the floor: it keeps whatever it already has.
            if (StayAtTemp <= -2 && WaxSeriesBelow != WaxSeries)
            {
                if (_score.WaxSeriesToUse == WaxSeries)
                {
                    myWaxRecord.Confidence = 0;
                }
                else if (_score.WaxSeriesToUse == WaxSeriesAbove)
                {
                    myWaxRecord.ContainsData = true;
                    myWaxRecord.Confidence = 40;
                }
            }

            if (StayAtTemp <= -2 && WaxSeriesTwoAbove is not null && _score.WaxSeriesToUse == WaxSeriesTwoAbove)
            {
                myWaxRecord.ContainsData = true;
                myWaxRecord.Confidence = 85;
            }
        }

    }
}
