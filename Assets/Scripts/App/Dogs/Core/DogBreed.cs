using System;

namespace App.Dogs.Core
{
    [Serializable]
    public class DogBreed
    {
        public string Id;
        public string Name;

        public DogBreed(string id, string name)
        {
            Id = id;
            Name = name;
        }
    }
}