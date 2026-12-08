
using Wax_Wizard.Model;
using WaxRequest;

namespace Wax_Wizard_Class.Model
{
    public class Event_Location
    {

        public Location     _location;
        public WaxRecType   _typeofrequest;
        public string       _adhocsearch;

        public Event_Location()
        {
            //_event = new Event();
            _location = new Location();
            _typeofrequest = new WaxRecType();
            _typeofrequest = WaxRecType.recreational;
            _adhocsearch = string.Empty;

        }

    }
}
