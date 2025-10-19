using Entidades;
using System.Data;

namespace AccesoDatos
{
    public class UsuarioAccesoDatos
    {
        private Conexion _conexion;
        private const string ConnectionStringName = "MySQLConexion"; //Trae la cadena de conexion

        public UsuarioAccesoDatos()
        {
            _conexion = new Conexion(ConnectionStringName);
        }

        public DataSet ValdarCredenciales(string nombreUsuario, string clave) 
        {
            string query = $"SELECT\r\n    u.Id AS ID_Usuario,\r\n    u.NombreUsuario,\r\n    u.Email,\r\n    m.nombre AS Nombre_Modulo,\r\n    up.permiso_escritura AS Permiso_Escritura,\r\n    up.permiso_leer_abrir AS Permiso_Leer_Abrir\r\nFROM\r\n    usuarios u\r\nJOIN\r\n    usuarios_permisos up ON u.Id = up.usuario_id\r\nJOIN\r\n    modulos m ON up.modulo_id = m.id\r\nWHERE\r\n    u.NombreUsuario = '{nombreUsuario}' AND u.Clave = '{clave}'\r\nORDER BY\r\n    u.NombreUsuario, m.nombre;";
            return _conexion.Consultar(query, "usuarios");
        }

        public DataSet MostrarUsuarios(string nombreUsuario) 
        {
            string query = $"SELECT * FROM v_Usuarios WHERE NombreUsuario like '%{nombreUsuario}%'; ";
            return _conexion.Consultar(query, "v_Usuarios");
        }

        public void InsertarUsuario(Usuario usuario) 
        {
            string query = $"CALL p_InsertarUsuario('{usuario.NombreUsuario}','{usuario.Clave}','{usuario.Email}')";
            _conexion.Comando(query);
        }

        public void EliminarUsuario(int id) 
        {
            string query = $"DELETE FROM usuarios WHERE Id={id}";
            _conexion.Comando(query);
        }

        public void ModificarUsuario(Usuario usuario) 
        {
            string query = $"UPDATE usuarios SET NombreUsuario = '{usuario.NombreUsuario}',Clave = '{usuario.Clave}', Email = '{usuario.Email}' WHERE Id = {usuario.Id}";
            _conexion.Comando(query);
        }
    }
}
