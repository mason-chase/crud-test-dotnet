
namespace Mc2.CrudTest.Presentation.Server.Application._BASE.Services;

public interface IEncryptionService
{
    string Encrypt(string plainText);
    string Decrypt(string cipherText);
}