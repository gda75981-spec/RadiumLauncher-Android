using Avalonia.Android;

namespace RadiumLauncher.Android;

[Activity(
    Label = "Radium Launcher",
    Theme = "@style/MyTheme.NoActionBar",
    MainLauncher = true,
    ConfigurationChanges = Android.Content.PM.ConfigChanges.Orientation |
                           Android.Content.PM.ConfigChanges.ScreenSize |
                           Android.Content.PM.ConfigChanges.UiMode)]
public class MainActivity : AvaloniaMainActivity
{
}
