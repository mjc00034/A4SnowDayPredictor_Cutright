
using A4SnowDayPredictor_Cutright.Data;

namespace A4SnowDayPredictor_Cutright.Services
{
    public interface INOAAWeatherService
    {
        Task<WeatherData> GetWeatherAsync(string city);
    }
}
