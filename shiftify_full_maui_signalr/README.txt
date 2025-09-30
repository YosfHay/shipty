Shiftify - Full Visual Studio starter (ASP.NET Core + Blazor Server) with improved security

What's included:
- ASP.NET Core app (net8.0) with Blazor Server frontend and REST API controllers.
- BCrypt password hashing for user passwords.
- JWT access tokens + Refresh tokens stored in DB.
- SQLite DB auto-created (shiftify_full.db) with seed data (users/products/shifts).
- Blazor pages: Shifts, Swaps, Products, Profile.

Run instructions:
1. Install .NET 8 SDK and Visual Studio 2022/2023 with ASP.NET workload.
2. Open Shiftify.sln in Visual Studio.
3. Build and Run (F5). The database will be created and seeded on first run.
4. Use the API endpoints to register/login (/api/auth/register, /api/auth/login).

Security notes:
- JWT key is in appsettings.json for convenience; replace with secure secret for production.
- Refresh tokens are stored in DB; implement revocation/cleanup for production.
- Consider HTTPS, CORS policy tuning, and stronger password policies before deploying.

Next steps I can do for you (choose one):
- Add .NET MAUI mobile client wired to the API.
- Add email/SMS notifications (for swap confirmations).
- Add scheduler module for auto-assignment with fairness algorithm.
- Add admin UI to create/edit shifts and products.

Additional features added:
- SchedulerService with /api/scheduler/run
- Admin Blazor pages for Shifts/Products/Users
- Background service to cleanup expired refresh tokens
- Dockerfile and MAUI scaffold
