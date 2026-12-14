using AutoMapper;
using CreditFlow.BussinesLogic.Helpers;
using CreditFlow.BussinesLogic.Profiles;
using CreditFlow.BussinesLogic.Services.Abstract;
using CreditFlow.BussinesLogic.Services.Concrete;
using CreditFlow.DataAccess;
using CreditFlow.DataAccess.Repositories.Abstract;
using CreditFlow.DataAccess.Repositories.Concrete;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;

namespace CreditFlow.BussinesLogic.Configurations.DependencyInjection
{
    public static class ServicesConfiguration
    {
        public static IServiceCollection RegisterDependencies(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<CreditFlowDbContext>(options => options.UseSqlServer(configuration.GetConnectionString("CreditFlow")));
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IRoleRepository, RoleRepository>();
            services.AddScoped<IClienteRepository, ClientRepository>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IClientService, ClientService>();
            services.AddScoped<ILoanProductRepository, LoanProductRepository>();
            services.AddScoped<ILoanProductService, LoanProductService>();

            var mapperConfiguration = new MapperConfigurationExpression();
            mapperConfiguration.AddMaps(typeof(AuthProfile).Assembly);
            services.AddSingleton(new MapperConfiguration(mapperConfiguration, NullLoggerFactory.Instance).CreateMapper());
            var key = configuration["Jwt:Key"];
            if (string.IsNullOrWhiteSpace(key)) throw new InvalidOperationException("Debe configurarse Jwt:Key.");
            int expirationMinutes;
            services.AddSingleton(new JwtTokenGenerator(key, int.TryParse(configuration["Jwt:ExpirationMinutes"], out expirationMinutes) ? expirationMinutes : 60));
            return services;
        }
    }
}
