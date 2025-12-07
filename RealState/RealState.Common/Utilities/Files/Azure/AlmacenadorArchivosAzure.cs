using Azure.Storage;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Azure.Storage.Sas;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using RealState.Common.Configurations;
using RealState.Common.IOptionPattern;

namespace RealState.Common.Utilities.Files.Azure;

public class AlmacenadorArchivosAzure : IAlmacenadorArchivosAzure
{
    private readonly BlobServiceClient _blobService;
    private readonly StorageSharedKeyCredential _sharedKey;
    private readonly string _accountName;
    private readonly string _accountKey;
    private readonly string _rootPath;

    public AlmacenadorArchivosAzure(IConfiguration configuration, IGenericOptionsService<FileConfiguration> dbOptionsService)
    {
        var connectionString = configuration.GetConnectionString("AzureStorageConnection");

        _blobService = new BlobServiceClient(connectionString);

        var parts = connectionString!.Split(';');
        _accountName = parts.First(p => p.StartsWith("AccountName=", StringComparison.OrdinalIgnoreCase)).Split('=')[1];
        _accountKey = string.Join("=", parts.First(p => p.StartsWith("AccountKey=", StringComparison.OrdinalIgnoreCase)).Split('=').Skip(1));

        _sharedKey = new StorageSharedKeyCredential(_accountName, _accountKey);

        _rootPath = dbOptionsService.GetSnapshotOptions().Url;
    }

    public async Task<string> Almacenar(string contenedor, IFormFile archivo, string nombre = "")
    {
        var container = _blobService.GetBlobContainerClient(contenedor);
        await container.CreateIfNotExistsAsync(PublicAccessType.None);

        var extension = Path.GetExtension(archivo.FileName);
        var nombreArchivo = string.IsNullOrWhiteSpace(nombre)
            ? $"{Guid.NewGuid()}{extension}"
            : $"{nombre}{extension}";

        var blob = container.GetBlobClient(nombreArchivo);

        var headers = new BlobHttpHeaders { ContentType = archivo.ContentType };
        await using var stream = archivo.OpenReadStream();
        await blob.UploadAsync(stream, new BlobUploadOptions { HttpHeaders = headers });

        return $"{contenedor}/{nombreArchivo}";
    }

    public async Task<string> AlmacenarDocumento(string contenedor, IFormFile archivo, string folio, string numeroDocumento)
    {
        var container = _blobService.GetBlobContainerClient(contenedor);
        await container.CreateIfNotExistsAsync(PublicAccessType.None);

        var extension = Path.GetExtension(archivo.FileName);
        string nombreArchivo = $"{folio}-{numeroDocumento}{extension}";

        var blob = container.GetBlobClient(nombreArchivo);

        var headers = new BlobHttpHeaders { ContentType = archivo.ContentType };
        await using var stream = archivo.OpenReadStream();
        await blob.UploadAsync(stream, new BlobUploadOptions { HttpHeaders = headers });

        return $"{contenedor}/{nombreArchivo}";
    }

    public async Task Borrar(string ruta, string contenedor)
    {
        if (string.IsNullOrEmpty(ruta)) return;

        var container = _blobService.GetBlobContainerClient(contenedor);
        await container.CreateIfNotExistsAsync(PublicAccessType.None);

        var nombreArchivo = Path.GetFileName(ruta);
        var blob = container.GetBlobClient(nombreArchivo);
        await blob.DeleteIfExistsAsync(DeleteSnapshotsOption.IncludeSnapshots);
    }

    public Uri GenerarSasLectura(string contenedor, string nombreArchivo, TimeSpan duracion)
    {
        var blobUri = new Uri($"https://{_accountName}.blob.core.windows.net/{contenedor}/{nombreArchivo}");

        var builder = new BlobSasBuilder
        {
            BlobContainerName = contenedor,
            BlobName = nombreArchivo,
            Resource = "b",
            ExpiresOn = DateTimeOffset.UtcNow.Add(duracion)
        };

        builder.SetPermissions(BlobSasPermissions.Read);

        var sasToken = builder.ToSasQueryParameters(_sharedKey).ToString();
        return new Uri($"{blobUri}?{sasToken}");
    }
}