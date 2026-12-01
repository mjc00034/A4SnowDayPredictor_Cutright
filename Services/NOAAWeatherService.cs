
using A4SnowDayPredictor_Cutright.Data;
using System.Text.Json;
using System.Globalization;

namespace A4SnowDayPredictor_Cutright.Services
{
    public class NOAAWeatherService : INOAAWeatherService
    {
        private readonly HttpClient _httpClient;

        public NOAAWeatherService(HttpClient httpClient)
        {
            _httpClient = httpClient;

            _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd(
                "SnowDayPredictor/1.0 (contact: developer@example.com)");
        }

        public async Task<WeatherData> GetWeatherAsync(string city)
        {
            // Step 1: Get geographical coordinates for the city
            string geoUrl =
                $"https://geocoding-api.open-meteo.com/v1/search?name={Uri.EscapeDataString(city)}&count=1&language=en&format=json";

            var geoResponse = await _httpClient.GetAsync(geoUrl);

            geoResponse.EnsureSuccessStatusCode();

            using var geoJson = JsonDocument.Parse(
                await geoResponse.Content.ReadAsStringAsync());

            if (!geoJson.RootElement.TryGetProperty("results", out var results)
                || results.GetArrayLength() == 0)
            {
                throw new Exception("City not found.");
            }

            var location = results[0];

            double latitude = location.GetProperty("latitude").GetDouble();
            double longitude = location.GetProperty("longitude").GetDouble();

            string cityName = location.GetProperty("name").GetString()
                              ?? city;

            // Step 2: Ask NOAA for the forecast grid
            string pointsUrl =
                $"https://api.weather.gov/points/{latitude},{longitude}";

            var pointsResponse = await _httpClient.GetAsync(pointsUrl);

            pointsResponse.EnsureSuccessStatusCode();

            using var pointsJson = JsonDocument.Parse(
                await pointsResponse.Content.ReadAsStringAsync());

            string forecastUrl = pointsJson.RootElement
                .GetProperty("properties")
                .GetProperty("forecastHourly")
                .GetString()!;

            // Step 3: Retrieve the NOAA forecast
            var forecastResponse = await _httpClient.GetAsync(forecastUrl);

            forecastResponse.EnsureSuccessStatusCode();

            using var forecastJson = JsonDocument.Parse(
                await forecastResponse.Content.ReadAsStringAsync());

            // Get tomorrow's forecast at 7:00 AM
            var periods = forecastJson.RootElement
                .GetProperty("properties")
                .GetProperty("periods")
                .EnumerateArray()
                .ToList();

            // Use the forecast location's time zone
            string timeZoneId = pointsJson.RootElement
                .GetProperty("properties")
                .GetProperty("timeZone")
                .GetString()!;

            var timeZone = TimeZoneInfo.FindSystemTimeZoneById(timeZoneId);

            DateTime localNow = TimeZoneInfo.ConvertTimeFromUtc(
                DateTime.UtcNow, timeZone);

            DateTime tomorrow = localNow.Date.AddDays(1);

            var firstPeriod = periods.FirstOrDefault(p =>
            {
                DateTimeOffset forecastTime = DateTimeOffset.Parse(
                    p.GetProperty("startTime").GetString()!);

                DateTime localForecastTime = TimeZoneInfo.ConvertTime(
                    forecastTime, timeZone).DateTime;

                return localForecastTime.Date == tomorrow
                    && localForecastTime.Hour == 7;
            });

            if (firstPeriod.ValueKind == JsonValueKind.Undefined)
            {
                throw new Exception(
                    "Tomorrow's 7 AM forecast is not available yet.");
            }

            // Step 4: Extract the weather information
            decimal temperature = firstPeriod
                .GetProperty("temperature").GetDecimal();

            string temperatureUnit = firstPeriod
                .GetProperty("temperatureUnit").GetString() ?? "F";

            string condition = firstPeriod
                .GetProperty("shortForecast").GetString() ?? "Unknown";

            string windSpeedText = firstPeriod
                .GetProperty("windSpeed").GetString() ?? "0 mph";

            decimal windSpeed = 0;

            decimal.TryParse(
                windSpeedText.Split(' ')[0],
                NumberStyles.Number,
                CultureInfo.InvariantCulture,
                out windSpeed);

            // Retrieve precipitation probability
            decimal? precipitation = null;

            if (firstPeriod.TryGetProperty(
                "probabilityOfPrecipitation", out var precipitationElement))
            {
                if (precipitationElement.TryGetProperty(
                    "value", out var probabilityValue) &&
                    probabilityValue.ValueKind == JsonValueKind.Number)
                {
                    precipitation = probabilityValue.GetDecimal();
                }
            }

            // Step 5: Return our WeatherData model
            return new WeatherData
            {
                City = cityName,
                Temperature = temperature,
                TemperatureUnit = temperatureUnit,
                WindSpeed = windSpeed,
                WindSpeedUnit = "mph",
                PrecipitationProbability = precipitation,
                WeatherCondition = condition,
                ForecastDate = firstPeriod
                    .GetProperty("startTime").GetDateTime(),

                SnowfallAmount = null
            };
        }
    }
}
