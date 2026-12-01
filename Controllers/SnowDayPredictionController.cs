
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using A4SnowDayPredictor_Cutright.Data;
using A4SnowDayPredictor_Cutright.Models;
using A4SnowDayPredictor_Cutright.Services;

namespace A4SnowDayPredictor_Cutright.Controllers
{
    public class SnowDayPredictionController : Controller
    {
        private readonly SchoolDistrictDbContext _context;
        private readonly INOAAWeatherService _weatherService;
        private readonly ISnowDayPredictionService _predictionService;

        public SnowDayPredictionController(
            SchoolDistrictDbContext context,
            INOAAWeatherService weatherService,
            ISnowDayPredictionService predictionService)
        {
            _context = context;
            _weatherService = weatherService;
            _predictionService = predictionService;
        }

        // GET: SnowDayPrediction/Index
        public IActionResult Index()
        {
            var districts = _context.SchoolDistricts.ToList();

            return View(districts);
        }

        // POST: SnowDayPrediction/Results
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Results(int schoolDistrictId)
        {
            // Step 1: Find the selected school district
            var district = await _context.SchoolDistricts
                .FirstOrDefaultAsync(d =>
                    d.SchoolDistrictId == schoolDistrictId);

            if (district == null)
            {
                return NotFound();
            }

            try
            {
                // Step 2: Retrieve NOAA weather information
                WeatherData weather =
                    await _weatherService.GetWeatherAsync(district.City);

                // Step 3: Calculate snow day probability
                decimal probability =
                    _predictionService.CalculateSnowDayProbability(weather);

                // Step 4: Generate recommendation
                string recommendation =
                    _predictionService.GetRecommendation(probability);

                // Step 5: Build the ViewModel
                var viewModel = new SnowDayPredictionViewModel
                {
                    Weather = weather,
                    SelectedSchoolDistrict = district,
                    SnowDayProbability = probability,
                    Recommendation = recommendation,
                    PredictionDate = weather.ForecastDate
                };

                // Step 6: Display results
                return View(viewModel);
            }
            catch (Exception)
            {
                ModelState.AddModelError(
                    "",
                    "Unable to retrieve weather information.");

                return View("Index",
                    _context.SchoolDistricts.ToList());
            }
        }
    }
}
