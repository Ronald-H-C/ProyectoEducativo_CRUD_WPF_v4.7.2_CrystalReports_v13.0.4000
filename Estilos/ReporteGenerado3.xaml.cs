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
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using System.Windows.Forms.Integration;
using CrystalDecisions.Windows.Forms;
using System.Data;
using DAO.Model;
using System.IO;
using DAO.Implementation;

namespace Estilos
{
    /// <summary>
    /// Lógica de interacción para GenerarReporte3.xaml
    /// </summary>
    public partial class GenerarReporte3 : Window
    {
        public GenerarReporte3()
        {
            InitializeComponent();
            try
            {
                // Crear una instancia del CrystalReportViewer
                CrystalReportViewer crystalReportViewer = new CrystalReportViewer();
                crystalReportViewer.ReportSource = null;

                // Crear una instancia de la clase de reporte que genera el DataTable
                ReporteImpl reporte = new ReporteImpl();
                
                // Obtener los datos para el rango de fechas seleccionado
                DataTable dataTable = reporte.GenerarReporte3(Reporte3Data.FechaInicio, Reporte3Data.FechaFin);

                // Verificar si hay filas en el DataTable antes de cargar el reporte
                if (dataTable.Rows.Count == 0)
                {
                    CustomMessageBox.Show("No hay datos para el rango de fechas seleccionado.");
                    windowsFormsHost.Child = crystalReportViewer;
                }

                // Crear una instancia del documento de reporte
                ReportDocument reportDocument = new ReportDocument();

                // Especificar la ruta del archivo .rpt
                string ruta = @"A:\PROGRAMACION\EXAMEN_CRUD\Examen4to\Estilos\CrystalReport3.rpt";
                if (!File.Exists(ruta))
                {
                    throw new FileNotFoundException("El archivo de reporte no se encuentra: " + ruta);
                }

                reportDocument.Load(ruta);
                reportDocument.SetDataSource(dataTable);
                // Establecer los parámetros del reporte
                reportDocument.SetParameterValue("user", Session.SessionUserName);

                // Asignar el DataTable como fuente de datos del reporte
              

                // Asignar el ReportDocument al visor de Crystal Reports
                crystalReportViewer.ReportSource = reportDocument;
               

                // Asignar el CrystalReportViewer al WindowsFormsHost
                windowsFormsHost.Child = crystalReportViewer;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar el reporte: {ex.Message}");
            }
        }

        private void btnMinimize_Click(object sender, RoutedEventArgs e)
        {
            this.WindowState = WindowState.Minimized;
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