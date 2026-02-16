# Calendar Synchronization Application

Multi-tenant calendar sync application integrating Exchange Server calendars with Salesforce events, emails, and contacts.

## Technology Stack

- **Frontend**: Angular (SPA) – `calendar-sync-app/`
- **Backend**: ASP.NET Core Web API (.NET 8) – `CalendarSyncAPI/`
- **Database**: SQL Server (LocalDB for dev)
- **Integrations**: Microsoft Exchange (EWS/Graph), Salesforce REST API (planned)

## Solution Structure

```
MyFirstApp/
├── CalendarSyncAPI/          # ASP.NET Core Web API
│   ├── Controllers/          # Organizations, Auth (stub), Exchange, Salesforce, Sync (planned)
│   ├── Services/             # Organization, Encryption, Exchange/Salesforce/Sync (stubs)
│   ├── Data/                 # EF Core DbContext, Repositories, Migrations
│   ├── Models/               # Entities + DTOs
│   ├── BackgroundServices/   # Sync background service (stub)
│   └── Utilities/            # MappingProfile, EncryptionHelper
├── calendar-sync-app/        # Angular SPA
│   └── src/app/
│       ├── core/             # services, guards, interceptors
│       ├── shared/            # models
│       └── features/          # dashboard, organization, exchange-config, salesforce-config, sync-management
└── README-CalendarSync.md    # This file
```

## Prerequisites

- .NET 8 SDK
- Node.js 18+ and npm
- SQL Server or LocalDB (for API)
- (Optional) Encryption key for production

## Backend (CalendarSyncAPI)

### Setup

1. **Connection string**  
   Edit `CalendarSyncAPI/appsettings.Development.json` (or `appsettings.json`) and set `ConnectionStrings:DefaultConnection` to your SQL Server instance. Default uses LocalDB:

   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=CalendarSyncDb;Trusted_Connection=True;MultipleActiveResultSets=true"
   }
   ```

2. **Encryption key (optional for Phase 1)**  
   For credential encryption (Phase 2+), set a 256-bit key (base64) in config or User Secrets:

   ```bash
   cd CalendarSyncAPI
   dotnet user-secrets set "Encryption:Key" "<base64-32-bytes>"
   ```

   Generate a key in code: `Convert.ToBase64String(EncryptionHelper.GenerateKey())` (see `Utilities/EncryptionHelper.cs`).

3. **Apply migrations and run**

   ```bash
   cd CalendarSyncAPI
   dotnet ef database update
   dotnet run
   ```

   API runs at **https://localhost:7040** (HTTPS) and **http://localhost:5026** (HTTP). Swagger: https://localhost:7040/swagger

### Organization API (Phase 1)

- `GET /api/organizations` – list organizations  
- `GET /api/organizations/{id}` – get by ID  
- `POST /api/organizations` – create (body: `CreateOrganizationRequest`)  
- `PUT /api/organizations/{id}` – update (body: `UpdateOrganizationRequest`)  
- `DELETE /api/organizations/{id}` – delete  

### Auth (stub)

- `POST /api/auth/login` – returns 501 until JWT is implemented in Phase 1.

## Frontend (calendar-sync-app)

### Setup

1. **API URL**  
   Dev API base URL is in `src/environments/environment.ts` (default `https://localhost:7040/api`). Change if your API uses a different origin.

2. **Install and run**

   ```bash
   cd calendar-sync-app
   npm install
   npm start
   ```

   App runs at **http://localhost:4200**. Use Dashboard, Organizations (list/create/settings), Exchange, Salesforce, and Sync placeholders.

### CORS

If the Angular app is on a different port (e.g. 4200), enable CORS in the API. In `CalendarSyncAPI/Program.cs` add:

```csharp
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins("http://localhost:4200").AllowAnyMethod().AllowAnyHeader();
    });
});
// ...
app.UseCors();
```

## Database Schema (Phase 1)

- **Organizations**: Id, Name, SubscriptionTier, CreatedDate, IsActive, Settings (JSON)
- **ExchangeConfigurations**, **Mailboxes**, **SalesforceConfigurations**, **SyncLogs**, **FieldMappings**, **SyncItems** – tables created by EF migration; used in later phases.

## Implementation Phases

1. **Phase 1 (current)**: Project structure, DB models, EF context, organization CRUD API and Angular app with routing and organization UI.
2. **Phase 2**: Exchange configuration, mailbox management, connection testing, background sync stub.
3. **Phase 3**: Salesforce OAuth, API client, token refresh.
4. **Phase 4**: Bi-directional sync engine, field mapping, conflict resolution, sync logs UI.
5. **Phase 5**: Full UI (wizards, dashboard, logs, field mapping, error reporting).

## Security (planned)

- Encrypt credentials at rest (AES-256) when `Encryption:Key` is set.
- HTTPS, OAuth 2.0 for Salesforce, secure Exchange auth (e.g. Modern Auth).
- RBAC, rate limiting, and audit logging in later phases.

## License

Internal use.
