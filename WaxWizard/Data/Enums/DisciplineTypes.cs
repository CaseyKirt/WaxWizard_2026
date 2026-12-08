using System.ComponentModel.DataAnnotations;

namespace WaxWizard.Data.Enum
{
 
        public enum SkiDisciplineTypes
        {
            [Display(Name = @"Alpine")] Alpine = 0,
            [Display(Name = @"Nordic")] Nordic = 1,
            [Display(Name = @"Ski Jump")] SkiJump = 2,
            [Display(Name = @"Snowboard")] Snowboard = 3

        }
    
}
