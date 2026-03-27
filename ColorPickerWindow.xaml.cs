using System.Windows;
using System.Windows.Media;
using TestBrush.ViewModels;

namespace TestBrush
{
	/// <summary>
	/// Interaction logic for ColorPickerWindow.xaml
	/// </summary>
	public partial class ColorPickerWindow : Window
	{
		public Color SelectedColor { get; private set; }
		ColorPickerViewModel _vm;

		public ColorPickerWindow(Color initialColor)
		{
			InitializeComponent();

			_vm = new ColorPickerViewModel(initialColor);
			DataContext = _vm;
		}

		void Ok_Click(object sender, RoutedEventArgs e)
		{
			SelectedColor = _vm.CurrentColor;
			DialogResult = true;
		}
	}
}