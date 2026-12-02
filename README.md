# My Portfolio

A professional portfolio website showcasing coursework and projects built with ASP.NET Core MVC.

## Overview

This portfolio application allows you to:
- Display your courses taken throughout your education
- Showcase projects developed in those courses
- Share project images and videos
- Manage content through an editor interface
- Maintain data integrity with transaction support

## Technology Stack

### Backend
- **Framework**: ASP.NET Core MVC (.NET 10)
- **Database**: PostgreSQL
- **ORM**: ADO.NET with Npgsql
- **Architecture**: Repository Pattern with Data Layer

### Frontend
- **HTML5**: Semantic markup
- **CSS3**: Bootstrap 5 framework
- **JavaScript**: Client-side validation
- **Responsive Design**: Mobile-first approach

## Database Schema

### Tables

#### `course`
- `course_id`: Unique identifier (auto-generated)
- `code`: Course code (UNIQUE, min 2 chars)
- `name`: Course name (min 2 chars)
- `description`: Optional course description

#### `project`
- `project_id`: Unique identifier (auto-generated)
- `course_id`: Foreign key to course (CASCADE delete)
- `title`: Project title (min 2 chars)
- `description`: Optional project description
- `technologies`: Technologies used
- `video_url`: Optional video link

#### `project_image`
- `project_image_id`: Unique identifier (auto-generated)
- `project_id`: Foreign key to project (CASCADE delete)
- `image_url`: Image URL (must be unique per project)
- `caption`: Optional image caption

## Features

### Viewer Mode
- Browse all courses
- View course details and associated projects
- View project details with images and videos
- Responsive gallery layout
- YouTube video embedding support

### Editor Mode
- Create, edit, and delete courses
- Create, edit, and delete projects
- Manage project images (one per line)
- Video URL management
- Full transactional support for data consistency

### Validation
- **Browser-side**: Real-time form validation
- **Server-side**: Comprehensive validation for all inputs
- **Regular Expressions**:
  - Image URLs: Must end with .jpg, .jpeg, .png, .gif, .webp, or .svg
  - Video URLs: Must be valid HTTP/HTTPS URLs
  - Text fields: Length validation

### Error Handling
- Database constraint violations:
  - Foreign key constraint (23503)
  - Unique constraint (23505)
  - Check constraint (23514)
- Not found (404) for missing resources
- Friendly error messages on forms
- Graceful error page for unexpected issues
- Transaction rollback on failure

## Setup Instructions

### Prerequisites
- .NET 10 SDK
- PostgreSQL
- Supabase account (or PostgreSQL instance)

### Database Setup

1. Create the schema and tables:
   ```bash
   psql -U postgres -h your-host -d your-database -f sql/schema.sql
   ```

2. Load sample data:
   ```bash
   psql -U postgres -h your-host -d your-database -f sql/seed.sql
   ```

### Configuration

1. Set up the connection string in User Secrets:
   ```bash
   dotnet user-secrets init
   dotnet user-secrets set "ConnectionStrings:portfolio" "Host=your-host;Username=your-user;Password=your-password;Database=your-database;SearchPath=portfolio"
   ```

2. Build the project:
   ```bash
   dotnet build
   ```

3. Run the application:
   ```bash
   dotnet run
   ```

4. Navigate to `https://localhost:5001` (or the port shown)

## Project Structure

```
portfolio/
├── Controllers/           # MVC controllers
│   ├── CoursesController.cs
│   ├── ProjectsController.cs
│   └── HomeController.cs
├── Data/                  # Repository classes
│   ├── CourseRepository.cs
│   ├── ProjectRepository.cs
│   └── ProjectImageRepository.cs
├── Models/                # Domain models
│   ├── Course.cs
│   ├── Project.cs
│   └── ProjectImage.cs
├── Views/                 # Razor templates
│   ├── Courses/
│   ├── Projects/
│   ├── Home/
│   └── Shared/
├── sql/                   # Database scripts
│   ├── schema.sql
│   └── seed.sql
├── wwwroot/               # Static files
├── Program.cs             # Startup configuration
├── appsettings.json       # Configuration
└── portfolio.csproj       # Project file
```

## Key Implementation Details

### Repository Pattern
Each entity has a dedicated repository class that handles:
- Data access
- SQL query construction
- Result mapping

### Transaction Support
When creating or editing projects with images:
1. Begin transaction
2. Insert/update project
3. Delete old images (if editing)
4. Insert all new images
5. Commit on success, rollback on error

### Validation
- Regex patterns validate image and video URLs
- Database constraints enforced at SQL level
- Server-side validation mirrored on client
- Meaningful error messages returned to user

### Error Handling
Database errors caught and handled:
- 23503: Foreign key violation → "Invalid course"
- 23505: Unique violation → "Duplicate data"
- 23514: Check violation → "Invalid values"

## Usage Examples

### Add a Course
1. Click "Add Course" button
2. Enter course code and name
3. Optionally add description
4. Submit form

### Add a Project
1. Navigate to course details
2. Click "Add Project"
3. Select course
4. Enter project details (title, description, technologies)
5. Enter image URLs (one per line)
6. Optionally add video URL
7. Submit - images are validated and added in a transaction

### Edit Project Images
1. Click "Edit Project"
2. Update the image URLs list
3. Submit - old images are deleted and new ones added in a transaction

## Security Considerations

- Parameterized queries prevent SQL injection
- Input validation on both client and server
- Database constraints enforce data integrity
- Error messages don't expose sensitive information
- No sensitive data in repository

## Browser Support

- Chrome/Edge (latest)
- Firefox (latest)
- Safari (latest)
- Mobile browsers (iOS Safari, Chrome Android)

## Contributing

This is a personal portfolio project. Feel free to fork and customize!

## License

This project is provided as-is for educational purposes.

## Contact

For inquiries about this portfolio or projects, please visit the About page.

---

**Built with ❤️ using ASP.NET Core MVC**
