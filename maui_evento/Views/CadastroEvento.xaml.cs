using maui_evento.Models;

namespace maui_evento.Views;

public partial class CadastroEvento : ContentPage
{
    App PropriedadesApp;

    public CadastroEvento()
    {
        InitializeComponent();

        PropriedadesApp = (App)Application.Current;

        dtpck_inicio.MinimumDate = DateTime.Now;
        dtpck_inicio.MaximumDate = DateTime.Now.AddYears(2);

        dtpck_termino.MinimumDate = dtpck_inicio.Date.Value;
        dtpck_termino.MaximumDate = dtpck_inicio.Date.Value.AddYears(2);
    }

    private async void Button_Clicked(object sender, EventArgs e)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(entry_nome.Text))
            {
                await DisplayAlert("Atenção", "Digite o nome do evento.", "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(entry_participantes.Text))
            {
                await DisplayAlert("Atenção", "Digite o número de participantes.", "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(entry_local.Text))
            {
                await DisplayAlert("Atenção", "Digite o local do evento.", "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(entry_custo.Text))
            {
                await DisplayAlert("Atenção", "Digite o custo por participante.", "OK");
                return;
            }

            int participantes = Convert.ToInt32(entry_participantes.Text);
            double custo = Convert.ToDouble(entry_custo.Text);

            if (dtpck_termino.Date.Value < dtpck_inicio.Date.Value)
            {
                await DisplayAlert("Atenção", "A data de término não pode ser menor que a data de início.", "OK");
                return;
            }

            Evento evento = new Evento
            {
                NomeEvento = entry_nome.Text,
                DataInicio = dtpck_inicio.Date.Value,
                DataTermino = dtpck_termino.Date.Value,
                NumeroParticipantes = participantes,
                LocalEvento = entry_local.Text,
                CustoPorParticipante = custo
            };

            PropriedadesApp.ListaEventos.Add(evento);

            await Navigation.PushAsync(new ResumoEvento()
            {
                BindingContext = evento
            });
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ops", ex.Message, "OK");
        }
    }

    private async void Button_Consultar_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ConsultaEventos());
    }

    private void dtpck_inicio_DateSelected(object sender, DateChangedEventArgs e)
    {
        dtpck_termino.MinimumDate = dtpck_inicio.Date.Value;
        dtpck_termino.MaximumDate = dtpck_inicio.Date.Value.AddYears(2);

        if (dtpck_termino.Date.Value < dtpck_inicio.Date.Value)
        {
            dtpck_termino.Date = dtpck_inicio.Date.Value;
        }
    }
}