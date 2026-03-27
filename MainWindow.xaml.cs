using System.Windows;
using System.Windows.Input;
using TestBrush.Tools;
using TestBrush.ViewModels;

namespace TestBrush
{
	/// <summary>
	/// Interaction logic for MainWindow.xaml
	/// </summary>
	public partial class MainWindow : Window
	{
		CanvasViewModel _vm;

		public MainWindow()
		{
			InitializeComponent();

			_vm = new CanvasViewModel();
			DataContext = _vm;

			PaintImage.Source = _vm.Bitmap;

			// Igen WPFs egen property - reelt set observer pattern. OnViewModelPropertyChanged subscriber til PropertyChanged i CanvasViewModel
			_vm.PropertyChanged += OnViewModelPropertyChanged;
		}

		// BrushTool sættes som aktivt tool, som en del af strategy pattern
		void BrushButton_Click(object sender, RoutedEventArgs e)
		{
			_vm.ActiveTool = new BrushTool();
			UpdateToolButtonStyles();
		}

		// og her sættes EraserTool så som aktivt tool, som en del af strategy pattern
		void EraserButton_Click(object sender, RoutedEventArgs e)
		{
			_vm.ActiveTool = new EraserTool();
			UpdateToolButtonStyles();
		}

		// De følgende har jeg ikke fået lavet, men idéen var at de også skulle følge strategy pattern
		void RectangleButton_Click(object sender, RoutedEventArgs e) 
		{
			// Har jeg ikke fået lavet, da vurderet det som værende en "Should" have use case at lave
		}

		void CircleButton_Click(object sender, RoutedEventArgs e) 
		{
			// Har jeg ikke fået lavet, da vurderet det som værende en "Should" have use case at lave
		}

		void TriangleButton_Click(object sender, RoutedEventArgs e) 
		{ 
			// Har jeg ikke fået lavet, da vurderet det som værende en "Should" have use case at lave
		}

		// UI opdatering af tool kanpperne
		void UpdateToolButtonStyles()
		{
			Style activeStyle = (Style)FindResource("ActiveToolButtonStyle");
			Style normalStyle = (Style)FindResource("ToolButtonStyle");

			BrushButton.Style = _vm.IsBrushActive ? activeStyle : normalStyle;
			EraserButton.Style = _vm.IsEraserActive ? activeStyle : normalStyle;
		}

		void UndoButton_Click(object sender, RoutedEventArgs e)
		{
			_vm.Undo();
		}

		void RedoButton_Click(object sender, RoutedEventArgs e)
		{
			_vm.Redo();
		}

		void ColorPicker_Click(object sender, MouseButtonEventArgs e)
		{
			ColorPickerWindow dialog = new ColorPickerWindow(_vm.ActiveColor) { Owner = this };
			if (dialog.ShowDialog() == true)
			{
				_vm.ActiveColor = dialog.SelectedColor;
			}
		}


		void SaveButton_Click(object sender, RoutedEventArgs e)
		{
			_vm.SaveImage();
		}

		void ImportButton_Click(object sender, RoutedEventArgs e)
		{
			_vm.ImportImage();
		}

		protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
		{
			base.OnClosing(e);

			if (!_vm.HasUnsavedChanges)
			{
				return;
			}

			UnsavedChangesWindow dialog = new UnsavedChangesWindow { Owner = this };
			bool userConfirmed = dialog.ShowDialog() == true;

			if (!userConfirmed)
			{
				e.Cancel = true;
				return;
			}

			if (dialog.ShouldSave)
			{
				bool saved = _vm.SaveImageWithResult();
				if (!saved)
				{
					e.Cancel = true;
					return;
				}
			}
		}

		
		// Bruger igen observer, med WPFs interne notifikation - hvis der sker en ændring i CanvasViewModel
		void OnViewModelPropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
		{
			if (e.PropertyName == nameof(_vm.HasUnsavedChanges))
			{
				Title = _vm.HasUnsavedChanges ? "Paint (ikke gemt)" : "Paint";
			}
		}


		void PaintImage_MouseDown(object sender, MouseButtonEventArgs e)
		{
			if (e.LeftButton != MouseButtonState.Pressed)
			{
				return;
			}
			PaintImage.CaptureMouse();
			_vm.OnMouseDown(GetBitmapPosition(e.GetPosition(PaintImage)));
		}

		void PaintImage_MouseMove(object sender, MouseEventArgs e)
		{
			Point pos = e.GetPosition(PaintImage);
			UpdateCursorOverlay(pos);
			_vm.OnMouseMove(pos, PaintImage.ActualWidth, PaintImage.ActualHeight);
		}

		void PaintImage_MouseUp(object sender, MouseButtonEventArgs e)
		{
			PaintImage.ReleaseMouseCapture();
			_vm.OnMouseUp(GetBitmapPosition(e.GetPosition(PaintImage)));
		}

		void PaintImage_MouseEnter(object sender, MouseEventArgs e)
		{
			BrushCursor.Visibility = Visibility.Visible;
		}

		void PaintImage_MouseLeave(object sender, MouseEventArgs e)
		{
			BrushCursor.Visibility = Visibility.Hidden;
		}

		Point GetBitmapPosition(Point controlPos)
		{
			if (PaintImage.ActualWidth == 0)
			{
				return controlPos;
			}
			double xRatio = _vm.Bitmap.PixelWidth / PaintImage.ActualWidth;
			double yRatio = _vm.Bitmap.PixelHeight / PaintImage.ActualHeight;
			return new Point(controlPos.X * xRatio, controlPos.Y * yRatio);
		}

		void UpdateCursorOverlay(Point pos)
		{
			double size = BrushCursor.Width;
			System.Windows.Controls.Canvas.SetLeft(BrushCursor, pos.X - size / 2);
			System.Windows.Controls.Canvas.SetTop(BrushCursor, pos.Y - size / 2);
		}
	}
}