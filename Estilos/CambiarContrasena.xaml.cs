using DAO.Implementation;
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

namespace Estilos
{
    /// <summary>
    /// Lógica de interacción para CambiarContrasena.xaml
    /// </summary>
    public partial class CambiarContrasena : Window
    {
        public CambiarContrasena()
        {
            InitializeComponent();
        }

        private void btnCancelar_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void btnGuardar_Click(object sender, RoutedEventArgs e)
        {
            UsuarioImpl usuario = new UsuarioImpl();
            string contrasenaActual = PasswordActualBox.Password;
            string nuevaContrasena = NuevaPasswordBox.Password;
            string confirmarContrasena = ConfirmarPasswordBox.Password;
            string mensaje = "";
            bool est = false;
            // Llamamos al método para verificar las contraseñas
            switch (usuario.VerificarCambiarContrasena(contrasenaActual, nuevaContrasena, confirmarContrasena))
            {
                case 1:
                    mensaje = "La contraseña actual es incorrecta";
                    break;

                case 2:
                    mensaje = "La nueva contraseña no cumple con los requisitos de seguridad";
                    break;

                case 3:
                    mensaje = "Las contraseñas no coinciden";
                    break;

                case 4:
                    mensaje = "Contraseña cambiada exitosamente";
                    est = true;
                    break;
            }
            
            MessageBox.Show(mensaje);
            if(est)
            {
                Login l = new Login();
                this.Close();
                l.Show();

            }
        }
    }
}
