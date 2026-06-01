using BiathlonTracker.Enums;
using BiathlonTracker.Models;
using System.Text.RegularExpressions;

namespace BiathlonTracker.Views;

public partial class TargetView : ContentView
{
	public static readonly BindableProperty ShotProperty = BindableProperty.Create("Shot", typeof(Shot), typeof(TargetView), null);

    public static readonly BindableProperty ShotTypeProperty = BindableProperty.Create("ShotType", typeof(ShootingType), typeof(TargetView), ShootingType.Prone);

    public Shot Shot
	{
		get => (Shot)GetValue(ShotProperty);
		set => SetValue(ShotProperty, value);
	}

    public ShootingType ShotType
    {
        get => (ShootingType)GetValue(ShotTypeProperty);
        set => SetValue(ShotTypeProperty, value);
    }

    public TargetView()
	{
		InitializeComponent();
	}

    // Implemented with the help of AI
    private void OnTargetTapped(object sender, TappedEventArgs e)
    {
        if (sender is VisualElement element && element.BindingContext is Models.Shot target)
        {
            var position = e.GetPosition(element);
            if (position.HasValue)
            {
                target.OffsetX = position.Value.X;
                target.OffsetY = position.Value.Y;
                target.IsShot = true;
                double distSq = System.Math.Pow(target.OffsetX - 100, 2) + System.Math.Pow(target.OffsetY - 100, 2);

                bool isProne = ShotType == ShootingType.Prone;

                if (isProne)
                {
                    target.IsHit = distSq <= 1600;
                }
                else
                {
                    target.IsHit = distSq <= 6400;
                }
            }
        }
    }

    private void OnSecondsEntryUnfocused(object sender, EventArgs e)
    {
        var entry = sender as Entry;

        if (string.IsNullOrEmpty(entry?.Text)) return;

        string delim = System.Globalization.CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator;

        if (!Regex.IsMatch(entry.Text, $@"^[0-9]*[{delim}]?[0-9]*$"))
            entry.Text = "0";
    }
}