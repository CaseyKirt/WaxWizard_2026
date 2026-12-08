using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WaxWizard.Data.Enum;
using System.Linq;


namespace WaxWizard.Models
{
    public class ResultsCache
    {
        [Key]
        public int CacheId { get; set; }

        public string? ResultsJson { get; set; }

        public DateTime InsertDate { get; set; }

        public DateTime SearchDate { get; set; }

        public int? EventID {  get; set; } = 0;

        public string? City { get; set; }

        public string? State { get; set; }

        public string? ZipCode { get; set; }


    }
}
