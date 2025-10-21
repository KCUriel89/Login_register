namespace Login_register.Pages;

public partial class RegisterPage : ContentPage
{
	public RegisterPage()
	{
		InitializeComponent();
	}
	private async void OnCreateAccountButtonClicked(object sender, EventArgs e)
	{
		string nombre = nombreEntry.Text;
		string apellido = apellidoEntry.Text;
		string email = emailEntry.Text;
		
		DateTime fechaNacimiento = fechaNacimientoPicker.Date;
		string username = usernameEntry.Text;
		string password = passwordEntry.Text;
		if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(apellido) ||
			string.IsNullOrWhiteSpace(email) || 
			string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
		{
			await DisplayAlert("Error", "Please fill in all fields.", "OK");
			return;
		}
		var registro = new Models.Registro
		{
			Nombre = nombre,
			Apellido = apellido,
			Email = email,
			
			FechaNacimiento = fechaNacimiento
		};
		var usuario = new Models.Usuario
		{
			Username = username,
			Password = password
		};
		await App.Database.SaveRegistroAsync(registro);
		await App.Database.SaveUsuarioAsync(usuario);
		await DisplayAlert("Success", "Account created successfully!", "OK");
		await Navigation.PushAsync(new LoginPage());
    }
}