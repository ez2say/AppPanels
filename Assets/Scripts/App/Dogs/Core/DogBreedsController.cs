using System;
using System.Threading;
using App.Contracts;
using Zenject;

namespace App.Dogs.Core
{
    public class DogBreedsController : ITabController,IDogBreedsController
    {
        private readonly IDogBreedsModel _breedsModel;
        private readonly IDogFactModel _factModel;
        private readonly IDogApiService _dogApiService;
        private readonly IDogBreedsView _dogBreedsView;

        private CancellationTokenSource _breedsRequestCts;
        private CancellationTokenSource _factsRequestCts;
        private bool _isActiveTab;

        [Inject]
        public DogBreedsController(
            IDogBreedsModel breedsModel,
            IDogFactModel factModel,
            IDogApiService dogApiService,
            IDogBreedsView dogBreedsView)
        {
            _breedsModel = breedsModel;
            _factModel = factModel;
            _dogApiService = dogApiService;
            _dogBreedsView = dogBreedsView;

            _breedsModel.OnBreedsChanged += OnBreedsChanged;
            _breedsModel.OnLoadingStateChanged += OnBreedsLoadingChanged;
            _factModel.OnLoadingStateChanged += OnFactLoadingChanged;
            _dogBreedsView.OnBreedClicked += OnBreedClicked;
        }

        public void SetActive(bool active)
        {
            _isActiveTab = active;

            if (active)
            {
                _dogBreedsView.Show();
                LoadBreeds();
            }
            else
            {
                _dogBreedsView.Hide();
                CancelAllRequests();
                _factModel.Clear();
            }
        }

        private async void LoadBreeds()
        {
            CancelAllRequests();
            _breedsRequestCts = new CancellationTokenSource();

            try
            {
                _breedsModel.SetLoading(true);
                var breeds = await _dogApiService.GetBreedsAsync(_breedsRequestCts.Token);
                _breedsModel.SetBreeds(breeds);
            }
            catch (OperationCanceledException)
            {
                throw new Exception("DogBreedsController: Breeds request cancelled");
            }
            catch (Exception ex)
            {
                throw new Exception($"DogBreedsController: Failed to load breeds - {ex.Message}");
            }
            finally
            {
                _breedsModel.SetLoading(false);
            }
        }

        public async void OnBreedClicked(string breedId, string breedName)
        {
            CancelFactsRequest();
            _factsRequestCts = new CancellationTokenSource();

            try
            {
                _factModel.SetLoading(true);
                var fact = await _dogApiService.GetBreedFactsAsync(breedId, _factsRequestCts.Token);
                _factModel.SetFact(fact);
                _dogBreedsView.ShowBreedDetailsPopup(breedName, fact.Description);
            }
            catch (OperationCanceledException)
            {
                throw new Exception("DogBreedsController: Facts request cancelled");
            }
            catch (Exception ex)
            {
                throw new Exception($" DogBreedsController: Failed to load facts - {ex.Message}");
            }
            finally
            {
                _factModel.SetLoading(false);
            }
        }
        private void OnBreedsChanged()
        {
            _dogBreedsView.UpdateBreedsList(_breedsModel.Breeds);
        }

        private void OnBreedsLoadingChanged()
        {
            _dogBreedsView.ShowLoading(_breedsModel.IsLoading);
        }

        private void OnFactLoadingChanged()
        {
            _dogBreedsView.ShowPopupLoading(_factModel.IsLoading);
        }


        private void CancelAllRequests()
        {
            CancelBreedsRequest();
            CancelFactsRequest();
        }

        private void CancelBreedsRequest()
        {
            _breedsRequestCts?.Cancel();
            _breedsRequestCts?.Dispose();
            _breedsRequestCts = null;
        }

        private void CancelFactsRequest()
        {
            _factsRequestCts?.Cancel();
            _factsRequestCts?.Dispose();
            _factsRequestCts = null;
        }
    }
}