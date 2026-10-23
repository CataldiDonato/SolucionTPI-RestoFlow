# RestoFlow – Sistema de gestión para restaurantes

Trabajo Práctico Integrador – Tecnologías de Desarrollo de Software IDE (.NET).
Integrantes: Cataldi, Donato · Curti, Tomás · Vada, Gaspar Ignacio.

RestoFlow administra el salón de un restaurante: mesas, reservas, carta (categorías y productos con historial de precios),
toma de pedidos (comandas maestro/detalle), monitor de cocina, cobro y reportes de ventas.
Funciona en **escritorio (Windows Forms)** y **web (Blazor Server)**; ambas interfaces consumen la misma **WebAPI** con autenticación **JWT**.

## Requisitos

- Visual Studio 2022 (17.8+) con las cargas de trabajo "Desarrollo de ASP.NET y web" y "Desarrollo de escritorio de .NET"
- .NET 8 SDK
- SQL Server LocalDB (`(localdb)\mssqllocaldb`, se instala con Visual Studio)
- Certificado HTTPS de desarrollo confiable: `dotnet dev-certs https --trust`

## Cómo ejecutarlo

1. Abrir `SolucionTPI.sln`.
2. Clic derecho en la solución → **Configurar proyectos de inicio** → *Varios proyectos de inicio* → marcar **Iniciar** en
   `WebAPI`, `RestoFlowBlazor` y `RestoFlow.WinForms` (la WebAPI primero).
3. F5. La WebAPI crea sola la base `RestoFlowDB_Final` con datos de prueba si no existe.

| Proyecto | URL |
|---|---|
| WebAPI (Swagger) | https://localhost:7132/swagger |
| Web (Blazor) | https://localhost:7059 |
| Escritorio | se conecta a la API en `https://localhost:7132/` (configurable con la variable de entorno `RESTOFLOW_API_URL`) |

Para volver a generar los datos de prueba, borrar la base `RestoFlowDB_Final` (SSMS o "Explorador de objetos de SQL Server") y reiniciar la WebAPI.
Las comandas de prueba se generan en las 4 semanas previas a la fecha de creación de la base.

## Usuarios de prueba

| Perfil | Email | Contraseña | Acceso |
|---|---|---|---|
| Administrador | admin@restoflow.com | admin123 | Todo, incluidos Usuarios, Productos/Categorías y Reportes |
| Mozo | mozo@restoflow.com | mozo123 | Mesas, Reservas, Comandas, Dashboard |
| Mozo | lucia@restoflow.com | mozo123 | Ídem |
| Cocinero | cocinero@restoflow.com | cocinero123 | Monitor de Cocina |
| Cocinero | diego@restoflow.com | cocinero123 | Ídem |

## Arquitectura

| Proyecto | Capa |
|---|---|
| `Domain.Model` | Modelo de dominio (entidades, enums y reglas propias de cada entidad) |
| `DTOs` | Objetos de transferencia compartidos entre API y clientes |
| `Data` | Acceso a datos: Entity Framework Core (repositorios) + **ADO.NET** (`ReporteRepository`) |
| `Application.Services` | Lógica de negocio y validaciones |
| `WebAPI` | Servicios HTTP (Minimal API), JWT, autorización por rol, Swagger |
| `API.Clients` | Clientes HTTP con token JWT usados por la app de escritorio |
| `RestoFlow.WinForms` (carpeta `WinFormsApp1`) | UI de escritorio |
| `RestoFlowBlazor` | UI web |

## Requerimientos cubiertos

- Login y logout en ambas interfaces, autenticación con token JWT y autorización por rol (en la API y en la UI).
- 6 ABMC: Usuarios, Mesas, Categorías, Productos, Reservas y Comandas.
- Búsqueda con filtros: Productos (nombre, categoría y tipo), Reservas y Usuarios.
- Maestro/Detalle: Comanda / DetalleComanda (alta, edición de ítems, cobro, cancelación y baja).
- Reportes (escritorio y web): *Ventas por día* (gráfico de barras) y *Productos más vendidos* (gráfico de barras horizontales).
  Escritorio con ScottPlot (exporta a CSV), web con Chart.js (imprimible).
- ADO.NET en `Data/ReporteRepository.cs`; el resto del acceso a datos con Entity Framework Core.
- Validaciones en UI y en dominio/servicios (la API devuelve 400 con el mensaje, que ambas UIs muestran).
