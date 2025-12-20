namespace Anbth.Helpers;

/// <summary>
/// Utilities for Bootstrap tag helpers.
/// </summary>
public static class BootstrapHelper
{
    /// <summary>
    /// Generates a unique ID for Bootstrap components.
    /// </summary>
    /// <returns>A unique ID in the format "anbth-{guid}".</returns>
    public static string GenerateId()
    {
        return $"anbth-{Guid.NewGuid():N}";
    }

    /// <summary>
    /// Converts a BootstrapVariant enum to its CSS class name.
    /// </summary>
    /// <param name="variant">The variant.</param>
    /// <param name="prefix">The prefix (e.g., "btn", "alert", "badge").</param>
    /// <returns>The CSS class name.</returns>
    public static string? VariantToClass(Enums.BootstrapVariant variant, string prefix)
    {
        return variant switch
        {
            Enums.BootstrapVariant.None => null,
            Enums.BootstrapVariant.Primary => $"{prefix}-primary",
            Enums.BootstrapVariant.Secondary => $"{prefix}-secondary",
            Enums.BootstrapVariant.Success => $"{prefix}-success",
            Enums.BootstrapVariant.Danger => $"{prefix}-danger",
            Enums.BootstrapVariant.Warning => $"{prefix}-warning",
            Enums.BootstrapVariant.Info => $"{prefix}-info",
            Enums.BootstrapVariant.Light => $"{prefix}-light",
            Enums.BootstrapVariant.Dark => $"{prefix}-dark",
            Enums.BootstrapVariant.Link => $"{prefix}-link",
            Enums.BootstrapVariant.Body => $"{prefix}-body",
            Enums.BootstrapVariant.Muted => $"{prefix}-muted",
            Enums.BootstrapVariant.White => $"{prefix}-white",
            Enums.BootstrapVariant.Black50 => $"{prefix}-black-50",
            _ => null,
        };
    }

    /// <summary>
    /// Converts a BootstrapSize enum to its CSS class suffix.
    /// </summary>
    /// <param name="size">The size.</param>
    /// <returns>The CSS class suffix (e.g., "sm", "lg").</returns>
    public static string? SizeToClass(Enums.BootstrapSize size)
    {
        return size switch
        {
            Enums.BootstrapSize.Default => null,
            Enums.BootstrapSize.Small => "sm",
            Enums.BootstrapSize.Large => "lg",
            Enums.BootstrapSize.ExtraSmall => "xs",
            _ => null,
        };
    }

    /// <summary>
    /// Converts a Placement enum to its data attribute value.
    /// </summary>
    /// <param name="placement">The placement.</param>
    /// <returns>The placement value for data-bs-placement.</returns>
    public static string PlacementToValue(Enums.Placement placement)
    {
        return placement switch
        {
            Enums.Placement.Auto => "auto",
            Enums.Placement.Top => "top",
            Enums.Placement.Bottom => "bottom",
            Enums.Placement.Left => "left",
            Enums.Placement.Right => "right",
            Enums.Placement.TopStart => "top-start",
            Enums.Placement.TopEnd => "top-end",
            Enums.Placement.BottomStart => "bottom-start",
            Enums.Placement.BottomEnd => "bottom-end",
            Enums.Placement.LeftStart => "left-start",
            Enums.Placement.LeftEnd => "left-end",
            Enums.Placement.RightStart => "right-start",
            Enums.Placement.RightEnd => "right-end",
            _ => "auto",
        };
    }

    /// <summary>
    /// Converts a BootstrapTheme enum to its data attribute value.
    /// </summary>
    /// <param name="theme">The theme.</param>
    /// <returns>The theme value for data-bs-theme.</returns>
    public static string ThemeToValue(Enums.BootstrapTheme theme)
    {
        return theme switch
        {
            Enums.BootstrapTheme.Auto => "auto",
            Enums.BootstrapTheme.Light => "light",
            Enums.BootstrapTheme.Dark => "dark",
            _ => "auto",
        };
    }
}
