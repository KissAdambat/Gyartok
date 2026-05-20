using System;
using MySqlConnector;

namespace Egyuttesek
{
    internal static class Connect
    {
        private const string ConnectionString = "Server=localhost;Database=vizsga;Uid=root;Pwd=;";

        public static MySqlConnection GetOpenConnection()
        {
            var conn = new MySqlConnection(ConnectionString);
            conn.Open();
            return conn;
        }

        public static int ExecuteNonQuery(string sql, params MySqlParameter[] parameters)
        {
            using (var conn = GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = sql;
                if (parameters != null && parameters.Length > 0)
                    cmd.Parameters.AddRange(parameters);
                return cmd.ExecuteNonQuery();
            }
        }

        public static MySqlDataReader ExecuteReader(string sql, params MySqlParameter[] parameters)
        {
            var conn = new MySqlConnection(ConnectionString);
            var cmd = conn.CreateCommand();
            cmd.CommandText = sql;
            if (parameters != null && parameters.Length > 0)
                cmd.Parameters.AddRange(parameters);
            conn.Open();
            return cmd.ExecuteReader(System.Data.CommandBehavior.CloseConnection);
        }
    }
}