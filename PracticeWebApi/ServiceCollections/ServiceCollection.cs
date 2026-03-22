namespace PracticeWebApi.ServiceCollections
{
    public static class ServiceCollection
    {
        public static IServiceCollection AddConfigurationMongo(this IServiceCollection services, IConfigurationManager configuration)
        {
            var getConnectionString = configuration.GetSection();

            return services;
        }
    }
}
