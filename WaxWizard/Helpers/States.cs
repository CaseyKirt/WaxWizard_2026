using Microsoft.AspNetCore.Mvc.Rendering;

namespace WaxWizard.Helpers
{
    public class States
    {

        public List<SelectListItem> StatesListAllFullName()

        {
            List<SelectListItem> states = new List<SelectListItem>()

                {
                    new SelectListItem { Value = "AL", Text = "Alabama" },
                    new SelectListItem { Value = "AK", Text = "Alaska" },
                    new SelectListItem { Value = "AZ", Text = "Arizona" },
                    new SelectListItem { Value = "AR", Text = "Arkansas" },
                    new SelectListItem { Value = "CA", Text = "California" },
                    new SelectListItem { Value = "CO", Text = "Colorado" },
                    new SelectListItem { Value = "CT", Text = "Connecticut" },
                    new SelectListItem { Value = "DE", Text = "Delaware" },
                    new SelectListItem { Value = "FL", Text = "Florida" },
                    new SelectListItem { Value = "GA", Text = "Georgia" },
                    new SelectListItem { Value = "HI", Text = "Hawaii" },
                    new SelectListItem { Value = "ID", Text = "Idaho" },
                    new SelectListItem { Value = "IL", Text = "Illinois" },
                    new SelectListItem { Value = "IN", Text = "Indiana" },
                    new SelectListItem { Value = "IA", Text = "Iowa" },
                    new SelectListItem { Value = "KS", Text = "Kansas" },
                    new SelectListItem { Value = "KY", Text = "Kentucky" },
                    new SelectListItem { Value = "LA", Text = "Louisiana" },
                    new SelectListItem { Value = "ME", Text = "Maine" },
                    new SelectListItem { Value = "MD", Text = "Maryland" },
                    new SelectListItem { Value = "MA", Text = "Massachusetts" },
                    new SelectListItem { Value = "MI", Text = "Michigan" },
                    new SelectListItem { Value = "MN", Text = "Minnesota" },
                    new SelectListItem { Value = "MS", Text = "Mississippi" },
                    new SelectListItem { Value = "MO", Text = "Missouri" },
                    new SelectListItem { Value = "MT", Text = "Montana" },
                    new SelectListItem { Value = "NE", Text = "Nebraska" },
                    new SelectListItem { Value = "NV", Text = "Nevada" },
                    new SelectListItem { Value = "NH", Text = "New Hampshire" },
                    new SelectListItem { Value = "NJ", Text = "New Jersey" },
                    new SelectListItem { Value = "NM", Text = "New Mexico" },
                    new SelectListItem { Value = "NY", Text = "New York" },
                    new SelectListItem { Value = "NC", Text = "North Carolina" },
                    new SelectListItem { Value = "ND", Text = "North Dakota" },
                    new SelectListItem { Value = "OH", Text = "Ohio" },
                    new SelectListItem { Value = "OK", Text = "Oklahoma" },
                    new SelectListItem { Value = "OR", Text = "Oregon" },
                    new SelectListItem { Value = "PA", Text = "Pennsylvania" },
                    new SelectListItem { Value = "RI", Text = "Rhode Island" },
                    new SelectListItem { Value = "SC", Text = "South Carolina" },
                    new SelectListItem { Value = "SD", Text = "South Dakota" },
                    new SelectListItem { Value = "TN", Text = "Tennessee" },
                    new SelectListItem { Value = "TX", Text = "Texas" },
                    new SelectListItem { Value = "UT", Text = "Utah" },
                    new SelectListItem { Value = "VT", Text = "Vermont" },
                    new SelectListItem { Value = "VA", Text = "Virginia" },
                    new SelectListItem { Value = "WA", Text = "Washington" },
                    new SelectListItem { Value = "WV", Text = "West Virginia" },
                    new SelectListItem { Value = "WI", Text = "Wisconsin" },
                    new SelectListItem { Value = "WY", Text = "Wyoming" }
                };

            return states;

        }

        public List<SelectListItem> StatesListAllShortName()

