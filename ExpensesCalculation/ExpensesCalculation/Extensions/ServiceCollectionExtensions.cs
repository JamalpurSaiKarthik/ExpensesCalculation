using ExpensesCalculation.DAL.Classes;
using ExpensesCalculation.DAL.Interfaces;
using ExpensesCalculation.Services.Interfaces;
using ExpensesCalculation.Services;

namespace ExpensesCalculation.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
        {
            // Register DAL services with scoped lifetime
            services.AddScoped<IUserDAL, UserDAL>();
            services.AddScoped<IExpensesDAL, ExpensesDAL>();
            services.AddScoped<ICategoryDAL, CategoryDAL>();
            services.AddScoped<IFileUploadDAL, FileUploadDAL>();

            // Register business services
            services.AddScoped<IExpensesService, ExpensesService>();

            // Add memory cache
            services.AddMemoryCache();

            // Add HTTP context accessor
            services.AddHttpContextAccessor();

            return services;
        }

        public static IServiceCollection AddApplicationOptions(this IServiceCollection services, IConfiguration configuration)
        {
            // Add configuration options
            services.Configure<ConnectionStrings>(configuration.GetSection("ConnectionStrings"));

            // Add any other configuration options here
            return services;
        }
    }

    public class ConnectionStrings
    {
        public string DefaultConnection { get; set; } = string.Empty;
    }
}