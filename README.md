# Technical Test API

API REST desarrollada con ASP.NET Core Minimal API sobre .NET 10. Implementa la administración de usuarios, direcciones y monedas, además de conversión de divisas. El acceso a todos los endpoints está protegido mediante API Key.

## Tecnologías utilizadas

- .NET 10
- ASP.NET Core Minimal API
- Entity Framework Core 10
- SQLite
- FluentValidation
- CQRS (Commands / Queries)
- ASP.NET Core PasswordHasher
- Git

## Arquitectura

El proyecto separa las responsabilidades en las siguientes carpetas:

- `Domain/Entities`: entidades del dominio (`User`, `Address` y `Currency`).
- `Application`: comandos, consultas y handlers.
- `Infrastructure/Data`: contexto de Entity Framework Core.
- `Validators`: validadores de solicitudes mediante FluentValidation.
- `Migrations`: migraciones de Entity Framework Core.

## Requisitos previos

- .NET SDK 10
- Git
- Herramienta `dotnet-ef` versión 10 (para crear o aplicar migraciones).

Instalación de `dotnet-ef`, si todavía no está instalada:

```bash
dotnet tool install --global dotnet-ef --version 10.0.16
```

## Descargar el proyecto

```bash
git clone https://github.com/AxelC-7/TechnicalTest.git
cd TechnicalTest
```

## Configuración

La configuración de SQLite y la API Key se encuentra en `appsettings.json`.

Configuración de base de datos:

```json
"ConnectionStrings": {
  "DefaultConnection": "Data Source=technicaltest.db"
}
```

La base de datos `technicaltest.db` se crea en el directorio del proyecto al aplicar las migraciones.

API Key de prueba:

```json
"ApiKey": {
  "Key": "technical-test-key-2026"
}
```

Para todas las solicitudes se debe enviar el header:

```http
X-API-KEY: technical-test-key-2026
```

La clave incluida es únicamente para evaluación y desarrollo. En un entorno productivo debe reemplazarse y mantenerse fuera del control de versiones.

## Restaurar, crear la base de datos y ejecutar

Desde el directorio que contiene `TechnicalTest.csproj`, ejecutar:

```bash
dotnet restore
dotnet ef database update
dotnet build
dotnet run
```

La API mostrará en la terminal la dirección local en la que está escuchando. Utilizar esa dirección como URL base para las solicitudes.

Para crear una nueva migración después de modificar el modelo:

```bash
dotnet ef migrations add NombreDeLaMigracion
dotnet ef database update
```

## Seguridad

Todos los endpoints requieren el header `X-API-KEY`.

- Si el header no está presente, la API responde `401 Unauthorized`.
- Si la clave es incorrecta, la API responde `401 Unauthorized`.
- Si la clave es correcta, la solicitud continúa hacia el endpoint correspondiente.

## Endpoints implementados

Todos los endpoints indicados a continuación requieren el header `X-API-KEY`.

### Users

| Método | Endpoint | Descripción |
|---|---|---|
| POST | `/users` | Crear un usuario. |
| GET | `/users` | Listar usuarios. |
| GET | `/users?isActive=true` | Listar usuarios filtrando por estado. |
| GET | `/users/{id}` | Obtener un usuario por ID. |
| PUT | `/users/{id}` | Actualizar nombre, email y estado del usuario. |
| DELETE | `/users/{id}` | Eliminar un usuario. |

Ejemplo para crear un usuario:

```bash
curl -i -X POST http://localhost:5220/users \
  -H "X-API-KEY: technical-test-key-2026" \
  -H "Content-Type: application/json" \
  -d '{"name":"Axel","email":"axel@example.com"}'
```

El endpoint genera una contraseña aleatoria y almacena su hash. El hash nunca se devuelve en las respuestas.

### Addresses

