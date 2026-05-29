using Microsoft.EntityFrameworkCore;
using System;
using System.Runtime.CompilerServices;

namespace CrudUowTest.Api.Data
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddDatabase(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddDbContext<AppDbcontext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

            return services;
        }
    }
    }

