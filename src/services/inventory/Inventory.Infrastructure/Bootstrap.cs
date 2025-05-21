using Lending.Application.Persistence;
using Lending.Infrastructure.Repositories;
using Lending.Resources.Interfaces;
using Lending.Resources.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventory.Infrastructure
{
    public static class Bootstrap
    {
        public static IServiceCollection AddLendingInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<IBaseContext, LendingDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("LocalConnection")));

            //services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            services.AddScoped(typeof(IInventoryRepository<>), typeof(LendingRepository<>));
            //services.AddTransient<ICustomerUnitOfWork, CustomerUnitOfWork>();
            //services.AddScoped<ICurrentUserService, CurrentUserService>();

            return services;
        }
    }
}
