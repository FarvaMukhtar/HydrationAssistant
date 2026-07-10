using System.IO;
using Microsoft.Data.Sqlite;
using HydrationAssistant.Models;

namespace HydrationAssistant.Services
{
    /// <summary>Stores reminder history in a local SQLite database (requirement 10).</summary>
    public sealed class HistoryService : IHistoryService
    {
        private readonly string _connectionString;

        public HistoryService(string appDataDir)
        {
            Directory.CreateDirectory(appDataDir);
            var dbPath = Path.Combine(appDataDir, "history.db");
            _connectionString = new SqliteConnectionStringBuilder
            {
                DataSource = dbPath
            }.ToString();
        }

        public void Initialize()
        {
            using var con = new SqliteConnection(_connectionString);
            con.Open();
            using var cmd = con.CreateCommand();
            cmd.CommandText = @"
                CREATE TABLE IF NOT EXISTS ReminderHistory (
                    Id          INTEGER PRIMARY KEY AUTOINCREMENT,
                    FiredAt     TEXT NOT NULL,
                    Answer      TEXT NOT NULL,
                    RespondedAt TEXT,
                    Note        TEXT
                );";
            cmd.ExecuteNonQuery();
        }

        public async Task LogAsync(DateTime firedAt, string answer, string? note = null)
        {
            await using var con = new SqliteConnection(_connectionString);
            await con.OpenAsync();
            var cmd = con.CreateCommand();
            cmd.CommandText = @"INSERT INTO ReminderHistory (FiredAt, Answer, RespondedAt, Note)
                                VALUES ($fired, $ans, $resp, $note);";
            cmd.Parameters.AddWithValue("$fired", firedAt.ToString("o"));
            cmd.Parameters.AddWithValue("$ans", answer);
            cmd.Parameters.AddWithValue("$resp", DateTime.UtcNow.ToString("o"));
            cmd.Parameters.AddWithValue("$note", (object?)note ?? DBNull.Value);
            await cmd.ExecuteNonQueryAsync();
        }

        public async Task<IReadOnlyList<ReminderRecord>> GetRecentAsync(int limit = 50)
        {
            var list = new List<ReminderRecord>();
            await using var con = new SqliteConnection(_connectionString);
            await con.OpenAsync();
            var cmd = con.CreateCommand();
            cmd.CommandText = @"SELECT Id, FiredAt, Answer, RespondedAt, Note
                                FROM ReminderHistory
                                ORDER BY Id DESC
                                LIMIT $limit;";
            cmd.Parameters.AddWithValue("$limit", limit);

            await using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                list.Add(new ReminderRecord
                {
                    Id = reader.GetInt64(0),
                    FiredAt = ParseDate(reader.GetString(1)) ?? DateTime.MinValue,
                    Answer = reader.GetString(2),
                    RespondedAt = reader.IsDBNull(3) ? null : ParseDate(reader.GetString(3)),
                    Note = reader.IsDBNull(4) ? null : reader.GetString(4)
                });
            }
            return list;
        }

        public async Task<int> GetTodayCountAsync(string answer)
        {
            await using var con = new SqliteConnection(_connectionString);
            await con.OpenAsync();
            var cmd = con.CreateCommand();
            cmd.CommandText = @"SELECT COUNT(*) FROM ReminderHistory
                                WHERE Answer = $ans
                                AND date(FiredAt) = date('now','localtime');";
            cmd.Parameters.AddWithValue("$ans", answer);
            var result = await cmd.ExecuteScalarAsync();
            return Convert.ToInt32(result ?? 0);
        }

        private static DateTime? ParseDate(string s)
            => DateTime.TryParse(s, null, System.Globalization.DateTimeStyles.RoundtripKind, out var d)
                ? d
                : null;
    }
}
