using BasAutomation.Core;
using System.IO;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace MyAddin.UI.Helpers;

public static class Helpers
{
    public static ImageSource GetPlaceholderImage()
    {
        string directory = Utilities.GetDllFolder();
        string imagePath = Path.Combine(directory, "Assets", "placeholder.png");

        if (File.Exists(imagePath))
        {
            return new BitmapImage(new Uri(imagePath, UriKind.Absolute));
        }

        return null;
    }
}