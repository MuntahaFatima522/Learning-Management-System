using MySql.Data.MySqlClient;
using Org.BouncyCastle.Tls;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DbFinal.BL
{
    internal class DatabaseHelper
    {
        private String serverName = "127.0.0.1";
        private String port = "3306";
        private String databaseName = "finalprojectdb";
        private String databaseUser = "root";
        private String databasePassword = "1234567890-=1234567890-=";

        private DatabaseHelper() { }

        private static DatabaseHelper _instance;
        public static DatabaseHelper Instance
        {
            get
            {
                if (_instance == null)
                    _instance = new DatabaseHelper();
                return _instance;
            }
        }
        public MySqlConnection getConnection()
        {
            string connectionString = $"server={serverName};port={port};user={databaseUser};database ={databaseName}; password ={databasePassword}; SslMode = Required; ";
            var connection = new MySqlConnection(connectionString);
            connection.Open();
            return connection;
        }

        public MySqlDataReader getData(string query)
        {
            using (var connection = getConnection())
            {
                using (var command = new MySqlCommand(query, getConnection()))
                {
                    return command.ExecuteReader();
                }
            }

        }

        public int Update(string query)
        {
            using (var connection = getConnection())
            {
                using (var command = new MySqlCommand(query, getConnection()))
                {
                    return command.ExecuteNonQuery();
                }
            }

        }
        public object GetScalarValue(string query)
        {
            using (var connection = getConnection())
            {
                using (var command = new MySqlCommand(query, connection))
                {
                    object result = command.ExecuteScalar();
                    return result != null && result != DBNull.Value ? result : null;
                }
            }
        }

        public int GetScalarValueAsInt(string query)
        {
            object result = GetScalarValue(query);
            return result != null ? Convert.ToInt32(result) : 0;
        }

        public DataTable GetDataTable(string query)
        {
            DataTable dt = new DataTable();
            using (var connection = getConnection())
            {
                using (var command = new MySqlCommand(query, connection))
                {
                    using (var adapter = new MySqlDataAdapter(command))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
            return dt;
        }

        public (MySqlConnection, MySqlTransaction) BeginTransaction()
        {
            var connection = getConnection();
            var transaction = connection.BeginTransaction();
            return (connection, transaction);
        }

        public int ExecuteNonQueryInTransaction(string query, Dictionary<string, object> parameters, MySqlConnection connection, MySqlTransaction transaction)
        {
            using (var command = new MySqlCommand(query, connection, transaction))
            {
                foreach (var param in parameters)
                {
                    command.Parameters.AddWithValue(param.Key, param.Value);
                }
                return command.ExecuteNonQuery();
            }
        }
        public int UpdateWithParameters(string query, Dictionary<string, object> parameters)
        {
            using (var connection = getConnection())
            {
                using (var command = new MySqlCommand(query, connection))
                {
                    foreach (var param in parameters)
                    {
                        command.Parameters.AddWithValue(param.Key, param.Value);
                    }
                    return command.ExecuteNonQuery();
                }
            }
        }
    }
    }


