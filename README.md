# Product Catalog Web API

Yo, this is a C# Web API for managing a product catalog and processing orders. It’s built to be clean, scalable, and production-ready, with stuff like product CRUD and order placement that prevents overselling. Below’s everything you need to get it running, plus some notes on why we built it this way.

## Setup Instructions

1. **Clone the Repo**:
   - Grab the code: `git clone <your-repo-url>`.
   - Open the `ProductCatalog.sln` in VS Code (I’m assuming you’re using VS Code with Solution Explorer).

2. **Install .NET 8**:
   - Make sure you got .NET 8 SDK installed. Check with `dotnet --version` in the terminal. If it’s not 8.0.x, download it from [here](https://dotnet.microsoft.com/download/dotnet/8.0).

3. **Set Up PostgreSQL**:
   - Install PostgreSQL (or use Docker: `docker run -d -p 5432:5432 -e POSTGRES_PASSWORD=admin123 postgres`).
   - Create a database called `product_db`:
     ```sql
     psql -h localhost -U postgres
     CREATE DATABASE product_db;
     CREATE USER product_user WITH PASSWORD 'admin123';
     GRANT ALL PRIVILEGES ON DATABASE product_db TO product_user;
     ```

4. **Configure the Connection String**:
   - In `src/ProductCatalog.Api/appsettings.json`, make sure it looks like this:
     ```json
     {
       "ConnectionStrings": {
         "DefaultConnection": "Host=localhost;Port=5432;Database=product_db;Username=product_user;Password=admin123;SearchPath=public"
       }
     }
     ```

5. **Run Migrations**:
   - Open VS Code’s terminal (`Ctrl + ~`) and go to `src/ProductCatalog.Infrastructure`:
     ```bash
     cd src/ProductCatalog.Infrastructure
     ```
   - Create migrations:
     ```bash
     dotnet ef migrations add InitialCreate --startup-project ../ProductCatalog.Api
     ```
   - Apply them to create the `products`, `orders`, and `order_items` tables:
     ```bash
     dotnet ef database update --startup-project ../ProductCatalog.Api
     ```

6. **Run the API**:
   - In Solution Explorer, right-click `ProductCatalog.Api` and select `Run`.
   - Or, in the terminal: `cd src/ProductCatalog.Api && dotnet run`.
   - Hit `https://localhost:5001/swagger` in your browser to test the API with Swagger.

7. **Test It Out**:
   - Use Swagger or Postman to try endpoints like:
     - `POST /api/Products` to add a product.
     - `GET /api/Products/{id}` to fetch one.
     - `POST /api/Orders` to place an order (it checks stock to avoid overselling).

## Assumptions

- You’re running this on a local machine with PostgreSQL (or Docker) and VS Code.
- The database is `product_db`, not something else like `studentcomplaints` (my bad for the earlier mix-up!).
- You’re cool with lowercase table names (`products`, `orders`, `order_items`) to avoid PostgreSQL case-sensitivity issues.
- You didn’t use MediatR or write test cases, so the project sticks to direct service and repository calls.
- You want a production-ready setup, so I included error handling and logging, but you’ll add authentication or caching later if needed.

## Tech Stack Choices

- **.NET 8 with ASP.NET Core**: It’s the latest LTS, super fast, and great for building REST APIs. Perfect for enterprise stuff.
- **Entity Framework Core**: Makes database stuff easy with migrations and LINQ. We used it with PostgreSQL for flexibility.
- **PostgreSQL**: Solid, open-source database that handles concurrent stock updates well (used locking for orders).
- **Clean Architecture**: Split into Domain, Application, Infrastructure, and Api layers to keep things organized, testable, and scalable.
- **Serilog**: Added for logging to track what’s happening (check `logs/app.log`).
- **Swagger**: Built-in for easy API testing.

## Important Notes

- **Case Sensitivity**: PostgreSQL is picky about table names. We set tables to lowercase (`products`) in `ProductCatalogDbContext.cs` to avoid errors like `relation "Products" does not exist`.
- **Concurrency**: The order endpoint uses database locking (`FOR UPDATE`) to prevent overselling when multiple users order at once.
- **Validation**: Basic checks are in the services, but you can add FluentValidation for fancier input checks.
- **Next Steps**: If you want, add JWT for auth, Redis for caching, or unit tests with xUnit and Moq. I skipped tests since you didn’t write them.
- **Debugging**: If migrations fail, check the connection string and make sure `product_db` exists. Use `psql \dt` to confirm tables.

Hit me up if you run into issues or wanna add more features!
