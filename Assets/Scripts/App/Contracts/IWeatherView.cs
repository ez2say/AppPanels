namespace App.Contracts
{
    public interface IWeatherView
    {
        void UpdateWeatherDisplay(string weatherText, string weatherType);
        void Show();
        void Hide();
    }
}

