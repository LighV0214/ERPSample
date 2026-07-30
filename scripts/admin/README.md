# Admin bootstrap

This project uses two separate admin paths:

- Development seed: when `ASPNETCORE_ENVIRONMENT=Development`, the API reads `DevelopmentAdminSeed` from user-secrets or environment variables and seeds that admin at startup if the user does not already exist.
- Production bootstrap: create the first production admin explicitly with SQL so production behavior stays predictable. Do not run this from app startup.

Configure local dev seed credentials with user-secrets:

```powershell
dotnet user-secrets set "DevelopmentAdminSeed:Email" "admin@dev.local" --project .\src\ERPSample.Api
dotnet user-secrets set "DevelopmentAdminSeed:Password" "Admin@123" --project .\src\ERPSample.Api
```

## Production bootstrap

1. Restore packages if needed.

   ```powershell
   dotnet restore ERPSample.sln
   ```

2. Generate a local SQL file. The script prompts for the admin password and writes a BCrypt hash, not the plain password.

   ```powershell
   .\scripts\admin\New-AdminSql.ps1 -Email admin@mini.com
   ```

3. Run the SQL against the target database.

   ```powershell
   psql "Host=localhost;Port=5432;Database=erpsample_dev;Username=postgres" -f scripts\admin\create-admin.local.sql
   ```

`create-admin.local.sql` is ignored by Git because it contains a password hash.

