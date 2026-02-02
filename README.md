# 🔑 LicenseHub

A comprehensive digital license management platform built with .NET 9.0, enabling customers to purchase, download, and manage digital licenses for software, games, and other digital products. The platform provides publishers with seamless integration capabilities and automated license key generation.

## Architecture

LicenseHub follows a **modular monolith architecture** with Domain-Driven Design (DDD) principles. The system is organized into distinct bounded contexts:

- **Auth**: User authentication and authorization
- **License**: License management and key generation
- **Order**: Order processing and product management
- **Shared**: Common infrastructure and domain components

## Tech Stack

- **Framework**: .NET 9.0
- **Database**: SQLite (with Entity Framework Core)
- **Authentication**: JWT tokens
- **Logging**: Serilog with structured logging
- **Testing**: xUnit, FluentAssertions, NSubstitute
- **Containerization**: Docker & Docker Compose
- **API Documentation**: Swagger/OpenAPI

## Prerequisites

- [.NET SDK 9.0+](https://dotnet.microsoft.com/en-us/download/dotnet/9.0)
- [Docker](https://www.docker.com/get-started/) (for containerized deployment)
- [Docker Compose](https://docs.docker.com/compose/install/)

## Getting Started
- You can read the [assignment description](./doc/assignment.md) first to understand the requirements for this project.
- To understand the architecture and design decisions, refer to the ADR files in the [doc/adr](./doc/adr) directory.
- If you are interested in the development process and iterations, check our [milestones](https://gitlab.fi.muni.cz/xpodvojs/licensehub/-/milestones).

## Event Storming diagram
[![Event Storming diagram](./doc/images/event-storming-diagram.svg) Source](https://excalidraw.com/#room=f06aa97ccdfae1677d9b,aVQ2v3woGd0qqFB-DC1o3w)

## How to run the project (Docker)
1. Make sure you have [Docker](https://www.docker.com/get-started/) and [Docker Compose](https://docs.docker.com/compose/install/) installed on your machine.
2. Clone the repository:
   ```bash
   git clone https://gitlab.fi.muni.cz/xpodvojs/licensehub.git
   cd licensehub
   ```
3. Build and start the containers:
   ```bash
   docker-compose up
   ```
4. Access the application in your web browser at http://localhost:8000/swagger/index.html.

## How to run the project (Locally)
1. Make sure you have dotnet SDK 9.0 or higher installed on your machine. You can download it from [here](https://dotnet.microsoft.com/en-us/download/dotnet/9.0).
2. Clone the repository:
   ```bash
   git clone https://gitlab.fi.muni.cz/xpodvojs/licensehub.git
   cd licensehub
   ```
3. Restore the project dependencies:
   ```bash
   dotnet restore
   ```
4. Build the project:
   ```bash
   dotnet build
   ```
5. Apply database migrations:
   ```bash
   dotnet ef database update --project Shared.Infrastructure --startup-project WebAPI
   ```
6. Test the project:
   ```bash
   dotnet test
   ```
7. Run the application:
   ```bash
   dotnet run --project WebAPI
   ```
8. Access the application in your web browser at http://localhost:5270/swagger/index.html.

## Project Structure

```
LicenseHub/
├── Auth/                          # Authentication bounded context
│   ├── Controllers/              # API controllers
│   ├── Domain/                   # Domain entities and services
│   ├── Features/                 # CQRS command/query handlers
│   └── Dtos/                     # Data transfer objects
├── License/                       # License management bounded context
│   ├── Controllers/              # API controllers
│   ├── Domain/                   # Domain entities and aggregates
│   ├── Features/                 # CQRS command/query handlers
│   └── Infrastructure/           # Data persistence layer
├── Order/                         # Order processing bounded context
│   ├── Controllers/              # API controllers
│   ├── Domain/                   # Domain entities and value objects
│   ├── Features/                 # CQRS command/query handlers
│   └── Infrastructure/           # Data persistence layer
├── Shared.Core/                   # Shared domain components
├── Shared.Infrastructure/         # Shared infrastructure services
├── WebAPI/                        # Main API project and startup
├── Tests/                         # Test projects
└── doc/                          # Documentation and ADRs
```

## Testing

The project includes comprehensive testing with:

- **Unit Tests**: Domain logic and business rules
- **Integration Tests**: API endpoints and database operations
- **Test Framework**: xUnit with FluentAssertions and NSubstitute

Run tests with:
```bash
dotnet test
```

## Configuration

Key configuration settings in `appsettings.json`:

### Database Connection
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=licensehub.db"
  }
}
```

### JWT Settings
```json
{
  "JwtSettings": {
    "Secret": "YourSecretKey",
    "Issuer": "LicenseHubAPI",
    "Audience": "LicenseHubAPI", 
    "ExpirationMinutes": 10080
  }
}
```

### Logging Configuration
The application uses Serilog for structured logging with console and file outputs.

### Environment Variables
The following environment variables can be used to override configuration:

| Variable | Description | Default |
|----------|-------------|---------|
| `ASPNETCORE_ENVIRONMENT` | Application environment | Development |
| `ConnectionStrings__DefaultConnection` | Database connection string | Data Source=licensehub.db |
| `JwtSettings__Secret` | JWT secret key | (configured in appsettings) |
| `JwtSettings__ExpirationMinutes` | Token expiration time | 10080 |

## Default Users

The application comes with pre-seeded users for testing:

| Username | Password | Role | Description |
|----------|----------|------|-------------|
| admin@licensehub.com | Admin@123 | Admin | Full administrative access |
| customer@licensehub.com | Customer@123 | Customer | Regular customer access |
| multiuser@licensehub.com | Multi@123 | Admin, Customer | Multi-role user |

## Development

### Development Setup
1. Install [Visual Studio](https://visualstudio.microsoft.com/) or [Rider](https://www.jetbrains.com/rider/)
2. Install [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
3. Clone and open the solution file `LicenseHub.sln`

### Coding Standards
- Follow [C# Coding Conventions](https://docs.microsoft.com/en-us/dotnet/csharp/fundamentals/coding-style/coding-conventions)
- Use [Conventional Commits](https://www.conventionalcommits.org/) for commit messages
- Implement proper error handling and logging
- Write comprehensive unit tests for new features

### Architecture Decisions
All architectural decisions are documented as ADRs in the `/doc/adr` directory. Key decisions include:
- Modular monolith architecture
- Domain-driven design approach
- Event-driven communication
- Clean architecture principles

## Troubleshooting

### Logs Location
- **Local**: Console output and `/logs/log-[date].txt`
- **Docker**: Container logs via `docker-compose logs`

## Contributing

1. Fork the project
2. Create your feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

Please ensure your code follows the project's coding standards and includes appropriate tests.

## License

This project is part of an academic assignment for PV293 Software Architectures course at Masaryk University.

## Support

If you encounter any issues or have questions:
- Check the [documentation](./doc/) directory
- Review [ADR decisions](./doc/adr/)
- Open an issue in the project repository

## CI/CD

The project uses GitLab CI/CD for automated testing and deployment. See `.gitlab-ci.yml` for pipeline configuration.

