using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace App.Dogs.DTO
{
    [Serializable]
    public class DogBreedsResponse
    {
        [JsonProperty("data")]
        public List<DogBreedData> Data { get; set; }
    }
}