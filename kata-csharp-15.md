# Kata: Movie API with EF Core and Services

In the previous kata, your Movie API used an **in-memory list** inside the controller.

In this kata you will evolve that API into a more realistic structure by introducing:

* **EF Core** for persistence (remember to install the required NuGet packages (Core, SQL, Design))
* **appsettings configuration** for the connection string
* **services** to separate business logic from controllers
* **dependency injection**
* **async / await** for database operations

The API endpoints should remain the same as before.

# Goals

By the end of this kata your API should:

* store movies in a **database instead of an in-memory list**
* use **`appsettings.json`** to configure the database connection
* retrieve services from the **services container**
* move movie logic into a **service layer**
* use **async EF Core queries**

# Main changes to make

### 1. Replace the in-memory list

Remove the static list from the controller.

Movie data should now come from a **database using EF Core**.

### 2. Add configuration

Move the database connection string into:

```
appsettings.json
```

Your API should read the connection string through the configuration system.

### 3. Register services

In `Program.cs`, register:

* the **DbContext**
* the **movie service**

This tells ASP.NET Core how to construct these objects when they are requested.

### 4. Introduce a service layer

Create an interface and implementation for movie operations.

Example idea:

```
IMovieService
MovieService
```

The service should contain the logic that was previously inside the controller.

The controller should only:

* handle HTTP
* return status codes
* call the service

### 5. Use dependency injection

The controller should receive the service through its constructor.

Example idea:

```
MoviesController → IMovieService → MovieService → MovieDbContext
```

The controller should **not create the service manually**.

### 6. Use async database operations

Update your service methods to use async EF Core methods such as:

```
ToListAsync()
SaveChangesAsync()
```

Controllers should also return `Task` and await the service methods.

# Expected architecture

Your project should roughly look like this:

```
Controllers
    MoviesController

Services
    IMovieService
    MovieService

Data
    MovieDbContext

Models
    Movie
```

Flow of control:

```
HTTP request
     ↓
Controller
     ↓
Service
     ↓
DbContext
     ↓
Database
```

# Testing

Use your `.http` file from the previous kata.

All previous endpoints should still work:

```
GET /api/v1/movies
GET /api/v1/movies/{id}
POST /api/v1/movies
PUT /api/v1/movies/{id}
DELETE /api/v1/movies/{id}
```

# Reflection

Answer briefly:

1. Why move the connection string into `appsettings.json`?
2. What responsibility does the controller have now that the service exists?
3. What responsibility does the service have?
4. Why does ASP.NET Core use dependency injection instead of creating objects manually?
5. Why are async database operations recommended in Web APIs?

