# Azure deployment

Deployment guide for MediCare. Nothing here is deployed yet — this is the
plan the team follows when the project is ready to go live.

## Free tier (demo hosting — no card charges if you stay in the limits)

This is the cheapest way to put the site on a public link so the team
stops passing zip files around:

- **App Service plan F1 (Free):** up to 10 apps, 1 GB storage,
  60 CPU minutes per day. The app sleeps after about 20 minutes idle
  and wakes on the first request (that first load is slow). No
  always-on, no custom-domain SSL on F1.
- **Azure SQL Database free offer:** 100,000 vCore seconds of
  serverless compute per month and 32 GB storage per database
  (choose "Auto-pause the database until next month" so it cannot
  bill you when the free amount runs out).
- A new Azure account also gives $200 credit for the first 30 days;
  the F1 plan and the SQL free offer above are always-free and do not
  need that credit. Creating the free account asks for a card for
  identity verification only.

The app is already prepared for this: a `Dockerfile` is in the repo
root, migrations apply automatically on startup (relational databases
only), and the admin account is seeded in Production when
`Seed:AdminPassword` is set in app settings. Set `Seed:DemoData=true`
as well if you want the demo doctors/patients on the hosted site.

Create the plan with the free SKU (replace B1 in the commands below
with F1 for the demo):

```bash
az appservice plan create --name medicare-plan --resource-group medicare-rg --sku F1 --is-linux
```

Create the SQL database in the Azure portal and pick the free offer;
the CLI in section 1 below uses the paid Basic tier, so use the
portal for the free database.


## Target architecture

| Piece | Azure service |
|---|---|
| Web app | App Service, Linux, .NET 8 |
| Database | Azure SQL Database, single database |
| Real-time notifications | Azure SignalR Service |
| Secrets | App Service configuration (app settings) |
| CI/CD | GitHub Actions |

LocalDB is only for local development. Azure SQL replaces the connection
string; no code change is needed, only configuration.

## 1. Resource group and database

```bash
az group create --name medicare-rg --location westeurope

az sql server create \
  --name medicare-sql \
  --resource-group medicare-rg \
  --location westeurope \
  --admin-user medicareadmin \
  --admin-password '<strong-password>'

az sql db create \
  --resource-group medicare-rg \
  --server medicare-sql \
  --name MediCareDb \
  --service-objective Basic

# Allow Azure services to reach the database.
az sql server firewall-rule create \
  --resource-group medicare-rg \
  --server medicare-sql \
  --name AllowAzureServices \
  --start-ip-address 0.0.0.0 \
  --end-ip-address 0.0.0.0
```

Connection string (store it in App Service app settings, never in the repo):

```
Server=tcp:medicare-sql.database.windows.net,1433;Initial Catalog=MediCareDb;Persist Security Info=False;User ID=medicareadmin;Password=<strong-password>;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;
```

Apply migrations to Azure SQL from a dev machine (optional — the app
applies pending migrations itself on startup):

```bash
dotnet ef database update \
  --project src/MediCare.Data \
  --startup-project src/MediCare.Web \
  --connection "<azure-sql-connection-string>"
```

## 2. App Service

```bash
az appservice plan create \
  --name medicare-plan \
  --resource-group medicare-rg \
  --sku B1 \
  --is-linux

az webapp create \
  --resource-group medicare-rg \
  --plan medicare-plan \
  --name medicare-clinic \
  --runtime "DOTNETCORE:8.0"
```

App settings on the web app (Configuration → Application settings):

| Setting | Value |
|---|---|
| `ConnectionStrings__DefaultConnection` | Azure SQL connection string above |
| `Seed__AdminPassword` | Strong admin password — also turns on the Production admin seed |
| `Twilio__AccountSid`, `Twilio__AuthToken`, `Twilio__FromNumber` | Twilio console values |
| `SendGrid__ApiKey`, `SendGrid__FromEmail` | SendGrid values |
| `Seed__DemoData` | `true` — only if you want the demo doctors/patients on the hosted site |
| `ASPNETCORE_ENVIRONMENT` | `Production` |

Notes:
- The admin seed runs in Production only when `Seed:AdminPassword` is
  set in app settings (it never uses the Development default password
  there). Set it to a strong password before the first visit.
  Do not leave `Seed:AdminPassword` in the repo.
- Uploaded patient files live in `App_Data/uploads` under the app content
  root. On App Service that folder is on the app's local disk; for a
  long-lived deployment move it to Azure Blob Storage (a `FileStorage`
  change, no controller changes).

## 3. Azure SignalR Service

The app already uses SignalR at `/hubs/notifications` with a self-hosted
hub. To scale out to more than one App Service instance, switch to Azure
SignalR:

```bash
az signalr create \
  --name medicare-signalr \
  --resource-group medicare-rg \
  --sku Standard_S1 \
  --unit-count 1
```

Then add the `Microsoft.Azure.SignalR` package to MediCare.Web, and in
`Program.cs` replace

```csharp
builder.Services.AddSignalR();
```

with

```csharp
builder.Services.AddSignalR()
    .AddAzureSignalR("<connection-string>");
```

The connection string goes in app settings as
`Azure__SignalR__ConnectionString`. The hub, client JavaScript, and
notification flow do not change.

## 4. GitHub Actions deploy

Add a deploy job to `.github/workflows/ci.yml` (or a separate
`deploy.yml`) that runs after the build job, only on pushes to `main`:

```yaml
deploy:
  needs: build-and-test
  if: github.ref == 'refs/heads/main'
  runs-on: ubuntu-latest
  steps:
    - name: Checkout
      uses: actions/checkout@v4

    - name: Setup .NET 8
      uses: actions/setup-dotnet@v4
      with:
        dotnet-version: 8.0.x

    - name: Publish
      run: dotnet publish src/MediCare.Web -c Release -o publish

    - name: Deploy to Azure Web App
      uses: azure/webapps-deploy@v3
      with:
        app-name: medicare-clinic
        publish-profile: ${{ secrets.AZURE_WEBAPP_PUBLISH_PROFILE }}
        package: publish
```

Setup:
1. In the Azure portal, open the web app → Deployment Center → download
   the publish profile.
2. In GitHub → repository Settings → Secrets and variables → Actions, add
   `AZURE_WEBAPP_PUBLISH_PROFILE` with the publish profile contents.
3. Push to `main`. The workflow builds, tests, publishes, and deploys.

Rollback: in the Azure portal, open the web app → Deployment Center →
redeploy the previous successful deployment.

## 5. Checklist before the first deploy

- [ ] `dotnet build` and `dotnet test` green on `main`.
- [ ] Migrations applied to Azure SQL.
- [ ] App settings filled in (connection string, Twilio, SendGrid).
- [ ] First admin account created.
- [ ] Health check: home page loads, login works, a test booking works.
- [ ] Publish profile secret added to GitHub.
