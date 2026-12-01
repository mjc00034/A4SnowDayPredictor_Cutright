using A4SnowDayPredictor_Cutright.Data;

namespace A4SnowDayPredictor_Cutright.Services
{
    public interface ISnowDayPredictionService
    {
        // Calculate the estimated probability of a snow day
        decimal CalculateSnowDayProbability(WeatherData weather);

        // Recommend whether a snow day is likely
        string GetRecommendation(decimal probability);
    }
}
