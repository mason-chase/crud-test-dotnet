using System.Security.Cryptography;
using System.Text;
using Mc2.CrudTest.Presentation.Server.Application._BASE.Services;

namespace Mc2.CrudTest.Presentation.Server.Infrastructure._BASE.Encryption;

public class EncryptionService(IConfiguration configuration) : IEncryptionService
{
    private readonly string KEY = configuration!["ENCRYPTION_KEY"]!;
    public string Decrypt(string cipherText)
    {
        var parts = cipherText.Split(':');
        byte[] iv = Convert.FromBase64String(parts[0]);
        byte[] encryptedBytes = Convert.FromBase64String(parts[1]);

        using var aes = Aes.Create();
        aes.Key = Encoding.UTF8.GetBytes(KEY.PadRight(32));
        aes.IV = iv;

        using var decryptor = aes.CreateDecryptor(aes.Key, aes.IV);
        byte[] decryptedBytes = decryptor.TransformFinalBlock(encryptedBytes, 0, encryptedBytes.Length);
        return Encoding.UTF8.GetString(decryptedBytes);
    }

    public string Encrypt(string plainText)
    {
        using var aes = Aes.Create();
        aes.Key = Encoding.UTF8.GetBytes(KEY.PadRight(32));
        aes.GenerateIV();

        using var encryptor = aes.CreateEncryptor(aes.Key, aes.IV);
        byte[] dataBytes = Encoding.UTF8.GetBytes(plainText);
        byte[] encryptedBytes = encryptor.TransformFinalBlock(dataBytes, 0, dataBytes.Length);

        return Convert.ToBase64String(aes.IV) + ":" + Convert.ToBase64String(encryptedBytes);
    }
}