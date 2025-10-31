# Bookshelf

ASP.NET Core application with multi-provider authentication and role-based authorization.

## Features

- **Authentication Providers:**
  - Email/Password
  - Google
  - Facebook
  - Amazon
  - Instagram

- **Roles:**
  - Administrator
  - User

## Setup

1. Update `appsettings.json` with your authentication provider credentials:
   - Google: Get from [Google Cloud Console](https://console.cloud.google.com/)
   - Facebook: Get from [Facebook Developers](https://developers.facebook.com/)
   - Amazon: Get from [Amazon Developer Portal](https://developer.amazon.com/)
   - Instagram: Get from [Meta for Developers](https://developers.facebook.com/)

2. Run migrations:
```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

3. Run the application:
```bash
dotnet run
```

## Default Roles

The application automatically creates "Administrator" and "User" roles on startup. New users are assigned the "User" role by default.

