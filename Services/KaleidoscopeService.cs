using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;
using SixLabors.ImageSharp.Formats.Png;

namespace KaleidoscopeGenerator.Services;

public class KaleidoscopeService
{
    public byte[] GenerateKaleidoscopeEffect(Stream inputStream, int segments = 12)
    {
        const int outputSize = 900;
        segments = Math.Clamp(segments, 6, 24);
        const double zoom = 1.15;

        using Image<Rgba32> source = Image.Load<Rgba32>(inputStream);

        source.Mutate(x => x.AutoOrient());

        // Crop the uploaded image to a centered square first.
        int squareSize = Math.Min(source.Width, source.Height);
        int cropX = (source.Width - squareSize) / 2;
        int cropY = (source.Height - squareSize) / 2;

        source.Mutate(x => x
            .Crop(new Rectangle(cropX, cropY, squareSize, squareSize))
            .Resize(outputSize, outputSize));

        using Image<Rgba32> output = new Image<Rgba32>(outputSize, outputSize);

        double center = outputSize / 2.0;
        double sliceAngle = 2.0 * Math.PI / segments;

        for (int y = 0; y < outputSize; y++)
        {
            for (int x = 0; x < outputSize; x++)
            {
                double dx = x - center;
                double dy = y - center;

                double radius = Math.Sqrt(dx * dx + dy * dy);
                double angle = Math.Atan2(dy, dx);

                if (angle < 0)
                {
                    angle += 2.0 * Math.PI;
                }

                // Find which kaleidoscope slice this pixel is in.
                int sliceIndex = (int)(angle / sliceAngle);

                // Angle inside the current slice.
                double angleInSlice = angle % sliceAngle;

                // Mirror every other slice.
                if (sliceIndex % 2 == 1)
                {
                    angleInSlice = sliceAngle - angleInSlice;
                }

                // Compress angle into a wedge to create repeated symmetry.
                double mappedAngle = angleInSlice - (sliceAngle / 2.0);

                // Map polar coordinate back into source image.
                double sampleX = center + Math.Cos(mappedAngle) * radius / zoom;
                double sampleY = center + Math.Sin(mappedAngle) * radius / zoom;

                int srcX = Clamp((int)Math.Round(sampleX), 0, source.Width - 1);
                int srcY = Clamp((int)Math.Round(sampleY), 0, source.Height - 1);

                output[x, y] = source[srcX, srcY];
            }
        }

        using MemoryStream ms = new MemoryStream();
        output.Save(ms, new PngEncoder());
        return ms.ToArray();
    }

    private static int Clamp(int value, int min, int max)
    {
        if (value < min) return min;
        if (value > max) return max;
        return value;
    }
}