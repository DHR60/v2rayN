using Semi.Avalonia;

namespace v2rayN.Desktop.Common;

internal static class AppStyles
{
    public static void ApplyTheme(string? currentTheme)
    {
        var app = Application.Current;
        if (app is null)
        {
            return;
        }
        app.RequestedThemeVariant = currentTheme switch
        {
            nameof(ETheme.Dark) => ThemeVariant.Dark,
            nameof(ETheme.Light) => ThemeVariant.Light,
            nameof(ETheme.Aquatic) => SemiTheme.Aquatic,
            nameof(ETheme.Desert) => SemiTheme.Desert,
            nameof(ETheme.Dusk) => SemiTheme.Dusk,
            nameof(ETheme.NightSky) => SemiTheme.NightSky,
            _ => ThemeVariant.Default,
        };
    }

    public static void ApplyFontSize(double size)
    {
        if (size < Global.MinFontSize || Application.Current is null)
        {
            return;
        }
        try
        {
            ApplyFontScaleFromRegular(size);
        }
        catch (Exception ex)
        {
            Logging.SaveLog("ApplyFontScaleFromRegular", ex);
            return;
        }
        ApplyDataGridRowHeight(size);
    }

    public static void ApplyDataGridRowHeight(double size)
    {
        var rowHeight = 20 + (size / 2);
        if (Application.Current is not null)
        {
            Application.Current.Resources["DataGridRowHeight"] = rowHeight;
        }
    }

    public static void ApplyFontFamily(string? currentFontFamily)
    {
        if (currentFontFamily.IsNullOrEmpty() || Application.Current is null)
        {
            return;
        }

        try
        {
            Application.Current.Resources["DefaultFontFamily"] = new FontFamily(currentFontFamily);
        }
        catch (Exception ex)
        {
            Logging.SaveLog("ApplyFontFamily", ex);
        }
    }

    private static readonly Dictionary<List<string>, double> BaseFontSizes =
        new()
        {
            [["SemiFontSizeSmall", "LabelTagFontSize", "TextBlockCodeFontSize", "RadioButtonButtonSmallFontSize", "CommandBarButtonLabelFontSize", "ToggleSwitchDefaultFontSize"]] = 12.0,
            [["SemiFontSizeRegular", "DefaultFontSize", "MenuFlyoutFontSize", "RadioButtonFontSize", "TextBlockFontSize", "NotificationCardMessageFontSize", "ButtonDefaultFontSize", "ToggleSwitchLargeFontSize", "CheckBoxFontSize", "ToggleButtonDefaultFontSize", "HyperlinkButtonFontSize"]] = 14.0,
            [["SemiFontSizeHeader6", "DrawerPageTitleFontSize", "NotificationCardTitleFontSize"]] = 16.0,
            [["SemiFontSizeHeader5"]] = 18.0,
            [["SemiFontSizeHeader4", "NotificationCardIconWidth", "NotificationCardIconHeight"]] = 20.0,
            [["SemiFontSizeHeader3"]] = 24.0,
            [["SemiFontSizeHeader2"]] = 28.0,
            [["SemiFontSizeHeader1"]] = 32.0,
        };

    private static void ApplyFontScaleFromRegular(
        double targetRegularFontSize,
        double? maxScale = null,
        double roundToStep = 0.5)
    {
        if (double.IsNaN(targetRegularFontSize)
            || double.IsInfinity(targetRegularFontSize)
            || targetRegularFontSize <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(targetRegularFontSize));
        }

        var scale = targetRegularFontSize / 14.0;
        if (maxScale is { } cap and > 0)
        {
            scale = Math.Min(scale, cap);
        }

        var resources = Application.Current?.Resources
            ?? throw new InvalidOperationException("Application.Current is null.");

        foreach (var (key, baseSize) in BaseFontSizes)
        {
            var value = key.Contains("SemiFontSizeRegular")
                ? targetRegularFontSize
                : baseSize * scale;

            if (roundToStep > 0)
            {
                value = Math.Round(value / roundToStep, MidpointRounding.AwayFromZero) * roundToStep;
            }

            foreach (var k in key)
            {
                resources[k] = value;
            }
        }
    }
}
