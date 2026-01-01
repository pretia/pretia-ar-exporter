using UnityEngine;
using System.Security.Cryptography;

namespace PretiaEditor
{
    public class Crypt
    {
        private const string GLYPHS = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

        public static string RandomString(int length)
        {
            var result = new char[length];
            using (var rng = new RNGCryptoServiceProvider())
            {
                var bytes = new byte[length];
                rng.GetBytes(bytes);
                for (var i = 0; i < length; i++)
                {
                    result[i] = GLYPHS[bytes[i] % GLYPHS.Length];
                }
            }
            return new string(result);
        }
        
        public static byte[] CalculateSHA256(byte[] data)
        {
            using (var sha256 = SHA256.Create())
            {
                return sha256.ComputeHash(data);
            }
        }
    }
}