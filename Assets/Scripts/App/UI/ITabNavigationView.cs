using System;

namespace App.Contracts
{
    public interface ITabNavigationView
    {
        event Action<int> OnTabSelected;
    }
}