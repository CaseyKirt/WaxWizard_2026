using System.ComponentModel.DataAnnotations;

namespace WaxWizard.Data.Enum
{
    public enum eSkiAreaTypes
    {
        [Display(Name = @"Nordic")] Nordic = 0,
        [Display(Name = @"Nordic Classic Only")] NordicClassicOnly = 1,
        [Display(Name = @"Nordic Skate Only")] NordicSkateOnly = 2,
        [Display(Name = @"Ski Jump")] SkiJump = 3,
        [Display(Name = @"Alpine")] Alpine = 4,
        [Display(Name = @"Alpine Skins Only")] AlpineSkinOnly = 5,
        [Display(Name = @"Back Country")] BackCountry = 6,
        [Display(Name = @"Trail System")] TrailSystem = 7,
        [Display(Name = @"Terrain Park")] TerrainPark = 8

    }


}
