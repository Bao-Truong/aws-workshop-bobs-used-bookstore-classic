
    using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Http;
using System.Data.Entity;
using Newtonsoft.Json;
using Microsoft.AspNetCore.Mvc.NewtonsoftJson;

namespace Bookstore
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add connection string from Web.config
            builder.Configuration.AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);
            builder.Configuration.AddEnvironmentVariables();

            // Store configuration in static ConfigurationManager
            ConfigurationManager.Configuration = builder.Configuration;

            // Add services to the container (formerly ConfigureServices)
            builder.Services.AddControllersWithViews()
                .AddNewtonsoftJson(options =>
                {
                    // Configure JSON serialization options if needed
                });

            // Register areas
            builder.Services.AddMvc()
                .AddMvcOptions(options => {
                    // Add any MVC filters here if needed
                });

            // Add bundling services (if needed)
            // builder.Services.AddWebOptimizer();

            // Add logging
            builder.Logging.ClearProviders();
            builder.Logging.AddConsole();
            builder.Logging.AddDebug();

            // Add configuration values from Web.config appSettings
            builder.Services.Configure<ClientValidationSettings>(options => {
                options.Enabled = bool.Parse(builder.Configuration["ClientValidationEnabled"] ?? "true");
            });

            // Add environment-specific configuration
            var environment = builder.Configuration["Environment"] ?? "Development";
            var authService = builder.Configuration["Services/Authentication"] ?? "local";
            var dbService = builder.Configuration["Services/Database"] ?? "local";
            var fileService = builder.Configuration["Services/FileService"] ?? "local";
            var imageValidationService = builder.Configuration["Services/ImageValidationService"] ?? "local";
            var loggingService = builder.Configuration["Services/LoggingService"] ?? "local";

            // Configure Entity Framework 6 (not EF Core)
            var connectionString = builder.Configuration.GetConnectionString("BookstoreDatabaseConnection");
            if (!string.IsNullOrEmpty(connectionString))
            {
                // Register EF6 DbContext if needed
                // Note: This requires the EntityFramework 6 package that's compatible with .NET Core
            }

            var app = builder.Build();

            // Configure the HTTP request pipeline (formerly Configure method)
            if (app.Environment.IsDevelopment() || environment.Equals("Development", StringComparison.OrdinalIgnoreCase))
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            // Register bundling middleware (if needed)
            // app.UseWebOptimizer();

            app.UseRouting();

            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            // Register area routes if needed
            app.MapControllerRoute(
                name: "areas",
                pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

            // Global error handling
            app.Use(async (context, next) =>
            {
                try
                {
                    await next(context);
                }
                catch (Exception ex)
                {
                    var logger = context.RequestServices.GetRequiredService<ILogger<Program>>();
                    logger.LogError(ex, "An unhandled exception occurred");
                    throw;
                }
            });

            app.Run();
        }
    }

    public class ConfigurationManager
    {
        public static IConfiguration Configuration { get; set; }
    }

    public class ClientValidationSettings
    {
        public bool Enabled { get; set; }
    }
}