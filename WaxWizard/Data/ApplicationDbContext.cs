using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using WaxWizard.Models;


namespace WaxWizard.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<SkiAreas> SkiAreas { get; set; } = default!;
        public DbSet<SkiEvents> SkiEvents { get; set; } = default!;
        public DbSet<SkiAreaTypes> SkiAreasTypes { get; set; } = default!;
        public DbSet<EventDisciplines> EventDisciplines { get; set; } = default!;
        public DbSet<EventTypes> EventTypes { get; set; } = default!;
        public DbSet<EventRequestLogModel>EventQueryLog { get; set; } = default!;
        public DbSet<GeoCode> GeoCode { get; set; } = default!;
        public DbSet<ResultsCache> ResultsCache {  get; set; } = default!;
        public DbSet<SkiShop> SkiShop { get; set; } = default!;
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            /*
                SkiArea can have many events
                SkiArea can have one SkiAreaType
                Events can have one Event Type
                Events can have one Discipline Type

             */
            modelBuilder.Entity<GeoCode>()
            .Property(e => e.Latitude)  // Replace 'YourDecimalProperty' with the actual property name
            .HasPrecision(9, 5);  // Precision: 9 digits total, Scale: 5 decimal places  

            modelBuilder.Entity<GeoCode>()
           .Property(e => e.Longitude)  // Replace 'YourDecimalProperty' with the actual property name
           .HasPrecision(9,5);  // Precision: 9 digits total, Scale: 5 decimal places  


            modelBuilder.Entity<GeoCode>()
            .Property(g => g.StateNameShort)
            .HasColumnName("StateNameShort");

            modelBuilder.Entity<SkiAreaTypes>()
                .HasMany(t => t.SkiAreas)
                .WithOne(a => a.SkiAreaType)
                .HasForeignKey(a => a.SkiAreaTypeID);

            modelBuilder.Entity<SkiAreas>()
                .HasMany(a => a.Events)
                .WithOne(e => e.SkiArea)
                .HasForeignKey(e => e.SkiAreaId);
                

            modelBuilder.Entity<EventTypes>()
                .HasMany(t => t.Events)
                .WithOne(e => e.EventType)
                .HasForeignKey(e => e.EventTypeId);

            modelBuilder.Entity<EventDisciplines>()
                .HasMany(d => d.Events)
                .WithOne(e => e.EventDiscipline)
                .HasForeignKey(e => e.EventDisciplineId);

            base.OnModelCreating(modelBuilder);
        }
       
    }

}
