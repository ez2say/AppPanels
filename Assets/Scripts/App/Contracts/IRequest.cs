using System.Threading;
using System.Threading.Tasks;

namespace App.RQ
{
    public interface IRequest<T>
    {
        Task<T> ExecuteAsync(CancellationToken cancellationToken = default);
    }
}