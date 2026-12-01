using Microsoft.EntityFrameworkCore;
using A4SnowDayPredictor_Cutright.Models;



namespace A4SnowDayPredictor_Cutright.Data
{
    public class SchoolDistrictDbContext : DbContext
    {
        public SchoolDistrictDbContext(DbContextOptions<SchoolDistrictDbContext> options) : base(options)
        {

        }

        public DbSet<SchoolDistrict> SchoolDistricts { get; set; }

    }
}
