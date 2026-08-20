namespace AppDeTareas
{
    public partial class App : Application
    {
        public App(MainPage mainPage)
        {
            InitializeComponent();
            // Envolvemos MainPage en un NavigationPage: esto habilita la
            // pila de navegación y la barra superior con botón de retroceso,
            // requisito para poder usar Navigation.PushAsync más adelante.
            MainPage = new NavigationPage(mainPage);
        }
    }
}