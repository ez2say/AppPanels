using System.Threading;
using System.Threading.Tasks;

namespace App.Contracts
{
    public interface IRequest<T>
    {
        Task<T> ExecuteAsync(CancellationToken cancellationToken = default);
    }
}