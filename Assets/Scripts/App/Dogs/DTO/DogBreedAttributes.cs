using System;
using Newtonsoft.Json;

namespace App.Dogs.DTO
{
    [Serializable]
    public class DogBreedAttributes
    {
        [JsonProperty("name")]
        public string Name { get; set; }
    }
}