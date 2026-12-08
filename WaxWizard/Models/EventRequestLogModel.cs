using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Http;
using System.Net;


namespace WaxWizard.Models
{
    public class EventRequestLogModel
    {
        [Key]
        public int id { get; set; }

        public string IPAddress { get; set; } = string.Empty;

        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public String SkiAreaName { get; set; } = string.Empty ;
        public int EventID { get; set; } = 0;
        public String EventName { get; set; } = string.Empty;
        public String SubName { get; set; } = string.Empty;
        public DateOnly EventDate {  get; set; } 
        public TimeOnly EventTime { get; set; }
 

    }
}
