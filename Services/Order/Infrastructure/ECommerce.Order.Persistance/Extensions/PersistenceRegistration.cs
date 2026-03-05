using ECommerce.Order.Application.Interfaces;
using ECommerce.Order.Persistance.Concrete;
using ECommerce.Order.Persistance.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ECommerce.Order.Persistance.Extensions
{
    public static class PersistenceRegistration
    {
        public static IServiceCollection AddPersitence(this IServiceCollection services,IConfiguration _configuration)
        {

            services.AddScoped(typeof(IRepository<>), typeof(GenericRepository<>));



            services.AddDbContext<AppDbContext>(optionst =>
            {

                optionst.UseSqlServer(_configuration.GetConnectionString("DefaultConnection"));

            });

            return services;
        }










    }
}
