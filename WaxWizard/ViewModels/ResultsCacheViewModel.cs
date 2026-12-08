namespace WaxWizard.ViewModels
{
    public class ResultsCacheViewModel
    {
        public DateTime SearchDate { get; set; }
        public string? State { get; set; }
        public DateTime InsertDate { get; set; }
        public string? City { get; set; }
        public int? EventID { get; set; } = 0;
        public string? ZipCode { get; set; }

    }
}
