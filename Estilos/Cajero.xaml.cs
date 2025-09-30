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
using DAO.Implementation;
using DAO.Model;

namespace Estilos
{
    /// <summary>
    /// Lógica de interacción para Cajero.xaml
    /// </summary>
    public partial class Cajero : Window
    {
        public Cajero()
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

        private void MenuButton_Click(object sender, RoutedEventArgs e)
        {

        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            lblMensaje.Content = $"Bienvenido {Session.SessionFullName}";
        }

       
        private void btnReporte3_Click(object sender, RoutedEventArgs e)
        {
            Reporte3 reportForm = new Reporte3();
            reportForm.ShowDialog();
        }
    }
}
