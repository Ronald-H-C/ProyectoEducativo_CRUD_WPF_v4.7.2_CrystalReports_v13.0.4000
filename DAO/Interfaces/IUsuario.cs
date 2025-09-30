using DAO.Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAO.Interfaces
{
    internal interface IUsuario: IDao<Usuario>
    {
        Usuario Get(byte id);
        bool ExisteNombreUsuario(string nombreUsuario);
        string GenerateMD5(string input);

        DataTable Login(string username, string password);
        int VerificarCambiarContrasena(string contrasenaActual, string nuevaContrasena, string confirmarContrasena);
        bool EsContrasenaSegura(string contrasena);
    }
}
