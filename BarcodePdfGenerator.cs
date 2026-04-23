using iText.IO.Image;
// iText7
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using ZXing;
using ZXing.Common;
using ZXing.Rendering;
using ZXing.Windows.Compatibility;
// Alias to fix conflict
using PdfImage = iText.Layout.Element.Image;

namespace BarcodeGeneratorApp
{
       

    public class BarcodePdfGenerator
    {
        public void GenerateBarcodesPdf(string filePath)
        {
            // Create PDF (A4)
            PdfWriter writer = new PdfWriter(filePath);
            PdfDocument pdf = new PdfDocument(writer);
            Document document = new Document(pdf, iText.Kernel.Geom.PageSize.A4);

            int columns = 4;
            Table table = new Table(columns);
            table.SetWidth(UnitValue.CreatePercentValue(100));

            for (int i = 3498; i <= 5000; i++)
            {
                using (Bitmap barcodeBitmap = GenerateBarcode(i.ToString()))
                using (MemoryStream ms = new MemoryStream())
                {
                    barcodeBitmap.Save(ms, ImageFormat.Png);

                    ImageData imageData = ImageDataFactory.Create(ms.ToArray());
                    PdfImage img = new PdfImage(imageData).ScaleToFit(110, 40);

                    Cell cell = new Cell();
                    cell.Add(img);

                    cell.Add(new Paragraph(i.ToString())
                        .SetTextAlignment(TextAlignment.CENTER)
                        .SetFontSize(9));

                    cell.SetTextAlignment(TextAlignment.CENTER);
                    cell.SetPadding(4);

                    table.AddCell(cell);
                }
            }

            document.Add(table);
            document.Close();
        }

        private Bitmap GenerateBarcode(string text)
        {
            var writer = new ZXing.BarcodeWriterPixelData
            {
                Format = ZXing.BarcodeFormat.CODE_128,
                Options = new ZXing.Common.EncodingOptions
                {
                    Width = 200,
                    Height = 60,
                    Margin = 1
                }
            };

            var pixelData = writer.Write(text);

            var bitmap = new Bitmap(pixelData.Width, pixelData.Height, System.Drawing.Imaging.PixelFormat.Format32bppRgb);

            var bitmapData = bitmap.LockBits(
                new Rectangle(0, 0, pixelData.Width, pixelData.Height),
                System.Drawing.Imaging.ImageLockMode.WriteOnly,
                System.Drawing.Imaging.PixelFormat.Format32bppRgb);

            try
            {
                System.Runtime.InteropServices.Marshal.Copy(pixelData.Pixels, 0, bitmapData.Scan0, pixelData.Pixels.Length);
            }
            finally
            {
                bitmap.UnlockBits(bitmapData);
            }

            return bitmap;
        }



    }


}
