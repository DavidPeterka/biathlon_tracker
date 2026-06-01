using BiathlonTracker.Enums;
using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace BiathlonTracker.Models
{
    public partial class Race : ObservableObject
    {
        [ObservableProperty]
        public string _name;

        [ObservableProperty]
        public Discipline _discipline;

        public ObservableCollection<Athlete> Athletes { get; set; } = [];
    }
}
