# Quick Start Guide

## Prerequisites
- .NET 10 SDK installed
- PostgreSQL or Supabase account
- Visual Studio or Visual Studio Code

## Step 1: Database Setup

### Option A: Supabase (Cloud - Recommended)
1. Create a Supabase account at https://supabase.com
2. Create a new project
3. In the SQL Editor, run the contents of `sql/schema.sql`
4. Then run the contents of `sql/seed.sql`
5. Copy your database connection string

### Option B: Local PostgreSQL
1. Install PostgreSQL locally
2. Create a database: `createdb portfolio`
3. Run schema: `psql -U postgres -d portfolio -f sql/schema.sql`
4. Run seed: `psql -U postgres -d portfolio -f sql/seed.sql`

## Step 2: Configure Connection String

Using .NET User Secrets (keeps password secure):

```bash
cd C:\Users\anson\source\repos\portfolio
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:portfolio" "Host=YOUR_HOST;Username=YOUR_USER;Password=YOUR_PASSWORD;Database=YOUR_DB;SearchPath=portfolio"
```

**Example for Supabase**:
```
Host=db.xxxxx.supabase.co;Username=postgres;Password=your_password;Database=postgres;SearchPath=portfolio
```

**Example for Local PostgreSQL**:
```
Host=localhost;Username=postgres;Password=your_password;Database=portfolio;SearchPath=portfolio
```

## Step 3: Build and Run

```bash
# Restore NuGet packages
dotnet restore

# Build the project
dotnet build

# Run the application
dotnet run
```

The application will start and display:
```
info: Microsoft.Hosting.Lifetime[14]
	  Now listening on: https://localhost:5001
```

## Step 4: Access the Application

Open your browser and navigate to:
- **https://localhost:5001** - Home page
- **https://localhost:5001/Courses** - View courses and projects
- **https://localhost:5001/Courses/Create** - Add a course (Editor)

## First Time Use

### View Your Portfolio
1. Click "View Portfolio" or navigate to `/Courses`
2. You'll see 3 sample courses with projects and images
3. Click "View Projects" on a course
4. Click "View" on a project to see details with images

### Edit Your Portfolio
1. On the Courses page, click "Add Course" to create a new course
2. Click "Edit" or "Delete" on existing courses
3. On a course details page, click "Add Project"
4. Enter project details and image URLs (one per line)
5. Each image URL must end with .jpg, .jpeg, .png, .gif, .webp, or .svg

## Important Features

### Transactions
When you create or edit a project with images:
- If validation fails, nothing is saved
- If a duplicate image URL exists, all changes are rolled back
- Database constraints ensure data integrity

### Validation
- **Browser**: Real-time validation as you type
- **Server**: Double-checked on the server
- **Image URLs**: Must be valid HTTP/HTTPS URLs with image extensions
- **Text fields**: Minimum 2 characters for titles

### Error Handling
If you get an error:
- Check the red error message on the form
- For database errors, it will show what constraint failed
- If a course is deleted, all its projects are automatically deleted (CASCADE)

## Troubleshooting

### "Connection string 'portfolio' is missing"
✅ Solution: Set the User Secret using the command in Step 2

### Database connection refused
✅ Solution: Check your connection string host, username, password, and database name

### "Invalid image URL format"
✅ Solution: Ensure each image URL ends with .jpg, .jpeg, .png, .gif, .webp, or .svg

### SQL errors from schema.sql
✅ Solution: Make sure the `portfolio` schema doesn't already exist, or drop it first:
```bash
psql -U postgres -d portfolio -c "DROP SCHEMA IF EXISTS portfolio CASCADE;"
```

## Project Structure

```
portfolio/
├── Controllers/        # MVC logic (Courses, Projects, Home)
├── Data/              # Repository classes (database access)
├── Models/            # Domain objects
├── Views/             # HTML templates with forms
├── sql/               # Database schema and sample data
├── wwwroot/           # Static files (CSS, JS, images)
├── Program.cs         # Configuration and startup
├── README.md          # Full documentation
└── IMPLEMENTATION.md  # Technical details
```

## Common Tasks

### Add a New Course
1. Go to Courses page
2. Click "Add Course"
3. Enter code (e.g., "CS101")
4. Enter name (e.g., "Data Structures")
5. Optionally add description
6. Click "Create Course"

### Add a Project to a Course
1. Go to Courses > View a course
2. Click "Add Project"
3. Select course (should be pre-selected)
4. Enter project title, description, technologies
5. Paste image URLs (one per line)
6. Optionally add video URL
7. Click "Create Project"

### Edit a Project's Images
1. Go to Projects > Details of a project
2. Click "Edit Project"
3. Update the image URLs list
4. Click "Update Project"
5. All images are replaced atomically (transaction)

### Delete Everything
1. Go to Courses
2. Click "Delete" on a course
3. ALL projects in that course are automatically deleted (CASCADE)

## Testing the Error Handling

### Test Duplicate Image URL
1. Create a project with image: `https://example.com/image.jpg`
2. Add the same URL twice
3. See error: "Image URLs must be unique"

### Test Invalid Image URL
1. Try to create a project with: `https://example.com/image.txt`
2. See error: "Invalid image URL format: ... must end with .jpg, .jpeg, ..."

### Test Duplicate Course Code
1. Create a course with code "TEST"
2. Try to create another course with code "TEST"
3. See error: "This course code already exists"

### Test Deleting a Course
1. Create a course with projects
2. Delete the course
3. All projects and images are deleted (CASCADE constraint)

## Next Steps

After confirming everything works:
1. Update the seed data with your actual projects
2. Customize the About page (Home/Privacy)
3. Add your own course/project data through the editor
4. Deploy to Azure or your hosting provider

## Support

For issues or questions:
1. Check IMPLEMENTATION.md for technical details
2. Review the error message shown in the browser
3. Check the browser console (F12 Developer Tools)
4. Verify your connection string in User Secrets

Happy building! 🚀
