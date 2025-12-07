using Microsoft.AspNetCore.Http;
using RealState.Common.Configurations;
using RealState.Common.IOptionPattern;

namespace RealState.Common.Utilities.Files.Local;

public class AlmacenadorArchivosLocal : IAlmacenadorArchivosLocal
{
    private readonly IGenericOptionsService<FileConfiguration> _dbOptionsService;
    private readonly string _rootPath;

    /// <summary>
    /// Constructor que inicializa el almacén de archivos con la ruta raíz especificada.
    /// </summary>
    /// <param name="rootPath">La ruta raíz donde se almacenarán los archivos.</param>
    public AlmacenadorArchivosLocal(IGenericOptionsService<FileConfiguration> dbOptionsService)
    {
        _dbOptionsService = dbOptionsService;
        _rootPath = _dbOptionsService.GetSnapshotOptions().Url;
    }

    /// <summary>
    /// Almacena un archivo en el contenedor especificado.
    /// </summary>
    /// <param name="contenedor">El nombre del contenedor donde se guardará el archivo.</param>
    /// <param name="archivo">El archivo a almacenar.</param>
    /// <returns>La ruta relativa del archivo almacenado.</returns>
    public async Task<string> Almacenar(string contenedor, IFormFile archivo, string nombre = "")
    {
        var extension = Path.GetExtension(archivo.FileName);
        string nombreArchivo;

        if (string.IsNullOrEmpty(nombre))
        {
            nombreArchivo = $"{Guid.NewGuid()}{extension}";
        }
        else
        {
            nombreArchivo = $"{nombre}{extension}";
        }

        string folder = Path.Combine(_rootPath, contenedor);

        if (!Directory.Exists(folder))
        {
            Directory.CreateDirectory(folder);
        }

        string ruta = Path.Combine(folder, nombreArchivo);
        using (var ms = new MemoryStream())
        {
            await archivo.CopyToAsync(ms);
            var contenido = ms.ToArray();
            await File.WriteAllBytesAsync(ruta, contenido);
        }

        return Path.Combine(_rootPath, contenedor, nombreArchivo).Replace("\\", "/");
    }

    public async Task<string> AlmacenarDocumento(string contenedor, IFormFile archivo, string Folio, string NumeroDocumento)
    {
        var extension = Path.GetExtension(archivo.FileName);
        string nombreArchivo = Folio + "-" + NumeroDocumento;

        //if (string.IsNullOrEmpty(nombreArchivo))
        //{
        //    nombreArchivo = $"{Guid.NewGuid()}{extension}";
        //}
        //else
        //{
        //    nombreArchivo = $"{nombreArchivo}{extension}";
        //}

        string folder = Path.Combine(_rootPath, contenedor);

        if (!Directory.Exists(folder))
        {
            Directory.CreateDirectory(folder);
        }

        string ruta = Path.Combine(folder, nombreArchivo + extension);
        using (var ms = new MemoryStream())
        {
            await archivo.CopyToAsync(ms);
            var contenido = ms.ToArray();
            await File.WriteAllBytesAsync(ruta, contenido);
        }

        return Path.Combine(_rootPath, contenedor, nombreArchivo + extension).Replace("\\", "/");
    }

    /// <summary>
    /// Borra un archivo del contenedor especificado.
    /// </summary>
    /// <param name="ruta">La ruta relativa del archivo a eliminar.</param>
    /// <param name="contenedor">El nombre del contenedor donde se encuentra el archivo.</param>
    /// <returns>Una tarea completada cuando se elimina el archivo.</returns>
    public Task Borrar(string ruta, string contenedor)
    {
        if (string.IsNullOrEmpty(ruta))
        {
            return Task.CompletedTask;
        }

        var nombreArchivo = Path.GetFileName(ruta);
        var directorioArchivo = Path.Combine(_rootPath, contenedor, nombreArchivo);

        if (File.Exists(directorioArchivo))
        {
            File.Delete(directorioArchivo);
        }

        return Task.CompletedTask;
    }
}