using maui_evento.Models;
using maui_evento.Views;

namespace maui_evento
{
    public partial class App : Application
    {
        public List<Evento> ListaEventos { get; set; } = new List<Evento>();

        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState activationState)
        {
            var window = new Window(new NavigationPage(new CadastroEvento()));

            // Tamanho parecido com celular quando rodar no Windows
            window.Width = 420;
            window.Height = 800;

            return window;
        }
    }
}