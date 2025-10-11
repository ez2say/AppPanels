using System.Collections.Generic;
using System.Threading.Tasks;
using System.Threading;
using App.Dogs.Core;

namespace App.Contracts
{
    public interface IDogApiService
    {
        Task<List<DogBreed>> GetBreedsAsync(CancellationToken cancellationToken = default);
        Task<DogBreedFact> GetBreedFactsAsync(string breedId, CancellationToken cancellationToken = default);
    }
}