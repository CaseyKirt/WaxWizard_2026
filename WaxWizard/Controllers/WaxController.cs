using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WaxWizard.Models;

namespace WaxWizard.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WaxController : ControllerBase
    {
        public static string RaceName = "No Race Selected"; //will be used to look up race data from database of races
        public static TimeOnly RaceTime = new TimeOnly(5, 00); //will be stored in race database
        public static DateOnly RaceDate = new DateOnly(2023, 1, 27); //will be stored in race database
        public static DateOnly RaceDateDO = new DateOnly();
        public static TimeOnly RaceTimeTO = new TimeOnly();
        public static bool ArtificalSnow = false;

        [HttpPost]
        public IActionResult Analysis([FromBody] WaxAnalysisRequestModel model)
        {
            if (model == null)
            {
                return BadRequest("sdfgsdfgsdfg");
            }



            return Ok();
        }
    }
}
