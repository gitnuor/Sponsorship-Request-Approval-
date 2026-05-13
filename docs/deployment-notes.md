# Deployment Notes

This repository includes the code and local setup assets, but live hosting is not performed inside this environment.

Suggested deployment split:
- Frontend: Vercel or Netlify
- Backend API + Swagger: Render, Railway, Fly.io, or Azure App Service
- PostgreSQL: Render Postgres, Railway Postgres, Neon, Supabase, or Azure Database for PostgreSQL

Environment variables to set:
- Backend connection string in `ConnectionStrings__DefaultConnection`
- Backend JWT settings in `JwtSettings__Issuer`, `JwtSettings__Audience`, `JwtSettings__SecretKey`, and `JwtSettings__ExpiryMinutes`
- Frontend `VITE_API_BASE_URL`

Local default:
- The included Docker compose file exposes PostgreSQL on `localhost:5433` to avoid collisions with existing local Postgres installations.

After deployment, update the README placeholders for:
- Frontend testing URL
- Backend API URL
- Swagger URL
- Git repository URL
