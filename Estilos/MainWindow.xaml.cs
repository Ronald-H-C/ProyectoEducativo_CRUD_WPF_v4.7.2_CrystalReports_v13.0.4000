using System;
using System.Collections.Generic;
using System.Data.SqlClient;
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
using System.Windows.Navigation;
using System.Windows.Shapes;
using MySql.Data.MySqlClient;
using System.Collections;
using MySqlX.XDevAPI.Relational;
using System.Windows.Controls.Primitives;
using DAO.Model;
using DAO.Implementation;
using DAO.Interfaces;
using System.Security.Cryptography;

namespace Estilos
{
    /// <summary>
    /// Lógica de interacción para MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
       
        private void CambiarContrasena_Click(object sender, RoutedEventArgs e)
        {
            CambiarContrasena c = new CambiarContrasena();
            c.Show();
            this.Close();
        }
        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            lblMensaje.Content = $"Bienvenido {Session.SessionFullName}";
        }

        private void btnGestionarUsuarios_Click(object sender, RoutedEventArgs e)
        {
            GestionUsuario g = new GestionUsuario();
            g.Show();
            this.Close();
        }

        private void MenuButton_Click(object sender, RoutedEventArgs e)
        {

        }
        
        private void btnReporte3_Click(object sender, RoutedEventArgs e)
        {
            Reporte3 reportForm = new Reporte3();
            reportForm.ShowDialog();
        }
    }
}
