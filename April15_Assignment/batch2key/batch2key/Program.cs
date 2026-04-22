using Azure.Identity;
using Azure.Security.KeyVault.Keys;
using Azure.Security.KeyVault.Keys.Cryptography;

namespace batch2key
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string tenantId = "";
            string clientId = "";
            string clientSecret = "";


            var credential = new ClientSecretCredential(tenantId, clientId, clientSecret);

            string vaultUrl = "https://key-vault-cg.vault.azure.net/";
            string keyName = "key-cg";


            var keyClient = new KeyClient(new Uri(vaultUrl), credential);
        }
    }
}
