using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Shared
{
    public interface IServiceBusPublisher
    {
        Task PublishMessageAsync<T>(T message, string queueName, CancellationToken cancellationToken = default);
    }
}
