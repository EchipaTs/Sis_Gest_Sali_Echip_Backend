# Sis Gest Sali Echip - Backend

API ASP.NET Core 8 pentru gestiunea sălilor, utilizatorilor, rezervărilor, cererilor de examen și orarului.

## Cerințe

- .NET 8 SDK
- SQL Server Express
- Visual Studio 2022 (sau VS Code cu extensia C#)

## Configurare locală (o singură dată)

1. **Connection string.** În `appsettings.json`, secțiunea `ConnectionStrings`, cheia `SisGestSEConnectionString`. Setează numele tău de server:
   ```
   Server=NUMELE_TAU\SQLEXPRESS; Database=SisGestSaliEchipDB; TrustServerCertificate=True; Trusted_Connection=True;
   ```
   Numele serverului îl vezi în SSMS, la conectare.

2. **Certificat HTTPS.** Rulează o dată:
   ```
   dotnet dev-certs https --trust
   ```

3. **Cheia JWT.** Cheia nu se pune în `appsettings.json`. Fiecare dezvoltator își generează propria cheie:
   ```
   dotnet user-secrets init
   ```
   Apoi generează o cheie aleatorie în PowerShell:
   ```powershell
   $b = New-Object byte[] 48
   (New-Object System.Security.Cryptography.RNGCryptoServiceProvider).GetBytes($b)
   [Convert]::ToBase64String($b)
   ```
   Și o salvezi:
   ```
   dotnet user-secrets set "Jwt:Key" "CHEIA_GENERATA"
   ```
   Verifică cu `dotnet
