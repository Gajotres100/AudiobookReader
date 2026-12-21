namespace AudioBookReader.App.Controls;

/// <summary>How an icon is coloured: the text colour, the amber accent, or for sitting on an amber fill.</summary>
public enum IconTone
{
    Ink,
    Accent,
    OnAccent,
}

/// <summary>
/// Puts one of the app's own icons on a button or an image: <c>ui:Icon.Name="close"</c>.
///
/// The icons replaced emoji, which every phone draws in its own font, at its own size and in full
/// colour — a toolbar of them read as a collection of stickers rather than as controls. These are
/// one drawing each (see tools/icons/make_icons.py), rasterised at build time once per colour,
/// because a MAUI image cannot be recoloured afterwards; this picks the light or dark copy and
/// follows the theme when it changes. Bindable, so a play button can switch to pause.
/// </summary>
public static class Icon
{
    public static readonly BindableProperty NameProperty = BindableProperty.CreateAttached(
        "Name", typeof(string), typeof(Icon), null, propertyChanged: (b, _, _) => Apply(b));

    public static readonly BindableProperty ToneProperty = BindableProperty.CreateAttached(
        "Tone", typeof(IconTone), typeof(Icon), IconTone.Ink, propertyChanged: (b, _, _) => Apply(b));

    public static string? GetName(BindableObject view) => (string?)view.GetValue(NameProperty);

    public static void SetName(BindableObject view, string? value) => view.SetValue(NameProperty, value);

    public static IconTone GetTone(BindableObject view) => (IconTone)view.GetValue(ToneProperty);

    public static void SetTone(BindableObject view, IconTone value) => view.SetValue(ToneProperty, value);

    private static void Apply(BindableObject view)
    {
        var property = view switch
        {
            Button => Button.ImageSourceProperty,
            ImageButton => ImageButton.SourceProperty,
            Image => Image.SourceProperty,
            _ => null,
        };

        if (property is null) return;

        if (GetName(view) is not { Length: > 0 } name)
        {
            view.ClearValue(property);
            return;
        }

        var (light, dark) = GetTone(view) switch
        {
            IconTone.Accent => ("_amb", "_amb_dk"),
            IconTone.OnAccent => ("_acc", "_acc_dk"),
            _ => ("", "_dk"),
        };

        view.SetAppTheme<ImageSource>(
            property,
            ImageSource.FromFile($"ic_{name}{light}.png"),
            ImageSource.FromFile($"ic_{name}{dark}.png"));
    }
}
