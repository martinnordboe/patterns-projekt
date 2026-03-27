using System;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Microsoft.Win32;

namespace TestBrush.IO
{

	// Hjælpeklasse til import og eksport af billeder
	public class ImageIO
	{
		// indlæser et billede som BGRA32 byte array.
		// altså 4 gange bytes á 8 bit. Rød, grøn, blå og alpha.
		// returnerer null hvis brugeren annullerer eller filen fejler
		public ImportResult? ImportImage()
		{
			OpenFileDialog dialog = new OpenFileDialog
			{
				Title = "Importer billede",
				Filter = "Billedfiler|*.png;*.jpg;*.jpeg;*.bmp;*.gif|Alle filer|*.*"
			};

			if (dialog.ShowDialog() != true)
			{
				return null;
			}

			try
			{
				BitmapImage bitmap = new BitmapImage(new Uri(dialog.FileName));
				FormatConvertedBitmap converted = new FormatConvertedBitmap(bitmap, PixelFormats.Bgra32, null, 0);

				int width = converted.PixelWidth;
				int height = converted.PixelHeight;
				// ikke et magisk tal, men antal bytes i en række.
				// MEGET vigtigt og man kalder det en stride
				int stride = width * 4;

				byte[] pixels = new byte[stride * height];
				converted.CopyPixels(pixels, stride, 0);

				return new ImportResult(pixels, width, height, Path.GetFileNameWithoutExtension(dialog.FileName));
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Kunne ikke indlæse billedet:\n{ex.Message}");
				return null;
			}
		}

		// Åbner Windows egen gem dialog og eksporterer pixelbufferen som PNG eller JPEG.
		// returnerer true ved succes, false ved annullering eller fejl
		public bool ExportImage(byte[] pixels, int width, int height)
		{
			SaveFileDialog dialog = new SaveFileDialog
			{
				Title = "Gem billede",
				Filter = "PNG billede|*.png|JPEG billede|*.jpg;*.jpeg",
				FilterIndex = 1,
				DefaultExt = ".png"
			};

			if (dialog.ShowDialog() != true)
			{
				return false;
			}

			try
			{
				WriteableBitmap bitmap = new WriteableBitmap(width, height, 96, 96, PixelFormats.Bgra32, null);
				bitmap.WritePixels(new Int32Rect(0, 0, width, height), pixels, width * 4, 0);

				// Ikke særlig robust, men nu skal det bare virke - også selv om det er nemt at break
				BitmapEncoder encoder = dialog.FilterIndex == 2 ? new JpegBitmapEncoder { QualityLevel = 100 } : new PngBitmapEncoder();

				encoder.Frames.Add(BitmapFrame.Create(bitmap));

				using FileStream stream = File.OpenWrite(dialog.FileName);
				encoder.Save(stream);

				return true;
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Kunne ikke gemme billedet:\n{ex.Message}");
				return false;
			}
		}
	}


	// Simpelt tranport objekt med pixels, navn på filen og dimensioner fra et importeret billede / fil.
	public class ImportResult
	{
		public byte[] Pixels { get; }
		public int Width { get; }
		public int Height { get; }
		public string FileName { get; }

		public ImportResult(byte[] pixels, int width, int height, string fileName)
		{
			Pixels = pixels;
			Width = width;
			Height = height;
			FileName = fileName;
		}
	}
}