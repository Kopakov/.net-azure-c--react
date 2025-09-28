# ModernApp - Full Stack .NET Core + React Application

A comprehensive full-stack application built with modern technologies including .NET Core, React, TypeScript, and Azure services.

## 🚀 Technology Stack

### Backend
- **.NET 8** - Core framework
- **ASP.NET Core Web API** - RESTful API
- **ASP.NET Core MVC** - Web application
- **Entity Framework Core** - ORM with Unit of Work and Repository patterns
- **MediatR** - CQRS pattern implementation
- **JWT Authentication** - Secure authentication
- **xUnit** - Unit and integration testing
- **FluentValidation** - Input validation
- **AutoMapper** - Object mapping

### Frontend
- **React 18** - UI library
- **TypeScript** - Type safety
- **Material-UI (MUI)** - Component library
- **Axios** - HTTP client
- **React Router** - Client-side routing

### Infrastructure
- **Docker** - Containerization
- **Kubernetes** - Container orchestration
- **Azure Services** - Cloud platform
  - App Service
  - Service Bus
  - Functions
  - SQL Database
  - Redis Cache
- **SQL Server** - Primary database
- **Redis** - Caching layer

### DevOps & Tools
- **Azure DevOps** - CI/CD pipeline
- **GitHub Actions** - CI/CD automation
- **Visual Studio / VS Code** - Development environment
- **Postman** - API testing
- **Serilog** - Structured logging

## 📁 Project Structure

```
ModernApp/
├── src/
│   ├── ModernApp.API/              # Web API project
│   ├── ModernApp.Web/              # MVC project
│   ├── ModernApp.Core/             # Domain entities and interfaces
│   ├── ModernApp.Application/      # Application layer (CQRS, DTOs)
│   └── ModernApp.Infrastructure/   # Data access and external services
├── tests/
│   ├── ModernApp.Tests/            # Unit tests
│   └── ModernApp.IntegrationTests/ # Integration tests
├── frontend/                       # React TypeScript application
├── docker/                         # Docker configuration
├── k8s/                           # Kubernetes manifests
└── .github/workflows/             # GitHub Actions CI/CD
```

## 🛠️ Getting Started

### Prerequisites
- .NET 8 SDK
- Node.js 18+
- Docker Desktop
- SQL Server (LocalDB or full instance)
- Visual Studio 2022 or VS Code

### Backend Setup

1. **Clone the repository**
   ```bash
   git clone <repository-url>
   cd ModernApp
   ```

2. **Restore dependencies**
   ```bash
   dotnet restore
   ```

3. **Update connection strings** in `src/ModernApp.API/appsettings.json`

4. **Run database migrations**
   ```bash
   cd src/ModernApp.API
   dotnet ef database update
   ```

5. **Run the API**
   ```bash
   dotnet run --project src/ModernApp.API
   ```

### Frontend Setup

1. **Navigate to frontend directory**
   ```bash
   cd frontend
   ```

2. **Install dependencies**
   ```bash
   npm install
   ```

3. **Start development server**
   ```bash
   npm start
   ```

### Docker Setup

1. **Build and run with Docker Compose**
   ```bash
   docker-compose -f docker/docker-compose.yml up --build
   ```

2. **Access the application**
   - Frontend: http://localhost:3000
   - API: http://localhost:7001
   - Swagger UI: http://localhost:7001/swagger

### Kubernetes Deployment

1. **Apply Kubernetes manifests**
   ```bash
   kubectl apply -f k8s/
   ```

2. **Access the application**
   - Add `modernapp.local` to your hosts file
   - Visit http://modernapp.local

## 🧪 Testing

### Run Unit Tests
```bash
dotnet test tests/ModernApp.Tests
```

### Run Integration Tests
```bash
dotnet test tests/ModernApp.IntegrationTests
```

### Run Frontend Tests
```bash
cd frontend
npm test
```

## 🔧 Configuration

### Environment Variables
- `ConnectionStrings__DefaultConnection` - SQL Server connection string
- `ConnectionStrings__RedisConnection` - Redis connection string
- `JwtSettings__SecretKey` - JWT signing key
- `JwtSettings__Issuer` - JWT issuer
- `JwtSettings__Audience` - JWT audience

### Azure Configuration
- Update Azure service connection strings in `appsettings.json`
- Configure Azure DevOps pipeline variables
- Set up Azure Container Registry for image storage

## 🚀 Deployment

### Azure App Service
1. Create Azure App Service
2. Configure connection strings
3. Deploy using Azure DevOps pipeline

### Azure Kubernetes Service
1. Create AKS cluster
2. Apply Kubernetes manifests
3. Configure ingress controller

### Docker
1. Build Docker images
2. Push to container registry
3. Deploy to container orchestration platform

## 📊 Monitoring & Logging

- **Serilog** for structured logging
- **Application Insights** for monitoring (Azure)
- **Health checks** for service monitoring
- **Performance counters** for metrics

## 🔒 Security Features

- JWT-based authentication
- Role-based authorization
- Input validation with FluentValidation
- SQL injection prevention (EF Core)
- XSS protection
- CSRF protection
- HTTPS enforcement

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Add tests for new functionality
5. Submit a pull request

## 📝 License

This project is licensed under the MIT License - see the LICENSE file for details.

## 🆘 Support

For support and questions:
- Create an issue in the repository
- Check the documentation
- Review the API documentation at `/swagger`

## 🔄 CI/CD Pipeline

The project includes automated CI/CD pipelines for:
- **GitHub Actions** - Build, test, and deploy on push/PR
- **Azure DevOps** - Enterprise-grade CI/CD with Azure integration

### Pipeline Stages
1. **Build** - Restore dependencies, build projects
2. **Test** - Run unit and integration tests
3. **Security Scan** - Static code analysis
4. **Build Images** - Create Docker images
5. **Deploy** - Deploy to Azure services

## 📈 Performance Considerations

- Entity Framework query optimization
- Redis caching for frequently accessed data
- Async/await patterns throughout
- Connection pooling
- Response compression
- CDN for static assets

## 🔧 Development Tools

- **Postman** - API testing and documentation
- **Fiddler** - HTTP debugging
- **Azure Storage Explorer** - Azure resource management
- **Docker Desktop** - Container management
- **kubectl** - Kubernetes management
