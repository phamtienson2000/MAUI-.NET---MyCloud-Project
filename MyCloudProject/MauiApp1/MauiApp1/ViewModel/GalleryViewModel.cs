using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

/// <summary>
/// Gets or sets the collection of image sources captured during runtime.
/// This collection can be data-bound to CarouselView in the UI.
/// </summary>
public class GalleryViewModel
{
    public ObservableCollection<ImageSource> CapturedImages { get; set; }
}

