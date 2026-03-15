using quiz.ViewModel.BaseClass;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using World_Game.Helpers;
using World_Game.Model;
using World_Game.Services;
using World_Game.ViewModels.utils;
using World_Game.Views;

namespace World_Game.ViewModels
{
    public class GameViewModel:  ViewModelBase
    {
        private readonly NavigationService _navigation;
        public ICommand CheckCountryCommand { get; }

        public TimerViewModel Timer { get; } = new TimerViewModel();


        private string _countryInputText;
        public string CountryInputText
        {
            get => _countryInputText;
            set
            {
                _countryInputText = value;
                onPropertyChanged(nameof(CountryInputText)); 
            }
        }

        public GameModel Game { get; } = new GameModel();

        public GameViewModel(NavigationService navigation)
        {
            CheckCountryCommand = new RelayCommand(CheckCountry);
            _navigation = navigation;
            Timer.Start(); 
          
        }

        private void CheckCountry(object parameter)
        {
            string country = parameter?.ToString() ?? "";
            if (Game.SelectedCountry.Name == country)
            {
                Timer.Stop();
                _navigation.NavigateTo(new GameSummaryView(_navigation, Game.Round, Timer.ElapsedTime, Game.SelectedCountry)); // Przekazywane parametry do Summary
            }
            Game.EnterNewAttempt(country);
            
            CountryInputText = ""; // <== Czyści ComboBox
        }
    }
}

// TODO: Dodawanie zdjęć
