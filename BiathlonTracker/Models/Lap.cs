using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace BiathlonTracker.Models
{
    public partial class Lap : ObservableObject
    {
        [ObservableProperty]
        private int _lapNr = 0;

        [ObservableProperty]
        private int _minutes = 0;

        [ObservableProperty]
        private double _seconds = 0;

        [JsonConstructor]
        public Lap() { }
        public Lap(int nr)
        {
            LapNr = nr;
        }
    }
}
