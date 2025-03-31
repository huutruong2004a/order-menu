using Order_Menu.Repositories.DishRepository;
using Order_Menu.Repositories.Implementations.CategoryRepository;
using Order_Menu.Repositories.Interfaces.DishRepository;
using Order_Menu.Repositories.Interfaces.ICategoryRepository;

namespace Order_Menu.Extensions.CollectionExtensions
{
    public static class CategoryCollectionExtensions
    {
        public static IServiceCollection CategoryServices(this IServiceCollection services)
        {
            services.AddScoped<ICategoryGetAllAsync, CategoryGetAllAsync>();
            services.AddScoped<ICategoryAddAsync, CategoryAddAsync>();
            services.AddScoped<ICategoryGetByIdAsync, CategoryGetByIdAsync>();
            services.AddScoped<ICategoryDeleteAsync, CategoryDeleteAsync>(); 
            services.AddScoped<ICategoryUpdateAsync, CategoryUpdateAsync>();

            return services;
        }
    }
}
