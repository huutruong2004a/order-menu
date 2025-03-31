using Order_Menu.Repositories.DishRepository;
using Order_Menu.Repositories.Implementations.TableRepository;
using Order_Menu.Repositories.Interfaces.DishRepository;
using Order_Menu.Repositories.Interfaces.TableRepository;

namespace Order_Menu.Extensions.CollectionExtensions
{
    public static class TableCollectionExtensions
    {
        public static IServiceCollection TableServices(this IServiceCollection services)
        {
            services.AddScoped<IGetAllAsyncTable, GetAllAsyncTable>();
            services.AddScoped<IGetByIdAsyncTable, GetByIdAsyncTable>();
            services.AddScoped<IAddAsyncTable, AddAsyncTable>();
            //services.AddScoped<IDishGetAllAsync, DishGetAllAsync>();
            //services.AddScoped<IDishGetByIdAsync, DishGetByIdAsync>();

            return services;
        }
    }
}
