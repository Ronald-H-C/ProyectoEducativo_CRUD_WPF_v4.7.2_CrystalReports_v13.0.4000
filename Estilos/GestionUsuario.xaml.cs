using DAO.Implementation;
using DAO.Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Estilos
{
    /// <summary>
    /// Lógica de interacción para GestionUsuario.xaml
    /// </summary>
    public partial class GestionUsuario : Window
    {
        public GestionUsuario()
        {
            InitializeComponent();
        }

        UsuarioImpl usuario;
        Usuario usuarioInsert;
        byte op;
        void SelectUsuario()
        {
            try
            {
                usuario = new UsuarioImpl();
                dgvTableU.ItemsSource = null;
                dgvTableU.ItemsSource = usuario.Select().DefaultView;
                dgvTableU.Columns[0].Visibility = Visibility.Collapsed;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        void EnableButtonsU()
        {
            btnInsertarU.IsEnabled = false;
            btnModificarU.IsEnabled = false;
            btnEliminarU.IsEnabled = false;
            btnGuardarU.IsEnabled = true;
            btnCancelarU.IsEnabled = true;
            txtCi.IsEnabled = true;
            txtNombreUsuario.IsEnabled = true;
            txtApellidoP.IsEnabled = true;
            txtApellidoM.IsEnabled = true;
            cmbSexo.IsEnabled = true;
            cmbRol.IsEnabled = true;
            txtCi.Focus();
        }

        void DisabledButtonsU()
        {
            btnInsertarU.IsEnabled = true;
            btnModificarU.IsEnabled = true;
            btnEliminarU.IsEnabled = true;
            btnGuardarU.IsEnabled = false;
            btnCancelarU.IsEnabled = false;
            txtCi.IsEnabled = false;
            txtNombreUsuario.IsEnabled = false;
            txtApellidoP.IsEnabled = false;
            txtApellidoM.IsEnabled = false;
            cmbSexo.IsEnabled = false;
            cmbRol.IsEnabled = false;
            txtCi.Clear();
            txtNombreUsuario.Clear();
            txtApellidoP.Clear();
            txtApellidoM.Clear();
            
        }

        private void btnInsertarU_Click(object sender, RoutedEventArgs e)
        {
            EnableButtonsU();
            this.op = 1;
        }

        private void btnModificarU_Click(object sender, RoutedEventArgs e)
        {
            EnableButtonsU();
            this.op = 2;
        }

        private void btnEliminarU_Click(object sender, RoutedEventArgs e)
        {
            if (usuarioInsert != null)
            {
                if (MessageBox.Show("Esta seguro de eliminar el registro", "Eliminar", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
                {
                    try
                    {
                        usuario = new UsuarioImpl();
                        DataRowView d = (DataRowView)dgvTableU.SelectedItem;
                        byte id = byte.Parse(d.Row.ItemArray[0].ToString());
                        usuarioInsert = usuario.Get(id);

                        if (usuario.Delete(usuarioInsert) > 0)
                        {
                            MessageBox.Show("Eliminacion realizada");
                            SelectUsuario();
                            DisabledButtonsU();
                        }
                        else
                        {
                            MessageBox.Show("Eliminacion no realizada");
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("Debe seleccionar un registro");
            }
        }

        private void btnGuardarU_Click(object sender, RoutedEventArgs e)
        {
            switch (op)
            {
                case 1:
                    string nombreUsuario = "";
                    string passwordInicial = "";
                    Random r = new Random();
                    do
                    {
                        nombreUsuario = txtNombreUsuario.Text + txtApellidoP.Text[0] + txtApellidoM.Text[0] + DateTime.Parse(dtpFecha.Text).Month + r.Next(9);
                    }
                    while (usuario.ExisteNombreUsuario(nombreUsuario));
                    /*
                    for (int i = 0; i < 7; i++)
                    {
                        passwordInicial += r.Next(9);
                    }*/
                    passwordInicial = txtCi.Text;
                    usuarioInsert = new Usuario(txtCi.Text, txtNombreUsuario.Text, txtApellidoP.Text, txtApellidoM.Text, DateTime.Parse(dtpFecha.Text), char.Parse(cmbSexo.Text), cmbRol.Text, nombreUsuario, usuario.GenerateMD5(passwordInicial), Session.SessionUserID);
                    UsuarioImpl usuarioI = new UsuarioImpl();

                    try
                    {
                        if (usuarioI.Insert(usuarioInsert) > 0)
                        {
                            MessageBox.Show("Insercion realizada");
                            SelectUsuario();
                            DisabledButtonsU();
                        }
                        else
                        {
                            MessageBox.Show("No");
                        }
                    }
                    catch
                    {
                        MessageBox.Show("Movimiento no ejecutado. Comuniquese con el soporte");
                    }
                    break;
                case 2:

                    usuarioInsert.Ci = txtCi.Text;
                    usuarioInsert.Nombres = txtNombreUsuario.Text;
                    usuarioInsert.PrimerApellido = txtApellidoP.Text;
                    usuarioInsert.SegundoApellido = txtApellidoM.Text;
                    usuarioInsert.FechaNacimiento = DateTime.Parse(dtpFecha.Text);
                    usuarioInsert.Sexo = char.Parse((cmbSexo.SelectedItem as ComboBoxItem).Content.ToString());
                    usuarioInsert.Rol = cmbRol.Text;

                    usuario = new UsuarioImpl();

                    try
                    {
                        if (usuario.Update(usuarioInsert) > 0)
                        {
                            MessageBox.Show("Modificacion realizada");
                            SelectUsuario();
                            DisabledButtonsU();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                    break;
            }
        }

        private void btnCancelarU_Click(object sender, RoutedEventArgs e)
        {
            DisabledButtonsU();
        }

        private void dgvTableU_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgvTableU.SelectedItem != null && dgvTableU.Items.Count > 0)
            {
                try
                {
                    DataRowView d = (DataRowView)dgvTableU.SelectedItem;
                    byte id = byte.Parse(d.Row.ItemArray[0].ToString());
                    usuario = new UsuarioImpl();
                    usuarioInsert = usuario.Get(id);

                    if (usuarioInsert != null)
                    {
                        txtCi.Text = usuarioInsert.Ci;
                        txtNombreUsuario.Text = usuarioInsert.Nombres;
                        txtApellidoP.Text = usuarioInsert.PrimerApellido;
                        txtApellidoM.Text = usuarioInsert.SegundoApellido;
                        dtpFecha.Text = usuarioInsert.FechaNacimiento.ToString();
                        cmbSexo.Text = usuarioInsert.Sexo.ToString();
                        cmbRol.Text = usuarioInsert.Rol;
                    }

                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }

            }
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            SelectUsuario();
        }

        private void btnVolver_Click(object sender, RoutedEventArgs e)
        {
            MainWindow m = new MainWindow();
            m.Show();
            this.Close();
        }
    }
}
