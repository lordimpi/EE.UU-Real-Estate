
# 🏡 RealState API – .NET 10, SQL Server, Identity, JWT

API REST para la gestión de propiedades inmobiliarias en Estados Unidos, desarrollada como una **propuesta técnica**.

Incluye:

- Autenticación con **ASP.NET Core Identity + JWT + Refresh Tokens**
- Gestión de **propiedades**, **imágenes** y **trazas/historial de cambios**
- Manejo de imágenes en **almacenamiento local o Azure Blob Storage**
- **Listados con filtros y paginación**
- Arquitectura en capas con **Unit of Work + Repositories + Services**
- **EF Core + SQL Server**, seeder automático y pruebas con **NUnit + Moq**

---

## 📑 Tabla de contenido <a id="tabla-de-contenido"></a>

1. [Arquitectura general](#arquitectura-general)
2. [Modelo de datos (ERD)](#modelo-de-datos-erd)
3. [Tecnologías utilizadas](#tecnologías-utilizadas)
4. [Configuración del proyecto](#configuración-del-proyecto)
   - [Cadenas de conexión](#cadenas-de-conexión)
   - [Configuración de archivos (local / Azure Blob)](#configuración-de-archivos-local--azure-blob)
5. [Seeder automático](#seeder-automático)
6. [Autenticación (Identity + JWT + Refresh Tokens)](#autenticación-identity--jwt--refresh-tokens)
7. [Endpoints principales](#endpoints-principales)
   - [Auths](#auths)
   - [Properties](#properties)
   - [PropertyImages](#propertyimages)
   - [PropertyTraces](#propertytraces)
8. [Filtros y paginación de propiedades](#filtros-y-paginación-de-propiedades)
9. [Manejo de imágenes](#manejo-de-imágenes)
10. [Output Caching](#output-caching)
11. [Formato de respuesta global (ApiResponse)](#formato-de-respuesta-global-apiresponse)
12. [Pruebas unitarias (NUnit + Moq)](#pruebas-unitarias-nunit--moq)
13. [Docker (opcional)](#docker-opcional)
14. [Cómo ejecutar el proyecto](#cómo-ejecutar-el-proyecto)
15. [Roadmap](#roadmap)
16. [Seguridad avanzada (JWE + cifrado de responses)](#seguridad-avanzada-jwe--cifrado-de-responses)

---

## 🏗️ Arquitectura general <a id="arquitectura-general"></a>

El proyecto sigue una arquitectura en capas, separando responsabilidades claramente:

<img width="1542" height="1024" alt="Arquitectura" src="https://github.com/user-attachments/assets/b2e81771-091c-4d49-ad65-72f5ba4d77ba" />

```text
RealState.WebAPI          → Capa de presentación (Controllers, Scalar/Swagger)
RealState.Bussiness       → Capa de negocio (Services, reglas de dominio)
RealState.DataAccess      → Repositorios, UnitOfWork, DbContext (EF Core)
RealState.Common          → Entidades, DTOs, configuraciones, utilidades
SQL Server                → Base de datos relacional
```

**Flujo típico de una request:**

```text
HTTP Request
   → Controller (WebAPI)
      → Service (Bussiness)
         → UnitOfWork
            → Repository (DataAccess)
               → AppDbContext (EF Core)
                  → SQL Server
```

---

## 🗄️ Modelo de datos (ERD) <a id="modelo-de-datos-erd"></a>

Modelo basado en el diagrama relacional de la prueba técnica:

<img width="1109" height="460" alt="image" src="https://github.com/user-attachments/assets/c09d231e-d05c-4ffe-92eb-d330c990607a" />

### Entidades principales

- **OwnerEntity**: hereda de `IdentityUser`
  - Campos adicionales: `Name`, `LastName`, `Address`, `Photo`, `Birthday`
  - Auditoría: `CreatedBy`, `CreatedAt`, `ModifiedBy`, `ModifiedAt`, `Status`

- **PropertyEntity**
  - `IdProperty`, `Name`, `Address`, `Price`, `CodeInternal`, `Year`, `IdOwner`
  - Relación con `OwnerEntity`, `PropertyImageEntity`, `PropertyTraceEntity`
  - Auditoría + `Status` (soft delete)

- **PropertyImageEntity**
  - `IdPropertyImage`, `IdProperty`, `File` (URL/ruta del archivo), `Order`
  - Auditoría + `Status`

- **PropertyTraceEntity**
  - `IdPropertyTrace`, `IdProperty`, `Name`, `Value`, `Tax`, `DateSale`
  - Auditoría + `Status`

---

## 🧰 Tecnologías utilizadas <a id="tecnologías-utilizadas"></a>

| Tecnología | Uso |
|-----------|-----|
| **.NET 10 Web API** | Framework principal de la API |
| **ASP.NET Core Identity** | Gestión de usuarios (Owners) |
| **JWT + Refresh Tokens** | Autenticación y renovación de sesiones |
| **Entity Framework Core + SQL Server** | Acceso a datos |
| **Serilog** | Logging estructurado |
| **Azure Blob Storage / File System** | Almacenamiento de imágenes de propiedades y owners |
| **Scalar / Swagger (v1.json)** | Documentación de la API |
| **Mapster** | Mapeo entre entidades y DTOs |
| **Output Cache** | Cacheo de listados de propiedades |
| **NUnit + Moq** | Pruebas unitarias |

---

## ⚙️ Configuración del proyecto <a id="configuración-del-proyecto"></a>

### Cadenas de conexión <a id="cadenas-de-conexión"></a>

En `appsettings.json` se definen las cadenas de conexión:

```json
"ConnectionStrings": {
  "DefaultConnection": "Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=RealState;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30",
  "AzureStorageConnection": "DefaultEndpointsProtocol=https;AccountName=fakeaccount123;AccountKey=AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA==;EndpointSuffix=core.windows.net"
}
```

🔴 **IMPORTANTE:**  
Antes de ejecutar el proyecto, debes reemplazar:

- `DefaultConnection` por la cadena SQL Server proporcionada en tu entorno.
- `AzureStorageConnection` por la conexión real de tu cuenta de Azure Storage (si usas Blob).

Si no vas a usar Azure Blob, puedes dejar un valor dummy, pero la clave es que `FileConfiguration.Blob` controle el modo de almacenamiento.

---

### Configuración de archivos (local / Azure Blob) <a id="configuración-de-archivos-local--azure-blob"></a>

En `FileConfiguration` (vía `IGenericOptionsService<FileConfiguration>`) se controla dónde se guardan los archivos:

```json
"FileConfiguration": {
  "Blob": false
}
```

- `false` → se almacena en **sistema de archivos local** usando `IAlmacenadorArchivosLocal`.
- `true`  → se almacena en **Azure Blob Storage** usando `IAlmacenadorArchivosAzure` y se generan SAS URLs temporales para lectura.

---

## 🌱 Seeder automático <a id="seeder-automático"></a>

El proyecto incluye un **seeder** que:

- Crea la base de datos si no existe.
- Aplica las migraciones de EF Core.
- Inserta datos iniciales (owners, propiedades, imágenes y trazas de ejemplo según la configuración).

Esto significa que:

> Al ejecutar la API por primera vez, la base de datos **RealState** se crea automáticamente y se llena con datos de prueba.  
> No es necesario correr scripts SQL manuales.

---

## 🔐 Autenticación (Identity + JWT + Refresh Tokens) <a id="autenticación-identity--jwt--refresh-tokens"></a>

La API utiliza:

- `OwnerEntity : IdentityUser`
- **Login + Registro + Actualización de perfil**
- **JWT de acceso de corta duración**
- **Refresh Tokens** persistidos en tabla `RefreshTokens` para renovar el JWT.

### Flujo de autenticación

```text
1. POST /api/v1/auths/register
   → Crea OwnerEntity (con foto opcional).

2. POST /api/v1/auths/login
   → Devuelve:
      - AccessToken (JWT)
      - RefreshToken (string)

3. El cliente usa el AccessToken en:
      Authorization: Bearer {token}

4. POST /api/v1/auths/refresh
   → Recibe refreshToken
   → Valida expiración / revocación
   → Genera nuevo par (access + refresh)

5. POST /api/v1/auths/logout
   → Revoca el refreshToken actual
```

### Endpoints de Auth

- `POST /api/v1/auths/register`  
  - `multipart/form-data` con campos de registro y `Photo` opcional (`IFormFile`).
- `PUT /api/v1/auths/update`  
  - Actualiza datos del owner autenticado (también admite nueva foto).
- `POST /api/v1/auths/login`
- `POST /api/v1/auths/refresh`
- `POST /api/v1/auths/logout`

Todos responden utilizando el modelo **ApiResponse<T>**.

---

## 📍 Endpoints principales <a id="endpoints-principales"></a>

> La especificación completa de la API está en `v1.json` (OpenAPI/Scalar).

### Auths <a id="auths"></a>

| Método | Endpoint | Descripción |
|--------|----------|-------------|
| POST | `/api/v1/auths/register` | Registrar nuevo owner (con foto opcional) |
| PUT | `/api/v1/auths/update` | Actualizar perfil del owner autenticado |
| POST | `/api/v1/auths/login` | Login con email y password |
| POST | `/api/v1/auths/refresh` | Renovar tokens |
| POST | `/api/v1/auths/logout` | Cerrar sesión (revoca refresh token) |

---

### Properties <a id="properties"></a>

Controlador: `PropertiesController`

| Método | Endpoint | Descripción |
|--------|----------|-------------|
| GET | `/api/v1/properties` | Listar propiedades con paginación y cache |
| GET | `/api/v1/properties/{id:int}` | Obtener propiedad por Id |
| GET | `/api/v1/properties/filter` | Listar propiedades con filtros + paginación |
| POST | `/api/v1/properties` | Crear nueva propiedad (el owner es el usuario autenticado) |
| PUT | `/api/v1/properties` | Actualizar datos de la propiedad |
| PUT | `/api/v1/properties/change-price` | Cambiar precio de la propiedad |

Los listados devuelven `ApiResponse<IEnumerable<PropertyDTO>>` con metadata de paginación.

---

### PropertyImages <a id="propertyimages"></a>

Controlador: `PropertyImagesController`

| Método | Endpoint | Descripción |
|--------|----------|-------------|
| POST | `/api/v1/propertyimages` | Agregar imagen a una propiedad (`multipart/form-data`) |
| DELETE | `/api/v1/propertyimages/{id:int}` | Eliminar una imagen de propiedad |

---

### PropertyTraces <a id="propertytraces"></a>

Controlador: `PropertyTracesController`

| Método | Endpoint | Descripción |
|--------|----------|-------------|
| GET | `/api/v1/propertytraces/{propertyId:int}` | Obtener historial (trazas) de una propiedad |
| POST | `/api/v1/propertytraces` | Agregar una nueva traza a la propiedad (venta, cambio, etc.) |

---

## 🔎 Filtros y paginación de propiedades <a id="filtros-y-paginación-de-propiedades"></a>

El endpoint de filtros expone varios parámetros opcionales:

```http
GET /api/v1/properties/filter?page=1&pageSize=10&
    name=House&
    address=NY&
    code=INT-001&
    minPrice=100000&
    maxPrice=500000&
    year=2024&
    owner=John
```

Parámetros soportados:

- `page`, `pageSize` → control de paginación (`PaginationRequest`)
- `name` → filtro por nombre de propiedad
- `address` → filtro por dirección
- `code` → código interno
- `minPrice`, `maxPrice` → rango de precio
- `year` → año de construcción
- `owner` → nombre del owner (campo calculado `OwnerFullName` en `PropertyDTO`)

Internamente, el `PropertiesController` utiliza:

- `_propertyService.Query()` → `IQueryable<PropertyDTO>`
- Filtros `Where(...)` encadenados
- `Skip/Take` para paginación
- Orden por `IdProperty` descendente

---

## 🖼️ Manejo de imágenes <a id="manejo-de-imágenes"></a>

### Owners

En el registro y actualización de perfil:

- `RegisterDTO.Photo` y `UpdateDTO.Photo` son `IFormFile` opcionales.
- Si se envía una foto:
  - Si `Blob = true` → se usa `IAlmacenadorArchivosAzure` y se guarda en contenedor `owners`.
  - Si `Blob = false` → se usa `IAlmacenadorArchivosLocal`.

### Properties

- `PropertyImagesController.AddImage` recibe `multipart/form-data` con:
  - `IdProperty`
  - `File` (IFormFile)
  - `Order`
- El `PropertyImageService` se encarga de:
  - Guardar el archivo (local/Azure)
  - Persistir la entidad `PropertyImageEntity`
  - Soft delete al eliminar (`Status`, `ModifiedAt`, etc.)

### Resolución de rutas

- Cuando no se usa Blob:
  - La API resuelve las rutas físicas combinando `ContentRootPath` + ruta relativa.
- Cuando se usa Blob:
  - Se generan **SAS URLs** de lectura temporal con `IAlmacenadorArchivosAzure.GenerarSasLectura(...)` para exponer imágenes de manera segura.

---

## ⚡ Output Caching <a id="output-caching"></a>

El listado principal de propiedades (`GET /api/v1/properties`) utiliza **OutputCache**:

```csharp
[OutputCache(PolicyName = "medium", Tags = [CacheTagProperties])]
public async Task<IActionResult> GetAll([FromQuery] PaginationRequest pagination) { ... }
```

- Respuestas cacheadas bajo la política `medium`.
- Cuando se crea/actualiza/cambia el precio de una propiedad:
  - Se limpia la cache usando `IOutputCacheStore.EvictByTagAsync("properties", ...)`.

Esto mejora el rendimiento en escenarios de alto consumo de lectura.

---

## 📦 Formato de respuesta global (ApiResponse) <a id="formato-de-respuesta-global-apiresponse"></a>

Todas las respuestas siguen el contrato:

```csharp
public class ApiResponse<T>
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public T? Data { get; set; }
    public PaginationMetadata? Pagination { get; set; }

    public static ApiResponse<T> Ok(T data, string message = "") { ... }
    public static ApiResponse<T> Fail(string message) { ... }
}
```

### Ejemplo de respuesta paginada:

```json
{
  "success": true,
  "message": "",
  "data": [
    {
      "idProperty": 1,
      "name": "Beautiful House",
      "address": "123 Main St, NY",
      "price": 250000,
      "codeInternal": "INT-001",
      "year": 2024,
      "ownerFullName": "John Doe",
      "images": [],
      "traces": []
    }
  ],
  "pagination": {
    "page": 1,
    "pageSize": 10,
    "totalItems": 25,
    "totalPages": 3
  }
}
```

---

## 🧪 Pruebas unitarias (NUnit + Moq) <a id="pruebas-unitarias-nunit--moq"></a>

El proyecto incluye una batería de pruebas con **NUnit** y **Moq**, cubriendo:

- **AuthsControllerTests**
  - Registro
  - Login (credenciales válidas/ inválidas)
  - Refresh token (válido / inválido / expirado / revocado)
  - Logout

- **PropertiesControllerTests**
  - GetAll con paginación
  - GetById
  - Filter
  - Create / Update / ChangePrice

- **PropertyServiceTests**
  - CreateAsync
  - UpdateAsync
  - ChangePriceAsync
  - GetAll / GetById

- **PropertyImageServiceTests**
  - AddImageAsync
  - DeleteAsync

- **PropertyTraceServiceTests**
  - AddTraceAsync
  - GetByPropertyIdAsync

### Utilidades de prueba

- `FakeUserManager` para simular `UserManager<OwnerEntity>`
- Mock completo de `IUnitOfWork`, incluyendo:
  - `PropertyRepository`
  - `PropertyImageRepository`
  - `PropertyTraceRepository`
  - `BeginTransactionAsync`, `CommitAsync`, `RollbackAsync`, `SaveChangesAsync`

Para ejecutar los tests:

```bash
dotnet test
```

---

## 🐳 Docker (opcional) <a id="docker-opcional"></a>

Levantar Seq con Docker Desktop

Con Docker Desktop instalado, ejecutar en PowerShell o terminal:

```bash
docker pull datalust/seq

docker run -d --name seq ^
  -e ACCEPT_EULA=Y ^
  -e SEQ_FIRSTRUN_ADMINPASSWORD=Admin123$ ^
  -p 5341:80 datalust/seq
```

Luego abrir:

```text
http://localhost:5341
```

Ahí se visualizarán los logs emitidos por la API (requests, errores, etc.) en tiempo real.

---
<img width="1919" height="921" alt="Seq" src="https://github.com/user-attachments/assets/b3f897cf-d0c8-4ef8-8e1b-9a98c273e412" />

<img width="1919" height="918" alt="Seq2" src="https://github.com/user-attachments/assets/cd33d007-e2db-4444-a45d-ee5a91c7f9ba" />

---

## 🔐 Seguridad avanzada (JWE + cifrado de responses) <a id="seguridad-avanzada-jwe--cifrado-de-responses"></a>

Esta API implementa mecanismos adicionales de seguridad a nivel de autenticación y transporte de datos, además del uso estándar de HTTPS.

### 1. Token cifrado con JWE (RSA + AES-GCM)

El `accessToken` que se devuelve en el login **no es un JWT plano legible**, sino un token **JWE** que encapsula el JWT firmado internamente.

- El JWT interno se firma usando la `JwtConfiguration.Key` (HMAC-SHA256).
- Luego se **cifra completamente** usando:
  - `JweAlgorithm.RSA_OAEP`
  - `JweEncryption.A256GCM`
- El resultado es un token JWE que se envía al cliente y se usa en:
  ```http
  Authorization: Bearer {accessToken}
  ```
- En la API, el middleware de autenticación:
  1. Lee el header `Authorization`.
  2. Extrae el token JWE (sin el prefijo `Bearer `).
  3. Lo descifra usando la **clave privada RSA** (`CryptoConfiguration.PrivateKey`).
  4. Obtiene el JWT original y lo valida con las reglas normales de `TokenValidationParameters` (emisor, audiencia, firma, expiración, etc.).

De esta forma:
- El cliente nunca ve el payload del JWT en texto claro.
- Cualquier intermediario que inspeccione el tráfico HTTP solo verá un token cifrado.

### 2. Cifrado de responses JSON con AES-GCM

En **entornos de Producción** (`ASPNETCORE_ENVIRONMENT != Development`), todos los responses que cumplan:

- Ruta que comienza con `/api`
- `Content-Type = application/json`

son interceptados por `ResponseEncryptionMiddleware` y cifrados con **AES-GCM** antes de ser enviados al cliente.

- La clave simétrica se toma de `CryptoConfiguration.AesKey` (formato hex).
- Se genera un `nonce` aleatorio de 12 bytes por respuesta.
- El resultado retornado al cliente tiene la forma:

```json
{
  "Nonce": "<base64>",
  "Cipher": "<base64>",
  "Tag": "<base64>"
}
```

Para desencriptar en el cliente:
1. Se convierten `Nonce`, `Cipher` y `Tag` desde Base64 a bytes.
2. Se usa la misma `AesKey` para ejecutar `AesGcm.Decrypt`.
3. El resultado es el JSON original que devolvió el controller (por ejemplo, un `ApiResponse<T>`).

En **Development**, el middleware se desactiva y las respuestas JSON se devuelven **sin cifrar** para facilitar el debugging con Postman, Scalar, etc.

### 3. Endpoint de debug para desencriptar responses

Para facilitar las pruebas mientras se desarrolla el cliente, se incluye un controlador de depuración:

```http
POST /debug/decrypt
```

- Solo está disponible si el entorno es **Development**.
- Recibe un body con el JSON cifrado que devuelve la API en Producción, por ejemplo:

```json
{
  "encrypted": "{ "Nonce": "...", "Cipher": "...", "Tag": "..." }"
}
```

- Internamente utiliza el mismo helper `AesHelper.DecryptToString(...)` y la misma `CryptoConfiguration.AesKey`.
- Devuelve el JSON plano dentro de una propiedad `decrypted`, para inspección manual.

> 🔒 En Producción este endpoint debe estar deshabilitado (la verificación de entorno ya lo bloquea) y solo clientes autorizados que conocen la `AesKey` pueden desencriptar las respuestas.

## ▶️ Cómo ejecutar el proyecto <a id="cómo-ejecutar-el-proyecto"></a>

### 1. Clonar el repositorio

```bash
git clone <tu-repo>
cd RealState
```

### 2. Configurar `appsettings.json`

- Ajustar `ConnectionStrings:DefaultConnection`
- Ajustar `ConnectionStrings:AzureStorageConnection` si aplica
- Ajustar `FileConfiguration:Blob` según el modo de almacenamiento

### 3. Ejecutar migraciones / seeder

Opciones:

- **Automático**: la app crea la BD al iniciar.
- O manualmente:

```bash
dotnet ef database update
```

### 4. Iniciar la API

```bash
dotnet run --project RealState.WebAPI
```

### 5. Probar la API

- Abrir Scalar/Swagger (según configuración de tu proyecto), por ejemplo:

```text
https://localhost:7032/scalar/v1
```

Desde allí puedes probar todos los endpoints definidos en `v1.json`.

---

## 🚀 Roadmap <a id="roadmap"></a>

Posibles mejoras futuras:

- Roles y autorización basada en roles (admin / owner normal)
- Uso de **cache distribuido** (Redis) en lugar de MemoryCache/OutputCache local para escenarios con múltiples instancias.
- Aplicar **Polly** para resiliencia (reintentos, circuit breakers, timeouts en operaciones críticas).
- Health checks y métricas de observabilidad (Prometheus / OpenTelemetry).
- Pruebas de integración y de carga (k6, JMeter).- Soporte para ordenamiento dinámico en filtros (price asc/desc, year, etc.)
- Endpoints públicos para listado de propiedades sin autenticación
- Frontend SPA (Angular/React) consumiendo esta API
- Métricas con Prometheus + Grafana

---
