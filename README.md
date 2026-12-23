# Technical Test API

API REST desarrollada con ASP.NET Core Minimal API como parte de una prueba técnica.

## Tecnologías utilizadas

- .NET 10
- ASP.NET Core Minimal API
- Entity Framework Core 10
- SQLite
- FluentValidation
- CQRS
- Git

## Arquitectura

El proyecto utiliza una separación por responsabilidades:

- Domain: entidades del dominio.
- Application: comandos, consultas y handlers.
- Infrastructure: acceso a datos mediante Entity Framework Core.
- Validators: validaciones de solicitudes.

## Requisitos

- .NET SDK 10
- Git

## Instalación

Clonar el repositorio:

```bash
git clone git@github.com:AxelC-7/TechnicalTest.git
cd TechnicalTest/TechnicalTest