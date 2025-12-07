using Microsoft.AspNetCore.Http;

namespace RealState.Common.Utilities.Files.Local;

/// <summary>
/// Define los métodos para interactuar con el almacenamiento de archivos en local.
/// </summary>
public interface IAlmacenadorArchivosLocal
{
    /// <summary>
    /// Almacena un archivo en un directorio.
    /// </summary>
    /// <param name="contenedor">Nombre del contenedor donde se almacenará el archivo.</param>
    /// <param name="archivo">Archivo a almacenar.</param>
    /// <returns>La URL del archivo almacenado.</returns>
    Task<string> Almacenar(string contenedor, IFormFile archivo, string nombre = "");

    /// <summary>
    /// Almacena un archivo en un directorio.
    /// </summary>
    /// <param name="contenedor">Nombre del contenedor donde se almacenará el archivo.</param>
    /// <param name="archivo">Archivo a almacenar.</param>
    /// <returns>La URL del archivo almacenado.</returns>
    Task<string> AlmacenarDocumento(string contenedor, IFormFile archivo, string Folio, string NumeroDocumento);

    /// <summary>
    /// Borra un archivo de un contenedor local.
    /// </summary>
    /// <param name="ruta">Ruta del archivo a borrar.</param>
    /// <param name="contenedor">Nombre del contenedor donde se encuentra el archivo.</param>
    Task Borrar(string ruta, string contenedor);

    /// <summary>
    /// Edita un archivo en contenedor local.
    /// </summary>
    /// <param name="ruta">Ruta del archivo a editar.</param>
    /// <param name="contenedor">Nombre del contenedor donde se encuentra el archivo.</param>
    /// <param name="archivo">Nuevo archivo para reemplazar el existente.</param>
    /// <returns>La URL del archivo editado.</returns>
    /// <remarks>
    /// Este método primero borra el archivo existente y luego almacena el nuevo archivo.
    /// </remarks>
    async Task<string> Editar(string ruta, string contenedor, IFormFile archivo)
    {
        await Borrar(ruta, contenedor);
        return await Almacenar(contenedor, archivo);
    }

    async Task<string> Editar(string ruta, string contenedor, IFormFile archivo, string Folio, string NumeroDocumento)
    {
        await Borrar(ruta, contenedor);
        return await AlmacenarDocumento(contenedor, archivo, Folio, NumeroDocumento);
    }
}