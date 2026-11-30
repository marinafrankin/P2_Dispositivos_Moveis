using MauiAppProvaMarina.Models;
using MauiAppProvaMarina.Services;
using Microsoft.Maui.Graphics;
using System.Collections.ObjectModel;

namespace MauiAppProvaMarina.Views
{
    public partial class MainPage : ContentPage
    {
        ObservableCollection<Tempo> lista_tempos = new();

        public MainPage()
        {
            InitializeComponent();
            lst_tempos.ItemsSource = lista_tempos;
            _ = CarregarAsync();
        }

        private async Task CarregarAsync()
        {
            ai_carregando.IsRunning = true;

            try
            {
                List<Tempo> tempos = await App.Db.Select();
                lista_tempos.Clear();

                foreach (Tempo tempo in tempos)
                    lista_tempos.Add(tempo);
            }
            finally
            {
                ai_carregando.IsRunning = false;
            }
        }

        private async void Button_Clicked_Previsao(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txt_cidade.Text))
                {
                    await DisplayAlertAsync("Ops", "Informe a cidade.", "OK");
                    return;
                }

                ai_carregando.IsRunning = true;

                Tempo? t = await DataService.GetTempo(txt_cidade.Text);

                if (t == null)
                {
                    await DisplayAlertAsync("Ops", "O serviço não retornou dados válidos para essa cidade.", "OK");
                    return;
                }

                await App.Db.Insert(t);
                await CarregarAsync();

                img_icone.Source = t.IconeUrl;
                lbl_previsao.Text = $"{t.description} em {t.Cidade}.";
                lbl_temperatura.Text = $"{t.temp:0.0} °C";
                Customizar(t);
                card_previsao.IsVisible = true;
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync("Ops", ex.Message, "OK");
            }
            finally
            {
                ai_carregando.IsRunning = false;
            }
        }

        private void Customizar(Tempo t)
        // Ele personaliza a interface com base no ícone do tempo
        {
            string icone = t.icon ?? string.Empty;
            string cor;

            if (icone.StartsWith("01"))
            {
                lbl_titulo.Text = "Céu limpo";
                cor = "#E0B463";
            }
            else if (icone.StartsWith("02") || icone.StartsWith("03") || icone.StartsWith("04"))
            {
                lbl_titulo.Text = "Nublado";
                cor = "#9AA6A2";
            }
            else if (icone.StartsWith("09") || icone.StartsWith("10"))
            {
                lbl_titulo.Text = "Chuva";
                cor = "#7C9EB2";
            }
            else if (icone.StartsWith("11"))
            {
                lbl_titulo.Text = "Tempestade";
                cor = "#8E88A8";
            }
            else if (icone.StartsWith("13"))
            {
                lbl_titulo.Text = "Neve";
                cor = "#AFC2C9";
            }
            else if (icone.StartsWith("50"))
            {
                lbl_titulo.Text = "Névoa";
                cor = "#B0A69B";
            }
            else
            {
                lbl_titulo.Text = "Previsão";
                cor = "#6F8F7B";
            }

            barra_clima.Color = Color.FromArgb(cor);
        }

        private async void ToolbarItem_Clicked_Busca(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new Busca());
        }

        private async void ToolbarItem_Clicked_Atualizar(object sender, EventArgs e)
        {
            await CarregarAsync();
        }

        private async void lst_tempos_Refreshing(object sender, EventArgs e)
        {
            await CarregarAsync();
            lst_tempos.IsRefreshing = false;
        }

        private void lst_tempos_ItemSelected(object sender, SelectedItemChangedEventArgs e)
        {
            lst_tempos.SelectedItem = null;
        }

        private async void MenuItem_Clicked(object sender, EventArgs e)
        {
            if ((sender as MenuItem)?.CommandParameter is not Tempo t)
                return;

            bool confirmado = await DisplayAlertAsync("Remover", $"Deseja remover a consulta de {t.Cidade}?", "Sim", "Não");

            if (!confirmado)
                return;

            await App.Db.Delete(t.Id);
            await CarregarAsync();
        }
    }
}
