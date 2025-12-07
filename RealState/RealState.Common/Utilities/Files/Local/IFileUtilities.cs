using Microsoft.AspNetCore.Http;

namespace RealState.Common.Utilities.Files.Local;

/// <summary>
/// Interfaz para manejo de archivos.
/// </summary>
public interface IFileUtilities
{
    /// <summary>
    /// Convierte un archivo desde una ruta local a un IFormFile.
    /// </summary>
    /// <param name="filePath">La ruta local del archivo.</param>
    /// <returns>Una representación de IFormFile del archivo.</returns>
    IFormFile GetIFormFileFromPath(string filePath);

    /// <summary>
    /// Determina el tipo de contenido de un archivo basado en su extensión.
    /// </summary>
    /// <param name="path">La ruta del archivo.</param>
    /// <returns>El tipo de contenido como una cadena.</returns>
    string GetContentType(string path);
}