using System;
using System.Windows.Forms;
using Entidades;
using Logica;

namespace Almacen_Usuarios
{
    public partial class FrmDatosUsuarios : Form
    {
        private UsuarioManejador _usuarioManejador;
        public FrmDatosUsuarios()
        {
            InitializeComponent();
            _usuarioManejador = new UsuarioManejador();

            if(FrmUsuarios.usuario.Id != 0) 
            {
                TxtNombre.Text = FrmUsuarios.usuario.NombreUsuario;
                TxtEmail.Text = FrmUsuarios.usuario.Email;
                TxtClave.Text = FrmUsuarios.usuario.Clave;
            }
        }


        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtNombre.Text) || string.IsNullOrWhiteSpace(TxtClave.Text) || string.IsNullOrWhiteSpace(TxtEmail.Text))
            {
                MessageBox.Show("Por favor, complete todos los campos.", "Campos incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (FrmUsuarios.usuario.Id == 0)
            {
                _usuarioManejador.RegistrarUsuario(new Usuario(0, TxtNombre.Text.ToString(), TxtClave.Text.ToString(), TxtEmail.Text.ToString()));
            }
            else
            {
                if (string.IsNullOrEmpty(TxtNombre.Text) || string.IsNullOrEmpty(TxtClave.Text) || string.IsNullOrEmpty(TxtEmail.Text))
                {
                    MessageBox.Show("Por favor, complete todos los campos.", "Campos incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                _usuarioManejador.ModificarUsuario(new Usuario(FrmUsuarios.usuario.Id, TxtNombre.Text, TxtClave.Text, TxtEmail.Text));
            }
            Close();
        }


        private void BtnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
