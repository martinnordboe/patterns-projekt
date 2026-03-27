using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Media;

namespace TestBrush.ViewModels
{

	// Observer pattern - implementerer INotifyPropertyChanged så WPF's databinding
	// automatisk opdaterer UI når R, G eller B ændres.
	// preview viser den farven fra RGB sliders via SelectedBrush.
	public class ColorPickerViewModel : INotifyPropertyChanged
	{
		byte _r;
		byte _g;
		byte _b;

		public byte R
		{
			get => _r;
			set { _r = value; OnPropertyChanged(); UpdateColor(); }
		}

		public byte G
		{
			get => _g;
			set { _g = value; OnPropertyChanged(); UpdateColor(); }
		}

		public byte B
		{
			get => _b;
			set { _b = value; OnPropertyChanged(); UpdateColor(); }
		}

		Color _currentColor;

		public Color CurrentColor
		{
			get => _currentColor;
			private set
			{
				_currentColor = value;
				OnPropertyChanged();
				// Send besked om propertychanged, så SelectedBrush bruger ny color og preview boksen opdateres med det samme, da den er binded til SelectedBrush
				OnPropertyChanged(nameof(SelectedBrush));
			}
		}

		public Brush SelectedBrush => new SolidColorBrush(_currentColor);

		public ColorPickerViewModel(Color initialColor)
		{
			R = initialColor.R;
			G = initialColor.G;
			B = initialColor.B;
		}

		void UpdateColor()
		{
			CurrentColor = Color.FromRgb(R, G, B);
		}

		public event PropertyChangedEventHandler? PropertyChanged;

		// [CallerMemberName] udfylder automatisk propertyName med kalderens navn
		// så vi ikke behøver at skrive det som en streng manuelt.
		void OnPropertyChanged([CallerMemberName] string? name = null)
		{
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
		}
	}
}