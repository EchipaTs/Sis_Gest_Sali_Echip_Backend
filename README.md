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
   Verifică cu `dotnet user-secrets list`. Cheia trebuie să aibă minim 32 de caractere, altfel login-ul dă `500`.

4. **Baza de date.** Din folderul backend-ului:
   ```
   dotnet restore
   dotnet ef database update
   ```
   Comanda creează baza `SisGestSaliEchipDB` din migrații.

## Rulare

Din Visual Studio (F5), sau din terminal:
```
dotnet run
```

API-ul pornește pe `https://localhost:7131`. Swagger: `https://localhost:7131/swagger`.

Frontend-ul trebuie să ruleze pe `http://localhost:4200`. Altă adresă este blocată de CORS din `Program.cs`. Dacă portul backend-ului diferă de `7131`, actualizează `apiUrl` în `src/environments/environment.ts` din frontend.

## Autentificare

Toate endpoint-urile, în afară de login, cer un token JWT.

1. `POST /api/Auth/login` cu `{ "email": "...", "password": "..." }`.
2. Răspunsul conține `token` și `user`.
3. Fiecare cerere trebuie să aibă antetul `Authorization: Bearer <token>`.
4. În Swagger: apasă **Authorize**, lipește tokenul (fără cuvântul `Bearer`), apoi **Authorize** și **Close**.

Tokenul expiră după 480 de minute. După expirare, răspunsul este `401`.

## Roluri

| Rol | Ce poate face |
|---|---|
| `admin` | Acces complet. Creează conturi, schimbă parolele altor utilizatori (cu excepția altor admini). |
| `secretariat` | Administrează sălile și utilizatorii, aprobă cererile de examen, importă orarul. |
| `teacher` | Rezervă direct săli. Descarcă orarul. |
| `group_leader` | Trimite cereri de examen. |

Răspunsuri: `401` lipsește tokenul sau e invalid, `403` rolul nu are voie.

## Endpoint-uri

| Metodă | Rută | Cine poate |
|---|---|---|
| POST | `/api/Auth/login` | toți (anonim) |
| GET | `/api/Rooms` | orice utilizator logat |
| GET | `/api/Rooms/search` | orice utilizator logat |
| POST, PUT, DELETE | `/api/Rooms` | secretariat, admin |
| GET | `/api/Users` | secretariat, admin |
| POST | `/api/Users` | secretariat, admin |
| PUT | `/api/Users/{id}` | secretariat, admin |
| DELETE | `/api/Users/{id}` | secretariat, admin |
| PUT | `/api/Users/{id}/password` | admin |
| GET, POST | `/api/Reservations` | teacher, secretariat |
| POST | `/api/Reservations/{id}/cancel` | teacher, secretariat |
| POST | `/api/ExamRequests` | group_leader |
| POST | `/api/ExamRequests/{id}/review` | admin, secretariat |
| POST | `/api/Schedule/import` | admin, secretariat |
| GET | `/api/Schedule/ics/teacher/{userId}?semester=` | orice utilizator logat |
| GET | `/api/Schedule/ics/room/{roomId}?semester=` | orice utilizator logat |

Semestrele acceptate sunt `2026-1` și `2027-2`.

## Pentru frontend

- Login-ul întoarce `{ token, user }`. Salvează `token` și folosește `user` pentru interfață.
- Un interceptor HTTP adaugă `Authorization: Bearer <token>` pe fiecare cerere, cu excepția login-ului.
- La `401`, delogează utilizatorul. La `403`, afișează că nu are drepturi.
- Contractul complet al endpoint-urilor este în `HANDOFF_FRONTEND.md`.

## Teste rapide

- `GET /api/Rooms` fără token: `401`.
- Login cu parolă greșită: `401`.
- Login cu cheie prea scurtă: `500` (verifică lungimea cheii din User Secrets).
- `GET /api/Users` cu token de `group_leader`: `403`.
- `GET /api/Users` cu token de `admin`: `200`.
