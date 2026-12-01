# Free hosting (no credit card)

Two options that need no credit card. **Render is the recommended one**
— modern, auto-deploys on every push, no ads. Somee is the fallback
if you want real SQL Server and no GitHub step, but it shows ads on
every page.

## Option 1 — Render (recommended)

Free tier, no credit card: 750 instance hours/month, 512 MB RAM, the
app sleeps after 15 minutes idle and takes about a minute to wake up
on the first request. Render's free PostgreSQL only lasts 90 days,
so MediCare uses **SQLite** here instead — a file database, no
separate database service needed. The file lives on the free
instance's ephemeral disk: if Render redeploys, the data resets and
the app re-seeds the demo doctors on startup (that is by design for
a demo).

The repo is already prepared: `Dockerfile`, `render.yaml`, and the
`Database:Provider=Sqlite` switch in `src/MediCare.Data` (SQLite
creates its schema from the model on startup; the SQL Server
migrations are untouched and still used locally).

Steps:

1. Push the code to GitHub (branch `main` — remember `develop` is
   behind `main`, merge `main` into `develop` first if you deploy
   from `develop`).
2. Sign up at render.com with GitHub — no card is asked for.
3. Dashboard → **New → Blueprint** → connect the MediCare repo.
   Render reads `render.yaml` and builds the Docker image.
4. After the first deploy, set these two environment variables in
   the Render dashboard (Environment → Environment Variables):
   - `Seed__AdminPassword` — a strong password. This creates the
     admin account `admin@medicare.local` on the hosted site.
   - Nothing else is required: `Database__Provider=Sqlite` and
     `Seed__DemoData=true` already come from `render.yaml`.
5. Open the `https://medicare-clinic.onrender.com` URL Render gives
   you. Log in as the admin, or as a demo doctor/patient
   (`Demo123!`, see `docs/setup-guide.md`).

Every later `git push` to `main` redeploys automatically — no more
zip files.

## Option 2 — Somee.com (real SQL Server, with ads)

Free ASP.NET hosting, no credit card: ASP.NET Core 8 is supported,
1 MS SQL Express database (30 MB), 150 MB storage, 5 GB/month
transfer. Downsides: a small ad is inserted at the bottom of every
page, the database is deleted if it is not used for a while, and
support for free accounts is limited. No code change is needed —
MediCare already runs on SQL Server.

Steps:

1. Sign up at somee.com (Free ASP.NET Hosting) — no card.
2. Create the website and one MS SQL 2022 database in the panel.
3. In Visual Studio: right-click `MediCare.Web` → **Publish** →
   Folder, framework-dependent, then upload the output with the
   panel's file manager (or FTP).
4. In the panel, set the connection string to the Somee database
   and add the app setting `Seed:AdminPassword` with a strong
   password (and `Seed:DemoData=true` if you want the demo data).
   The app applies migrations on startup, so no manual
   `dotnet ef database update` is needed.
5. Open the `*.somee.com` address from the panel.

## Not recommended anymore

- **Koyeb**: its free Starter plan was closed to new signups in
  February 2026 (after the Mistral AI deal); new accounts must pay
  Pro ($29/month). Older articles still list it as free.
- **Azure**: still the project's official target (see
  `docs/azure-deployment.md`), but the free account asks for a card
  for identity verification.
- **Fly.io / Railway**: Fly.io asks for a card; Railway's free
  offer is a one-time $5 trial credit, not a permanent free tier.
