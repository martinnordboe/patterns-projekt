using System.Windows;
using System.Windows.Media;
using TestBrush.History;

namespace TestBrush.Tools
{
	// Jeg har lavet lidt en hybrid brug af Template Method pattern og Strategy pattern.
	// Abstrakt base for alle brush tools i mit projekt, som styrer flowet
	// Subklasserne skal kun implementere DrawAt, som det er lavet nu.
	// Implementerer IDrawingTool så CanvasViewModel kan bruge alle brush tools via interfacet, hvilket matcher Strategy pattern.
	public abstract class BaseBrushTool : IDrawingTool
	{
		byte[]? _pixels;
		int _width;
		int _height;

		byte[]? _snapshotBefore;
		Point? _lastPosition;


		// Kaldes af CanvasViewModel når tool sæættes eller bufferen ændres.
		public void Init(byte[] pixels, int width, int height)
		{
			if(pixels == null)
			{
				throw new ArgumentNullException(nameof(pixels), "Pixelbufferen er null");
			}

			_pixels = pixels;
			_width = width;
			_height = height;
		}

		// OnMouseDown - gem snapshot FØR tegning, tegn første cirkel
		public void OnMouseDown(Color color, int brushSize, DrawingHistory history, Point position)
		{
			// Gem tilstanden FØR tegning så Undo kan gendanne den
			if(_pixels != null)
			{
				_snapshotBefore = new byte[_pixels.Length];
				Array.Copy(_pixels, _snapshotBefore, _pixels.Length);
				_lastPosition = position;
				DrawAt(color, brushSize, position);
			}
		}

		// OnMouseMove - Bresenham interpoleringmellem forrige og nye position
		public void OnMouseMove(Color color, int brushSize, Point position)
		{
			// Så vi ikke prøver at interpolere uden der er klikket
			if (_lastPosition == null || _snapshotBefore == null)
			{
				return;
			}
			// Her kalder vi magien og roden til meget af min smerte i projektet haha.
			InterpolateLine(color, brushSize, _lastPosition.Value, position);
			_lastPosition = position;
		}

		// OnMouseUp - opret kommando med snapshots, gem i historik
		public void OnMouseUp(DrawingHistory history, Point position)
		{
			if (_snapshotBefore == null)
			{
				return;
			}

			if(_pixels != null)
			{
				// Bruger mit command pattern her, nu hvor begge snapshots kendes
				BitmapSnapshotCommand command = new BitmapSnapshotCommand(_snapshotBefore, _pixels);
				// Tilføjer kommandoen til historik
				history.AddCommand(command);

				// Clear for at position og snapshot af pixelbuffer kan tjekkes igen senere
				_snapshotBefore = null;
				_lastPosition = null;
			}
		}

	
		// Abstrakt metode som alle subklasserne skal implementere, lige pt. er der kun:
		// BrushTool tegner en cirkel med den aktive farve.
		// EraserTool tegner en cirkel med transparent farve og "sletter" dermed de tegnet pixels.
		// Kunne udvides med firkantet brush og eller noget gradient
		protected abstract void DrawAt(Color color, int brushSize, Point position);

