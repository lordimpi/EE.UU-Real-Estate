using System.Security.Cryptography;

namespace RealState.Common.Helpers;

/// <summary>
/// Proveedor utilitario para construir instancias de <see cref="RSA"/>
/// a partir de claves RSA codificadas en Base64.
/// </summary>
/// <remarks>
/// Este helper centraliza la carga y conversión de claves públicas y privadas.
/// Las claves deben estar en formato PKCS#1 o PKCS#8 exportadas como bytes
/// y luego convertidas a Base64.
///
/// Se utiliza principalmente para:
/// <list type="bullet">
/// <item>Desencriptar tokens JWE en el servidor (clave privada).</item>
/// <item>Encriptar tokens JWE en el cliente/servidor (clave pública).</item>
/// </list>
/// </remarks>
public static class RsaKeyProvider
{
    /// <summary>
    /// Construye un objeto <see cref="RSA"/> usando una clave pública
    /// codificada en Base64.
    /// </summary>
    /// <param name="pk">
    /// Cadena Base64 que representa la clave pública RSA exportada en formato binario.
    /// </param>
    /// <returns>
    /// Una instancia inicializada de <see cref="RSA"/> lista para operaciones de cifrado
    /// o validación de firmas.
    /// </returns>
    /// <exception cref="FormatException">
    /// Lanzada si la cadena Base64 no es válida.
    /// </exception>
    public static RSA GetPublicKey(string pk)
    {
        var key = Convert.FromBase64String(pk);
        var rsa = RSA.Create();
        rsa.ImportRSAPublicKey(key, out _);
        return rsa;
    }

    /// <summary>
    /// Construye un objeto <see cref="RSA"/> usando una clave privada
    /// codificada en Base64.
    /// </summary>
    /// <param name="pk">
    /// Cadena Base64 que representa la clave privada RSA exportada en formato binario.
    /// </param>
    /// <returns>
    /// Una instancia inicializada de <see cref="RSA"/> lista para operaciones
    /// de desencriptación o firmado criptográfico.
    /// </returns>
    /// <exception cref="FormatException">
    /// Lanzada cuando la clave privada no es una cadena Base64 válida.
    /// </exception>
    public static RSA GetPrivateKey(string pk)
    {
        var key = Convert.FromBase64String(pk);
        var rsa = RSA.Create();
        rsa.ImportRSAPrivateKey(key, out _);
        return rsa;
    }
}
