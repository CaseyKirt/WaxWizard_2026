using Microsoft.AspNetCore.Identity;
using WaxWizard.Data.Enum;
using WaxWizard.Models;

namespace WaxWizard.Data

{
    public class SeedDatabase   
    {
        public static async Task SeedDb(IApplicationBuilder applicationBuilder)
        {
            using (var serviceScope = applicationBuilder.ApplicationServices.CreateScope())
            {
                var context = serviceScope.ServiceProvider.GetService<ApplicationDbContext>();

                context.Database.EnsureCreated();

                if (!context.SkiArea.Any())
                {
                    context.SkiArea.AddRange(new List<SkiArea>()
                    {
                        new SkiArea()
                        {
                            Name = "Ski Area 1",
                            SkiAreaType = SkiAreaTypes.Nordic,
                            Address = new Address()
                            {
                                Street = "123 Main St",
                                City = "Maple Grove",
                                State = "MN"
                            }
                         },
                                                new SkiArea()
                        {
                            Name = "Ski Area 2",
                            SkiAreaType = SkiAreaTypes.Nordic,
                            Address = new Address()
                            {
                                Street = "123 Main St",
                                City = "Maple Grove",
                                State = "MN"
                            }
                         },                        new SkiArea()
                        {
                            Name = "Ski Area 3",
                            SkiAreaType = SkiAreaTypes.Nordic,
                            Address = new Address()
                            {
                                Street = "123 Main St",
                                City = "Maple Grove",
                                State = "MN"
                            }
                         },                        new SkiArea()
                        {
                            Name = "Ski Area 4",
                            SkiAreaType = SkiAreaTypes.Nordic,
                            Address = new Address()
                            {
                                Street = "123 Main St",
                                City = "Maple Grove",
                                State = "MN"
                            }
                         }
                    }
                    );
                    context.SaveChanges();
                }

            }
        }
 
   

    }

}

