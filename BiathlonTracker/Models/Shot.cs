using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace BiathlonTracker.Models
{
    public partial class Shot : ObservableObject
    {
        [ObservableProperty]
        private bool _isHit = false;

        [ObservableProperty]
        private bool _isShot = false;

        [ObservableProperty]
        private double _offsetX = 0;

        [ObservableProperty]
        private double _offsetY = 0;

        [ObservableProperty]
        private double _shotTime = 0;
    }
}
