# ShoppingEra

**ShoppingEra — Shop Beyond Ordinary** is an e-commerce demo and QA portfolio project built with ASP.NET Core MVC and C#. It provides a storefront for browsing products, viewing product details, creating an account, signing in, and managing a shopping cart.

> **Project status:** This repository is a learning/demo project, not a production-ready online store. It does not include a real payment gateway or shipping-carrier integration.

## Technology stack

- **Language:** C#
- **Framework:** ASP.NET Core MVC
- **Target framework:** .NET 10 (`net10.0`)
- **Frontend:** Razor views, HTML, CSS, Bootstrap 5 and JavaScript
- **Database:** SQLite
- **Data access:** Entity Framework Core 10 (SQLite provider)
- **Authentication:** ASP.NET Core cookie authentication
- **Password hashing:** PBKDF2-SHA256 through the project's password-hasher service

## Features in the active source project

- Storefront home page
- Product catalogue and product details
- Product search, category filtering, sorting and pagination (as implemented by the product listing)
- Customer registration, login, logout and access-denied page
- Shopping cart: view, add items, update quantities, remove items and clear the cart
- Seed data for product categories, products and a demo customer/order dataset
- Anti-forgery protection on applicable form actions

The application is a demo. Checkout, payment processing, real shipping, transactional email/SMS and inventory administration are not provided as live third-party integrations.

## Repository structure

```text
ShoppingEra/
├── src/
│   └── ShoppingEra.Web/
│       ├── Controllers/       # MVC request handlers
│       ├── Data/              # EF Core DbContext and seed data
│       ├── Extensions/        # Application extensions
│       ├── Models/            # Entity models
│       ├── Services/          # Cart and password services
│       ├── ViewComponents/    # Reusable MVC view components
│       ├── ViewModels/        # Data passed between controllers and views
│       ├── Views/             # Razor pages and shared layouts
│       ├── wwwroot/           # CSS, JavaScript, images and static assets
│       ├── Program.cs         # Application configuration and startup
│       └── ShoppingEra.Web.csproj
├── scripts/
│   ├── smoke-test.ps1         # HTTP smoke-test script
│   └── start-app.ps1          # Local Windows launcher
├── docs/
│   ├── ShoppingEra-QA-Test-Report.html
│   ├── smoke-test-output.txt
│   ├── URLS-AND-ACCESS.md
│   ├── DEPLOY-MONSTERASP.md
│   └── login-page.png
├── ShoppingEra.slnx
├── .gitignore
└── README.md
```

`archive/`, published build output, the local SQLite database, Data Protection keys and the Cloudflare executable are intentionally not part of the recommended public source repository. The `docs/ShoppingEra-QA-Test-Report.html` document describes a broader QA scope; check that report against the active `src/` code before treating every documented workflow as currently implemented. Older controller/view files are present under `archive/` and are not the active application source.

## Requirements

- Windows, macOS or Linux
- .NET 10 SDK
- Git (optional, for cloning/version control)
- A browser such as Chrome or Edge

Check the installed SDK:

```bash
dotnet --version
```

The installed SDK should report a .NET 10 version.

## Run locally

1. Clone the repository or download its source files.
2. Open a terminal in the repository root (the folder containing `ShoppingEra.slnx`).
3. Restore dependencies and build:

```bash
dotnet restore ShoppingEra.slnx
dotnet build ShoppingEra.slnx
```

4. Start the application in Development mode:

**PowerShell:**

```powershell
$env:ASPNETCORE_ENVIRONMENT = 'Development'
dotnet run --project .\src\ShoppingEra.Web\ShoppingEra.Web.csproj --no-launch-profile --urls http://localhost:5080
```

5. Open the local site in your browser:

```text
http://localhost:5080
```

Stop the server with `Ctrl+C` in the terminal.

## Database and sample data

The application uses SQLite through Entity Framework Core. The default development connection string points to:

```text
src/ShoppingEra.Web/App_Data/shoppingera.db
```

The application startup code creates the database directory and runs the project's database seeder. The database and Data Protection key files are local runtime data and should not be committed to Git. A fresh local database is created when the application starts if the configured database does not already exist.

A demo account is documented in the local access notes (`docs/URLS-AND-ACCESS.md`). Treat any seeded credentials as development-only; do not reuse them for a real service.

## QA and testing

The repository includes a PowerShell HTTP smoke-test script:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\scripts\smoke-test.ps1
```

Start the application before running the script. The script defaults to `http://localhost:5080`; it also accepts a `-BaseUrl` parameter.

The QA report and saved smoke-test output are available under `docs/`. They are project documentation and historical test evidence, not a guarantee that the tests have been rerun against every later revision. For a strong QA portfolio, add dated test execution evidence and reproducible bug reports when you personally rerun the tests.

### Known intentional issue documented for QA practice

The QA report records an intentional cart-display defect: after increasing an item's quantity, the displayed line total and cart totals may not refresh as expected. Verify the current active build before reporting this as an open defect, and record the exact build/environment and actual result observed during your test.

## Security and repository hygiene

Do not commit:

- SQLite database files (`*.db`, `*.sqlite`, including WAL/SHM files)
- ASP.NET Core Data Protection key files
- Passwords, tokens, API keys or other secrets
- Local logs, build output (`bin/`, `obj/`) or published deployment bundles
- `cloudflared.exe` or other downloaded executables

Use environment variables or a secure secret store for real deployment secrets. Review configuration files before making the repository public.

## Future improvements

Potential next steps for this portfolio project:

- Add automated browser UI tests with Selenium WebDriver and NUnit
- Add API endpoints and API tests if an API layer is introduced
- Improve accessibility and responsive-browser coverage
- Add CI build and test workflows
- Resolve and retest any confirmed cart calculation/display defects
- Integrate a secure payment provider only if the project is intentionally extended beyond demo use

## Disclaimer

ShoppingEra is an educational and portfolio demonstration. Product names, sample users, orders and other seed data are illustrative. It is not intended to process real payments or customer orders.
