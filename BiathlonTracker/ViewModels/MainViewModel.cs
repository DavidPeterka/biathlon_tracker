using BiathlonTracker.Enums;
using BiathlonTracker.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui.Controls.Platform.Compatibility;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace BiathlonTracker.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        [ObservableProperty]
        private Race _race = new();

        [ObservableProperty]
        private String _newName = "";

        [ObservableProperty]
        private bool _canChangeDiscipline = true;

        [ObservableProperty]
        private Athlete? _selectedAthlete;

        [ObservableProperty]
        private ApplicationTab _selectedTab = ApplicationTab.None;

        [ObservableProperty]
        private Shooting? _selectedShooting;

        [ObservableProperty]
        private string _shootingResult = "0/0";

        [ObservableProperty]
        private TimeSpan _totalTime = TimeSpan.Zero;

        JsonSerializerOptions options = new()
        {
            Converters = { new JsonStringEnumConverter() },
            PropertyNameCaseInsensitive = true
        };

        public List<Discipline> Disciplines { get; } = [.. Enum.GetValues<Discipline>()];

        [RelayCommand]
        public void AddAthlete()
        {
            CanChangeDiscipline = false;
            Race.Athletes.Add(new(NewName.Length != 0 ? NewName : $"New Athlete {Race.Athletes.Count + 1}", Race.Discipline));
            SelectedAthlete = Race.Athletes[^1];
            NewName = "";
            
        }

        [RelayCommand]
        private void NewRace()
        {
            Race = new();
            CanChangeDiscipline = true;
            SelectedAthlete = null;
            SelectedTab = ApplicationTab.None;
        }

        [RelayCommand]
        private async Task SaveRace()
        {

            using var stream = new MemoryStream();
            await JsonSerializer.SerializeAsync(stream, Race, options);
            await CommunityToolkit.Maui.Storage.FileSaver.Default.SaveAsync("race.json", stream);
        }

        [RelayCommand]
        private async Task LoadRace()
        {
            var result = await FilePicker.Default.PickAsync();

            if (result != null)
            {
                try
                {
                    using var stream = await result.OpenReadAsync();
                    var newRace = await JsonSerializer.DeserializeAsync<Race>(stream, options);
                    if (newRace != null)
                    {
                        Race = newRace;
                        SelectedTab = ApplicationTab.None;
                        SelectedAthlete = null;
                        CanChangeDiscipline = Race.Athletes.Count == 0;
                    }
                }
                catch (JsonException)
                {
                    await Shell.Current.DisplayAlertAsync("Loading failed", "The file could not be read", "OK");
                }
            }
        }
        [RelayCommand]
        private void SelectShooting()
        {
            SelectedTab = ApplicationTab.Shooting;
            SelectedShooting ??= SelectedAthlete!.Shootings[0];
        }

        [RelayCommand]
        private void SelectSkiing()
        {
            SelectedTab = ApplicationTab.Skiing;
        }

        [RelayCommand]
        private void SelectOverview()
        {
            CalculateOverview();
            SelectedTab = ApplicationTab.Overview;
        }

        private void CalculateOverview()
        {
            if (SelectedAthlete == null) return;

            int shotsFired = SelectedAthlete.Shootings.SelectMany(x => x.Shots).Count();
            int shotsHit = SelectedAthlete.Shootings.SelectMany(x => x.Shots).Count(x => x.IsHit);

            ShootingResult = $"{shotsHit}/{shotsFired}";

            int minutes = SelectedAthlete.Laps.Sum(x => x.Minutes) + (Race.Discipline == Discipline.Pursuit ? SelectedAthlete.PursuitDeficit.Minutes : 0);
            double seconds = SelectedAthlete.Laps.Sum(x => x.Seconds) 
                + SelectedAthlete.Shootings.Sum(x => x.RangeTime) 
                + (Race.Discipline == Discipline.Individual ? 60 * (shotsFired - shotsHit) : 0) 
                + (Race.Discipline == Discipline.Pursuit ? SelectedAthlete.PursuitDeficit.Seconds : 0);

            TotalTime = TimeSpan.FromSeconds(minutes * 60 + seconds);
        }
    }
}
