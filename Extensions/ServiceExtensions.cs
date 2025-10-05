namespace ECommerce.API.Extensions
{
    public static class ServiceExtensions
    {
        public static void AddAppServices(this IServiceCollection services)
        {
            services.AddScoped<ProductRepository>();
            services.AddScoped<IProductService, ProductService>();
        }

        public static void AddSwagger(this IServiceCollection services)
        {
            services.AddSwaggerGen();
        }
    }
}
