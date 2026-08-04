# User Accounts

A generic user registration/authentication module (C# API + React/TypeScript frontend) — a reusable "starter" building block, not a specific product's account system.

> **Context**: I built a full account-management module for a paid client project, but that code belongs to the client and can't be published. This is a from-scratch rewrite of just the foundational piece — register/login/profile with JWT — written to demonstrate the pattern without any of the client's business logic, branding, or data.

## What's here
| | |
|---|---|
| `api/` | ASP.NET Core Web API: register, login, JWT issuance, protected `/me` endpoint |
| `api-tests/` | 12 tests — unit tests against the service layer + full HTTP integration tests (real JWT validation, real HTTP pipeline, via `WebApplicationFactory`) |
| `web/` | React + TypeScript (Vite) frontend: register/login forms, a protected profile page, session persisted via a stored JWT |

## Security notes (this is a starter, read this before reusing it)
- Passwords are hashed with ASP.NET Core Identity's `PasswordHasher<T>` (PBKDF2), not stored or compared in plaintext.
- Login returns the same generic "Invalid email or password" error whether the email doesn't exist or the password is wrong — it never reveals which, to avoid leaking which emails are registered.
- The JWT signing key in `appsettings.json` is a **clearly-labeled development placeholder**. A real deployment must override it with a real secret (environment variable, Key Vault, etc.) — never commit a production key.
- CORS is locked to an explicit allow-list (`Cors:AllowedOrigins` in config), not a wildcard.

## Running it
**API** (defaults to `http://localhost:5247`):
```bash
dotnet run --project api
```

**Frontend**:
```bash
cd web
cp .env.example .env   # points at the API above by default
npm install
npm run dev
```

## Testing
```bash
dotnet test api-tests   # 12/12 — unit + full HTTP integration tests
cd web && npm run build # type-checks and builds the frontend
```

## What was actually verified
Beyond the automated tests, the full flow was exercised manually end-to-end in a browser against the running API: register → land on profile → reload the page (session persists via the stored token) → log out → wrong password shows the right error → correct password logs back in. Not just "should work."

## License
MIT
