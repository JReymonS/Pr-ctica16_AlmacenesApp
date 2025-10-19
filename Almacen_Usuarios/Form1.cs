using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Windows.Forms;
using Logica;

namespace Almacen_Usuarios
{
    public partial class FrmLogin : Form
    {
        private UsuarioManejador _usuarioManejador;
        public FrmLogin()
        {
            InitializeComponent();
            _usuarioManejador = new UsuarioManejador();
        }

        private void BtnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void BtnIngresar_Click(object sender, EventArgs e)
        {
            string usuario = TxtUsuario.Text;
            string clave = TxtPassword.Text;

            var resultado = _usuarioManejador.ValidarLogin(usuario, clave);

            if (resultado.EsValido) 
            {
                Menu_Principal menuPrincial = new Menu_Principal(resultado.UsuarioEncontrado);
                menuPrincial.ShowDialog();
                this.Close();
            }
            else
            {
                MessageBox.Show(resultado.Mensaje, "Error en Login", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
