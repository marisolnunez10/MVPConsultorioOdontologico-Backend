\# Aurora — Turnos médicos



App fullstack: API en ASP.NET Core (N-Tier, EF Core, Identity + JWT) y frontend en Next.js.



\## Estructura

\- `Aurora.Domain`: entidades y constantes

\- `Aurora.Application`: DTOs, interfaces y servicios (lógica de negocio)

\- `Aurora.Infrastructure`: DbContext, repositorios, Identity, JWT, seeder

\- `Aurora.API`: controllers, middleware, Program.cs

\- `aurora-frontend`: Next.js



\## Requisitos

.NET 8 SDK, PostgreSQL y Node.js.



\## Backend: configuración

Los secretos no están en el repo. En local se usan User Secrets:



```bash

dotnet user-secrets init --project Aurora.API

dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=ClinicaAurora;Username=postgres;Password=TU\_PASSWORD" --project Aurora.API

dotnet user-secrets set "Jwt:Key" "una-clave-de-al-menos-32-caracteres" --project Aurora.API

```



En el deploy se cargan como variables de entorno (ver `Aurora.API/.env.example`).



\## Backend: correr

```bash

dotnet run --project Aurora.API

```

Al iniciar aplica las migraciones y carga datos de prueba. Swagger en `/swagger`.



\## Usuarios de prueba (contraseña `Aurora123`)

| Rol | Email |

|---|---|

| Paciente | paciente@aurora.com |

| Secretaria | secre@aurora.com |

| Doctor | doctor@aurora.com |



\## Frontend

(completar cuando esté el front: instalar, `.env.local` a partir de `.env.example`, `npm run dev`)