| Método | Endpoint | Descripción |
|---|---|---|
| POST | `/users/{userId}/addresses` | Crear una dirección para un usuario. |
| GET | `/users/{userId}/addresses` | Listar las direcciones de un usuario. |
| PUT | `/addresses/{id}` | Actualizar una dirección. |
| DELETE | `/addresses/{id}` | Eliminar una dirección. |

Ejemplo para crear una dirección:

```bash
curl -i -X POST http://localhost:5220/users/1/addresses \
  -H "X-API-KEY: technical-test-key-2026" \
  -H "Content-Type: application/json" \
  -d '{"street":"Av. Ejemplo 123","city":"Asuncion","country":"Paraguay","zipCode":"1234"}'
```

Cada dirección pertenece a un usuario mediante la relación `UserId`. La clave foránea está configurada para eliminar las direcciones asociadas cuando se elimina su usuario.

### Currencies

| Método | Endpoint | Descripción |
|---|---|---|
| GET | `/currencies` | Listar monedas. |
| POST | `/currencies` | Registrar una moneda. |

Ejemplo para registrar una moneda:

```bash
curl -i -X POST http://localhost:5220/currencies \
  -H "X-API-KEY: technical-test-key-2026" \
  -H "Content-Type: application/json" \
  -d '{"code":"PYG","name":"Guarani paraguayo","rateToBase":1}'
```
```bash
curl -i -X POST http://localhost:5220/currencies \
  -H "X-API-KEY: technical-test-key-2026" \
  -H "Content-Type: application/json" \
  -d '{"code":"USD","name":"Dólar estadounidense","rateToBase":7300}'
```

El código de moneda debe ser único. `RateToBase` debe ser mayor que cero.

### Currency conversion

| Método | Endpoint | Descripción |
|---|---|---|
| POST | `/currency/convert` | Convertir un importe entre dos monedas registradas. |

Ejemplo de conversión:

```bash
curl -i -X POST http://localhost:5220/currency/convert \
  -H "X-API-KEY: technical-test-key-2026" \
  -H "Content-Type: application/json" \
  -d '{"fromCurrencyCode":"USD","toCurrencyCode":"PYG","amount":10}'
```

La conversión utiliza la fórmula:

```text
convertedAmount = amount * from.RateToBase / to.RateToBase
```

Ambas monedas deben existir y el importe debe ser mayor que cero.

## Validaciones y respuestas HTTP

Las solicitudes se validan mediante FluentValidation. Entre otras reglas:

- Nombre, email y campos obligatorios no pueden estar vacíos.
- El email debe tener un formato válido y ser único.
- Los códigos de moneda deben ser únicos.
- `RateToBase` y el importe de conversión deben ser mayores que cero.
- La dirección debe estar asociada a un usuario existente.

La API utiliza códigos HTTP según el resultado de la operación, por ejemplo:

- `200 OK`: consulta o actualización exitosa.
- `201 Created`: recurso creado.
- `204 No Content`: eliminación exitosa.
- `400 Bad Request`: solicitud o datos inválidos.
- `401 Unauthorized`: API Key ausente o incorrecta.
- `404 Not Found`: recurso o moneda no encontrado.
- `409 Conflict`: conflicto con un dato único, como email o código de moneda.

## Alcance implementado

- CRUD de usuarios.
- Email único y validación de solicitudes.
- Almacenamiento de contraseña mediante hash.
- Relación uno a muchos entre usuarios y direcciones.
- CRUD de direcciones.
- Consulta y registro de monedas.
- Conversión entre monedas registradas.
- Protección global de endpoints mediante API Key.
- Persistencia SQLite con Entity Framework Core y migraciones.
- Organización CQRS con Commands, Queries y Handlers.

## Fuera del alcance

- Inicio de sesión de usuarios y emisión de tokens de autenticación.
- Gestión de contraseñas proporcionadas por el usuario: el endpoint de creación genera una contraseña aleatoria y almacena su hash, de acuerdo con el contrato solicitado para `POST /users`.

## Repositorio

https://github.com/AxelC-7/TechnicalTest
