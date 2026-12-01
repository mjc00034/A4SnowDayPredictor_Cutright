 
using A4SnowDayPredictor_Cutright.Data;

namespace A4SnowDayPredictor_Cutright.Models
    {
        public class SnowDayPredictionViewModel
        {
            // Weather information from NOAA
            public WeatherData? Weather { get; set; }

            // School district selected by the user
            public SchoolDistrict? SelectedSchoolDistrict { get; set; }

            // Estimated probability of a snow day
            public decimal SnowDayProbability { get; set; }

            // Recommendation based on weather conditions
            public string Recommendation { get; set; } = string.Empty;

            // Date of the prediction
            public DateTime PredictionDate { get; set; }
        }
    }


