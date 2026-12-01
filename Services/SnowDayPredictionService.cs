
using A4SnowDayPredictor_Cutright.Data;

namespace A4SnowDayPredictor_Cutright.Services
{
    public class SnowDayPredictionService : ISnowDayPredictionService
    {
        public decimal CalculateSnowDayProbability(WeatherData weather)
        {
            decimal probability = 0;

            string condition = (weather.WeatherCondition ?? "")
                .ToLowerInvariant();

            // Snowy weather
            if (condition.Contains("snow") ||
                condition.Contains("blizzard"))
            {
                probability = 65;
            }

            // Sleet or freezing rain
            else if (condition.Contains("sleet") ||
                     condition.Contains("freezing rain"))
            {
                probability = 55;
            }

            // Rainy weather
            else if (condition.Contains("rain") ||
                     condition.Contains("shower"))
            {
                probability = 10;
            }

            // Clear or sunny weather
            else if (condition.Contains("sun") ||
                     condition.Contains("clear"))
            {
                probability = 5;
            }

            // Cloudy weather
            else if (condition.Contains("cloud") ||
                     condition.Contains("overcast"))
            {
                probability = 15;
            }

            // Default
            else
            {
                probability = 10;
            }

            // Additional temperature adjustments
            if (weather.Temperature <= 20)
            {
                probability += 20;
            }
            else if (weather.Temperature <= 32)
            {
                probability += 10;
            }

            // Precipitation adjustment
            if (weather.PrecipitationProbability >= 70)
            {
                probability += 15;
            }

            // Keep probability between 0 and 100
            return Math.Clamp(probability, 0, 100);
        }

        public string GetRecommendation(decimal probability)
        {
            if (probability >= 75)
            {
                return "High chance of a snow day!";
            }
            else if (probability >= 40)
            {
                return "A snow day is possible.";
            }
            else
            {
                return "A snow day is unlikely.";
            }
        }
    }
}
