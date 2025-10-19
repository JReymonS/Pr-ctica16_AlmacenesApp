using Entidades;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Almacen_Usuarios
{
    public partial class Menu_Principal : Form
    {
        private Usuario _usuario;
        public Menu_Principal(Usuario usuario)
        {
            InitializeComponent();
            _usuario= usuario;
        }

        private void Menu_Principal_Load(object sender, EventArgs e)
        {
            LblUsuario.Text = _usuario.NombreUsuario;
            productoToolStripMenuItem.Enabled = false;
            usuarioToolStripMenuItem.Enabled = false;
            salirToolStripMenuItem.Enabled = true;

            foreach(var permiso in _usuario.Permisos) 
            {
                if(permiso.NombreModulo.Equals("productos", StringComparison.OrdinalIgnoreCase))
                {
                    productoToolStripMenuItem.Enabled = permiso.PermisoLeerAbrir;
                }
                else if (permiso.NombreModulo.Equals("usuarios", StringComparison.OrdinalIgnoreCase))
                {
                    usuarioToolStripMenuItem.Enabled = permiso.PermisoLeerAbrir;
                }
            }
        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void productoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Módulo de Productos", "Productos", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void usuarioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmUsuarios fmrU = new FrmUsuarios(_usuario);
            fmrU.MdiParent = this;
            fmrU.Show();
        }
    }
}
