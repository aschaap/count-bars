using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.Versioning;

// Make Windows-only support explicit for System.Drawing
[assembly: SupportedOSPlatform("windows")]

if (args.Length != 1)
{
    Console.WriteLine($"Usage: {AppDomain.CurrentDomain.FriendlyName} <filename.jpg>");
    return;
}

string filename = args[0];

if (!File.Exists(filename))
{
    Console.WriteLine($"File {filename} does not exist or is inaccessible.");
    return;
}

try
{
    var img = new Bitmap(filename);

    // images used will always be in jpeg format, but application must not crash
    if (img.RawFormat.Guid != ImageFormat.Jpeg.Guid)
    {
        Console.WriteLine($"File {filename} is not a JPEG file");
        return;
    }

    // top half and bottom half having the same lines implies we inspect the vertical middle
    var middleHeight = img.Height / 2;
    var barCount = 0;
    var inBar = false;

    for (int x = 0; x < img.Width; x++)
    {
        var pixelColor = img.GetPixel(x, middleHeight);

        // depending on the degree of artifacting, this threshold could be refined
        if (pixelColor.R < 128)
        {
            if (!inBar)
            {
                barCount++;
                inBar = true;
            }
        }
        else
        {
            inBar = false;
        }
    }

    Console.WriteLine($"{barCount}");
}
catch (ArgumentOutOfRangeException)
{
    // should never nappen assuming x < img.Width and middleHeight < img.Height, but just in case
    Console.WriteLine($"Pixel coordinates are outside the image dimensions for file {filename}");
    return;
}
catch (Exception ex) when (ex is ArgumentException || ex is OutOfMemoryException)
{
    Console.WriteLine($"File {filename} is not a valid image file");
    return;
}
catch (Exception ex)
{
    Console.WriteLine($"Error loading or processing image: {ex.Message}");
    return;
}