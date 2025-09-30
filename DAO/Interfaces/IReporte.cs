using System;
using System.Collections.Generic;
using System.Data;
using DAO.Model;

namespace DAO.Interfaces
{
    internal interface IReporte 
    {
       
        DataTable GenerarReporte3(DateTime fechaInicio, DateTime fechaFin);
    }
}

