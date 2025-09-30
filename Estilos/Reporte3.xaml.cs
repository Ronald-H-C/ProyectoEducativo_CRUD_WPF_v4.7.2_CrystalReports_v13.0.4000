using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using DAO.Model;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms.Integration; // Importante para integrar controles de Windows Forms

namespace Estilos
{
    public partial class Reporte3 : Window
    {
        public Reporte3()
        {
            InitializeComponent();
        }


        private void btnGenerarReporte_Click(object sender, RoutedEventArgs e)
        {
            
            if (!dtpFechaInicio.SelectedDate.HasValue && !dtpFechaFin.SelectedDate.HasValue)
            {
                lblNotificacion.Content = "Por favor, seleccione ambas fechas.";
                lblNotificacion.Visibility = Visibility.Visible;
                return; 
            }
            if (!dtpFechaInicio.SelectedDate.HasValue)
            {
                lblNotificacion.Content = "Por favor, seleccione la fecha de inicio.";
                lblNotificacion.Visibility = Visibility.Visible;
                return; 
            }
            if (!dtpFechaFin.SelectedDate.HasValue)
            {
                lblNotificacion.Content = "Por favor, seleccione la fecha de fin.";
                lblNotificacion.Visibility = Visibility.Visible;
                return; 
            }

            if (dtpFechaInicio.SelectedDate.Value > DateTime.Now)
            {
                lblNotificacion.Content = "La fecha de inicio no puede ser mayor a la fecha actual.";
                lblNotificacion.Visibility = Visibility.Visible;
                return; 
            }

            if (dtpFechaFin.SelectedDate.Value > DateTime.Now)
            {
                lblNotificacion.Content = "La fecha de fin no puede ser mayor a la fecha actual.";
                lblNotificacion.Visibility = Visibility.Visible;
                return; 
            }
            if (dtpFechaInicio.SelectedDate.Value > dtpFechaFin.SelectedDate.Value)
            {
                lblNotificacion.Content = "La fecha de inicio no puede ser mayor a la fecha de fin.";
                lblNotificacion.Visibility = Visibility.Visible;
                return; 
            }

            Reporte3Data.FechaInicio = dtpFechaInicio.SelectedDate.Value;
            Reporte3Data.FechaFin = dtpFechaFin.SelectedDate.Value;

            GenerarReporte3 r = new GenerarReporte3();
            r.Show();
            this.Close();
        }




        private void btnMinimize_Click(object sender, RoutedEventArgs e)
        {
           this.WindowState=WindowState.Minimized;
        }
        private void btnMaximize_Click(object sender, RoutedEventArgs e)
        {
            if (this.WindowState == WindowState.Normal)
            {
                this.WindowState = WindowState.Maximized;
            }
            else
            {
                this.WindowState = WindowState.Normal;
            }

        }
        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}


