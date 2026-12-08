using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WaxRequest
{
    /// <summary>
    /// This contains all of the Location & time data for processing the request 
    /// Location has an Event an Event has a many Dates associated with it
    /// </summary>
    /// 

    public class Location
    {
        public string? Name { get; set; } = string.Empty;
        public string? City { get; set; } = string.Empty;
        public string? State { get; set; } = string.Empty;
        public string? Zip { get; set; } = string.Empty;
        public decimal? Longitude { get; set; }
        public decimal? Latitude { get; set; }
        public string? WXStation { get; set; } = string.Empty;
        public string? WXOffice { get; set; } = string.Empty;
        public string? SkiAreaTimeZone {  get; set; } = string.Empty;

        public int SkiAreaID { get; set; }


        public Event? Event { get; set; }

        public Location()
        {
                Event = new Event();
     
        }

    } 
}
