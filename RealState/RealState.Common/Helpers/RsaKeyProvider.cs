using System.Security.Cryptography;

namespace RealState.Common.Helpers;

public static class RsaKeyProvider
{
    public static RSA GetPublicKey(string pk)
    {
        var key = Convert.FromBase64String(pk);
        var rsa = RSA.Create();
        rsa.ImportRSAPublicKey(key, out _);
        return rsa;
    }

    public static RSA GetPrivateKey(string pk)
    {
        var key = Convert.FromBase64String(pk);
        var rsa = RSA.Create();
        rsa.ImportRSAPrivateKey(key, out _);
        return rsa;
    }
}
