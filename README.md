# User Management API

Prueba técnica para desarrollar una API REST en C# .NET para gestionar usuarios y su información geográfica.

## Tecnologías

-   **.NET 8**
-   **PostgreSQL**
-   **Dapper**
-   **FluentValidation**
-   **AutoMapper**
-   **Serilog**
-   **Swagger**
-   **Docker**

## Estructura del Proyecto

El proyecto sigue una **Clean Architecture**:

-   **src/UserManager.Domain**: Entidades y reglas de negocio.
-   **src/UserManager.Application**: Casos de uso, DTOs y validaciones.
-   **src/UserManager.Infrastructure**: Acceso a datos (Dapper) y repositorios.
-   **src/UserManager.API**: Controladores y configuración.

## Requisitos Previos

-   .NET 8 SDK
-   Docker & Docker Compose

## Instrucciones de Ejecución

1.  **Clonar el repositorio**.
2.  **Ejecutar la base de datos**:
    ```bash
    docker-compose up -d db
    ```
    Esto levantará un contenedor de PostgreSQL y ejecutará automáticamente los scripts de creación de tablas y procedimientos almacenados ubicados en la carpeta `scripts/`.

3.  **Ejecutar la API**:
    ```bash
    dotnet run --project src/UserManager.API/UserManager.API.csproj
    ```
    O usando Docker:
    ```bash
    docker-compose up --build
    ```

4.  **Acceder a Swagger**:
    Abrir `http://localhost:5000/swagger` (si se usa Docker) o la URL que indique `dotnet run` (usualmente `http://localhost:5200/swagger`).

## Pruebas

Para ejecutar las pruebas unitarias:

```bash
dotnet test
```

## Endpoints Principales

### Usuarios (`/api/Users`)
-   `POST /api/Users`: Crear un usuario.
-   `GET /api/Users`: Obtener todos los usuarios.
-   `PUT /api/Users/{id}`: Actualizar un usuario.
-   `DELETE /api/Users/{id}`: Eliminar un usuario.

### Ubicaciones (`/api/Locations`)
-   `GET /api/Locations/countries`: Obtener países.
-   `GET /api/Locations/countries/{id}/departments`: Obtener departamentos por país.
-   `GET /api/Locations/departments/{id}/municipalities`: Obtener municipios por departamento.
