
using Microsoft.ML;
using Microsoft.AspNetCore.Mvc;
using static DanciStefan_LAB4.RidePredictionModel;
namespace DanciStefan_LAB4.Controllers
{
    public class RideController : Controller
    {
        [HttpGet]
        public IActionResult Duration()
        {
            return View(new ModelInput());
        }

        [HttpPost]
        public IActionResult Duration(ModelInput input)
        {
            var result = Predict(input);
            ViewBag.DurationSecs = result.Score;
            return View(input);
        }
    }
}
