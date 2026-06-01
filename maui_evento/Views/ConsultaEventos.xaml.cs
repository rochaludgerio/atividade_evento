namespace maui_evento.Views;

public partial class ConsultaEventos : ContentPage
{
    App PropriedadesApp;

    public ConsultaEventos()
    {
        InitializeComponent();

        PropriedadesApp = (App)Application.Current;

        collection_eventos.ItemsSource = PropriedadesApp.ListaEventos;
    }

    private async void Button_Clicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}