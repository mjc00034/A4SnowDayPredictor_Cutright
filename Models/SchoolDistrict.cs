using Microsoft.Extensions.Diagnostics.HealthChecks;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;




namespace A4SnowDayPredictor_Cutright.Models
{
    public class SchoolDistrict
    {
        [Key]
        public int SchoolDistrictId { get; set; }

        public string Name { get; set; }
        //I think name could also be county. For ex: upshur county school district is the name but also the county

        public string City { get; set; }

        public string State { get; set; }

        public TimeSpan NormalStartTime { get; set; }


    }
}
