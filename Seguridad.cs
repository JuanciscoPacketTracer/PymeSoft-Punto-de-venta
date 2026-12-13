using System;
using System.Security.Cryptography;
using System.Text;

namespace PymeSoft
{
    /// <summary>
    /// Utilidades de seguridad para credenciales.
    /// La base guarda SHA-256 en hexadecimal; para producción se recomienda
    /// migrar a PBKDF2, bcrypt o Argon2.
    /// </summary>
    public static class Seguridad
    {
        public static string Hash(string texto)
        {
            using (SHA256 algoritmo = SHA256.Create())
            {
                byte[] bytes = algoritmo.ComputeHash(Encoding.UTF8.GetBytes(texto ?? string.Empty));
                StringBuilder salida = new StringBuilder(bytes.Length * 2);
                for (int i = 0; i < bytes.Length; i++)
                    salida.Append(bytes[i].ToString("x2"));
                return salida.ToString();
            }
        }

        public static bool Verify(string texto, string hash)
        {
            return string.Equals(Hash(texto), hash, StringComparison.OrdinalIgnoreCase);
        }
    }
}
