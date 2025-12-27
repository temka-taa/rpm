using rpm.models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;

namespace rpm
{
    class MainViewModel
    {
        public ObservableCollection<Ad> Ads { get; set; } = new();


        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        private Ad _selectedAd;
        public Ad SelectedAd
        {
            get => _selectedAd;
            set
            {
                _selectedAd = value;
                OnPropertyChanged();

                // ← ВОТ ТУТ ЗАПОЛНЯЕМ currAd!
                if (value != null)
                {
                    currAd.Id = value.Id;
                    currAd.IdUs = value.IdUs;
                    currAd.CVives = value.CVives;
                    currAd.Photo = value.Photo;
                }
                _selectedAd = value;
                OnPropertyChanged();
            }
        }

        public MainViewModel()
        {
            using var db = new RpmContext();
            var list = db.Ads.ToList();

            foreach (var ad in list)
            {
                Ads.Add(ad);
            }

        }
        public void LoadAds()
        {
            Ads.Clear();
            using var db = new RpmContext();
            foreach (var ad in db.Ads.ToList())
            {
                Ads.Add(ad);
                
            }
        }
        
    }

}
