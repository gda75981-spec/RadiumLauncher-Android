using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.Interactivity;

namespace RadiumLauncher.Android;

public partial class MainView : UserControl
{
    public MainView()
    {
        AvaloniaXamlLoader.Load(this);
    }

    private void Play_Click(object? sender, RoutedEventArgs e)
    {
        var context = Android.App.Application.Context;
        var intent = new Android.Content.Intent(context, typeof(GameActivity));
        intent.AddFlags(Android.Content.ActivityFlags.NewTask);
        context.StartActivity(intent);
    }
}
