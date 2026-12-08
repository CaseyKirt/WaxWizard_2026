using Wax_Wizard.Model;
using Wax_Wizard_Class.Wax_Logic;
using Wax_Wizard_Class.Wax_Logic.Wax;


namespace Wax_Wizard.Wax_Logic
{
    public class Series20Wax : WaxDataBase
    {
        // Values that are to be evaluated to select the wax
        private WaxScorecardResults _score = new WaxScorecardResults();

        // marketing values that are associated with the waxes
        private WaxProperties myWaxProperties = new WaxProperties();

        // return object
        private WaxRecRecord myWaxRecord = new WaxRecRecord();

        int _min = 0;
        int _max = 0;
        WaxSeriesBase WaxSeries = WaxSeriesBase.Twenty;
        WaxSeriesBase WaxSeriesAbove = WaxSeriesBase.Thirty;
        WaxSeriesBase WaxSeriesBelow = WaxSeriesBase.Ten;
        WaxSeriesBase? WaxSeriesTwoAbove = WaxSeriesBase.Forty;


        public Series20Wax()
        {
            _min = HS20Min;
            _max = HS20Max;
        }

        public WaxRecRecord Series20WaxRec(WaxScoreCardModel _Scorecard, WaxRecType waxrectype)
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

            if (_score.disciplines == RaceDisciplines.Alpine | _score.disciplines == RaceDisciplines.Snowboard)
            {
                switch (_waxrectype)
                {
                    case WaxRecType.recreational:
                        myWaxProperties.Set_Alpine_Cold_Properties(myWaxRecord);
                        break;

                    case WaxRecType.amateur:
                        myWaxProperties.Set_Thunderbolt20_Properties(myWaxRecord);
                        break;

                    case WaxRecType.pro:
                        if (_score.humiditymodifier > 0)
                        { myWaxProperties.Set_ThunderboltPlus20_Properties(myWaxRecord); }        // race wax }
                        else
                        { myWaxProperties.Set_Thunderbolt20_Properties(myWaxRecord); }       // midlevel race wax
                        break;
                }

            }
            else if
                (_score.disciplines == RaceDisciplines.Nordic)
            {
                switch (_waxrectype)
                {
                    case WaxRecType.recreational:
                        myWaxProperties.Set_HS20_Properties(myWaxRecord);
                        break;

                    case WaxRecType.amateur:
                        myWaxProperties.Set_Thunderbolt20_Properties(myWaxRecord);
                        break;

                    case WaxRecType.pro:
                        if (_score.humiditymodifier > 0)
                        { myWaxProperties.Set_ThunderboltPlus20_Properties(myWaxRecord); }        // race wax }
                        else
                        { myWaxProperties.Set_Thunderbolt20_Properties(myWaxRecord); }       // midlevel race wax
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

                // Confidence values mapped based on difference from _min  14-26
                int[] confidenceLevels = Series20confidenceLevels;
                int index = TempAtStart - _min;

                if (index >= 0 && index < confidenceLevels.Length)
                {
                    myWaxRecord.Confidence = confidenceLevels[index];
                }
            }

            if (_score.WaxSeriesToUse == WaxSeriesAbove && StayAtTemp < 0)
            {
                // We are dropping down from a warmer wax to this wax
                // Set flag for caller to inform them there is data present in the results
                myWaxRecord.ContainsData = true;

                { myWaxRecord.Confidence = 95; }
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
