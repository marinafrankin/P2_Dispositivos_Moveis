using SQLite;

namespace MauiAppProvaMarina.Models
{
    public class Tempo
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public DateTime DataConsulta { get; set; }
        public string Cidade { get; set; } = string.Empty;

        public double? lon { get; set; }
        public double? lat { get; set; }
        public int? weather_id { get; set; }
        public string description { get; set; } = string.Empty;
        public string icon { get; set; } = string.Empty;
        public string @base { get; set; } = string.Empty;
        public double? temp { get; set; }
        public double? feels_like { get; set; }
        public double? temp_min { get; set; }
        public double? temp_max { get; set; }
        public int? pressure { get; set; }
        public int? humidity { get; set; }
        public int? sea_level { get; set; }
        public int? grnd_level { get; set; }
        public int? visibility { get; set; }
        public double? wind_speed { get; set; }
        public int? wind_deg { get; set; }
        public double? wind_gust { get; set; }
        public int? clouds_all { get; set; }
        public DateTime? data_observacao { get; set; }
        public int? timezone { get; set; }
        public string country { get; set; } = string.Empty;
        public int? sys_type { get; set; }
        public int? sys_id { get; set; }
        public DateTime? sunrise { get; set; }
        public DateTime? sunset { get; set; }
        public int? id_openweather { get; set; }
        public int? cod { get; set; }
        public string dados_json { get; set; } = string.Empty;

        [Ignore]
        public string IconeUrl => $"https://openweathermap.org/img/wn/{icon}@2x.png";
    }
}
