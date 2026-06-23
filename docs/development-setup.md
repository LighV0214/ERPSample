# Development Setup

## User secrets

`ERPSample.Api` uses .NET user-secrets for local values that should not be committed.

Set the required secrets after cloning:

```powershell
dotnet user-secrets set "Jwt:SecretKey" "replace-with-a-local-secret-at-least-32-characters" --project src\ERPSample.Api\ERPSample.Api.csproj
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=erpsample_dev;Username=postgres;Password=postgres" --project src\ERPSample.Api\ERPSample.Api.csproj
```

List configured local secrets:

```powershell
dotnet user-secrets list --project src\ERPSample.Api\ERPSample.Api.csproj
```

Do not commit real connection strings, database passwords, or JWT signing keys.
