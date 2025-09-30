using System;
using System.Collections.Generic;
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
using DAO.Model;
using DAO.Implementation;
using System.Data;

namespace Estilos
{
    /// <summary>
    /// Lógica de interacción para Login.xaml
    /// </summary>
    public partial class Login : Window
    {
        public Login()
        {
            InitializeComponent();
        }

        private void IniciarSesion_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                UsuarioImpl usuario = new UsuarioImpl();
                DataTable data = usuario.Login(txtUsuario.Text, pbPassword.Password);
                
                if (data.Rows.Count > 0)
                {
                    Session.SessionUserID = byte.Parse(data.Rows[0][0].ToString());
                    Session.SessionUserName = data.Rows[0][3].ToString();
                    Session.SessionRole = data.Rows[0][2].ToString();
                    Session.SessionFullName = data.Rows[0][1].ToString();
                    
                    if (Session.SessionRole == "Administrador")
                    {
                        MainWindow m = new MainWindow();
                        m.Show();
                    }
                    else
                    {
                        Cajero c =  new Cajero();
                        c.Show();
                    }
                    this.Visibility = Visibility.Hidden;
                }
                else
                {
                    lblErrorMessage.Content = "Usuario y/o Contrasena incorrectos";
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
           
            Application.Current.Shutdown();
        }

    }

       
}

