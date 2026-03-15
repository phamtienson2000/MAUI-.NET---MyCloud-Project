using System.Collections.ObjectModel;

namespace MauiApp1;

/// <summary>
/// A page that displays a gallery of images using a bound <see cref="GalleryViewModel"/>.
/// </summary>
public partial class GalleryPage : ContentPage
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GalleryPage"/> class with the specified image collection.
    /// </summary>
    /// <param name="images">The collection of <see cref="ImageSource"/> objects to display in the gallery view.</param>
    public GalleryPage(ObservableCollection<ImageSource> images)
    {
        InitializeComponent();
        BindingContext = new GalleryViewModel { CapturedImages = images };
    }
}

