using System.Text.RegularExpressions;
using WaxWizard.ViewModels;

namespace WaxWizard.Helpers
{
    public class SearchInputSanitation
    {
        private readonly SeachInputSanitationViewModel.UserInputDataResult _results;
        public SearchInputSanitation()
        {
            _results = new SeachInputSanitationViewModel.UserInputDataResult();
        }

        public SeachInputSanitationViewModel.UserInputDataResult StringSanitation(string _userInput)
        {
            string pattern = @"^[a-zA-Z\s]*$";  // Allow only letters and spaces
            if (Regex.IsMatch(_userInput, pattern))
            {
                if (_userInput.Length > 3 && _userInput.Length < 50)
                {
                    _results.sucsess = true;
                    _results.errormsg = "no errors";
                }
                else if (_userInput.Length < 3)
                {
                    _results.sucsess = true;
                    _results.errormsg = "Input to short.";
                }
                else if (_userInput.Length >= 50)
                {
                    _results.sucsess = true;
                    _results.errormsg = "Input to long.";
                }
                else
                {
                    _results.sucsess = false;
                    _results.errormsg = "Invalid characters in the input.";

                }
            }
 
            // Replace 'Satint' with 'St.'
           _results._cityname = Regex.Replace(_userInput, @"\bSaint\b", "St.");


            return _results;
        }
    
        public SeachInputSanitationViewModel.UserInputDataResult ZipCodeSanitation(string _userInput)
        {
            // Passing in string and assuming Regex will use unicode to determine if the sting value is a number


            string pattern = @"^\d{5}(?:-\d{4})?$";  // Allow only numbers a hypen and more numbers
            //^[A-Za-z\d\s\-]{3,10}$ International Zip Code
            if (Regex.IsMatch(_userInput, pattern))
            {
                if (_userInput.Length >=5 && _userInput.Length <=10)
                {
                    _results.sucsess = true;
                    _results.errormsg = "no errors";
                }
                else if (_userInput.Length < 5)
                {
                    _results.sucsess = true;
                    _results.errormsg = "Zip Code to short.";
                }
                else if (_userInput.Length >= 11)
                {
                    _results.sucsess = true;
                    _results.errormsg = "Zip Code to long.";
                }
                else
                {
                    _results.sucsess = false;
                    _results.errormsg = "Invalid characters in Zip Code.";
                }
            }
            return _results;
        }
    }
}
