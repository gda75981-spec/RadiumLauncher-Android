using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace RadiumLauncher.Android;

public partial class MainView : UserControl
{
    public MainView()
    {
        AvaloniaXamlLoader.Load(this);
    }
}
