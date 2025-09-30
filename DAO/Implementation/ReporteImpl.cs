using System;
using System.Data;
using DAO.Interfaces;
using DAO.Model;
using MySql.Data.MySqlClient;

namespace DAO.Implementation
{
    public class ReporteImpl : Database, IReporte
    {
        /// <summary>
        /// Genera un reporte de productos vendidos y sus cantidades en un rango de fechas.
        /// </summary>
        /// <param name="FechaInicio">Fecha de inicio del rango.</param>
        /// <param name="FechaFin">Fecha de fin del rango.</param>
        /// <returns>DataTable con los productos y la cantidad vendida.</returns>
        public DataTable GenerarReporte3(DateTime FechaInicio, DateTime FechaFin)
        {
            // Consulta SQL para obtener el nombre del producto y la cantidad vendida en el rango de fechas
            string query = @"
                SELECT p.nombre AS Producto, SUM(d.cantidad) AS CantidadVendida
                FROM detalle d
                JOIN venta v ON d.idVenta = v.id
                JOIN producto p ON d.idProducto = p.id
                WHERE v.fecha >= @FechaInicio AND v.fecha <= @FechaFin
                GROUP BY p.nombre
                ORDER BY CantidadVendida DESC";

            // Crear el comando y asignar los parámetros
            MySqlCommand command = CreateBasicCommand(query);
            command.Parameters.AddWithValue("@FechaInicio", FechaInicio);
            command.Parameters.AddWithValue("@FechaFin", FechaFin);

            try
            {
                // Ejecutar el comando y obtener los resultados en un DataTable
                DataTable dataTable = ExecuteDataTableCommand(command);

                // Agregar una columna para el índice de enumeración
                DataColumn indexColumn = new DataColumn("No", typeof(int));
                dataTable.Columns.Add(indexColumn);

                // Asignar el índice de enumeración automáticamente
                int index = 1;
                foreach (DataRow row in dataTable.Rows)
                {
                    row["No"] = index++;
                }

                return dataTable;
            }
            catch (Exception ex)
            {
               
                throw new Exception("Error al generar el reporte de productos vendidos: " + ex.Message);
            }
        }
    }
}
