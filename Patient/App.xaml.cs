namespace Patient
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            MainPage = new NavigationPage(new Views.MainView())
            {
                BarBackgroundColor = Color.FromArgb("#3B82F6"),
                BarTextColor = Colors.White
            };
        }
    }
}