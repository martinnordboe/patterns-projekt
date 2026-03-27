using System.Windows;
using System.Windows.Media;

namespace TestBrush.Tools
{
	public class BrushTool : BaseBrushTool
	{
		// Brush tool der nedarver fra min abstract class med alt funktionalitet
		protected override void DrawAt(Color color, int brushSize, Point position)
		{
			DrawCircle(color, brushSize, position);
		}
	}
	// Primære forskel på disse tools, er at Eraser bruger transparent color, altså alpha laget i 0.
	// Brush tool bruger den aktive farve vi har i CanvasViewModel
	public class EraserTool : BaseBrushTool
	{
		// Eraser tool der nedarver fra min abstract class med alt funktionalitet
		Color TransparentColor = Color.FromArgb(0, 0, 0, 0);

		protected override void DrawAt(Color color, int brushSize, Point position)
		{
			DrawCircle(TransparentColor, brushSize, position);
		}
	}
}