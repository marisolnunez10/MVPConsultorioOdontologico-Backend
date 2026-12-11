# MVP Consultorio Odontológico - Aurora | Backend

Sistema de gestión para un Consultorio Odontológico Aurora.

Permite gestionar pacientes, odontólogos, turnos, y la atención del consultorio.

## Tecnologías

- C# / .NET
- Arquitectura en capas
- Entity Framework / SQL Server

## Estructura del proyecto

Controllers/ -> Endpoints de la API

Dtos/ -> Objetos de transferencia de datos

Models/ -> Entidades de la base de datos

Repositories/ -> Acceso a datos

Services/ -> Lógica de negocio

## Cómo correrlo

1. Abrir el archivo .sln en Visual Studio
2. Restaurar los paquetes NuGet
3. Configurar la cadena de conexión en appsettings.json
4. Darle Play / F5

## Endpoints principales

- GET /api/pacientes - Listar pacientes
- POST /api/pacientes - Crear paciente
- GET /api/turnos - Listar turnos
- POST /api/turnos - Crear turno
