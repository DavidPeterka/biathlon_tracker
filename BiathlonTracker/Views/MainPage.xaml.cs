using System.Text.RegularExpressions;

namespace BiathlonTracker.Views;

public partial class MainPage : ContentPage
{
    public MainPage()
	{
		InitializeComponent();
	}
    
    private void OnSecondsEntryUnfocused(object sender, EventArgs e)
    {
        var entry = sender as Entry;

        if (string.IsNullOrEmpty(entry?.Text)) return;

        string delim = System.Globalization.CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator;

        if (!Regex.IsMatch(entry.Text, $@"^[0-9]*[{delim}]?[0-9]*$"))
            entry.Text = "0";
    }

    private void OnMinutesEntryUnfocused(object sender, EventArgs e)
    {
        var entry = sender as Entry;

        if (string.IsNullOrEmpty(entry?.Text)) return;

        if (!Regex.IsMatch(entry.Text, @"^[0-9]*$"))
            entry.Text = "0";
    }
}