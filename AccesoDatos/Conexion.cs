using System;
using System.Configuration;
using System.Data;
using MySql.Data.MySqlClient;//Libreria

namespace AccesoDatos
{
    public class Conexion
    {
        private string _connectionString;

        //CONSTRUCTOR
        public Conexion(string nombreCadenaConexion)
        {
            ConnectionStringSettings settings = ConfigurationManager.ConnectionStrings[nombreCadenaConexion]; //Configuramos la conexion
            if (settings == null || string.IsNullOrEmpty(settings.ConnectionString))
            {
                throw new InvalidOperationException("No se encontro a cadena de conexion........");
            }
            _connectionString = settings.ConnectionString; //Crea la configuracion de conexión
        }


        public string Comando(string q)  //Query
        {
            using (MySqlConnection con = new MySqlConnection(_connectionString)) //Crea la conexión
            {
                try
                {
                    using (MySqlCommand i = new MySqlCommand(q, con)) //Permite ejecutar la consulta
                    {
                        con.Open();
                        int filasAfectadas = i.ExecuteNonQuery(); //Devuelve filas afectadas
                        con.Close();
                        return $"Correcto, filas afectas: {filasAfectadas}";

                    }
                }
                catch (Exception ex)
                {
                    return $"Error en comando: {ex.Message}";
                }
            }
        }


        public DataSet Consultar(string q, string tabla)
        {
            DataSet ds = new DataSet();
            using (MySqlConnection con = new MySqlConnection(_connectionString)) //Crea la conexión
            {
                try
                {
                    using (MySqlDataAdapter da = new MySqlDataAdapter(q, con)) 
                    {
                        con.Open();
                        da.Fill(ds, tabla);
                        con.Close();
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error de consulta: {ex.Message}");
                }
                return ds;
            }
        }

    }
}
