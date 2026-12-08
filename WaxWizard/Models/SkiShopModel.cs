using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WaxWizard.Models
{
    public class SkiShop
    {
        [Key]
        public int ShopId { get; set; }

        public Guid? ShopIdGuid { get; set; }

        public DateTime? CreateDate { get; set; }

        public string ShopName { get; set; } = string.Empty;

        public ShopTypes Type { get; set; }

        public string? Address1 { get; set; } = string.Empty;
        public string? Address2 { get; set; } = string.Empty;
        public string? City { get; set; } = string.Empty;
        public string? StateShort { get; set; } = string.Empty;

        [DataType(DataType.PostalCode)]
        public string? Zip { get; set; } = string.Empty;

        public string? Country { get; set; } = string.Empty;

        public string? Phonenumber { get; set; } = string.Empty;

        public string? EmailAddress { get; set; } = string.Empty;

        [DataType(DataType.Url)]
        public string? Url { get; set; } = null;

        [Precision(9, 5)]
        public decimal? Latitude { get; set; }

        [Precision(9, 5)]
        public decimal? Longitude { get; set; }

        public byte[]? LogoImage { get; set; } = Array.Empty<byte>();   

        [NotMapped] // This prevents it from being mapped to a database column
        public IFormFile? LogoImageData { get; set; }

        // Optionally, store the file type (e.g., image/jpeg, image/png)
        public string? LogoImageContentType { get; set; } = "image/jpg";

        public int EventDistance { get; set; }
    }

    public enum ShopTypes
    {AlpineSki, NordiSki, Snowboard}
}
