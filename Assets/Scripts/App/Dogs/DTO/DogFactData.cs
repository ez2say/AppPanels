using System;
using Newtonsoft.Json;

namespace App.Dogs.DTO
{
    [Serializable]
    public class DogFactData
    {
        [JsonProperty("attributes")]
        public DogFactAttributes Attributes { get; set; }
    }
}