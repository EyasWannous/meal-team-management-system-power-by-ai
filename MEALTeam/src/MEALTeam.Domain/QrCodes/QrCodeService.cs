using QRCoder;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Drawing.Processing;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;
using SixLabors.Fonts;
using System;
using System.IO;
using System.Threading.Tasks;
using Volo.Abp.Domain.Services;

namespace MEALTeam.QrCodes;

public class QrCodeService : DomainService, IQrCodeService
{
    public async Task<byte[]> GeneratePngAsync(string data, int pixelsPerModule = 20, string? label = null)
    {
        if (string.IsNullOrWhiteSpace(data))
            throw new ArgumentException("Data must not be empty", nameof(data));

        // Generate QR as PNG bytes (sync; fast CPU work)
        using var generator = new QRCodeGenerator();
        var qrData = generator.CreateQrCode(data, QRCodeGenerator.ECCLevel.M);
        var pngQrCode = new PngByteQRCode(qrData);
        var qrBytes = pngQrCode.GetGraphic(pixelsPerModule);

        if (string.IsNullOrEmpty(label))
            return qrBytes;

        // Load QR image into ImageSharp
        using var qrImage = Image.Load<Rgba32>(qrBytes);

        // Prepare font and text options
        var font = SystemFonts.CreateFont("Arial", 12); // you can pick any installed font
        var rto = new RichTextOptions(font)
        {
            // We'll manually position the text; keep default alignment
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Top
        };

        // Measure label size (RichTextOptions derives from TextOptions, so it's valid here)
        var labelSize = TextMeasurer.MeasureSize(label, rto); // returns FontRectangle (Width/Height) :contentReference[oaicite:2]{index=2}

        const int paddingY = 8;
        const int paddingX = 8;
        
        int labelHeight = (int)Math.Ceiling(labelSize.Height + paddingY * 2);

        // Create output image: QR on top + label area below
        using var output = new Image<Rgba32>(qrImage.Width, qrImage.Height + labelHeight);

        output.Mutate(ctx =>
        {
            ctx.Fill(Color.White);
            ctx.DrawImage(qrImage, new Point(0, 0), 1f);

            // Compute top-left to center text horizontally
            float x = (qrImage.Width - (float)labelSize.Width) / 2f;
            float y = qrImage.Height + paddingY;

            // Set draw origin
            rto.Origin = new PointF(x, y);

            // Draw label
            ctx.DrawText(rto, label, Color.Black); // expects RichTextOptions overload :contentReference[oaicite:3]{index=3}
        });

        using var ms = new MemoryStream();
        await output.SaveAsPngAsync(ms); // true async I/O
        return ms.ToArray();
    }
}
