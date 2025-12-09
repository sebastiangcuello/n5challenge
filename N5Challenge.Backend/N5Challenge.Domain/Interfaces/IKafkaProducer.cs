using System;
using System.Threading;
using System.Threading.Tasks;

namespace N5Challenge.Domain.Interfaces
{
    public interface IKafkaProducer
    {
        Task ProduceAsync(string topic, string key, object value, CancellationToken cancellationToken = default);
    }
}
