namespace MauiAppHotel.Views;

public partial class HospedagemContratada : ContentPage
{
    public HospedagemContratada(
        string descricao,
        int adultos,
        int criancas,
        DateTime checkin,
        DateTime checkout,
        double valorTotal)
    {
        InitializeComponent();

        lbl_descricao.Text = descricao;
        lbl_adultos.Text = adultos.ToString();
        lbl_criancas.Text = criancas.ToString();

        lbl_checkin.Text = checkin.ToString("dd/MM/yyyy");
        lbl_checkout.Text = checkout.ToString("dd/MM/yyyy");

        int dias = (checkout - checkin).Days;
        lbl_estadia.Text = dias + " dias";

        lbl_total.Text = valorTotal.ToString("C");
    }

    private void Button_Clicked(object sender, EventArgs e)
    {
        try
        {
            Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            DisplayAlert("Ops", ex.Message, "OK");
        }
    }
}