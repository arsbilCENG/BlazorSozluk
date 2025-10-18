using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace BlazorSozluk.Infrastructure.Persistence.Extensions
{
    public static class Registration
    {
        public static IServiceCollection AddInfrastructureRegistration(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<Context.BlazorSozlukContext>(options =>
            {
                var connString = configuration["BlazorSozlukDbConnectionString"].ToString();
                options.UseSqlServer(connString, sqlOptions =>
                {
                    sqlOptions.EnableRetryOnFailure();
                }); 
            });

            //var seedData = new Context.SeedData();
            //seedData.SeedAsync(configuration).GetAwaiter().GetResult();

            return services;

        }
    }
}
