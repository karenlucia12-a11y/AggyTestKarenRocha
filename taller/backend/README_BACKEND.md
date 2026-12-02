# Backend (Visual Studio 2026)

1. Crear proyecto: ASP.NET Core Web API (.NET 10), nombre `TallerApi`, con controladores (no minimal API).
2. Copiar las carpetas Models, Data, Dtos, Services, Controllers y reemplazar Program.cs / appsettings.json.
3. Paquetes NuGet (Package Manager Console):
   Install-Package Npgsql.EntityFrameworkCore.PostgreSQL
   Install-Package EFCore.NamingConventions
   Install-Package Swashbuckle.AspNetCore
4. Cadena de conexión SIN guardarla en el código (clic derecho al proyecto > Manage User Secrets):
   {
     "ConnectionStrings": {
       "Default": "Host=34.72.138.52;Port=5433;Database=taller_karen_rocha;Username=cand_karen_rocha;Password=TU_PASSWORD"
     }
   }
5. Ejecutar 01_schema.sql y 02_seed.sql en la BD (DBeaver, pgAdmin o psql).
6. F5 -> Swagger en /swagger. Si el puerto https cambia, ajustar VITE_API_URL en el front.
