using System;
using Newtonsoft.Json;

namespace App.Dogs.DTO
{

    [Serializable]
    public class DogFactAttributes
    {
        [JsonProperty("body")]
        public string Body { get; set; }
    }
}