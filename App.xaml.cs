namespace Arete;

public partial class App : Application
{
	public App()
	{
		InitializeComponent();
	}

	protected override Window CreateWindow(IActivationState? activationState)
	{
		var bar = new TitleBar
		{
			HeightRequest = 30,
			LeadingContent = new Image
			{
				Source = "arete_logo.png",
				WidthRequest = 25,
				HeightRequest = 25,
				Margin = new Thickness(12, 0, 0, 0)
			}
		};
		bar.SetAppThemeColor(VisualElement.BackgroundColorProperty,
			Color.FromArgb("#EEEEEE"), Color.FromArgb("#0E0E0E"));
		bar.SetAppThemeColor(TitleBar.ForegroundColorProperty,
			Color.FromArgb("#1D1D1F"), Color.FromArgb("#F5F5F7"));

		return new Window(new MainPage()) { Title = "Arete", TitleBar = bar };
	}
}
