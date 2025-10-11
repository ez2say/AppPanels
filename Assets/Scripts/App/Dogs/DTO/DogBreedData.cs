using System;
using Newtonsoft.Json;

namespace App.Dogs.DTO
{
    [Serializable]
    public class DogBreedData
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("attributes")]
        public DogBreedAttributes Attributes { get; set; }
    }
}