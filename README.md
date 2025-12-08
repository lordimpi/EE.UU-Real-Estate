# 🏡 RealState API – .NET 10, SQL Server, Identity, JWT

API REST para la gestión de propiedades inmobiliarias en Estados Unidos, desarrollada como una **propuesta técnica**, usando **Visual Studio 2022/2026** como IDE principal.

Incluye:

- Autenticación con **ASP.NET Core Identity + JWT + Refresh Tokens**
- Gestión de **propiedades**, **imágenes** y **trazas**
- Almacenamiento local o **Azure Blob Storage**
- **Filtros y paginación**
- Arquitectura por capas con **Unit of Work + Repositorios + Servicios**
- **EF Core + SQL Server**, seeder automático
- Pruebas con **NUnit + Moq** ejecutadas en **Test Explorer de Visual Studio**
- Seguridad avanzada con **JWE + AES-GCM**

---

## 📑 Tabla de contenido

1. [Arquitectura general](#arquitectura-general)
2. [Modelo de datos (ERD)](#modelo-de-datos-erd)
3. [Tecnologías utilizadas](#tecnologías-utilizadas)
4. [Configuración del proyecto](#configuración-del-proyecto)
   - [Requisitos previos](#requisitos-previos)
   - [Cadenas de conexión](#cadenas-de-conexión)
   - [Modo de almacenamiento de archivos](#modo-de-almacenamiento-de-archivos)
5. [Seeder automático](#seeder-automático)
6. [Autenticación (Identity + JWT + Refresh Tokens)](#autenticación)
7. [Endpoints principales](#endpoints-principales)
8. [Filtros y paginación](#filtros-y-paginación)
9. [Manejo de imágenes](#manejo-de-imágenes)
10. [Output Caching](#output-caching)
11. [Formato ApiResponse](#apiresponse)
12. [Pruebas unitarias en Visual Studio](#pruebas-unitarias)
13. [Docker (Seq)](#docker)
14. [Seguridad avanzada (JWE + AES-GCM)](#seguridad)
15. [Cómo ejecutar el proyecto](#ejecución)
16. [Roadmap](#roadmap)

---

## 🏗️ Arquitectura general

<img width="1542" height="1024" src="https://github.com/user-attachments/assets/b2e81771-091c-4d49-ad65-72f5ba4d77ba" />

```text
RealState.WebAPI    → Controllers, Scalar/Swagger, Middlewares
RealState.Bussiness → Services y lógica de dominio
RealState.DataAccess → Repositorios, UnitOfWork, DbContext (EF Core)
RealState.Common    → DTOs, entidades, configuraciones
SQL Server          → Base de datos
```

---

## 🗄️ Modelo de datos (ERD)

<img width="1109" height="460" src="https://github.com/user-attachments/assets/c09d231e-d05c-4ffe-92eb-d330c990607a" />

Entidades:

- **OwnerEntity** (hereda de `IdentityUser`)
- **PropertyEntity**
- **PropertyImageEntity**
- **PropertyTraceEntity**

Incluyen auditoría y soporte para *soft delete* mediante campo `Status`.

---

## 🧰 Tecnologías utilizadas

| Tecnología | Uso |
|-----------|-----|
| **.NET 10 Web API** | Backend |
| **Visual Studio 2022/2026** | IDE principal |
| **EF Core + SQL Server** | ORM + Base de datos |
| **Identity** | Usuarios / autenticación |
| **JWT + Refresh Tokens** | Seguridad |
| **JWE + AES-GCM** | Protección avanzada |
| **Azure Blob / File System** | Archivos |
| **Mapster** | Mapeo DTO ↔ Entidad |
| **Serilog + Seq** | Logging |
| **NUnit + Moq** | Pruebas (Test Explorer VS) |

---

## ⚙️ Configuración del proyecto

### 🧩 Requisitos previos

- **SDK .NET 10**  
- **Visual Studio 2022 / 2026**  
  Cargar workloads:
  - ASP.NET & Web Development  
  - Data Storage and Processing  
  - Azure Development (opcional)
- SQL Server (Express / LocalDB)
- Docker Desktop *(opcional para Seq)*

---

### Cadenas de conexión

```json
"ConnectionStrings": {
  "DefaultConnection": "TU_SQL_SERVER",
  "AzureStorageConnection": "TU_STORAGE_CONNECTION"
}
```

---

### Modo de almacenamiento de archivos

```json
"FileConfiguration": {
  "Blob": false
}
```

- `false` → disco local  
- `true` → Azure Blob Storage  

---

## 🌱 Seeder automático

Al iniciar la API:

- Aplica migraciones
- Crea la BD
- Inserta registros iniciales

Sin necesidad de scripts SQL manuales.

---

## 🔐 Autenticación

Soporta:

- Registro
- Login
- Refresh Tokens
- Logout
- Update Profile

Flujo:

```text
Login → Access Token + Refresh Token
Refresh → Nuevo acceso y refresh
Logout → Revocación
```

Los tokens están **cifrados** usando **JWE**.

---

## 📍 Endpoints principales

Incluye:

- `/auths`
- `/properties`
- `/propertyimages`
- `/propertytraces`

Organizados con separación clara Controller → Service → Repository.

---

## 🔎 Filtros y paginación

Incluye parámetros:

- `page`, `pageSize`
- Nombre, dirección, precio, año
- Owner
- Código interno

Los resultados siguen el formato ApiResponse con metadata de paginación.

---

## 🖼️ Manejo de imágenes

- Carga con `multipart/form-data`
- Almacenamiento local o Azure Blob
- SAS URLs para lectura segura si usas Blob

---

## ⚡ Output Caching

Para el endpoint principal de propiedades:

- Mejora rendimiento
- Limpieza automática al crear/actualizar propiedades

---

## 📦 Formato ApiResponse

```json
{
  "success": true,
  "message": "",
  "data": {},
  "pagination": {}
}
```

---

## 🧪 Pruebas unitarias <a id="pruebas-unitarias"></a>

Ejecutadas **directamente en Visual Studio** mediante:

**Test → Test Explorer → Run All**

Frameworks:

- **NUnit**
- **Moq**

Se prueba:

- Auths
- Properties
- PropertyImages
- PropertyTraces
- Servicios y UoW mockeado

---

## 🐳 Docker (opcional) — Seq

Para logs estructurados:

```bash
docker run -d --name seq -e ACCEPT_EULA=Y -p 5341:80 datalust/seq
```

Abrir:

```
http://localhost:5341
```

---

## 🔐 Seguridad avanzada (JWE + AES-GCM)

- El AccessToken es **cifrado (JWE)** antes de enviarse.
- Las respuestas en producción son cifradas con **AES-GCM**.
- Middleware automático según entorno.

Incluye `/debug/decrypt` disponible **solo en Development**.

---

## ▶️ Cómo ejecutar el proyecto <a id="ejecución"></a>

### 1. Clonar

```bash
git clone <repo>
cd RealState
```

### 2. Configurar `appsettings.json`

### 3. Restaurar paquetes

Visual Studio lo hace automáticamente al abrir la solución.

### 4. Ejecutar migraciones (opcional)

Package Manager Console:

```powershell
Update-Database
```

### 5. Ejecutar la API

Presiona **F5** en Visual Studio.

Documentación disponible en:

```
https://localhost:<puerto>/scalar/v1
```

---

## 🚀 Roadmap

- Agregar roles y autorización avanzada
- Cache distribuida (Redis)
- Ordenamiento dinámico
- Frontend SPA
- Pruebas de integración
- Observabilidad con Prometheus/Grafana

---

