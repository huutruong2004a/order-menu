using Order_Menu.Repositories.DishRepository;
using Order_Menu.Repositories.Implementations.DishRepository;
using Order_Menu.Repositories.Interfaces.DishRepository;
using Order_Menu.Repositories.Interfaces.IDishrepository;

namespace Order_Menu.Extensions.CollectionExtensions
{
    public static class DishCollectionExtensions
    {
        public static IServiceCollection DishServices(this IServiceCollection services)
        {
            services.AddScoped<IDishAdd, DishAdd>();
            services.AddScoped<IDishUpdate, DishUpdate>();
            services.AddScoped<IDishDelete, DishDelete>();
            services.AddScoped<IDishGetAllAsync, DishGetAllAsync>();
            services.AddScoped<IDishGetByIdAsync, DishGetByIdAsync>();
            services.AddScoped<IDishGetBySlugAsync, DishGetBySlugAsync>();
            services.AddScoped<IDishGetNewestDishesAsync, DishGetNewestDishesAsync>();


            return services; 
        }
    }
}
