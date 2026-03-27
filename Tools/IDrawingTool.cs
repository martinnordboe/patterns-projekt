using System.Windows;
using System.Windows.Media;
using TestBrush.History;

namespace TestBrush.Tools
{
	// Interface for mit Strategy pattern - bruges i CanvasViewModel og alle DrawingTools jeg laver bør implementere det.
	public interface IDrawingTool
	{
		void Init(byte[] pixels, int width, int height);
		void OnMouseDown(Color color, int brushSize, DrawingHistory history, Point position);
		void OnMouseMove(Color color, int brushSize, Point position);
		void OnMouseUp(DrawingHistory history, Point position);
	}
}