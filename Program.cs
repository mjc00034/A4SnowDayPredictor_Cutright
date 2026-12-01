using A4SnowDayPredictor_Cutright.Data;
using A4SnowDayPredictor_Cutright.Services;
using Microsoft.EntityFrameworkCore;
using A4SnowDayPredictor_Cutright.Services;





namespace A4SnowDayPredictor_Cutright
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddDbContext<SchoolDistrictDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            // Register NOAA weather service
            builder.Services.AddHttpClient<INOAAWeatherService, NOAAWeatherService>();

            builder.Services.AddScoped<ISnowDayPredictionService, SnowDayPredictionService>();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=SnowDayPrediction}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
