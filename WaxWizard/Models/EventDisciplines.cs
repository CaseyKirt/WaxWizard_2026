namespace WaxWizard.Models
{
    public class EventDisciplines
    {
        public int Id { get; set; }
        public  string Name { get; set; } = string.Empty;
        public  string Label { get; set; } = string.Empty;

        //  1:1 relationship back to skievents model
        //public SkiEvents SkiEvents { get; set; }
        
        // Many to many relationship back to skievents model
         public ICollection<SkiEvents> Events { get; set; } = new List<SkiEvents>();
    }
}
