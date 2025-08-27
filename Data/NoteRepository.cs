using System.Collections.Generic;
using System.Configuration;
using MySql.Data.MySqlClient;
using MvcMySqlSample.Models;

namespace MvcMySqlSample.Data
{
    public class NoteRepository
    {
        private readonly string _cs = ConfigurationManager.ConnectionStrings["MySqlConn"].ConnectionString;

        public IEnumerable<Note> GetAll()
        {
            var list = new List<Note>();
            using (var conn = new MySqlConnection(_cs))
            using (var cmd = new MySqlCommand("SELECT Id, Title, Body, CreatedAt FROM Notes ORDER BY CreatedAt DESC", conn))
            {
                conn.Open();
                using (var rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        list.Add(new Note
                        {
                            Id = rd.GetInt32("Id"),
                            Title = rd.GetString("Title"),
                            Body = rd.GetString("Body"),
                            CreatedAt = rd.GetDateTime("CreatedAt")
                        });
                    }
                }
            }
            return list;
        }

        public void Add(Note note)
        {
            using (var conn = new MySqlConnection(_cs))
            using (var cmd = new MySqlCommand("INSERT INTO Notes (Title, Body) VALUES (@t, @b)", conn))
            {
                cmd.Parameters.AddWithValue("@t", note.Title);
                cmd.Parameters.AddWithValue("@b", note.Body);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
