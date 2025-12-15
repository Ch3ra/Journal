namespace JournalApp;

public partial class App : Application
{
	public App()
	{
		InitializeComponent();
	}

	protected override Window CreateWindow(IActivationState? activationState)
	{
		var window = new Window(new AppShell());
		
		// Navigate to login page on startup
		window.Created += (s, e) =>
		{
			Shell.Current.GoToAsync("//LoginPage");
		};
		
		return window;
	}
}