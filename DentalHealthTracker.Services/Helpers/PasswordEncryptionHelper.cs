using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Configuration;

namespace DentalHealthTracker.Services.Helpers
{
    public class PasswordEncryptionHelper
    {
        private readonly string _key;
        private readonly string _iv;

        public PasswordEncryptionHelper(IConfiguration configuration)
        {
            _key = configuration["EncryptionSettings:Key"]!;
            _iv = configuration["EncryptionSettings:IV"]!;
        }

        public string Encrypt(string plainText)
        {
            using Aes aes = Aes.Create();
            aes.Key = Encoding.UTF8.GetBytes(_key); // string'i byte dizisine çeviriyoruz, AES byte ile çalışır
            aes.IV = Encoding.UTF8.GetBytes(_iv);

            using ICryptoTransform encryptor = aes.CreateEncryptor(aes.Key, aes.IV);
            using MemoryStream ms = new MemoryStream();
            using (CryptoStream cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
            using (StreamWriter sw = new StreamWriter(cs))
            {
                sw.Write(plainText); // plainText, CryptoStream üzerinden şifrelenerek ms'e yazılır
            }

            return Convert.ToBase64String(ms.ToArray()); // byte dizisini veritabanına yazılabilecek metne çeviriyoruz
        }

        public string Decrypt(string cipherText)
        {
            using Aes aes = Aes.Create();
            aes.Key = Encoding.UTF8.GetBytes(_key);
            aes.IV = Encoding.UTF8.GetBytes(_iv);

            using ICryptoTransform decryptor = aes.CreateDecryptor(aes.Key, aes.IV);
            using MemoryStream ms = new MemoryStream(Convert.FromBase64String(cipherText));
            using CryptoStream cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read);
            using StreamReader sr = new StreamReader(cs);

            return sr.ReadToEnd();
        }
    }
}