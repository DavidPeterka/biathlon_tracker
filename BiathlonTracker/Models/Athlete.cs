using BiathlonTracker.Enums;
using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Text.Json.Serialization;

namespace BiathlonTracker.Models
{
    public partial class Athlete : ObservableObject
    {
        [ObservableProperty]
        private string _name = "";

        public ObservableCollection<Shooting> Shootings { get; set; } = [];
        public ObservableCollection<Lap> Laps { get; set; } = [];

        [ObservableProperty]
        private Lap _pursuitDeficit;

        [JsonConstructor]
        public Athlete() { }

        public Athlete(String name, Discipline dis)
        {
            _name = name;
            int laps = 5;
            PursuitDeficit = new(0);

            switch (dis)
            {
                case Discipline.Sprint:
                    Shootings.Add(new(1, ShootingType.Prone));
                    Shootings.Add(new(2, ShootingType.Standing));
                    laps = 3;
                    break;
                case Discipline.Individual:
                    Shootings.Add(new(1, ShootingType.Prone));
                    Shootings.Add(new(2, ShootingType.Standing));
                    Shootings.Add(new(3, ShootingType.Prone));
                    Shootings.Add(new(4, ShootingType.Standing));
                    break;
                case Discipline.MassStart or Discipline.Pursuit:
                    Shootings.Add(new(1, ShootingType.Prone));
                    Shootings.Add(new(2, ShootingType.Prone));
                    Shootings.Add(new(3, ShootingType.Standing));
                    Shootings.Add(new(4, ShootingType.Standing));
                    break;
            }          

            for (int i = 0; i < laps; i++)
                Laps.Add(new(i + 1));
        }

    }
}
