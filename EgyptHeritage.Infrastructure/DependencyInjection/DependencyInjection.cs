using EgyptHeritage.Application.Abstractions.IRepositories;
using EgyptHeritage.Infrastructure.Persistence.Context;
using EgyptHeritage.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace EgyptHeritage.Infrastructure.DependencyInjection
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
        {
            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

            services.AddScoped<IPlaceRepository, PlaceRepository>();
            services.AddScoped<IAudioRepository, AudioRepository>();
            services.AddScoped<IReviewRepository, ReviewRepository>();
            services.AddScoped<IFavoriteRepository, FavoriteRepository>();
            services.AddScoped<IVisitLogRepository, VisitLogRepository>();
            services.AddScoped<ICategoryRepository, CategoryReposatory>();

            return services;
        }
    }
}
