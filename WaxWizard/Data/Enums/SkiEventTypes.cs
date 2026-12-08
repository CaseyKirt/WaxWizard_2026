using System.ComponentModel.DataAnnotations;

namespace WaxWizard.Data.Enum
{
    public enum SkiEventTypes
    {
        [Display(Name = @"Giant Slalom")] GiantSlalom = 0,
        [Display(Name = @"Downhill")] Downhill = 1,
        [Display(Name = @"Super G")] SuperG = 2,
        [Display(Name = @"Giant Slalom")] Slalom = 3,
        [Display(Name = @"Alpine Combined")] AlpineCombined = 4,
        [Display(Name = @"Parallel")] Parallel = 5,
        [Display(Name = @"Team Event")] TeamEvent = 6,
        [Display(Name = @"Classic")] Classic = 7,
        [Display(Name = @"Skate")] Skate = 8,
        [Display(Name = @"Snowboard Cross")] SnowboardCross = 9,
        [Display(Name = @"Team Snowboard Cross")] TeamSnowboardCross = 10,
        [Display(Name = @"Banked Slalom")] BankedSlalom = 11,
        [Display(Name = @"Biathlon")] Biathlon = 12,
        [Display(Name = @"Skijoring")] Skijoring = 13,
        [Display(Name = @"Aerial")] Aerial = 14,
        [Display(Name = @"Big Air")] BigAir = 15,
        [Display(Name = @"Rail Jam")] RailJam = 16,
        [Display(Name = @"Freeriding")] Freeriding = 17,
        [Display(Name = @"Freeskiing")] Freeskiing = 18,
        [Display(Name = @"Mogul")] Mogul = 19,
        [Display(Name = @"Ski Ballet")] SkiBallet = 20,
        [Display(Name = @"Slopestyle")] Slopestyle = 21,
        [Display(Name = @"Half Pipe")] HalfPipe = 22,
        [Display(Name = @"Park")] Park = 23,
        [Display(Name = @"Combined")] Combined = 24,
        [Display(Name = @"Telemark")] Telemark = 25,
        [Display(Name = @"Marathon")] Marathon = 26
    }
}