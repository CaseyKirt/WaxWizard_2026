namespace WaxWizard.ViewModels
{
    public class SeachInputSanitationViewModel
    {


       public class UserInputDataResult
        {
            /*
             Simple object to pass back a message and status to the caller on the results
             of sanitation operations on user inputted data
            */

            public bool sucsess { get; set; } = false;

            public string errormsg { get; set; } = string.Empty;

            public string _cityname { get; set; } = string.Empty;
        }
    }
}
