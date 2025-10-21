namespace Login_register.Pages;

public partial class LoginPage : ContentPage
{
	public LoginPage()
	{
		InitializeComponent();
	}
	private async void OnRegisterButtonClicked(object sender, EventArgs e)
	{
		await Navigation.PushAsync(new RegisterPage());
    }
	private async void OnLoginButtonClicked(object sender, EventArgs e)
	{
		string username = usernameEntry.Text;
		string password = passwordEntry.Text;
		if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
		{
			await DisplayAlert("Error", "Please enter both username and password.", "OK");
			return;
		}
		bool isValidUser = await App.Database.ValidateUserAsync(username, password);
		if (isValidUser)
		{
			await DisplayAlert("Success", "Login successful!", "OK");
			await Navigation.PushAsync(new MainPage(username));
		}
		else
		{
			await DisplayAlert("Error", "Invalid username or password.", "OK");
		}
    }
}