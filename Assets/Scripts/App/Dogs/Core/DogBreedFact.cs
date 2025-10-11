using System;

namespace App.Dogs.Core
{
    [Serializable]
    public class DogBreedFact
    {
        public string BreedName;
        public string Description;

        public DogBreedFact(string breedName, string description)
        {
            BreedName = breedName;
            Description = description;
        }
    }
}