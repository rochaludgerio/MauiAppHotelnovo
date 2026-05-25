using MauiAppHotel.Models;

namespace MauiAppHotel.Views;

public partial class ContratacaoHospedagem : ContentPage
{
    App PropriedadesApp;

    public ContratacaoHospedagem()
    {
        InitializeComponent();

        PropriedadesApp = (App)Application.Current;

        pck_quarto.ItemsSource = PropriedadesApp.lista_quartos;

        dtpck_checkin.MinimumDate = DateTime.Now;
        dtpck_checkin.MaximumDate = DateTime.Now.AddMonths(1);

        DateTime dataCheckin = dtpck_checkin.Date.Value;

        dtpck_checkout.MinimumDate = dataCheckin.AddDays(1);
        dtpck_checkout.MaximumDate = dataCheckin.AddMonths(6);
    }

    private void Button_Clicked(object sender, EventArgs e)
    {
        try
        {
            Quarto q = (Quarto)pck_quarto.SelectedItem;

            int adultos = (int)stp_adultos.Value;
            int criancas = (int)stp_criancas.Value;

            DateTime checkin = dtpck_checkin.Date.Value;
            DateTime checkout = dtpck_checkout.Date.Value;

            int dias = (checkout - checkin).Days;

            double totalAdultos =
                adultos * q.ValorDiariaAdulto * dias;

            double totalCriancas =
                criancas * q.ValorDiariaCrianca * dias;

            double total = totalAdultos + totalCriancas;

            Navigation.PushAsync(
                new HospedagemContratada(
                    q.Descricao,
                    adultos,
                    criancas,
                    checkin,
                    checkout,
                    total
                )
            );
        }
        catch (Exception ex)
        {
            DisplayAlert("Ops", ex.Message, "OK");
        }
    }

    private void dtpck_checkout_DateSelected(object sender, DateChangedEventArgs e)
    {
    }
}