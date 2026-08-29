# Task Management API

Backend de gestión de proyectos y tareas construido en **.NET 10** siguiendo **Clean Architecture** (Domain / Application / Infrastructure / Api), con notificaciones en tiempo real vía **SignalR (WebSocket)** y envío de **correos** por SMTP.

## Tabla de contenidos

- [Instalación y puesta en marcha desde cero](#instalación-y-puesta-en-marcha-desde-cero)
- [Arquitectura del proyecto](#arquitectura-del-proyecto)
- [Funcionalidades desarrolladas](#funcionalidades-desarrolladas)
- [Conexiones disponibles (HTTP y WebSocket)](#conexiones-disponibles-http-y-websocket)
- [Lógica de negocio](#lógica-de-negocio)

---

## Instalación y puesta en marcha desde cero

### Requisitos previos

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Docker](https://www.docker.com/) (para levantar PostgreSQL vía `docker-compose`) — alternativamente, cualquier instancia de PostgreSQL propia.
- Una cuenta SMTP de pruebas (por ejemplo [Mailtrap](https://mailtrap.io)) si se quiere probar el envío de correos.

### 1. Clonar el repositorio

```bash
git clone https://github.com/ElGatoProyectos/gestion-tareas-con-notificacion.net.git
cd gestion-tareas-con-notificacion.net/project
```

### 2. Levantar la base de datos (PostgreSQL)

El repositorio incluye un `docker-compose.yml` que levanta PostgreSQL. Las variables (`POSTGRES_USER`, `POSTGRES_PASSWORD`, `POSTGRES_DB`, `POSTGRES_PORT`) ya tienen valores por defecto en `.env.example` — cópialo a `.env` si quieres personalizarlos:

```bash
cp .env.example .env
docker compose up -d
```

Esto expone Postgres en `localhost:5432` con la base `task_management`.

### 3. Restaurar dependencias

```bash
dotnet restore
```

### 4. Configurar secretos de desarrollo (`dotnet user-secrets`)

Los valores sensibles **no** están en `appsettings.json` (contiene solo placeholders `SET_VIA_USER_SECRETS_OR_ENV_VAR`). En desarrollo se cargan desde el almacén local de `dotnet user-secrets`, ligado al proyecto `TaskManagement.Api` vía el `<UserSecretsId>` de su `.csproj`.

Desde la carpeta `project`:

```bash
dotnet user-secrets init --project src/TaskManagement.Api

dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=task_management;Username=postgres;Password=postgres" --project src/TaskManagement.Api

dotnet user-secrets set "Jwt:Key" "UNA_CLAVE_LARGA_Y_ALEATORIA_DE_AL_MENOS_32_CARACTERES" --project src/TaskManagement.Api

dotnet user-secrets set "Smtp:Username" "tu_usuario_smtp" --project src/TaskManagement.Api
dotnet user-secrets set "Smtp:Password" "tu_password_smtp" --project src/TaskManagement.Api
```

> El resto de la configuración de `Smtp` (host, puerto, remitente) y de `Jwt` (issuer, audience, expiración) sí vive en `appsettings.json` porque no es secreta; ajústala si tu proveedor SMTP difiere de Mailtrap.
>
> Para producción no se usa `user-secrets` (es solo de desarrollo): esos mismos valores se deben inyectar como **variables de entorno**, usando `__` como separador de nivel (ej. `Smtp__Password`, `ConnectionStrings__DefaultConnection`).

### 5. Aplicar migraciones de base de datos

```bash
dotnet tool restore # solo si dotnet-ef no está instalado globalmente
dotnet ef database update --project src/TaskManagement.Infrastructure --startup-project src/TaskManagement.Api
```

### 6. Cargar configuración inicial obligatoria (multitabla)

El sistema de adjuntos depende de una fila de configuración en la tabla `multi_table` con `Key = "QUANTITY_FIELDS_PER_TASK"` (máximo de adjuntos por tarea, hasta 3). Insértala manualmente (o vía seed/migración propia) antes de crear adjuntos, por ejemplo:

```sql
INSERT INTO multi_table ("Name", "Key", "Value") VALUES ('Cantidad de adjuntos por tarea', 'QUANTITY_FIELDS_PER_TASK', '3');
```

### 7. Ejecutar la API

```bash
dotnet run --project src/TaskManagement.Api
```

Por defecto queda disponible en:

- HTTP: `http://localhost:5023`
- HTTPS: `https://localhost:7019`

En entorno `Development` se expone además documentación OpenAPI interactiva (Scalar) en `/scalar` (`app.MapScalarApiReference()`).

### 8. (Opcional) Cliente de prueba de WebSocket

En `../ws-test-client/index.html` (fuera de esta carpeta, en la raíz del repo de trabajo) hay un cliente HTML standalone basado en `@microsoft/signalr` para probar la recepción de notificaciones en tiempo real. Basta abrirlo en el navegador, indicar la URL base de la API y un token JWT válido (obtenido desde `POST /api/Auth/login`, campo `accessToken`) y conectar.

---

## Arquitectura del proyecto

Clean Architecture en 4 capas, organizadas por *vertical slices* (una carpeta por caso de uso):

```
src/
  TaskManagement.Domain          Entidades y enums puros, sin dependencias externas
  TaskManagement.Application     Casos de uso (Features/{Entidad}/{Commands|Queries}/{CasoDeUso}),
                                  contratos (Abstractions/), validadores (FluentValidation)
  TaskManagement.Infrastructure  EF Core + PostgreSQL, repositorios, envío de correo (MailKit),
                                  hosted services (background jobs)
  TaskManagement.Api             Controladores REST, Hub de SignalR, autenticación JWT, DI raíz
```

Reglas de dependencia: `Api` → `Infrastructure`/`Application` → `Domain`. La capa `Application` nunca referencia tipos de ASP.NET Core, SignalR o MailKit directamente; siempre a través de una interfaz en `Application/Abstractions/` implementada en `Infrastructure` o `Api`.

---

## Funcionalidades desarrolladas

- **Usuarios y autenticación**: registro de usuario (con correo de bienvenida) y login con JWT (access token de vida corta + refresh token con rotación y revocación, ver más abajo).
- **Proyectos**: creación, edición, borrado, listado paginado (propios / donde participa) y detalle. Tipo `Personal` o `Compartido`.
- **Invitaciones a proyectos**: invitar por correo, listar invitaciones recibidas, aceptar/rechazar, eliminar a un miembro invitado del proyecto.
- **Tareas**: creación (con hasta 3 adjuntos), edición, borrado, listado paginado por proyecto (con filtros de usuario asignado / estado / vencidas), detalle, y **cambio de estado** con reglas de permisos y de negocio (ver más abajo).
- **Adjuntos**: subida/edición/borrado/descarga de archivos de una tarea, con validación de tipo (PDF, Word, Markdown, imágenes, Excel) y tamaño máximo (10 MB), y cuota configurable de cantidad por tarea.
- **Vencimiento automático de tareas**: job recurrente en segundo plano que marca tareas como vencidas (`isLapsed = true`) al llegar su `EndDate`, y avisa una única vez cuando faltan menos de 24 h para vencer.
- **Notificaciones in-app**: registro persistente por usuario, con lectura paginada tipo *infinite scroll* (cursor) y filtro por leídas/no leídas.
- **Notificaciones en tiempo real (WebSocket / SignalR)**: push inmediato al usuario dueño de la notificación en cuanto se genera, sin necesidad de refrescar.
- **Notificaciones por correo**: bienvenida al registrarse, asignación de tarea, tarea por vencer, invitación a proyecto recibida, invitación aceptada.
- **Multitabla de configuración**: catálogo genérico clave-valor jerárquico (`multi_table`) usado hoy para parametrizar la cantidad máxima de adjuntos por tarea; expuesto también por API para lectura/edición general.
- **Etiquetas de proyecto**: modeladas en el dominio y la base de datos (`Label`, `ProjectLabel`, relación muchos-a-muchos con `Project`), pendientes de exponer vía endpoint propio.
- **Secretos fuera del código**: cadena de conexión, clave JWT y credenciales SMTP se resuelven vía `dotnet user-secrets` en desarrollo (o variables de entorno en producción), nunca hardcodeados en `appsettings.json`.

---

## Conexiones disponibles (HTTP y WS)

Base URL de desarrollo: `http://localhost:5023`. Todas las rutas bajo `/api/**` salvo `Auth` y `Users` (creación) requieren header `Authorization: Bearer {accessToken}`.

### Auth

| Método | Ruta | Descripción |
|---|---|---|
| POST | `/api/Auth/login` | Login (`email`, `password`) → `{ id, username, email, accessToken, refreshToken }` |
| POST | `/api/Auth/refresh` | Canjea un `refreshToken` vigente por un par nuevo (`accessToken` + `refreshToken`). El token usado queda revocado (rotación) |
| POST | `/api/Auth/logout` | Revoca un `refreshToken` (cierre de sesión explícito) |

El `accessToken` (JWT) expira en `Jwt:ExpiryMinutes` (30 min por defecto) y es el que se usa en `Authorization: Bearer`. El `refreshToken` es un valor opaco de vida larga (`Jwt:RefreshTokenExpiryDays`, 30 días por defecto) que solo sirve para `POST /api/Auth/refresh`; se guarda hasheado (SHA-256) en la base, nunca en texto plano. Cada canje **rota** el refresh token (invalida el usado, entrega uno nuevo); si un cliente presenta un refresh token que ya fue usado/revocado, el servidor interpreta que pudo haber sido robado y revoca **todas** las sesiones activas de ese usuario como medida defensiva, obligando a un nuevo login en todos los dispositivos.

### Users

| Método | Ruta | Descripción |
|---|---|---|
| POST | `/api/Users` | Registro de usuario (envía correo de bienvenida) |
| GET | `/api/Users?page&limit&search` | Listado paginado |

### Projects

| Método | Ruta | Descripción |
|---|---|---|
| POST | `/api/Projects` | Crear proyecto (`title`, `description`, `type`) |
| GET | `/api/Projects/{id}` | Detalle |
| GET | `/api/Projects?page&limit&owner` | Listado paginado (propios o donde participa) |
| PUT | `/api/Projects/{id}` | Editar |
| DELETE | `/api/Projects/{id}` | Eliminar |
| POST | `/api/Projects/invitations` | Invitar usuario por correo a un proyecto compartido |
| GET | `/api/Projects/invitations_received?page&limit&status` | Invitaciones recibidas |
| POST | `/api/Projects/response_invitation` | Aceptar/rechazar invitación (`invitation_id`, `response`) |
| DELETE | `/api/Projects/delete_users_invitated` | Quitar a un miembro invitado del proyecto |

### Tasks

| Método | Ruta | Descripción |
|---|---|---|
| POST | `/api/Task` (`multipart/form-data`) | Crear tarea (hasta 3 adjuntos) |
| GET | `/api/Task/by_project/{id}?page&limit&userAssignedId&status&isLapsed` | Listado paginado por proyecto |
| GET | `/api/Task/{id}` | Detalle |
| PUT | `/api/Task/{id}` | Editar |
| PATCH | `/api/Task/update_status/{id}` | Cambiar estado (ver reglas de negocio) |
| DELETE | `/api/Task/{id}` | Eliminar |

### Attachment

| Método | Ruta | Descripción |
|---|---|---|
| POST | `/api/Attachment/for_task` (`multipart/form-data`) | Adjuntar archivo a una tarea |
| PUT | `/api/Attachment/{id}` (`multipart/form-data`) | Reemplazar archivo |
| DELETE | `/api/Attachment/{id}` | Eliminar |
| GET | `/api/Attachment/{id}` | Metadatos + URL de descarga |
| GET | `/api/Attachment/{id}/file` | Descargar archivo |

### Notifications

| Método | Ruta | Descripción |
|---|---|---|
| GET | `/api/Notifications?nextCursorId&read` | Listado in-app paginado por cursor (más recientes primero) |

### Settings (multitabla)

| Método | Ruta | Descripción |
|---|---|---|
| GET | `/api/Settings?page&limit&search` | Listado paginado |
| GET | `/api/Settings/{id}` | Detalle |
| PATCH | `/api/Settings/{id}` | Editar (`name`, `value`, `parentId`) |

### WebSocket (SignalR)

| Endpoint | Descripción |
|---|---|
| `wss://.../hubs/notifications` | Hub de notificaciones en tiempo real. Requiere JWT autenticado. |

- **Autenticación**: el navegador no puede enviar el header `Authorization` en el *handshake* de WebSocket, así que el token se pasa por query string: el cliente SignalR lo hace mediante `accessTokenFactory` (`?access_token=...`), y el servidor lo valida solo para la ruta `/hubs/notifications` (`JwtBearerEvents.OnMessageReceived`).
- **Targeting por usuario**: cada conexión se identifica por el claim `sub` del JWT (`ClaimsUserIdProvider`), de forma que el backend puede empujar eventos a `Clients.User(userId)` sin necesidad de *groups* manuales.
- **Evento recibido por el cliente**: `ReceiveNotification`, con el payload:
  ```ts
  { id: number, title: string, message: string, taskId: number | null, projectId: number | null, createdAt: string }
  ```
- **Negociación**: si el cliente usa el transporte por defecto de SignalR, primero hace un `POST /hubs/notifications/negotiate` (sujeto a CORS). El backend no tiene CORS configurado para el hub, así que en el cliente de prueba se usa `skipNegotiation: true` + `transport: WebSockets` para ir directo al WebSocket. Un frontend real que necesite *fallback* a long-polling deberá configurar CORS para esta ruta.

---

## Lógica de negocio

### Usuarios y proyectos

Un usuario puede crear uno o más proyectos y también puede ser invitado a proyectos de otros usuarios. Cada proyecto tiene:

- **Título, descripción, tipo** (`Personal` o `Compartido`) y **etiquetas** (modeladas en la base de datos para clasificación futura).
- Un **usuario propietario** (`CreatedById`), dueño del proyecto.
- Cero o más **usuarios invitados** (tabla `UserProject`), cada uno con un flag `CanCreateTasks` que el propietario puede activar para delegar la creación de tareas.

**Personal vs. Compartido**: un proyecto `Personal` no admite invitaciones — sirve para que el propio usuario organice sus tareas. Un proyecto `Compartido` sí permite invitar a otros usuarios por correo electrónico.

### Tareas

Actividades con fecha de inicio y fin que deben completarse dentro de un proyecto, siempre asignadas a un usuario (`UserAssignedId`). Datos: nombre, descripción, hasta 3 adjuntos, fecha de inicio, fecha de fin, usuario asignado, estado y bandera de vencimiento (`isLapsed`).

**Estados**: `Pendiente` → `EnProgreso` → `Completado` (transición libre entre los tres, no forzosamente lineal).

**Permisos para crear/gestionar tareas en un proyecto**: el propietario del proyecto siempre puede; un usuario invitado solo si tiene `CanCreateTasks = true`.

**Cambio de estado (`PATCH /api/Task/update_status/{id}`)**:
- Puede ejecutarlo el propietario del proyecto, un invitado con permiso de gestión de tareas, o el propio usuario asignado a la tarea.
- Intentar poner el mismo estado que ya tiene la tarea es un error (400).
- Al pasar a `Completado` se registra `dateCompleted = ahora` y se limpia `isLapsed`.
- Al salir de `Completado` hacia otro estado, `dateCompleted` vuelve a `null`.

**Vencimiento automático**: un `BackgroundService` recurrente (cada 15 min) revisa las tareas:
- Si `EndDate` ya pasó y la tarea no está `Completado` ni ya marcada, la marca `isLapsed = true`.
- Si a `EndDate` le faltan 24 h o menos y aún no se avisó (`dueSoonNotifiedAt == null`), dispara la notificación de "por vencer" y guarda `dueSoonNotifiedAt` para no repetir el aviso.

### Notificaciones

**El usuario invitado (asignado a la tarea) recibe notificación cuando:**
- Se le asigna una tarea nueva (in-app + correo).
- La tarea que tiene asignada está por vencer y no se ha completado (in-app + correo, una sola vez por tarea).
- Se realizan cambios sobre esa tarea (in-app).

**El usuario propietario recibe notificación cuando:**
- Una tarea que creó, asignada a un usuario invitado, cambia de estado **por acción de ese usuario invitado** (in-app). No se notifica si el propio propietario es quien cambia el estado, ni si la tarea está autoasignada al propietario.

**Invitaciones a proyectos:**
- Al crear una invitación, se notifica al usuario invitado (in-app + correo).
- Al **aceptar** una invitación, se notifica a quien invitó (in-app + correo). Si se **rechaza**, no se genera ninguna notificación.

Todas las notificaciones quedan persistidas (`Notification`: título, mensaje, `read`, `createdAt`, referencia opcional a `Task` o a `Project`) y se entregan por dos canales adicionales cuando corresponde: push inmediato por WebSocket al usuario destinatario, y correo electrónico asíncrono (cola en memoria + `BackgroundService` con MailKit/SMTP). La escritura en base de datos, el push por WebSocket y el envío del correo están orquestados para que el push/correo solo ocurra **después** de que la transacción que originó la notificación se haya confirmado con éxito.

### Adjuntos

Hasta 3 archivos por tarea (límite configurable vía la multitabla, clave `QUANTITY_FIELDS_PER_TASK`), tipos permitidos: PDF, Word (`.doc`/`.docx`), Markdown, imágenes (`.jpg`/`.jpeg`/`.png`/`.gif`/`.webp`) y Excel (`.xls`/`.xlsx`), tamaño máximo 10 MB por archivo.
