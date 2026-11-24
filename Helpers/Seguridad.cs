using System;
using System.Security.Cryptography;
using System.Text;

namespace FinanzasPersonales.Helpers
{
    // Clase para proteger contraseñas: HASH + SALT.
    // - Salt: texto aleatorio distinto para cada usuario.
    // - Hash: resultado irreversible de (contraseña + salt) con SHA-256.
    public static class Seguridad
    {
        // Crea un salt aleatorio de 16 bytes y lo devuelve como texto
        public static string GenerarSalt()
        {
            var bytes = new byte[16];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(bytes);
            }
            return Convert.ToBase64String(bytes);
        }

        // Calcula el hash de la contraseña unida al salt
        public static string CalcularHash(string password, string salt)
        {
            using (var sha = SHA256.Create())
            {
                byte[] datos = Encoding.UTF8.GetBytes(password + salt);
                return Convert.ToBase64String(sha.ComputeHash(datos));
            }
        }
    }
}
