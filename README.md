# Video Games Catalogue

A full-stack web application for managing a video game catalogue, built with ASP.NET Core and Angular.

## Project Overview

This is a simple application that allows users to:
- Browse a list of video games
- View game details
- Add new games
- Edit existing games
- Delete games

## Technologies Used

### Backend
- **ASP.NET Core 10.0** - Web API framework
- **Entity Framework Core 10.0** - ORM for database operations
- **SQL Server LocalDB** - Local database for development
- **Swagger/OpenAPI** - API documentation and testing
- **xUnit** - Unit testing framework
- **Moq** - Mocking framework for tests
- **MockQueryable.Moq** - Mocking Entity Framework DbSet

### Frontend
- **Angular 19** - Frontend framework
- **TypeScript** - Programming language
- **Bootstrap 5** - CSS framework for styling
- **RxJS** - Reactive programming with Observables


## Getting Started

### Backend Setup

1. Navigate to the backend directory:
   ```bash
   cd Backend/VideoGamesCatalogue.API
   ```

2. Restore dependencies:
   ```bash
   dotnet restore
   ```

3. Update the database:
   ```bash
   dotnet ef database update
   ```

4. Run the API:
   ```bash
   dotnet run
   ```

   Or to explicitly specify the HTTP profile:
   ```bash
   dotnet run --launch-profile http
   ```

5. The API will start at `http://localhost:5043`
   - Browser will automatically open with Swagger UI at the root URL
   - The HTTP profile (port 5043) is configured as the default launch profile
   - Swagger UI provides interactive API documentation and testing

### Frontend Setup

1. Navigate to the frontend directory:
   ```bash
   cd Frontend
   ```

2. Install dependencies:
   ```bash
   npm install
   ```

3. Start the development server:
   ```bash
   npm start
   ```

4. The app will open at `http://localhost:4200`


## API Endpoints

1. `/api/videogames` : Get all video games 
2. `/api/videogames/{id}` : Get game by ID      
3. `/api/videogames` : Create new game       
4. `/api/videogames/{id}` :  Update existing game
5. `/api/videogames/{id}` : Delete game          

## Database Schema

### VideoGame Table
Id, Title, Genre, Description

## Key Implementation Details

### Backend
- **Entity Framework Code First**: Database schema created from C# models
- **Dependency Injection**: Services injected via constructor
- **Async/Await**: All database operations are asynchronous
- **Unit Testing**: Moq framework with MockQueryable for DbSet mocking
- **Logging**: ILogger for structured logging

### Frontend
- **Standalone Components**: Modern Angular without NgModules
- **Reactive Forms**: Form validation and state management
- **Observables**: RxJS for async HTTP operations
- **Services**: Separation of concerns with dedicated HTTP service
- **Routing**: Client-side routing for SPA navigation


