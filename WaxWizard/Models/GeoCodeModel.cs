using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WaxWizard.Models
{
    public class GeoCode
    {
        [Key]
        public int Id { get; set; }

        [MaxLength(5, ErrorMessage = "Must be less than 100 characters long")]
        public string ZipCode { get; set; } = string.Empty;

        public string City { get; set; } = string.Empty ;

        [Column("StateNameShort")]
        [MaxLength(2)]
        public string StateNameShort { get; set; } = string.Empty ;

        public string StateNameFull { get; set; } = string.Empty ;

        /// <summary>
        /// Time zone for the city / state so the application will process the right time values
        /// </summary>
        public string? TimeZone { get; set; } = string.Empty ;

        /// <summary>
        /// Stations gather observation data
        /// </summary>
        public string? WXStation { get; set; } = string.Empty;
        /// <summary>
        /// Offices calculate a forecast
        /// </summary>
        public string? WXOffice {  get; set; } = string.Empty ;

        [Precision(9, 5)]
        public decimal? Latitude { get; set; }

        [Precision(9, 5)]
        public decimal? Longitude { get; set; }

    }



}