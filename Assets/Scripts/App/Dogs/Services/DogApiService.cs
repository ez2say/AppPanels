using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using App.Contracts;
using App.Dogs.Core;
using App.Dogs.DTO;
using App.RQ;
using Newtonsoft.Json;
using UnityEngine.Networking;
using System;

namespace App.Dogs.Services
{
    public class DogApiService:IDogApiService
    {
        private readonly RequestQueue _requestQueue;
        private const string BREEDS_API_URL = "https://dogapi.dog/api/v2/breeds";
        private const string FACTS_API_URL = "https://dogapi.dog/api/v2/facts";

        public DogApiService(RequestQueue requestQueue)
        {
            _requestQueue = requestQueue;
        }

        public async Task<List<DogBreed>> GetBreedsAsync(CancellationToken cancellationToken = default)
        {
            var request = new BreedsRequest();
            return await _requestQueue.EnqueueRequestAsync(request, cancellationToken);
        }

        public async Task<DogBreedFact> GetBreedFactsAsync(string breedId, CancellationToken cancellationToken = default)
        {
            var request = new BreedFactsRequest(breedId);
            return await _requestQueue.EnqueueRequestAsync(request, cancellationToken);
        }

        private class BreedsRequest : IRequest<List<DogBreed>>
        {
            public async Task<List<DogBreed>> ExecuteAsync(CancellationToken cancellationToken = default)
            {
                using var webRequest = UnityWebRequest.Get(BREEDS_API_URL);
                var operation = webRequest.SendWebRequest();

                while (!operation.isDone && !cancellationToken.IsCancellationRequested)
                {
                    await Task.Yield();
                }

                if (cancellationToken.IsCancellationRequested)
                {
                    webRequest.Abort();
                    throw new OperationCanceledException(cancellationToken);
                }

                if (webRequest.result != UnityWebRequest.Result.Success)
                {
                    throw new Exception($"Breeds request failed: {webRequest.error}");
                }

                var jsonResponse = webRequest.downloadHandler.text;
                var breedsResponse = JsonConvert.DeserializeObject<DogBreedsResponse>(jsonResponse);

                var breeds = new List<DogBreed>();
                foreach (var breedData in breedsResponse.Data)
                {
                    breeds.Add(new DogBreed(breedData.Id, breedData.Attributes.Name));
                }

                return breeds;
            }
        }

        private class BreedFactsRequest : IRequest<DogBreedFact>
        {
            private readonly string _breedId;

            public BreedFactsRequest(string breedId)
            {
                _breedId = breedId;
            }

            public async Task<DogBreedFact> ExecuteAsync(CancellationToken cancellationToken = default)
            {
                string url = $"{FACTS_API_URL}?breed_id={_breedId}";

                using var webRequest = UnityWebRequest.Get(url);
                var operation = webRequest.SendWebRequest();

                while (!operation.isDone && !cancellationToken.IsCancellationRequested)
                {
                    await Task.Yield();
                }

                if (cancellationToken.IsCancellationRequested)
                {
                    webRequest.Abort();
                    throw new OperationCanceledException(cancellationToken);
                }

                if (webRequest.result != UnityWebRequest.Result.Success)
                {
                    throw new  Exception($"Breed facts request failed: {webRequest.error}");
                }

                var jsonResponse = webRequest.downloadHandler.text;

                var factsResponse = JsonConvert.DeserializeObject<DogBreedFactsResponse>(jsonResponse);

                if (factsResponse.Data.Count == 0)
                {
                    throw new Exception("No facts found for this breed");
                }

                var fact = factsResponse.Data[0];

                return new DogBreedFact(_breedId, fact.Attributes.Body);
            }
        }
    }
    
}