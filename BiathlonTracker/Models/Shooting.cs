using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Text;
using System.Collections.ObjectModel;

using BiathlonTracker.Enums;
using System.Text.Json.Serialization;

namespace BiathlonTracker.Models
{
    public partial class Shooting : ObservableObject
    {
        [ObservableProperty]
        private int _id;

        [ObservableProperty]
        private ShootingType _type = ShootingType.Prone;

        [ObservableProperty]
        private double _rangeTime = 0;

        [ObservableProperty]
        public string _display = "";
        public ObservableCollection<Shot> Shots { get; set; } = [new(), new(), new(), new(), new()];

        [JsonConstructor]
        public Shooting() { }

        public Shooting(int id, ShootingType type)
        {
            _id = id;
            _type = type;
            Display = $"Shooting {Id} ({Type.ToString()})";
        }

    }
}
