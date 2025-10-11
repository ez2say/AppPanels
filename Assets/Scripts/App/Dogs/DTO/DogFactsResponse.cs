using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace App.Dogs.DTO
{
    [Serializable]
    public class DogBreedFactsResponse
    {
        [JsonProperty("data")]
        public List<DogFactData> Data { get; set; }
    }
}