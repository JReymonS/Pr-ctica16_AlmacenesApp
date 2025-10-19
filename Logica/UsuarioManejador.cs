using AccesoDatos;
using Entidades;
using System;
using System.Data;
using System.Windows.Forms;

namespace Logica
{
    public class UsuarioManejador
    {
        public UsuarioAccesoDatos _usuarioAccesoDatos;
        public UsuarioManejador()
        {
            _usuarioAccesoDatos = new UsuarioAccesoDatos();
        }


        public(bool EsValido, string Mensaje, Usuario UsuarioEncontrado) ValidarLogin(string usuario, string clave)  //Metodo con tupla.
        {
            if(string.IsNullOrWhiteSpace(usuario) || string.IsNullOrWhiteSpace(clave)) 
            {
                return (false, "Por favor, ingrese el nombre de usuario y contraseña", null);
            }

            DataSet ds = _usuarioAccesoDatos.ValdarCredenciales(usuario, clave);
            if(ds.Tables.Count >0 && ds.Tables[0].Rows.Count >=1) 
            {
                DataTable dt = ds.Tables[0];
                Usuario user = new Usuario(0,"","","");

                foreach (DataRow row in dt.Rows)
                {
                    if (user.Id == 0)
                    {
                        user.Id = Convert.ToInt32(row["Id_Usuario"]);
                        user.NombreUsuario = row["NombreUsuario"].ToString();
                        user.Email = row["Email"].ToString();
                    }

                    Permisos permisos = new Permisos //Crea el objeto y lo llena.
                    {
                        NombreModulo = row["Nombre_Modulo"].ToString(),
                        PermisoEscritura = Convert.ToBoolean(row["Permiso_escritura"]),
                        PermisoLeerAbrir = Convert.ToBoolean(row["Permiso_leer_abrir"])
                    };

                    user.Permisos.Add(permisos);
                }
                return (true, "Inicio de sesion exitoso", user);
            }
            else 
            {
                return (false, "Credenciales incorrectas. Verifica usuario y contraseña", null);
            }
        }


        public void LlenarDataGridUsuarios(DataGridView DtgDatos, string nombreUsuario)
        {
            DtgDatos.Columns.Clear();
            DtgDatos.DataSource=_usuarioAccesoDatos.MostrarUsuarios(nombreUsuario).Tables[0];
            DtgDatos.Columns["Id"].Visible = false;
        }


        public void RegistrarUsuario(Usuario usuario)
        {
            _usuarioAccesoDatos.InsertarUsuario(usuario);
        }


        public void EliminarUsuario(int id)
        {
            _usuarioAccesoDatos.EliminarUsuario(id);
        }


        public void ModificarUsuario(Usuario usuario)
        {
            _usuarioAccesoDatos.ModificarUsuario(usuario);
        }
    }
}
