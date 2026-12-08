using WaxRequest.Weather;
using WaxWizard_Service.Request;

namespace Wax_Wizard.Wax_Logic.Commentary
{

    public partial class CommentaryDetails
    {

        public string SkyCoverCommentary(int randomComment, WaxServiceRequest request)
        {
            int skyCoverTmp = (int)(request._weather?.Forecast?._periodLimits?._upToEventStart?._skycover?.EndValue ?? 0);

            string skyCover = request._weather?.Forecast?._periodLimits?.SkyCoverInWords(skyCoverTmp) ?? SkyCoverOptions.Clear.ToString();
            string skyCoverComments = $"The sky cover will be {skyCover}.";

            return skyCoverComments;
        }


    }
}
