using Entidades;
using Logica;
using System;
using System.Windows.Forms;

namespace Almacen_Usuarios
{
    public partial class FrmUsuarios : Form
    {
        int fila=0;
        public static Usuario usuario = new Usuario(0,"","",""); //Usuario para elimiar o modificar.

        private Usuario _usuario;
        private UsuarioManejador _usuarioManejador;
        public FrmUsuarios(Usuario usuario)
        {
            InitializeComponent();
            _usuario = usuario;
            _usuarioManejador = new UsuarioManejador();
        }


        private void FrmUsuarios_Load(object sender, EventArgs e)
        {
            BtnAgregar.Enabled = false;
            BtnEliminar.Enabled = false;
            BtnModificar.Enabled = false;
            
            foreach(var permiso in _usuario.Permisos) 
            {
                if(permiso.NombreModulo.Equals("usuarios", StringComparison.OrdinalIgnoreCase))
                {
                    BtnAgregar.Enabled = permiso.PermisoEscritura;
                    BtnEliminar.Enabled = permiso.PermisoEscritura;
                    BtnModificar.Enabled = permiso.PermisoEscritura;
                }
            }
        }


        private void BtnBuscar_Click(object sender, EventArgs e)
        {
            _usuarioManejador.LlenarDataGridUsuarios(DtgDatos, TxtNombre.Text.ToString().ToLower());
        }


        private void BtnAgregar_Click(object sender, EventArgs e)
        {
            usuario.Id = 0;
            usuario.NombreUsuario = "";
            usuario.Email = "";
            usuario.Clave = "";
            FrmDatosUsuarios frmAU = new FrmDatosUsuarios();
            frmAU.ShowDialog();
            DtgDatos.Columns.Clear();
        }


        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (usuario.Id != 0)
            {
                var rs = MessageBox.Show($"¿Esta seguro de eliminar al usuario: '{usuario.NombreUsuario}'?", "¡ATENCIÓN!", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (rs == DialogResult.Yes)
                {
                    _usuarioManejador.EliminarUsuario(usuario.Id);
                    _usuarioManejador.LlenarDataGridUsuarios(DtgDatos, TxtNombre.Text.ToString().ToLower());
                    usuario.Id = 0;
                    usuario.NombreUsuario = "";
                    usuario.Email = "";
                    usuario.Clave = "";
                }
                else
                {
                    usuario.Id = 0;
                    usuario.NombreUsuario = "";
                    usuario.Email = "";
                    usuario.Clave = "";
                    DtgDatos.Columns.Clear();

                }
            }
            else
            {
                MessageBox.Show("Seleccione un usuario para eliminar.", "¡ATENCIÓN!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }


        private void BtnModificar_Click(object sender, EventArgs e)
        {
            if(usuario.Id !=0) 
            {
                FrmDatosUsuarios frmAU = new FrmDatosUsuarios();
                frmAU.ShowDialog();
                DtgDatos.Columns.Clear();
                usuario.Id = 0;
                usuario.NombreUsuario = "";
                usuario.Email = "";
                usuario.Clave = "";
                DtgDatos.Columns.Clear();

            }
            else 
            {
                MessageBox.Show("Seleccione un usuario para modificar.", "¡ATENCIÓN!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }


        private void BtnRegresar_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        private void DtgDatos_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            fila = e.RowIndex;
        }

        private void DtgDatos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            usuario.Id = int.Parse(DtgDatos.Rows[fila].Cells[0].Value.ToString());
            usuario.NombreUsuario = DtgDatos.Rows[fila].Cells["NombreUsuario"].Value.ToString();
            usuario.Email = DtgDatos.Rows[fila].Cells["Email"].Value.ToString();
            usuario.Clave = DtgDatos.Rows[fila].Cells["Clave"].Value.ToString();
        }

       
    }
}
