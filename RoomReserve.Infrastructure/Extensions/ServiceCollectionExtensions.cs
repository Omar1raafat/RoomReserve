using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RoomReserve.Contracts.Interfaces.Services;
using RoomReserve.Core.Interfaces.Repositories;
using RoomReserve.Infrastructure.DBContexts;
using RoomReserve.Infrastructure.Repositories;
using RoomReserve.Infrastructure.Services;

namespace RoomReserve.Infrastructure.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<RoomReserveDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"),
                    b => b.MigrationsAssembly(typeof(RoomReserveDbContext).Assembly.FullName)));

            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IRoomRepository, RoomRepository>();
            services.AddScoped<IBookingRepository, BookingRepository>();
            services.AddScoped<IRecurringBookingRepository, RecurringBookingRepository>();
            services.AddScoped<INotificationService, NotificationService>();
            services.AddScoped<ITokenService, TokenService>();

            return services;
        }
    }
}
