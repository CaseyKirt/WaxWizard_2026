
using Wax_Wizard.Commentary;
using Wax_Wizard.Wax_Logic;
using Wax_Wizard;

namespace Wax_Wizard_Class.Wax_Logic.Wax
{
    public class WaxSelectionModel
    {
        public WaxSelectionData Pro;

        public WaxSelectionData Amature;

        public WaxSelectionData Recreational;


        public WaxSelectionModel()
        {
            Pro = new();

            Amature = new();

            Recreational = new();

        }



        public class WaxSelectionData
        {
            public WaxSelectionCommentary Commentary { get; set; }
            public WaxProperties WaxProperties { get; set; }
            public BasePrep BasePrep { get; set; }
            public Series00Wax Series00 { get; set; }
            public Series10Wax Series10 { get; set; }
            public Series20Wax Series20 { get; set; }
            public Series30Wax Series30 { get; set; }
            public Series40Wax Series40 { get; set; }
            public Additive Additive { get; set; }

            public WaxSelectionData()
            {
                Commentary = new();
                BasePrep = new();
                Series00 = new();
                Series10 = new();
                Series20 = new();
                Series30 = new();
                Series40 = new();
                WaxProperties = new();
                Additive = new();
            }

        }
    }
}


