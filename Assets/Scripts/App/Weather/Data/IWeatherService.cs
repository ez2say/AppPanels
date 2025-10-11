using System.Threading;
using System.Threading.Tasks;
using App.Weather.Data;

namespace App.Contracts
{
    public interface IWeatherService
    {
        Task<WeatherPeriod> GetWeatherAsync(CancellationToken cancellationToken = default);
    }
}
