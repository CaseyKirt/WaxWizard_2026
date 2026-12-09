using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WaxWizard.Data.Enum;
using System.Linq;

namespace WaxWizard.Models
{
    public class SkiAreas
    {
        [Key]
        public int SkiAreaId { get; set;}

        public string Name {  get; set; } = string.Empty;

        public DateTime? CreateDate { get; set; }

        public string? Address { get; set; } = null;

        public string? City { get; set; } = null;

        public string? State { get; set; } = null;

        [DataType(DataType.PostalCode)]
        public string Zip { get; set; } = string.Empty;

        [DataType(DataType.Url)]
        public string? Url { get; set; } =null;

        public string? Country { get; set; } = string.Empty;

        /// <summary>
        /// Time zone the ski area is in so the application will process the right time values
        /// </summary>
        public string? TimeZone { get; set; } = null;

        /// <summary>
        /// Stations gather observation data
        /// </summary>
        public string WXStation { get; set; } = string.Empty;
        /// <summary>
        /// Offices calculate a forecast
        /// </summary>
        public string WXOffice { get; set; } = string.Empty;

        //  the key value of the type stored in the SkiArea record
        [Display(Name = "Ski Area Type")]
        [ForeignKey("SkiAreaTypeModel")]
        public int SkiAreaTypeID { get; set; }
                
        //  a local represemtation of the db look up table
        public virtual SkiAreaTypes? SkiAreaType { get; set; }

        //  a local variable to store the human readable name of the type
        //  a navigation property to show the orm what data to show
        public string? SkiAreaTypeName => SkiAreaType?.Name;

        [Precision(9, 5)]
        public decimal Latitude { get; set; }

        [Precision(9, 5)]
        public decimal Longitude { get; set; }

        //  many to one relationship with ski events, a ski area may have zero or many events
        public ICollection<SkiEvents> Events { get; set; } = new List<SkiEvents>();


        public Guid? SkiAreaGuid {  get; set; }
    }
}
