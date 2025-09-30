using DAO.Interfaces;
using DAO.Model;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace DAO.Implementation
{
    public class UsuarioImpl: Database, IUsuario
    {
        public Usuario Get(byte id)
        {
            Usuario usuario = null;
            string query = @"SELECT * FROM usuario WHERE id = @id";

            MySqlCommand command = CreateBasicCommand(query);
            command.Parameters.AddWithValue("@id", id);

            try
            {
                DataTable dt = ExecuteDataTableCommand(command);

                if (dt.Rows.Count > 0)
                {
                    byte idUsuario = byte.Parse(dt.Rows[0]["id"].ToString());
                    string ci = dt.Rows[0]["ci"].ToString();
                    string nombres = dt.Rows[0]["nombres"].ToString();
                    string primerApellido = dt.Rows[0]["primerApellido"].ToString();
                    string segundoApellido = dt.Rows[0]["segundoApellido"].ToString();
                    DateTime fechaNacimiento = DateTime.Parse(dt.Rows[0]["fechaNacimiento"].ToString());
                    char sexo = char.Parse(dt.Rows[0]["sexo"].ToString());
                    string rol = dt.Rows[0]["rol"].ToString();
                    string nombreUsuario = dt.Rows[0]["nombreUsuario"].ToString();
                    string contrasenia = dt.Rows[0]["contrasenia"].ToString();
                    byte estado = byte.Parse(dt.Rows[0]["estado"].ToString());
                    DateTime fechaRegistro = DateTime.Parse(dt.Rows[0]["fechaRegistro"].ToString());
                    byte idUsuarioModificador = byte.Parse(dt.Rows[0]["idUsuario"].ToString());

                    usuario = new Usuario(idUsuario, ci, nombres, primerApellido, segundoApellido, fechaNacimiento, sexo, rol, nombreUsuario, contrasenia, estado, fechaRegistro, idUsuarioModificador);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return usuario;
        }

        public int Delete(Usuario t)
        {
            string query = @"UPDATE usuario 
                         SET estado = 0, fechaActualizacion = CURRENT_TIMESTAMP(), idUsuario = @idUsuario 
                         WHERE id = @id;";

            MySqlCommand command = CreateBasicCommand(query);
            command.Parameters.AddWithValue("@idUsuario", Session.SessionUserID);
            command.Parameters.AddWithValue("@id", t.Id);

            try
            {
                return ExecuteBasicCommand(command);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int Insert(Usuario t)
        {
            string query = @"INSERT INTO usuario (ci, nombres, primerApellido, segundoApellido, fechaNacimiento, sexo, rol, nombreUsuario, contrasenia, fechaRegistro, idUsuario)
                         VALUES (@ci, @nombres, @primerApellido, @segundoApellido, @fechaNacimiento, @sexo, @rol, @nombreUsuario, @contrasenia, CURRENT_TIMESTAMP(), @idUsuario);";

            MySqlCommand command = CreateBasicCommand(query);
            command.Parameters.AddWithValue("@ci", t.Ci);
            command.Parameters.AddWithValue("@nombres", t.Nombres);
            command.Parameters.AddWithValue("@primerApellido", t.PrimerApellido);
            command.Parameters.AddWithValue("@segundoApellido", t.SegundoApellido);
            command.Parameters.AddWithValue("@fechaNacimiento", t.FechaNacimiento);
            command.Parameters.AddWithValue("@sexo", t.Sexo);
            command.Parameters.AddWithValue("@rol", t.Rol);
            command.Parameters.AddWithValue("@nombreUsuario", t.NombreUsuario);
            command.Parameters.AddWithValue("@contrasenia", t.Contrasenia);
            command.Parameters.AddWithValue("@idUsuario", Session.SessionUserID);

            try
            {
                return ExecuteBasicCommand(command);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable Select()
        {
            string query = @"SELECT 
                            id AS idUsuario,
                            ci AS 'CI',
                            CONCAT(nombres, ' ', primerApellido, ' ', segundoApellido) AS 'Nombre Completo',
                            fechaNacimiento AS 'Fecha de Nacimiento',
                            sexo AS 'Sexo',
                            rol AS 'Rol',
                            nombreUsuario AS 'Usuario',
                            fechaRegistro AS 'Fecha de Registro'
                        FROM 
                            usuario
                        WHERE estado = 1;";

            MySqlCommand command = CreateBasicCommand(query);

            try
            {
                return ExecuteDataTableCommand(command);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int Update(Usuario t)
        {
            string query = @"UPDATE usuario 
                         SET 
                             ci = @ci,
                             nombres = @nombres,
                             primerApellido = @primerApellido,
                             segundoApellido = @segundoApellido,
                             fechaNacimiento = @fechaNacimiento,
                             sexo = @sexo,
                             rol = @rol,
                             fechaActualizacion = CURRENT_TIMESTAMP,
                             idUsuario = @idUsuario
                         WHERE 
                             id = @id";

            MySqlCommand command = CreateBasicCommand(query);
            command.Parameters.AddWithValue("@ci", t.Ci);
            command.Parameters.AddWithValue("@nombres", t.Nombres);
            command.Parameters.AddWithValue("@primerApellido", t.PrimerApellido);
            command.Parameters.AddWithValue("@segundoApellido", t.SegundoApellido);
            command.Parameters.AddWithValue("@fechaNacimiento", t.FechaNacimiento);
            command.Parameters.AddWithValue("@sexo", t.Sexo);
            command.Parameters.AddWithValue("@rol", t.Rol);
            command.Parameters.AddWithValue("@idUsuario", Session.SessionUserID);
            command.Parameters.AddWithValue("@id", t.Id);

            try
            {
                return ExecuteBasicCommand(command);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public bool ExisteNombreUsuario(string nombreUsuario)
        {
            
            query = "SELECT COUNT(*) FROM usuario WHERE nombreUsuario = @nombreUsuario";

            
            MySqlCommand command = CreateBasicCommand(query);
            command.Parameters.AddWithValue("@nombreUsuario", nombreUsuario);

            try
            {
                
                DataTable result = ExecuteDataTableCommand(command);

                if (result.Rows.Count > 0)
                {
                    int count = Convert.ToInt32(result.Rows[0][0]);
                    return count > 0;
                }
                return false;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al verificar el nombre de usuario", ex);
            }
        }

        public string GenerateMD5(string input)
        {
            using (MD5 md5 = MD5.Create())
            {
                
                byte[] hashBytes = md5.ComputeHash(Encoding.UTF8.GetBytes(input));

                return BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
            }
        }

        public DataTable Login(string username, string password)
        {
            query = @"SELECT id, 
       CONCAT(nombres, ' ', primerApellido, ' ', segundoApellido) AS nombreCompleto, 
       rol, 
       nombreUsuario, 
       contrasenia 
        FROM usuario 
        WHERE estado = 1 
      AND nombreUsuario = @nombreUsuario 
      AND contrasenia = MD5(@contrasenia);
";
            MySqlCommand command = CreateBasicCommand(query);
            command.Parameters.AddWithValue("@nombreUsuario", username);
            command.Parameters.AddWithValue("@contrasenia", password);
            try
            {
                return ExecuteDataTableCommand(command);
            }
            catch(Exception ex) 
            {
                throw ex;
            }
        }
        public int VerificarCambiarContrasena(string contrasenaActual, string nuevaContrasena, string confirmarContrasena)
        {
            string query = @"SELECT contrasenia FROM usuario WHERE id = @id";

            MySqlCommand command = CreateBasicCommand(query);
            command.Parameters.AddWithValue("@id", Session.SessionUserID);
            DataTable dt = ExecuteDataTableCommand(command);
            // Simulación de verificación de la contraseña actual (debería estar en la base de datos)
            string contrasenaGuardada = dt.Rows[0][0].ToString(); // Ejemplo, debería obtenerse desde la base de datos

            if (GenerateMD5(contrasenaActual) != contrasenaGuardada)
            {
                return 1;
            }

            // Verificar que la nueva contraseña cumple con los requisitos de seguridad
            if (!EsContrasenaSegura(nuevaContrasena))
            {
                return 2;
                
            }

            // Verificar que ambas contraseñas nuevas coinciden
            if (nuevaContrasena != confirmarContrasena)
            {
                return 3;
                
            }

            query = @"update usuario 
                    set contrasenia = @contrasenia, 
                    fechaActualizacion = current_timestamp(), 
                    idUsuario =  @idUsuario 
                    where id = @id;";
            command = CreateBasicCommand(query);
            command.Parameters.AddWithValue("@id", Session.SessionUserID);
            command.Parameters.AddWithValue("@contrasenia", GenerateMD5(nuevaContrasena));
            command.Parameters.AddWithValue("@idUsuario", Session.SessionUserID);
    
            ExecuteBasicCommand(command);
            // Si todas las validaciones son correctas
            return 4;
        }
        public bool EsContrasenaSegura(string contrasena)
        {
            // Verificar que tenga al menos 8 caracteres
            if (contrasena.Length < 8) return false;

            // Verificar que tenga al menos un número
            if (!Regex.IsMatch(contrasena, @"\d")) return false;

            // Verificar que tenga al menos un carácter especial
            if (!Regex.IsMatch(contrasena, @"[\W_]")) return false;

            // Verificar que tenga al menos una letra minúscula
            if (!Regex.IsMatch(contrasena, "[a-z]")) return false;

            // Verificar que tenga al menos una letra mayúscula
            if (!Regex.IsMatch(contrasena, "[A-Z]")) return false;

            return true;
        }

    }
}



