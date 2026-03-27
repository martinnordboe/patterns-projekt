using System.Windows;

namespace TestBrush
{
	/// <summary>
	/// Interaction logic for UnsavedChangesWindow.xaml
	/// </summary>
	public partial class UnsavedChangesWindow : Window
	{
		public bool ShouldSave { get; private set; }

		public UnsavedChangesWindow()
		{
			InitializeComponent();
		}

		void SaveButton_Click(object sender, RoutedEventArgs e)
		{
			ShouldSave = true;
			DialogResult = true;
		}

		void DiscardButton_Click(object sender, RoutedEventArgs e)
		{
			ShouldSave = false;
			DialogResult = true;
		}

		void CancelButton_Click(object sender, RoutedEventArgs e)
		{
			ShouldSave = false;
			DialogResult = false;
		}
	}
}