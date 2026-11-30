using MauiAppProvaMarina.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace MauiAppProvaMarina.Services
{
    public class DataService
    {
        public static async Task<Tempo?> GetTempo(string cidade)
        {
            Tempo? t = null;

            string chave = "6135072afe7f6cec1537d5cb08a5a1a2";

            string url = $"https://api.openweathermap.org/data/2.5/weather?" +
                         $"q={Uri.EscapeDataString(cidade.Trim())}" +
                         $"&units=metric&lang=pt_br&appid={chave}";

            using (HttpClient client = new HttpClient())
            {
                HttpResponseMessage resp = await client.GetAsync(url);

                if (resp.IsSuccessStatusCode)
                {
                    string json = await resp.Content.ReadAsStringAsync();
                    // Ele lê o conteúdo da string Json
                    JObject rascunho = JObject.Parse(json);
                    // Ele armazena o conteúdo da string em Json

                    if (rascunho["main"]?["temp"] == null ||
                        rascunho["weather"]?[0]?["icon"] == null ||
                        rascunho["name"] == null)
                        return null;

                    RemoverNulos(rascunho);

                    t = new()
                    {
                        DataConsulta = DateTime.Now,
                        Cidade = rascunho.Value<string>("name") ?? string.Empty,
                        lon = rascunho["coord"]?.Value<double?>("lon"),
                        lat = rascunho["coord"]?.Value<double?>("lat"),
                        weather_id = rascunho["weather"]?[0]?.Value<int?>("id"),
                        description = rascunho["weather"]?[0]?.Value<string>("description") ?? string.Empty,
                        icon = rascunho["weather"]?[0]?.Value<string>("icon") ?? string.Empty,
                        @base = rascunho.Value<string>("base") ?? string.Empty,
                        temp = rascunho["main"]?.Value<double?>("temp"),
                        feels_like = rascunho["main"]?.Value<double?>("feels_like"),
                        temp_min = rascunho["main"]?.Value<double?>("temp_min"),
                        temp_max = rascunho["main"]?.Value<double?>("temp_max"),
                        pressure = rascunho["main"]?.Value<int?>("pressure"),
                        humidity = rascunho["main"]?.Value<int?>("humidity"),
                        sea_level = rascunho["main"]?.Value<int?>("sea_level"),
                        grnd_level = rascunho["main"]?.Value<int?>("grnd_level"),
                        visibility = rascunho.Value<int?>("visibility"),
                        wind_speed = rascunho["wind"]?.Value<double?>("speed"),
                        wind_deg = rascunho["wind"]?.Value<int?>("deg"),
                        wind_gust = rascunho["wind"]?.Value<double?>("gust"),
                        clouds_all = rascunho["clouds"]?.Value<int?>("all"),
                        data_observacao = ConverterData(rascunho.Value<long?>("dt")),
                        timezone = rascunho.Value<int?>("timezone"),
                        country = rascunho["sys"]?.Value<string>("country") ?? string.Empty,
                        sys_type = rascunho["sys"]?.Value<int?>("type"),
                        sys_id = rascunho["sys"]?.Value<int?>("id"),
                        sunrise = ConverterData(rascunho["sys"]?.Value<long?>("sunrise")),
                        sunset = ConverterData(rascunho["sys"]?.Value<long?>("sunset")),
                        id_openweather = rascunho.Value<int?>("id"),
                        cod = rascunho.Value<int?>("cod"),
                        dados_json = rascunho.ToString(Formatting.None)
                    };
                }
            }

            return t;
        }

        static DateTime? ConverterData(long? segundos)
        {
            if (segundos == null)
                return null;

            return DateTimeOffset.FromUnixTimeSeconds(segundos.Value).LocalDateTime;
        }

        static void RemoverNulos(JToken token)
        {
            if (token is JObject objeto)
            {
                foreach (JProperty propriedade in objeto.Properties().ToList())
                {
                    if (propriedade.Value.Type == JTokenType.Null)
                        propriedade.Remove();
                    else
                        RemoverNulos(propriedade.Value);
                }
            }
            else if (token is JArray array)
            {
                foreach (JToken item in array.ToList())
                    RemoverNulos(item);
            }
        }
    }
}
