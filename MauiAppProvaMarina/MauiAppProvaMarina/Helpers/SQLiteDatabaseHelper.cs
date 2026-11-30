using MauiAppProvaMarina.Models;
using SQLite;
using System.Globalization;
using System.Text;

namespace MauiAppProvaMarina.Helpers
{
    public class SQLiteDatabaseHelper
    {
        readonly SQLiteAsyncConnection _conn;

        public SQLiteDatabaseHelper(string path)
        {
            _conn = new SQLiteAsyncConnection(path);
            _conn.CreateTableAsync<Tempo>().Wait();
        }

        public Task<int> Insert(Tempo t)
        {
            return _conn.InsertAsync(t);
        }

        public Task<List<Tempo>> Select()
        {
            return _conn.Table<Tempo>()
                .OrderByDescending(t => t.DataConsulta)
                .ToListAsync();
        }

        public async Task<List<Tempo>> Search(string cidade, DateTime inicio, DateTime fim)
        {
            const string sql = "SELECT * FROM Tempo WHERE DataConsulta BETWEEN ? AND ? ORDER BY DataConsulta DESC";
            List<Tempo> tempos = await _conn.QueryAsync<Tempo>(sql, inicio, fim);

            if (string.IsNullOrWhiteSpace(cidade))
                return tempos;

            string termo = Normalizar(cidade);
            return tempos.Where(t => Normalizar(t.Cidade ?? string.Empty).Contains(termo)).ToList();
        }

        static string Normalizar(string texto)
        {
            string decomposto = texto.Normalize(NormalizationForm.FormD);
            StringBuilder resultado = new();

            foreach (char caractere in decomposto)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(caractere) != UnicodeCategory.NonSpacingMark)
                    resultado.Append(caractere);
            }

            return resultado.ToString().ToLowerInvariant();
        }

        public Task<int> Delete(int id)
        {
            return _conn.Table<Tempo>().DeleteAsync(t => t.Id == id);
        }
    }
}
