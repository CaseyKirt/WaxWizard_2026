using System.Text.Json;

namespace WaxWizard.Helpers
{
    /// <summary>
    /// System.Text.Json settings that read and write the same JSON Newtonsoft.Json did, so results cached
    /// before the switch still load: public fields are included (for example WaxRecommendationViewModel.ScorecardResults)
    /// and property names are matched without regard to case.
    /// </summary>
    public static class JsonDefaults
    {
        public static readonly JsonSerializerOptions Options = new()
        {
            IncludeFields = true,
            PropertyNameCaseInsensitive = true,
        };
    }
}
