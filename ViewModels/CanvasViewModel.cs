using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using TestBrush.History;
using TestBrush.IO;
using TestBrush.Tools;

namespace TestBrush.ViewModels
{
	// Oserver Pattern — implementerer INotifyPropertyChanged.
	// Valgte tool (strategy pattern) lever her.
	public class CanvasViewModel : INotifyPropertyChanged
	{
		public WriteableBitmap Bitmap { get; }
		public byte[] PixelBuffer { get; }

		int _canvasWidth = 800;
		int _canvasHeight = 600;

		DrawingHistory _history = new DrawingHistory();

		ImageIO _imageIO = new ImageIO();

		IDrawingTool _activeTool;

		// Det aktive tool - igen er det her jeg bruger strategy, bare for at highlighte det igen.
		public IDrawingTool ActiveTool
		{
			get => _activeTool;
			set
			{
				_activeTool = value;
				ApplyDecorators(); // pt. kun size decorator, men kunne udvides med f.eks. opacity, hvis jeg brugte tid nok på pixel blending
				OnPropertyChanged();
				OnPropertyChanged(nameof(IsBrushActive));
				OnPropertyChanged(nameof(IsEraserActive));
			}
		}

		// Pakker alle decorator lag af for at nå toolet indeni
		// Bruges til at tjekke hvilken type redskab der er aktivt
		IDrawingTool UnwrapAll()
		{
			IDrawingTool tool = _activeTool;

			while (tool is SizeDecorator sizeDecorator)
			{
				tool = sizeDecorator.InnerTool;
			}

			return tool;
		}

		public bool IsBrushActive => (UnwrapAll().GetType() == typeof(BrushTool));

		public bool IsEraserActive => (UnwrapAll().GetType() == typeof(EraserTool));

		Color _activeColor = Colors.Black;

		public Color ActiveColor
		{
			get => _activeColor;
			set
			{
				if (_activeColor == value)
				{
					return;
				}
				_activeColor = value;
				OnPropertyChanged();
				OnPropertyChanged(nameof(ActiveColorBrush));
			}
		}

		public SolidColorBrush ActiveColorBrush
		{
			get { return new SolidColorBrush(_activeColor); }
		}

		int _brushSize = 10;

		public int BrushSize
		{
			get => _brushSize;
			set
			{
				if (_brushSize == value)
				{
					return;
				}
				_brushSize = value;
				OnPropertyChanged();
			}
		}


		double _sizeScale = 1.0d;

		public double SizeScale
		{
			get => _sizeScale;
			set
			{
				if (_sizeScale == value)
				{
					return;
				}
				_sizeScale = value;
				OnPropertyChanged();
				ApplyDecorators();
			}
		}

		//
		void ApplyDecorators()
		{
			IDrawingTool baseTool = UnwrapAll();
			IDrawingTool result = baseTool;

			if (_sizeScale != 1.0)
			{
				result = new SizeDecorator(result, _sizeScale);
			}

			_activeTool = result;
			_activeTool.Init(PixelBuffer, _canvasWidth, _canvasHeight);
		}

		int _mouseX;
		int _mouseY;

		// bruges til at vise koordinater i bunden af mainwindow
		public int MouseX
		{
			get => _mouseX;
			set
			{
				_mouseX = value;
				OnPropertyChanged();
				OnPropertyChanged(nameof(MouseCoordinates));
			}
		}
		
		// bruges til at vise koordinater i bunden af mainwindow
		public int MouseY
		{
			get => _mouseY;
			set
			{
				_mouseY = value;
				OnPropertyChanged();
				OnPropertyChanged(nameof(MouseCoordinates));
			}
		}

		// vises i bunden af mainwindow
		public string MouseCoordinates
		{
			get { return $"X: {_mouseX}  Y: {_mouseY}"; }
		}

		public bool CanUndo
		{
			get { return _history.CanUndo; }
		}

		public bool CanRedo
		{
			get { return _history.CanRedo; }
		}

		bool _hasUnsavedChanges;

		public bool HasUnsavedChanges
		{
			get => _hasUnsavedChanges;
			private set
			{
				if (_hasUnsavedChanges == value)
				{
					return;
				}
				_hasUnsavedChanges = value;
				OnPropertyChanged();
			}
		}

		public CanvasViewModel()
		{
			Bitmap = new WriteableBitmap(_canvasWidth, _canvasHeight, 96, 96, PixelFormats.Bgra32, null);
			PixelBuffer = new byte[_canvasWidth * _canvasHeight * 4];

			_activeTool = new BrushTool();
			_activeTool.Init(PixelBuffer, _canvasWidth, _canvasHeight);
		}

