# User Directory Application

A full-stack User Directory application built with React (Frontend) and .NET 8 Web API (Backend), using SQLite for data persistence.

---

## Application Structure
```
user-directory/
├── backend/
│   └── UserDirectory/
│       ├── Controllers/        # API Controllers
│       ├── Data/               # DbContext (EF Core)
│       ├── DTOs/               # Data Transfer Objects
│       ├── Models/             # Entity Models
│       ├── Repositories/       # Interface + Implementation
│       ├── Program.cs          # App entry point & middleware
│       └── appsettings.json    # Configuration (DB path etc.)
├── frontend/
│   └── User-Directory-UI/
│       ├── src/
│       │   ├── components/     # Navbar
│       │   ├── pages/          # UserList, AddUser, EditUser
│       │   ├── services/       # Axios API calls
│       │   ├── styles/         # CSS files
│       │   └── types/          # TypeScript interfaces
│       └── index.html
└── README.md
```

---

## Tech Stack

### Frontend
- React 18 + Vite
- TypeScript
- React Router DOM v6
- Axios
- Plain CSS

### Backend
- .NET 8 Web API
- Entity Framework Core
- SQLite
- Swagger / OpenAPI

---

## Features

### Core
- List all users in a clean table view
- Add new user with client-side validation
- Edit existing user with pre-filled form
- Delete user with confirmation dialog
- Loading spinner while fetching data
- Error handling with user-friendly messages
- Success toast notifications
- Empty state handling
- Active link highlighting in Navbar

### Architecture
- Repository Pattern for clean separation of concerns
- DTOs for request/response models
- Automatic database creation on startup
- Configurable SQLite DB path via appsettings.json

---

## Getting Started

### Prerequisites
- .NET 8 SDK
- Node.js v18+
- npm

### Backend Setup
```bash
cd backend/UserDirectory
dotnet restore
dotnet run
```
API runs at: `https://localhost:7023`
Swagger UI: `https://localhost:7023/swagger`

### Frontend Setup
```bash
cd frontend/User-Directory-UI
npm install
npm run dev
```
App runs at: `http://localhost:5174`

---

## API Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | /api/users | Get all users |
| GET | /api/users/{id} | Get user by ID |
| POST | /api/users | Create new user |
| PUT | /api/users/{id} | Update user |
| DELETE | /api/users/{id} | Delete user |

---

## Database

- SQLite database file stored at `data/app.db` (configurable in `appsettings.json`)
- Database and tables are auto-created on first run
- No manual migrations needed

---

## AI Tools Used

This project was developed with the assistance of **Claude AI (Anthropic)** for:
- Code structure and architecture guidance
- Boilerplate code generation
- Debugging TypeScript errors
- Best practices recommendations

All code was reviewed, understood, and implemented manually step by step.

---

## Development Time
Approximately 6-7 hours