        {
            List<SelectListItem> states = new List<SelectListItem>()

                {
                    new SelectListItem { Value = "AL", Text = "AL" },
                    new SelectListItem { Value = "AK", Text = "AK" },
                    new SelectListItem { Value = "AZ", Text = "AZ" },
                    new SelectListItem { Value = "AR", Text = "AR" },
                    new SelectListItem { Value = "CA", Text = "CA" },
                    new SelectListItem { Value = "CO", Text = "CO" },
                    new SelectListItem { Value = "CT", Text = "CT" },
                    new SelectListItem { Value = "DE", Text = "DE" },
                    new SelectListItem { Value = "FL", Text = "FL" },
                    new SelectListItem { Value = "GA", Text = "GA" },
                    new SelectListItem { Value = "HI", Text = "HI" },
                    new SelectListItem { Value = "ID", Text = "ID" },
                    new SelectListItem { Value = "IL", Text = "IL" },
                    new SelectListItem { Value = "IN", Text = "IN" },
                    new SelectListItem { Value = "IA", Text = "IA" },
                    new SelectListItem { Value = "KS", Text = "KS" },
                    new SelectListItem { Value = "KY", Text = "KY" },
                    new SelectListItem { Value = "LA", Text = "LA" },
                    new SelectListItem { Value = "ME", Text = "ME" },
                    new SelectListItem { Value = "MD", Text = "MD" },
                    new SelectListItem { Value = "MA", Text = "MA" },
                    new SelectListItem { Value = "MI", Text = "MI" },
                    new SelectListItem { Value = "MN", Text = "MN" },
                    new SelectListItem { Value = "MS", Text = "MS" },
                    new SelectListItem { Value = "MO", Text = "MO" },
                    new SelectListItem { Value = "MT", Text = "MT" },
                    new SelectListItem { Value = "NE", Text = "NE" },
                    new SelectListItem { Value = "NV", Text = "NV" },
                    new SelectListItem { Value = "NH", Text = "NH" },
                    new SelectListItem { Value = "NJ", Text = "NJ" },
                    new SelectListItem { Value = "NM", Text = "NM" },
                    new SelectListItem { Value = "NY", Text = "NY" },
                    new SelectListItem { Value = "NC", Text = "NC" },
                    new SelectListItem { Value = "ND", Text = "ND" },
                    new SelectListItem { Value = "OH", Text = "OH" },
                    new SelectListItem { Value = "OK", Text = "OK" },
                    new SelectListItem { Value = "OR", Text = "OR" },
                    new SelectListItem { Value = "PA", Text = "PA" },
                    new SelectListItem { Value = "RI", Text = "RI" },
                    new SelectListItem { Value = "SC", Text = "SC" },
                    new SelectListItem { Value = "SD", Text = "SD" },
                    new SelectListItem { Value = "TN", Text = "TN" },
                    new SelectListItem { Value = "TX", Text = "TX" },
                    new SelectListItem { Value = "UT", Text = "UT" },
                    new SelectListItem { Value = "VT", Text = "VT" },
                    new SelectListItem { Value = "VA", Text = "VA" },
                    new SelectListItem { Value = "WA", Text = "WA" },
                    new SelectListItem { Value = "WV", Text = "WV" },
                    new SelectListItem { Value = "WI", Text = "WI" },
                    new SelectListItem { Value = "WY", Text = "WY" }
             };      
            

            return states;

        }

        public List<SelectListItem> SnowStatesListShortName()

        {
            List<SelectListItem> states = new List<SelectListItem>()

                {
                
                    new SelectListItem { Value = "AK", Text = "AK" },
                    new SelectListItem { Value = "AZ", Text = "AZ" },
                    new SelectListItem { Value = "CA", Text = "CA" },
                    new SelectListItem { Value = "CO", Text = "CO" },
                    new SelectListItem { Value = "CT", Text = "CT" },
                    new SelectListItem { Value = "DE", Text = "DE" },
                    new SelectListItem { Value = "HI", Text = "HI" },
                    new SelectListItem { Value = "ID", Text = "ID" },
                    new SelectListItem { Value = "IL", Text = "IL" },
                    new SelectListItem { Value = "IN", Text = "IN" },
                    new SelectListItem { Value = "IA", Text = "IA" },
                    new SelectListItem { Value = "ME", Text = "ME" },
                    new SelectListItem { Value = "MD", Text = "MD" },
                    new SelectListItem { Value = "MA", Text = "MA" },
                    new SelectListItem { Value = "MI", Text = "MI" },
                    new SelectListItem { Value = "MN", Text = "MN" },
                    new SelectListItem { Value = "MO", Text = "MO" },
                    new SelectListItem { Value = "MT", Text = "MT" },
                    new SelectListItem { Value = "NE", Text = "NE" },
                    new SelectListItem { Value = "NV", Text = "NV" },
                    new SelectListItem { Value = "NH", Text = "NH" },
                    new SelectListItem { Value = "NJ", Text = "NJ" },
                    new SelectListItem { Value = "NM", Text = "NM" },
                    new SelectListItem { Value = "NY", Text = "NY" },
                    new SelectListItem { Value = "NC", Text = "NC" },
                    new SelectListItem { Value = "ND", Text = "ND" },
                    new SelectListItem { Value = "OH", Text = "OH" },
                    new SelectListItem { Value = "OR", Text = "OR" },
                    new SelectListItem { Value = "PA", Text = "PA" },
                    new SelectListItem { Value = "RI", Text = "RI" },
                    new SelectListItem { Value = "SD", Text = "SD" },
                    new SelectListItem { Value = "UT", Text = "UT" },
                    new SelectListItem { Value = "VT", Text = "VT" },
                    new SelectListItem { Value = "VA", Text = "VA" },
                    new SelectListItem { Value = "WA", Text = "WA" },
                    new SelectListItem { Value = "WV", Text = "WV" },
                    new SelectListItem { Value = "WI", Text = "WI" },
                    new SelectListItem { Value = "WY", Text = "WY" }
             };


            return states;

        }





    }
}