		bool _isDrawing;

		public void OnMouseDown(Point position)
		{
			_isDrawing = true;
			_activeTool.OnMouseDown(_activeColor, _brushSize, _history, position);
			RefreshUndoRedoState();
			Render();
		}

		public void OnMouseMove(Point controlPos, double controlWidth, double controlHeight)
		{
			// Bruges til at finde musens koordinat i bitmappen
			double xRatio = _canvasWidth / controlWidth;
			double yRatio = _canvasHeight / controlHeight;
			Point bitmapPos = new Point(controlPos.X * xRatio, controlPos.Y * yRatio);

			MouseX = (int)Math.Clamp(bitmapPos.X, 0, _canvasWidth - 1);
			MouseY = (int)Math.Clamp(bitmapPos.Y, 0, _canvasHeight - 1);

			if (_isDrawing)
			{
				_activeTool.OnMouseMove(_activeColor, _brushSize, bitmapPos);
				Render();
			}
		}

		public void OnMouseUp(Point position)
		{
			if (!_isDrawing)
			{
				return;
			}
			_isDrawing = false;
			_activeTool.OnMouseUp(_history, position);
			RefreshUndoRedoState();
			HasUnsavedChanges = true;
		}

		// Direkte brug af command pattern
		public void Undo()
		{
			_history.Undo();
			RefreshUndoRedoState();
			Render();
		}

		// Direkte brug af command pattern
		public void Redo()
		{
			_history.Redo();
			RefreshUndoRedoState();
			Render();
		}

		void RefreshUndoRedoState()
		{
			OnPropertyChanged(nameof(CanUndo));
			OnPropertyChanged(nameof(CanRedo));
		}

		public void SaveImage()
		{
			bool saved = _imageIO.ExportImage(PixelBuffer, _canvasWidth, _canvasHeight);
			if (saved)
			{
				HasUnsavedChanges = false;
			}
		}

		public bool SaveImageWithResult()
		{
			bool saved = _imageIO.ExportImage(PixelBuffer, _canvasWidth, _canvasHeight);
			if (saved)
			{
				HasUnsavedChanges = false;
			}
			return saved;
		}

		public void ImportImage()
		{
			// billede importeres ind mit transport objekt
			ImportResult? importedImage = _imageIO.ImportImage();
			if (importedImage == null)
			{
				return;
			}

			// Gem tilstanden FØR importen så Undo kan gendanne den
			byte[] snapshotBefore = new byte[PixelBuffer.Length];
			Array.Copy(PixelBuffer, snapshotBefore, PixelBuffer.Length);

			// centrer det importerede billede på lærredet
			int offsetX = Math.Max(0, (_canvasWidth - importedImage.Width) / 2);
			int offsetY = Math.Max(0, (_canvasHeight - importedImage.Height) / 2);
			// hvor mange pixels vi faktisk kan kopiere, uden at gå udenfor canvas
			int copyWidth = Math.Min(importedImage.Width, _canvasWidth - offsetX);
			int copyHeight = Math.Min(importedImage.Height, _canvasHeight - offsetY);

			// looper igennem alle pixels
			for (int y = 0; y < copyHeight; y++)
			{
				for (int x = 0; x < copyWidth; x++)
				{
					int sourceIndex = (y * importedImage.Width + x) * 4;
					int destinationIndex = ((y + offsetY) * _canvasWidth + (x + offsetX)) * 4;

					// bitmap indsættes i pixel buffer i de korrekte positioner - disse 4 svarer til en enkelt pixel
					PixelBuffer[destinationIndex + 0] = importedImage.Pixels[sourceIndex + 0];
					PixelBuffer[destinationIndex + 1] = importedImage.Pixels[sourceIndex + 1];
					PixelBuffer[destinationIndex + 2] = importedImage.Pixels[sourceIndex + 2];
					PixelBuffer[destinationIndex + 3] = importedImage.Pixels[sourceIndex + 3];
				}
			}

			BitmapSnapshotCommand command = new BitmapSnapshotCommand(snapshotBefore, PixelBuffer);
			_history.AddCommand(command);
			RefreshUndoRedoState();
			Render();
			HasUnsavedChanges = true; // flag der ved ændring til true sender propertychanged event og bruges i mainwindow til at skrive "Paint (ikke gemt)".
		}

		public void Render()
		{
			Bitmap.WritePixels(new Int32Rect(0, 0, _canvasWidth, _canvasHeight), PixelBuffer, _canvasWidth * 4, 0);
		}

		public event PropertyChangedEventHandler? PropertyChanged;

		protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
		{
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
		}
	}
}