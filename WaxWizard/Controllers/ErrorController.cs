namespace WaxWizard.Controllers
{

    using Microsoft.AspNetCore.Mvc;

    public class ErrorController : Controller
    {
        // General error action
        [Route("Error/General")]
        public IActionResult General()
        {
            return View();
        }

        // 404 error action
        [Route("Error/404")]
        public new IActionResult NotFound()
        {
            Response.StatusCode = 404; // Set HTTP status code to 404
            return View();
        }

        // 500 error action
        [Route("Error/500")]
        public IActionResult ServerError()
        {
            Response.StatusCode = 500; // Set HTTP status code to 500
            return View();
        }
    }

}
