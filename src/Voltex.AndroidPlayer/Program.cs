using Android.App;
using Android.Content.PM;
using Avalonia;
using Avalonia.Android;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Themes.Fluent;

namespace Voltex.AndroidPlayer;

[Activity(Label = "Voltex Player", Theme = "@style/MyTheme.NoActionBar", MainLauncher = true, ConfigurationChanges = ConfigChanges.Orientation | ConfigChanges.ScreenSize | ConfigChanges.UiMode, Exported = true)]
public sealed class MainActivity : AvaloniaMainActivity<VoltexAndroidApp> { }

public sealed class VoltexAndroidApp : Avalonia.Application
{
    public override void Initialize() => Styles.Add(new FluentTheme());
    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is Avalonia.Controls.ApplicationLifetimes.ISingleViewApplicationLifetime single)
            single.MainView = new Border
            {
                Background = new SolidColorBrush(Color.Parse("#0B1018")),
                Child = new StackPanel
                {
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center,
                    Spacing = 12,
                    Children =
                    {
                        new TextBlock { Text = "VOLTEX", FontSize = 36, FontWeight = FontWeight.Bold, Foreground = new SolidColorBrush(Color.Parse("#EAFBFF")), HorizontalAlignment = HorizontalAlignment.Center },
                        new TextBlock { Text = "Android Player · 1.0 Zero", Foreground = Brushes.LightGray, HorizontalAlignment = HorizontalAlignment.Center }
                    }
                }
            };
        base.OnFrameworkInitializationCompleted();
    }
}
