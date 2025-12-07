using Microsoft.AspNetCore.Http;

namespace RealState.Common.Utilities.Files.Local;

/// <summary>
/// Implementación de IFileUtilities para manejo de archivos locales.
/// </summary>
public class FileUtilities : IFileUtilities
{
    public IFormFile GetIFormFileFromPath(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            throw new ArgumentException("La ruta del archivo no puede ser nula o estar vacía.", nameof(filePath));

        if (!File.Exists(filePath))
            throw new FileNotFoundException($"El archivo no fue encontrado: {filePath}");

        // Leer el archivo a un flujo de memoria
        var fileBytes = File.ReadAllBytes(filePath);
        var memoryStream = new MemoryStream(fileBytes);

        return new FormFile(memoryStream, 0, memoryStream.Length, null!, Path.GetFileName(filePath))
        {
            Headers = new HeaderDictionary(),
            ContentType = GetContentType(filePath)
        };
    }

    public string GetContentType(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
            throw new ArgumentException("La ruta no puede ser nula o estar vacía.", nameof(path));

        var extension = Path.GetExtension(path).ToLowerInvariant();
        return extension switch
        {
            ".txt" => "text/plain",
            ".pdf" => "application/pdf",
            ".doc" => "application/msword",
            ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
            ".xls" => "application/vnd.ms-excel",
            ".xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            ".png" => "image/png",
            ".jpg" => "image/jpeg",
            ".jpeg" => "image/jpeg",
            ".gif" => "image/gif",
            ".bmp" => "image/bmp",
            ".svg" => "image/svg+xml",
            ".webp" => "image/webp",
            ".json" => "application/json",
            ".csv" => "text/csv",
            ".xml" => "application/xml",
            ".zip" => "application/zip",
            ".rar" => "application/vnd.rar",
            ".7z" => "application/x-7z-compressed",
            ".tar" => "application/x-tar",
            ".gz" => "application/gzip",
            ".mp4" => "video/mp4",
            ".mkv" => "video/x-matroska",
            ".mp3" => "audio/mpeg",
            ".wav" => "audio/wav",
            ".ogg" => "audio/ogg",
            ".flac" => "audio/flac",
            ".avi" => "video/x-msvideo",
            _ => "application/octet-stream",
        };
    }
}