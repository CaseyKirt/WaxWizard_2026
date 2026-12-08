 

namespace WaxWizard.ViewModels
{
    public class EventWaxRecommendationProLevel
    {
        public int WaxLevel_0 { get; set; }
        public string? Name_0 { get; set; } = string.Empty;
        public string? URL_0 { get; set; } = string.Empty;
        public int? Confidence_0 { get; set; }
        public string? Description_0 { get; set; } = string.Empty;
        public string? Confidence_Statement_0 { get => MakeConfidenceStatement(Confidence_0); }

        public int WaxLevel_1 { get; set; }
        public string? Name_1 { get; set; } = string.Empty;
        public string? URL_1 { get; set; } = string.Empty;
        public int? Confidence_1 { get; set; }
        public string? Description_1 { get; set; } = string.Empty;
        public string? Confidence_Statement_1 { get => MakeConfidenceStatement(Confidence_1); }

        public int WaxLevel_2 { get; set; }
        public string? Name_2 { get; set; } = string.Empty;
        public string? URL_2 { get; set; } = string.Empty;
        public int? Confidence_2 { get; set; }
        public string? Description_2 { get; set; } = string.Empty;
        public string? Confidence_Statement_2 { get => MakeConfidenceStatement(Confidence_2); }


        public int WaxLevel_3 { get; set; }
        public string? Name_3 { get; set; } = string.Empty;
        public string? URL_3 { get; set; } = string.Empty;
        public int? Confidence_3 { get; set; }
        public string? Description_3 { get; set; } = string.Empty;
        public string? Confidence_Statement_3 { get => MakeConfidenceStatement(Confidence_3); }


        public int WaxLevel_4 { get; set; }
        public string? Name_4 { get; set; } = string.Empty;
        public string? URL_4 { get; set; } = string.Empty;
        public int? Confidence_4 { get; set; }
        public string? Description_4 { get; set; } = string.Empty;
        public string? Confidence_Statement_4 { get => MakeConfidenceStatement(Confidence_4); }


        public int WaxLevel_5 { get; set; }
        public string? Name_5 { get; set; } = string.Empty;
        public string? URL_5 { get; set; } = string.Empty;
        public int? Confidence_5 { get; set; }
        public string? Description_5 { get; set; } = string.Empty;
        public string? Confidence_Statement_5 { get => MakeConfidenceStatement(Confidence_5); }


        public int WaxLevel_6 { get; set; }
        public string? Name_6 { get; set; } = string.Empty;
        public string? URL_6{ get; set; } = string.Empty;
        public int? Confidence_6 { get; set; }
        public string? Description_6 { get; set; } = string.Empty;
        public string? Confidence_Statement_6 { get => MakeConfidenceStatement(Confidence_6); }


        public string WaxComments_Pro { get; set; } = string.Empty;


        public string MakeConfidenceStatement(int? Val)
        {
            string _statement = string.Empty;
  
                switch (Val)
                {
                    case >= 0 and < 30:
                        return _statement = "Not recommended";
                    case >= 30 and < 50:
                        return _statement = "Low confidence";
                    case >= 30 and < 60:
                        return _statement = "Some confidence";
                    case >= 60 and < 80:
                        return _statement = "Confident";
                    case >= 80 and <= 100:
                        return _statement = "Recommended";

                 }
                return _statement;
         }
 
     }

 }
 