		// MAGIEN! Så min tegnet linjer blev fyldt med huller, pga. hastigheden - medmindre jeg tegnede langsommere.
		// Fandt ud af at man bør bruge noget der hedder Bresenhams linjealgoritme, når der arbejdes med rasterisering,
		// i stedet for eksempelvis Lineær Interpolering / LERP (hvilket også er floating points og ikke hel tal), da Bresenhams arbejder med akkumulering af fejl.
		// Så Bresenhams vil prøve at finde den pixel der er tættest på ideal linjen.
		// Jeg bruger algoritmen her for at forhindre hullerne - og har været genstand for en del trial and error haha.
		void InterpolateLine(Color color, int brushSize, Point from, Point to)
		{
			int currentX = (int)from.X;
			int currentY = (int)from.Y;
			int targetX = (int)to.X;
			int targetY = (int)to.Y;

			int distanceX = Math.Abs(targetX - currentX);
			int distanceY = Math.Abs(targetY - currentY);

			int directionX;
			// Hvilken X retning vi skal i, minus eller plus
			if (currentX < targetX)
			{
				directionX = 1;
			}
			else
			{
				directionX = -1;
			}
			// Hvilken Y retning vi skal i, minus eller plus
			int directionY;
			if (currentY < targetY)
			{
				directionY = 1;
			}
			else
			{
				directionY = -1;
			}

			// Fejl mellem den ideelle linje og vores pixel udregning, så vidt jeg forstår haha
			int errorDistance = distanceX - distanceY;

			while (true)
			{
				// Vi tegner pixel
				DrawAt(color, brushSize, new Point(currentX, currentY));
				// Den vigtige ting er, at vi stopper med at tegne når vi har nået target positionen - ellers går breaker computeren fuldstændigt ligesom sidst!!
				if (currentX == targetX && currentY == targetY)
				{
					break;
				}
				// Bruges til at afgøre hvilken retning vi skal bevæge os næste gang
				int doubledError = 2 * errorDistance;

				// Bevæg i x retning hvis vi er for langt i y
				if (doubledError > -distanceY)
				{
					errorDistance -= distanceY;
					currentX += directionX;
				}

				// Bevæg i y retningen hvis vi er for langt i x
				if (doubledError < distanceX)
				{
					errorDistance += distanceX;
					currentY += directionY;
				}
			}
		}

		
		// Tegner en cirkel ud fra positionen, med en radius der svarer til halvdelen af brush størrelsen.
		protected void DrawCircle(Color color, int brushSize, Point center)
		{
			// jeg caster center.X og center.Y til integers, for at undgå at arbejde med floating points og gør ingen forskel udover at spare memory.
			int circleX = (int)center.X;
			int circleY = (int)center.Y;
			int radius = Math.Max(1, brushSize / 2);

			// Vi starter i den negative del af radius og bevæger os hele vejen om til den positive radius, det sikrer os at vi kommer igennem hele diameteren.
			// Jeg bruger det her på denne måde, så diameterY og diameterX direkte kan bruges som værdier i PaintPixel metoden.
			for (int diameterY = -radius; diameterY <= radius; diameterY++)
			{
				// Samme her
				for (int diameterX = -radius; diameterX <= radius; diameterX++)
				{
					// basically den matematiske formel for en cirkel. Altså X i anden + Y i anden =  radius i anden.
					// Hvis positionen X og Y er indenfor radius af cirklen, så farver vi den pixel position i pixel bufferen.
					if (diameterX * diameterX + diameterY * diameterY <= radius * radius)
					{
						PaintPixel(circleX + diameterX, circleY + diameterY, color);
					}

				}
			}
		}

		// Hele min applikation er basically afhængig af denne funktion, der fylder pixels ind i en pixel buffer, før det bliver sat ind i bitmappen.
		// Den rasteriserede magi.
		void PaintPixel(int x, int y, Color color)
		{
			// Laver bounding checks, for at vi ikke prøver at farve pixels, der ikke er indenfor området.
			// Altså mindre en 0 eller >= end bredden (da vi starter i 0)
			if (x < 0 || x >= _width)
			{
				return;
			}
			// Samme her, bare med Y 
			if (y < 0 || y >= _height)
			{
				return;
			}

			// Fordi pixels i en bitmap ikke er koordinater som sådan, så er det i stedet et stort array med pixels, der starter fra venstre top og går til højre - skifter til næste linje/række osv.
			// Derfor bruger vi Y som defintion på hvilken række af pixels vi er i og _width til at definere hvor lang en række er og X som vores tæller i hvor i rækken vi er.
			// Dermed har vi en pixel position.
			// Det ganger vi med 4, fordi en pixel består af en 4x bytes. Altså 8 bit.
			// Rød, grøn, blå og en alpha kanal
			// En byte er 0-255 og voila, vi har en RGB med alpha, altså RGBA.
			int index = (y * _width + x) * 4;

			if(_pixels != null)
			{
				// Hvorfor RGBA er omvendt, aner jeg ikke, men vi switcher det nemt
				_pixels[index + 0] = color.B;
				_pixels[index + 1] = color.G;
				_pixels[index + 2] = color.R;
				_pixels[index + 3] = color.A;
			}
		}
	}
}