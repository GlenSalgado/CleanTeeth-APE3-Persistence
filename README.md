# CleanTeeth — APE 3 (Persistencia)

La solución está organizada para que el árbol del Explorador de soluciones sea igual en Windows y Linux:

```text
Core/
  CleanTeeth.Application/
  CleanTeeth.Domain/
Infrastructure/
  CleanTeeth.FileSystem/
  CleanTeeth.Notifications/
  CleanTeeth.Persistence/
  CleanTeeth.Security/
Presentation/API/CleanTeeth.API/
Tests/
```

## Abrir en Linux Mint con VS Code

Instala Git, el SDK de .NET 10 y Visual Studio Code. Después, en la terminal:

```bash
git clone https://github.com/GlenSalgado/CleanTeeth-APE3-Persistence.git
cd CleanTeeth-APE3-Persistence
code .
```

En VS Code abre `Cleanteeeth.slnx` si no se carga automáticamente.

## Compilar y ejecutar la API

La persistencia usa Microsoft SQL Server. En Linux configura una instancia accesible y sus credenciales mediante la variable de entorno de .NET; la cadena de Windows guardada en `appsettings.json` no sirve para autenticación en Linux:

```bash
export ConnectionStrings__CleanTeethConnectionString='Server=localhost,1433;Database=CleanTeethDb;User Id=sa;Password=TU_CLAVE;TrustServerCertificate=True;Encrypt=False'
dotnet restore Cleanteeeth.slnx
dotnet run --project Presentation/API/CleanTeeth.API/CleanTeeth.API.csproj --launch-profile http
```

La API escucha en `http://localhost:5068`. Para crear o actualizar la base con las migraciones incluidas:

```bash
dotnet tool restore
dotnet ef database update --project Infrastructure/CleanTeeth.Persistence/CleanTeeth.Persistence.csproj --startup-project Presentation/API/CleanTeeth.API/CleanTeeth.API.csproj
```

La misma variable `ConnectionStrings__CleanTeethConnectionString` debe estar definida antes de ejecutar la actualización de base de datos.

## Pruebas de integración con SQL Server

Las pruebas de Persistence borran y vuelven a crear `CleanTeethTests`; las pruebas de API hacen lo mismo con `CleanTeethApiTests`. No uses esas bases para datos que quieras conservar. Para ejecutar las tres pruebas de persistencia desde Linux contra un SQL Server accesible por Tailscale:

```bash
export CLEAN_TEETH_SQLSERVER='Server=100.116.168.99,1433;User Id=TU_USUARIO_SQL;Password=TU_CLAVE;TrustServerCertificate=True;Encrypt=False'
dotnet test Tests/CleanTeeth.Persistence.Tests/CleanTeeth.Persistence.Tests.csproj
```

El servidor debe aceptar conexiones TCP por ese puerto y el usuario SQL debe poder crear y eliminar bases. Al terminar, en SSMS actualiza la lista de bases y revisa `CleanTeethTests` → Tables → `dbo.DentalOffices`; las pruebas la dejan con la fila `Consultorio Norte`.
