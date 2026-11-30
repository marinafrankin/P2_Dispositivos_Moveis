using MauiAppProvaMarina.Models;
using System.Collections.ObjectModel;

namespace MauiAppProvaMarina.Views
{
    public partial class Busca : ContentPage
    {
        ObservableCollection<Tempo> lista_resultados = new();

        public Busca()
        {
            InitializeComponent();

            dt_inicio.Date = DateTime.Today.AddDays(-30);
            // Ele define a data de início a 30 dias atrás
            dt_fim.Date = DateTime.Today;
            hr_inicio.Time = TimeSpan.Zero;
            hr_fim.Time = new TimeSpan(23, 59, 59);

            lst_resultados.ItemsSource = lista_resultados;
        }

        private async void Button_Clicked_Buscar(object sender, EventArgs e)
        {
            try
            {
                DateTime inicio = (dt_inicio.Date ?? DateTime.Today).Add(hr_inicio.Time ?? TimeSpan.Zero);
                DateTime fim = (dt_fim.Date ?? DateTime.Today).Add(hr_fim.Time ?? TimeSpan.Zero);

                if (fim < inicio)
                {
                    await DisplayAlertAsync("Ops", "A data e hora finais devem ser maiores ou iguais às iniciais.", "OK");
                    return;
                }

                List<Tempo> encontrados = await App.Db.Search(txt_cidade.Text, inicio, fim);
                lista_resultados.Clear();

                foreach (Tempo tempo in encontrados)
                    lista_resultados.Add(tempo);

                if (encontrados.Count == 0)
                    await DisplayAlertAsync("Busca", "Nenhuma consulta encontrada no período informado.", "OK");
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync("Ops", ex.Message, "OK");
            }
        }
    }
}
