namespace App.Contracts
{
    public interface IDogBreedsController
    {
        void SetActive(bool active);
        void OnBreedClicked(string breedId, string breedName);
    }
}
