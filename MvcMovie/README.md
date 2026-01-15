# Samuel Movies - ASP.NET Core MVC Application

## Overview
Samuel Movies is an ASP.NET Core MVC web application that allows users to manage and search a movie database. This application was built following the Microsoft ASP.NET Core MVC tutorial with additional custom functionality.

## Features

### Core Functionality
- **CRUD Operations**: Create, Read, Update, and Delete movie records
- **Movie Search**: Search movies by title
- **Year-based Filtering**: Filter movies by release year (displays movies from selected year or newer)
- **Movie Details**: View complete information for each movie including title, genre, release date, rating, and price

### User Interface
- **Custom Branding**: Application titled "Samuel Movies" instead of generic "Movie App"
- **Responsive Design**: Bootstrap-based responsive UI that works on desktop and mobile
- **Improved Styling**: Custom CSS with proper form element padding for better UX
- **Professional Layout**: Clean navigation and organized movie listing page titled "My Movies"

### Sample Data
The application comes pre-populated with three sample movies:
- The Shawshank Redemption (1994, Drama, R-rated, $14.99)
- The Dark Knight (2008, Action, PG-13, $12.99)
- Inception (2010, Sci-Fi, PG-13, $12.99)

## Technology Stack
- **Framework**: ASP.NET Core 8.0 (LTS)
- **Database**: SQLite with Entity Framework Core
- **ORM**: Entity Framework Core 8.0
- **UI Framework**: Bootstrap 5
- **View Engine**: Razor Pages
- **Language**: C#

## Project Structure
```
MvcMovie/
├── Controllers/
│   ├── HomeController.cs          # Home page controller
│   └── MoviesController.cs        # Movie management controller
├── Models/
│   ├── Movie.cs                   # Movie model with validation
│   ├── MovieSearchViewModel.cs    # View model for search functionality
│   └── ErrorViewModel.cs          # Error handling model
├── Views/
│   ├── Movies/
│   │   ├── Index.cshtml          # Movie listing with search
│   │   ├── Create.cshtml         # Create movie form
│   │   ├── Edit.cshtml           # Edit movie form
│   │   ├── Details.cshtml        # Movie details view
│   │   └── Delete.cshtml         # Delete confirmation view
│   ├── Home/
│   ├── Shared/
│   │   └── _Layout.cshtml        # Master layout
│   └── ...
├── Data/
│   └── MvcMovieContext.cs        # Entity Framework DbContext
├── wwwroot/
│   └── css/
│       └── site.css              # Custom styling
├── Migrations/
│   ├── 20260115214007_InitialCreate.cs
│   └── MvcMovieContextModelSnapshot.cs
├── Program.cs                     # Application startup configuration
├── appsettings.json              # Application settings
└── MvcMovie.csproj               # Project file
```

## Getting Started

### Prerequisites
- .NET 8.0 SDK or later
- Visual Studio Code or Visual Studio 2022

### Installation & Running

1. Clone the repository:
```bash
git clone <repository-url>
cd MvcMovie
```

2. Restore dependencies:
```bash
dotnet restore
```

3. Build the project:
```bash
dotnet build
```

4. Run the application:
```bash
dotnet run
```

5. Open your browser and navigate to:
```
http://localhost:5002
```

6. Click on "Movies" in the navigation menu to view the movie listing.

## Usage

### Viewing Movies
- Navigate to the Movies page to see all movies with search and filter options
- Use the search box to find movies by title
- Use the year dropdown to filter movies from a specific year or newer

### Creating a Movie
1. Click the "Create New" button on the Movies page
2. Fill in the movie details (Title, Release Date, Genre, Rating, Price)
3. Click the "Create" button

### Editing a Movie
1. Click the "Edit" button on a movie row
2. Update the movie information
3. Click the "Save" button

### Viewing Movie Details
1. Click the "Details" button on a movie row to view complete information

### Deleting a Movie
1. Click the "Delete" button on a movie row
2. Confirm the deletion

## Data Validation
- **Title**: Required, 3-60 characters
- **Release Date**: Required date value
- **Genre**: Optional, up to 5 characters
- **Rating**: Optional, up to 5 characters
- **Price**: Required, value between 1-100

## Database
The application uses SQLite for data persistence. The database file (`MvcMovie.db`) is created automatically on first run.

### Migrations
Entity Framework Core migrations are used for database schema management:
- `InitialCreate`: Creates the Movie table with all required columns

## CSS Customization
Custom styling includes:
- Form element padding (0.75rem) for improved spacing
- Bootstrap integration for responsive design
- Improved visual hierarchy and readability

## Learning Outcomes
This project demonstrates:
1. ASP.NET Core MVC architecture and conventions
2. Entity Framework Core for data access
3. Razor syntax for view templates
4. Model-View-Controller pattern implementation
5. Data validation and error handling
6. Search and filtering functionality
7. Responsive web design with Bootstrap
8. Database migrations and seeding

## Future Enhancements
- Add user authentication and authorization
- Implement movie ratings and reviews
- Add image uploads for movie posters
- Implement pagination for large datasets
- Add advanced filtering options
- Create an API for mobile applications

## License
This project is part of an educational assignment.

## Author
Samuel

## Date
January 15, 2026
