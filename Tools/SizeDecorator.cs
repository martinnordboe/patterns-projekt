using System;
using System.Windows;
using System.Windows.Media;
using TestBrush.History;

namespace TestBrush.Tools
{
	// Decorator pattern. Skalerer brush størrelsen med en faktor - det løser ikke rigtigt et problem lige her, men er mere for at have brugt nok patterns i opgaven...
	// Kunne måske bruges til opacity på brush tools, men ville kræve meget arbejde at lave 
	public class SizeDecorator : IDrawingTool
	{
		IDrawingTool _innerTool;
		public IDrawingTool InnerTool => _innerTool;

		double _scaleFactor;

		public SizeDecorator(IDrawingTool innerTool, double scaleFactor)
		{
			_innerTool = innerTool;
			_scaleFactor = Math.Max(0.1, scaleFactor);
		}

		public void Init(byte[] pixels, int width, int height)
		{
			_innerTool.Init(pixels, width, height);
		}

		public void OnMouseDown(Color color, int brushSize, DrawingHistory history, Point position)
		{
			_innerTool.OnMouseDown(color, ScaledSize(brushSize), history, position);
		}

		public void OnMouseMove(Color color, int brushSize, Point position)
		{
			_innerTool.OnMouseMove(color, ScaledSize(brushSize), position);
		}

		public void OnMouseUp(DrawingHistory history, Point position)
		{
			_innerTool.OnMouseUp(history, position);
		}

		int ScaledSize(int size) 
		{
			return Math.Max(1, (int)(size * _scaleFactor));
		}
	}
}