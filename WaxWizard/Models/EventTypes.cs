namespace WaxWizard.Models
{
    public class EventTypes
    {
        public  int Id { get; set; }
        public  string Name { get; set; }
        public  string Label { get; set; }

        //  1:1 relationship back to skievents model
        //public SkiEvents skiEvents { get; set; }

        //  Many to Many relationship back to skievents model
          public ICollection<SkiEvents> Events { get; set; } = new List<SkiEvents>();
    }
}
