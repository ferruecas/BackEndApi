# BackEndApi

API REST en **ASP.NET Core** para la gestiÃ³n de empleados.

## CaracterÃ­sticas
- Endpoints para empleados y departamentos.
- SeparaciÃ³n en capas: DTO, Models, Services, Migrations y Utilidades.
- Mapeo entre entidades y DTOs con **AutoMapper** (AutoMapperProfile).
- Persistencia con **Entity Framework Core** sobre SQL Server (base DBEmpleado).

## Stack
- C# / .NET (ASP.NET Core)
- Entity Framework Core + Migrations
- AutoMapper
- SQL Server

## CÃ³mo ejecutar
1.  + "dotnet restore" + 
 +
2. Configura la cadena de conexiÃ³n MyDatabaseConnection en BackEndApi/appsettings.json (usa valores de ejemplo; tu cadena local va en ppsettings.Development.json, que estÃ¡ ignorada).
3.  + "dotnet run" + 
 + 
## Estructura
- Controllers/, DTO/, Models/, Services/, Migrations/, Utilidades/

## Relacionado
- Proyecto de prÃ¡ctica personal, sin frontend asociado en este momento.