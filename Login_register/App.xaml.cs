using Login_register.Pages;

namespace Login_register
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            MainPage = new RegisterPage();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}