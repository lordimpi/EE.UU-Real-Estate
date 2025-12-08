using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace RealState.Common.Helpers;

/// <summary>
/// Helper criptográfico para cifrado y descifrado simétrico
/// utilizando <see cref="AesGcm"/> (AES en modo Galois/Counter Mode).
/// </summary>
/// <remarks>
/// Implementa cifrado autenticado (AEAD), lo que garantiza:
/// <list type="bullet">
/// <item><b>Confidencialidad</b>: los datos quedan cifrados.</item>
/// <item><b>Integridad</b>: el receptor detecta cualquier alteración.</item>
/// <item><b>Autenticidad</b>: solo quien posee la clave puede descifrar.</item>
/// </list>
///
/// Este helper trabaja con claves AES proporcionadas en formato hexadecimal
/// (32 bytes = AES-256).
///
/// Los resultados se serializan en un objeto <see cref="AesEncryptedPayload"/>
/// que contiene el <c>nonce</c>, el texto cifrado y el tag de autenticación.
/// </remarks>
public static class AesHelper
{
    private const int TagSizeBytes = 16; // 128-bit tag

    /// <summary>
    /// Cifra un texto plano utilizando AES-GCM y retorna un JSON con la estructura del payload cifrado.
    /// </summary>
    /// <param name="plainText">Texto plano en UTF-8 ya serializado.</param>
    /// <param name="keyHex">Clave AES en formato hexadecimal (256 bits recomendado).</param>
    /// <returns>
    /// Una cadena JSON que contiene <see cref="AesEncryptedPayload"/>:
    /// nonce, datos cifrados y tag de autenticación.
    /// </returns>
    public static string EncryptRaw(string plainText, string keyHex)
    {
        var key = Convert.FromHexString(keyHex);
        var nonce = RandomNumberGenerator.GetBytes(12);

        byte[] plainBytes = Encoding.UTF8.GetBytes(plainText);
        byte[] cipherBytes = new byte[plainBytes.Length];
        byte[] tag = new byte[TagSizeBytes];

        using var aes = new AesGcm(key, TagSizeBytes);
        aes.Encrypt(nonce, plainBytes, cipherBytes, tag);

        var payload = new AesEncryptedPayload
        {
            Nonce = Convert.ToBase64String(nonce),
            Cipher = Convert.ToBase64String(cipherBytes),
            Tag = Convert.ToBase64String(tag)
        };

        return JsonSerializer.Serialize(payload);
    }

    /// <summary>
    /// Cifra un objeto serializándolo internamente a JSON.
    /// </summary>
    /// <typeparam name="T">Tipo del objeto a cifrar.</typeparam>
    /// <param name="data">Objeto a serializar y cifrar.</param>
    /// <param name="keyHex">Clave AES en formato hexadecimal.</param>
    /// <returns>JSON cifrado representando la estructura <see cref="AesEncryptedPayload"/>.</returns>
    public static string EncryptObject<T>(T data, string keyHex)
    {
        string json = JsonSerializer.Serialize(data);
        return EncryptRaw(json, keyHex);
    }

    /// <summary>
    /// Descifra un JSON previamente generado por <see cref="EncryptRaw"/>.
    /// </summary>
    /// <param name="encryptedJson">JSON con el payload cifrado.</param>
    /// <param name="keyHex">Clave AES en hexadecimal.</param>
    /// <returns>Texto plano UTF-8 resultante del descifrado.</returns>
    /// <exception cref="InvalidOperationException">
    /// Lanzada si el payload no tiene un formato válido.
    /// </exception>
    public static string DecryptToString(string encryptedJson, string keyHex)
    {
        var key = Convert.FromHexString(keyHex);
        var payload = JsonSerializer.Deserialize<AesEncryptedPayload>(encryptedJson)
                      ?? throw new InvalidOperationException("Payload inválido");

        byte[] nonce = Convert.FromBase64String(payload.Nonce);
        byte[] cipher = Convert.FromBase64String(payload.Cipher);
        byte[] tag = Convert.FromBase64String(payload.Tag);

        byte[] plainBytes = new byte[cipher.Length];

        using var aes = new AesGcm(key, TagSizeBytes);
        aes.Decrypt(nonce, cipher, tag, plainBytes);

        return Encoding.UTF8.GetString(plainBytes);
    }

    /// <summary>
    /// Descifra un JSON cifrado y lo deserializa al objeto especificado.
    /// </summary>
    /// <typeparam name="T">Tipo al cual deserializar el JSON descifrado.</typeparam>
    /// <param name="encryptedJson">Respuesta cifrada.</param>
    /// <param name="keyHex">Clave AES en hexadecimal.</param>
    /// <returns>Instancia del objeto descifrado.</returns>
    public static T DecryptToObject<T>(string encryptedJson, string keyHex)
    {
        var plain = DecryptToString(encryptedJson, keyHex);
        return JsonSerializer.Deserialize<T>(plain)!;
    }
}

/// <summary>
/// Estructura contenedora para un mensaje cifrado con AES-GCM.
/// </summary>
/// <remarks>
/// Todos los campos están codificados en Base64 para facilitar el transporte.
/// </remarks>
public class AesEncryptedPayload
{
    public string Nonce { get; set; } = string.Empty;
    public string Cipher { get; set; } = string.Empty;
    public string Tag { get; set; } = string.Empty;
}