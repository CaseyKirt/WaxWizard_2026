using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using WaxWizard.Data.Enum;

namespace WaxWizard.Models
{
    public class SkiAreaViewModel
    {
        public int SkiAreaId { get; set; }

 
        public string Name {  get; set; } = string.Empty;


        public string Address { get; set; } = string.Empty;


        public string City { get; set; } = string.Empty;


        public string State { get; set; } = string.Empty;


        [DataType(DataType.PostalCode)]
        public string Zip { get; set; } = string.Empty;


        [DataType(DataType.Url)]
        public string Url { get; set; } = string.Empty;


        [Display(Name = "Ski Area Type")]
        public int SkiAreaTypeID { get; set; }

        public virtual SkiAreaTypes? SkiAreaType { get; set; }

        public string SkiAreaTypeName { get; set; } = string.Empty;

        public DateTime CreateDate { get; set; }

        public ICollection<SkiEvents> Events { get; set; } = new List<SkiEvents>();

 



    }
}
