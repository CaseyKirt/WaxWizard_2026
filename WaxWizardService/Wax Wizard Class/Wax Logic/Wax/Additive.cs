using Wax_Wizard.Model;
using Wax_Wizard_Class.Wax_Logic;
using Wax_Wizard_Class.Wax_Logic.Wax;
using WaxRequest.Weather;
using WaxWizard_Service.Request;

namespace Wax_Wizard.Wax_Logic
{
    public class Additive : WaxDataBase
    {
        // Values that are to be evaluated to select the wax
        private WaxScorecardResults _score = new WaxScorecardResults();

        // marketing values that are associated with the waxes
        private WaxProperties myWaxProperties = new WaxProperties();

        // return object
        private WaxRecRecord myWaxRecord = new WaxRecRecord();
 
        int _max = 28;

        public WaxRecRecord AdditiveRec(WaxScoreCardModel _Scorecard, WaxRecType waxrectype)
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
            
            if (_score.additivemodifier > 0 && TempAtStart <= _max)
            {
                if (_score.waxrectype == WaxRecType.recreational)
                {
                    if (_score.disciplines == RaceDisciplines.Alpine | _score.disciplines == RaceDisciplines.Snowboard)
                    { myWaxProperties.Moly_Cold(myWaxRecord); }          // Alpine recreational wax

                    else if (_score.disciplines == RaceDisciplines.SkiJump)
                    { myWaxProperties.Set_Graphite_Cold_Properties(myWaxRecord); }

                    else if (_score.disciplines == RaceDisciplines.Nordic)
                    { myWaxProperties.Moly_Cold(myWaxRecord); }
                }

                if (_score.waxrectype == WaxRecType.amateur)
                {
                    if (_score.disciplines == RaceDisciplines.Alpine | _score.disciplines == RaceDisciplines.Snowboard)
                    { myWaxProperties.Set_Graphite_Cold_Properties(myWaxRecord); }          // Alpine recreational wax

                    else if (_score.disciplines == RaceDisciplines.SkiJump)
                    { myWaxProperties.Set_Graphite_Cold_Properties(myWaxRecord); }

                    else if (_score.disciplines == RaceDisciplines.Nordic)
                    { myWaxProperties.Set_Graphite_Cold_Properties(myWaxRecord); }
                }

                if (_score.waxrectype == WaxRecType.pro)
                {
                    if (_score.disciplines == RaceDisciplines.Alpine | _score.disciplines == RaceDisciplines.Snowboard)
                        if (_score.humiditymodifier > 0)
                        { myWaxProperties.Moly_Cold(myWaxRecord); }        // race wax }
                        else
                        { myWaxProperties.Set_Graphite_Cold_Properties(myWaxRecord); }       // midlevel race wax

                    else if (_score.disciplines == RaceDisciplines.SkiJump)
                        if (_score.humiditymodifier > 0)
                        { myWaxProperties.Moly_Cold(myWaxRecord); }        // race wax }
                        else
                        { myWaxProperties.Set_Graphite_Cold_Properties(myWaxRecord); }       // midlevel race wax

                    else if (_score.disciplines == RaceDisciplines.Nordic)
                        if (_score.humiditymodifier > 0)
                        { myWaxProperties.Moly_Cold(myWaxRecord); }        // race wax }
                        else
                        { myWaxProperties.Set_Graphite_Cold_Properties(myWaxRecord); }       // midlevel race wax
                }
            }


            if (_score.additivemodifier > 0 && TempAtStart > _max)
            {
                if (_score.waxrectype == WaxRecType.recreational)
                {
                    if (_score.disciplines == RaceDisciplines.Alpine | _score.disciplines == RaceDisciplines.Snowboard)
                    { myWaxProperties.Set_Moly_Warm_Properties(myWaxRecord); }          // Alpine recreational wax

                    else if (_score.disciplines == RaceDisciplines.SkiJump)
                    { myWaxProperties.Set_Graphite_Warm_Properties(myWaxRecord); }

                    else if (_score.disciplines == RaceDisciplines.Nordic)
                    { myWaxProperties.Set_Moly_Warm_Properties(myWaxRecord); }
                }

                if (_score.waxrectype == WaxRecType.amateur)
                {
                    if (_score.disciplines == RaceDisciplines.Alpine | _score.disciplines == RaceDisciplines.Snowboard)
                    { myWaxProperties.Set_Graphite_Warm_Properties(myWaxRecord); }          // Alpine recreational wax

                    else if (_score.disciplines == RaceDisciplines.SkiJump)
                    { myWaxProperties.Set_Graphite_Warm_Properties(myWaxRecord); }

                    else if (_score.disciplines == RaceDisciplines.Nordic)
                    { myWaxProperties.Set_Graphite_Warm_Properties(myWaxRecord); }
                }

                if (_score.waxrectype == WaxRecType.pro)
                {
                    if (_score.disciplines == RaceDisciplines.Alpine | _score.disciplines == RaceDisciplines.Snowboard)
                        if (_score.humiditymodifier > 0)
                        { myWaxProperties.Set_Moly_Warm_Properties(myWaxRecord); }        // race wax }
                        else
                        { myWaxProperties.Set_Graphite_Warm_Properties(myWaxRecord); }       // midlevel race wax

                    else if (_score.disciplines == RaceDisciplines.SkiJump)
                        if (_score.humiditymodifier > 0)
                        { myWaxProperties.Set_Moly_Warm_Properties(myWaxRecord); }        // race wax }
                        else
                        { myWaxProperties.Set_Graphite_Warm_Properties(myWaxRecord); }       // midlevel race wax

                    else if (_score.disciplines == RaceDisciplines.Nordic)
                        if (_score.humiditymodifier > 0)
                        { myWaxProperties.Set_Moly_Warm_Properties(myWaxRecord); }        // race wax }
                        else
                        { myWaxProperties.Set_Graphite_Warm_Properties(myWaxRecord); }       // midlevel race wax
                }
            }

            // This logic is not right
            if (_score.electrostaticmodifier > 0)
            {
                if (_score.TempAtStart < 28)
                { myWaxProperties.Moly_Cold(myWaxRecord); }
                else
                { myWaxProperties.Set_Moly_Warm_Properties(myWaxRecord); }
            }
        }

        public WaxRecRecord _AdditiveWaxSimple()
        {
            myWaxProperties.Set_Graphite_Cold_Properties(myWaxRecord);

            return myWaxRecord;
        }

        private void SetConfidence()
        {
            // set default value, update it if we are the right wax
            myWaxRecord.Confidence = 0;

            myWaxRecord.ContainsData = true;

            if (_score.additivemodifier == 1)
            { myWaxRecord.Confidence = 65; }

            if (_score.additivemodifier == 2)
            { myWaxRecord.Confidence = 85; }

            if (_score.additivemodifier == 3)
            { myWaxRecord.Confidence = 100; }

        }

    }
}
