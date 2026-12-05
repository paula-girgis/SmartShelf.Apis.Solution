# SmartShelf API

SmartShelf is a .NET 8 REST API for a digital bookshelf. Readers can browse books, save favorites, track their reading history, leave reviews, and contact administrators. The repository contains the API, domain entities, SQL Server persistence, and integrations for SMTP email and Cloudinary.

[Demo walkthrough](docs/smartshelf-demo.mp4)

## Run locally

Install the .NET 8 SDK and use a disposable SQL Server database. The following example uses SQL Server LocalDB on Windows.

~~~powershell
$env:ConnectionStrings__DefaultConnection = 'Server=(localdb)\MSSQLLocalDB;Database=SmartShelfLocal;Integrated Security=True;TrustServerCertificate=True'
Set-Location SmartShelf.Apis
dotnet tool restore
dotnet ef database update --project ../SmartShelf.Repository
dotnet run --launch-profile http
~~~

Open [Swagger](http://localhost:5059/swagger). Apply migrations only to a database you explicitly intend to update. The API does not apply them at startup.

## Configuration

Supply integration settings through environment variables or the hosting control panel. A confirmed account signs in through ASP.NET Core Identity. Keep its session cookie on subsequent requests. Production uses HTTPS for the session, and private book, account, and message operations require authentication and check ownership where applicable.

| Integration | Environment variables |
| --- | --- |
| SQL Server | ConnectionStrings__DefaultConnection |
| SMTP | EmailSetting__SmtpServer, EmailSetting__Port, EmailSetting__Username, EmailSetting__Password, EmailSetting__From |
| Registration confirmation | EmailSetting__ConfirmationUrl (the full HTTPS URL of /api/User/emailConfirmation) |
| Cloudinary | Cloudinary__CloudName, Cloudinary__ApiKey, Cloudinary__ApiSecret |

## Verification status

- Passed locally with a seeded SQL Server LocalDB database. Login, book browsing, adding and reading a favorite, and adding and reading history.
- Verified that signed-out requests return HTTP 401 and that another reader’s favorites and admin-only account listing return HTTP 403.
- Real SMTP delivery, Cloudinary upload, and production hosting still require verification with the intended environment and access.
