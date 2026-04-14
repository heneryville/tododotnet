# TodoNet

A full-stack personal todo app built with .NET Minimal APIs on the backend and Vite + React on the frontend.

## Tech Stack

**Backend**
- .NET Minimal APIs
- ASP.NET Core Identity
- Dapper
- SQLite
- FluentMigrator
- Swashbuckle

**Frontend**
- Vite + React 19
- React Query v5
- React Router v7

---

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [Node.js 20+](https://nodejs.org/) — required to run Vite (build tooling only, not a runtime)

---

## Installation & Setup

### 1. Start the backend

```bash
cd backend/TodoNet.Api
dotnet run
```

The API starts at `http://localhost:5220`. On first run, FluentMigrator automatically creates the SQLite database file (`todonet.db`) in the working directory and applies all schema migrations.

### 2. Start the frontend

```bash
cd frontend
npm install
npm run dev
```

The Vite dev server starts at `http://localhost:5173`.

---

## Using the App

Open `http://localhost:5173` in your browser. Register an account, then create and manage your todos. Each user can have up to 100 items.

---

## Swagger UI

The Swagger UI is available in development at:

```
http://localhost:5220/swagger
```

It documents all API endpoints and lets you call them directly from the browser.
It will use the same cookie as your logged in session.

### API Endpoints

**Auth**

| Method | Path | Auth | Description |
|--------|------|------|-------------|
| `POST` | `/api/auth/register` | No | Create an account and sign in |
| `POST` | `/api/auth/login` | No | Sign in with email and password |
| `POST` | `/api/auth/logout` | Yes | Sign out |
| `GET` | `/api/auth/me` | Yes | Get the current user |

**Todos**

| Method | Path | Auth | Description |
|--------|------|------|-------------|
| `GET` | `/api/todos` | Yes | List all todos for the current user |
| `POST` | `/api/todos` | Yes | Create a new todo (max 100 per user) |
| `PATCH` | `/api/todos/{id}` | Yes | Update content and/or completion status |
| `DELETE` | `/api/todos/{id}` | Yes | Delete a todo |

Update and delete support optimistic concurrency via the `If-Unmodified-Since` header. If the item was modified after the given timestamp the server returns `412 Precondition Failed`.

---

## Running Tests

```bash
cd backend
dotnet test
```

Integration tests use `WebApplicationFactory` with an isolated in-memory SQLite database per test run.

---

## Design Decisions

- **One list per user** — Just trying to make the simplest demo app possible
- **No email verification** — to reduce dependencies on email services
- **Dapper** — I *really* like writing SQL as opposed to ORMs that are doing who-knows-what magic
- **FluentMigrator** — Needed something and this is lightweight
- **Custom `DapperUserStore`** — keeps the entire data layer in Dapper without pulling in EF Core
- **SQLite** — Need a data layer and this one is reasonable
- **Concurrency** - For fun I implemented a limited optimistic concurrency on edits with the IfModifiedSince header. It will reject edits to items if you're not looking at the latest change. In actuality we're still last-writer-wins if requests are *very* close in time since the precision of the header is only to-the-second, meaning we've got to round it anyway. However, that's still a pretty reasonable thing to do.
- **JS and not Typescript** - I've done Typescript before, but have been doing mostly JS lately. With needing to catch up on dotnet I decided to limit the new-to-me stuff and not do Typescript.

## Next steps
- Add FE tests. I find these to be higher effort and lower value than BE tests, so skipped them. But they still have their place.
- Include some of the features from below
- Use Typescript on the FE
- I'm not super happy with the concurrency/transaction boundaries. It's fine for what this app is doing, but would really need some kind of locking/transaction behavior if we were doing anything more complex

## Features that would be fun
- Nested todo items
- Email verification and password reset
- Multiple named lists
- List sharing and collaboration
- Drag-to-reorder todos
- HSTS since we're just locally served
