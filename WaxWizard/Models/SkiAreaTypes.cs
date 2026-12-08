using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WaxWizard.Data.Enum;

namespace WaxWizard.Models;


    public class SkiAreaTypes
    {
        [Key]
        public int Id { get; set; }
        public string? Name { get; set; } = null;
        public string? Label { get; set; } = null;

        //  a 1:1 relationship back to the parent table 
        //public SkiAreas? SkiAreas { get; set; } = null;
        
        // Return Icollection since there are many 

        //  A many to many relationship 
        public ICollection<SkiAreas> SkiAreas { get; set; } = new List<SkiAreas>();

        
    }


