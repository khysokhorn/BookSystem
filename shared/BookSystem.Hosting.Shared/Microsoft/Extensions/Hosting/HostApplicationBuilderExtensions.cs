using Microsoft.Extensions.Configuration;

namespace Microsoft.Extensions.Hosting;

public static class HostApplicationBuilderExtensions
{
    public static IHostApplicationBuilder AddSharedEndpoints(this IHostApplicationBuilder builder)
    {
        builder.AddRabbitMQClient(
            connectionName: BookSystemNames.RabbitMq,
            action =>
                action.ConnectionString = builder.Configuration.GetConnectionString(
                    BookSystemNames.RabbitMq
                )
        );
        builder.AddRedisDistributedCache(connectionName: BookSystemNames.Redis);
        builder.AddSeqEndpoint(connectionName: BookSystemNames.Seq);

        return builder;
    }
}
