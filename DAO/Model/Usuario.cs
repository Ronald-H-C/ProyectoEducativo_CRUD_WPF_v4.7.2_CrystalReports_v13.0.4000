using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAO.Model
{
    public class Usuario : BaseClass
    {
        public short Id { get; set; }
        public string Ci { get; set; }
        public string Nombres { get; set; }
        public string PrimerApellido { get; set; }
        public string SegundoApellido { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public char Sexo { get; set; }
        public string Rol { get; set; }
        public string NombreUsuario { get; set; }
        public string Contrasenia { get; set; }

        public Usuario()
        {

        }

        // Constructor para obtener el usuario
        public Usuario(short id, string ci, string nombres, string primerApellido, string segundoApellido, DateTime fechaNacimiento, char sexo, string rol, string nombreUsuario, string contrasenia, byte estado, DateTime fechaRegistro, DateTime fechaActualizacion, byte idUsuario)
            : base(estado, fechaRegistro, fechaActualizacion, idUsuario)
        {
            Id = id;
            Ci = ci;
            Nombres = nombres;
            PrimerApellido = primerApellido;
            SegundoApellido = segundoApellido;
            FechaNacimiento = fechaNacimiento;
            Sexo = sexo;
            Rol = rol;
            NombreUsuario = nombreUsuario;
            Contrasenia = contrasenia;
            Estado = estado;
            FechaRegistro = fechaRegistro;
            FechaActualizacion = fechaActualizacion;
            IdUsuario = idUsuario;
        }

        // Constructor para insertar un nuevo usuario
        public Usuario(string ci, string nombres, string primerApellido, string segundoApellido, DateTime fechaNacimiento, char sexo, string rol, string nombreUsuario, string contrasenia, byte idUsuario)
            : base(idUsuario)
        {
            
            Ci = ci;
            Nombres = nombres;
            PrimerApellido = primerApellido;
            SegundoApellido = segundoApellido;
            FechaNacimiento = fechaNacimiento;
            Sexo = sexo;
            Rol = rol;
            NombreUsuario = nombreUsuario;
            Contrasenia = contrasenia;
        }
        public Usuario(byte id, string ci, string nombres, string primerApellido, string segundoApellido, DateTime fechaNacimiento, char sexo, string rol, string nombreUsuario, string contrasenia,byte estado, DateTime fechaRegistro, byte idUsuario)
            : base(estado, fechaRegistro, idUsuario)
        {
            Id = id;
            Ci = ci;
            Nombres = nombres;
            PrimerApellido = primerApellido;
            SegundoApellido = segundoApellido;
            FechaNacimiento = fechaNacimiento;
            Sexo = sexo;
            Rol = rol;
            NombreUsuario = nombreUsuario;
            Contrasenia = contrasenia;
        }
        // Constructor basado en el ID del usuario
        public Usuario(short id)
        {
            Id = id;
        }
    }

}
