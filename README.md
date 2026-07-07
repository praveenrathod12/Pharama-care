# Pharmacy Management System

A full-stack Pharmacy Management System built with ASP.NET Core 9 (Backend) and Angular (Frontend).

## Features
- Doctor & Admin role-based authentication
- Drug & Inventory management
- Order placement and management
- Special orders system
- Sales tracking
- Supplier management

## Tech Stack
- **Backend**: ASP.NET Core 9, Entity Framework Core, SQL Server, JWT Auth
- **Frontend**: Angular, Bootstrap 5

---

## Setup Instructions

### Backend Setup

1. Clone the repository
2. Navigate to `PharmacyManagement/`
3. Create `appsettings.Development.json` with your credentials:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER;Database=PharmacyDb;User Id=YOUR_USER;Password=YOUR_PASSWORD;Trusted_Connection=False;Encrypt=False"
  },
  "Jwt": {
    "Key": "YOUR_JWT_SECRET_KEY_MIN_32_CHARACTERS",
    "Issuer": "PharmacyManagementAPI",
    "Audience": "PharmacyManagementClient"
  }
}
```

4. Run migrations:
```bash
dotnet ef database update
```

5. Start the backend:
```bash
dotnet run
```

---

### Frontend Setup

1. Navigate to `pharmacy-frontend/`
2. Create `src/environments/environment.ts`:

```typescript
export const environment = {
  production: false,
  apiUrl: 'http://localhost:5077'
};
```

3. Install dependencies:
```bash
npm install
```

4. Start the frontend:
```bash
ng serve
```

5. Open browser at `http://localhost:4200`
