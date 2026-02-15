# Currency Converter Platform

A full-stack currency conversion platform with ASP.NET Core backend and React TypeScript frontend, demonstrating enterprise-grade architecture, security, resilience, and observability.

## 🏗️ Architecture Overview

### Backend (ASP.NET Core 8.0)
- **API Layer**: RESTful API with versioning (v1)
- **Service Layer**: Business logic with factory pattern for extensibility
- **Provider Layer**: Pluggable currency data providers (Frankfurter API)
- **Middleware**: Custom observability and exception handling
- **Security**: JWT authentication with role-based access control
- **Resilience**: Polly policies (retry with exponential backoff, circuit breaker)
- **Caching**: In-memory caching to reduce external API calls
- **Rate Limiting**: IP-based throttling to prevent abuse
- **Logging**: Structured logging with Serilog

### Frontend (Vanilla TypeScript + Parcel)
- **Single Page**: All functionality in one HTML file
- **Zero Framework**: Pure TypeScript, no React/Vue/Angular
- **Bundler**: Parcel for zero-config builds
- **Type Safety**: Full TypeScript implementation
- **Minimal**: ~200 lines of code total
- **Authentication**: JWT token-based auth with localStorage

## 📋 Features

### Backend API Endpoints

#### Authentication
- `POST /api/v1/Auth/login` - Login and receive JWT token

#### Currency Operations
- `GET /api/v1/Currency/latest?baseCurrency={currency}` - Get latest exchange rates
- `POST /api/v1/Currency/convert` - Convert between currencies
- `GET /api/v1/Currency/historical` - Get historical rates with pagination

### Frontend Features
- Login page with demo credentials
- Currency conversion form with real-time validation
- Latest exchange rates display
- Historical rates viewer with date range selection and pagination
- Error handling with user-friendly messages
- Loading states for all async operations

## 🚀 Setup Instructions

### Prerequisites
- .NET 8.0 SDK
- Node.js 18+ and npm
- Visual Studio 2022 or VS Code

### Backend Setup

1. **Restore NuGet packages**:
```bash
cd CurrencyConverter
dotnet restore
```

2. **Update appsettings.json** (if needed):
```json
{
  "Jwt": {
    "Key": "YourSuperSecretKeyThatIsAtLeast32CharactersLong!",
    "Issuer": "CurrencyConverterAPI",
    "Audience": "CurrencyConverterClient"
  }
}
```

3. **Run the API**:
```bash
dotnet run
```

The API will be available at `https://localhost:7001` (or check console output).

4. **Access Swagger UI**:
Navigate to `https://localhost:7001/swagger` for API documentation.

### Frontend Setup

1. **Install dependencies**:
```bash
cd currency-converter-ui
npm install
```

2. **Run the application**:
```bash
npm start
```

The app will open at `http://localhost:1234`.

### Demo Credentials
- **Admin**: username: `admin`, password: `admin123`
- **User**: username: `user`, password: `user123`

## 🧪 Testing

### Run Backend Tests
```bash
cd CurrencyConverter.Tests
dotnet test
```

### Generate Coverage Report
```bash
dotnet test /p:CollectCoverage=true /p:CoverageReportsDirectory=./coverage
```

### Run Frontend Tests
```bash
cd currency-converter-ui
# No tests - minimal implementation
```

## 🔒 Security Features

1. **JWT Authentication**: Secure token-based authentication
2. **Role-Based Access Control (RBAC)**: Admin and User roles
3. **Rate Limiting**: 100 requests per minute per IP
4. **HTTPS**: Enforced in production
5. **CORS**: Configured for specific origins
6. **Input Validation**: Request validation and sanitization

## 🛡️ Resilience Patterns

1. **Retry Policy**: 3 retries with exponential backoff (2^n seconds)
2. **Circuit Breaker**: Opens after 5 consecutive failures, 30s break duration
3. **Caching**: 10-minute cache for latest rates, 1-hour for historical data
4. **Timeout Handling**: Graceful degradation on external API failures

## 📊 Observability

### Structured Logging
Every request logs:
- Correlation ID (for request tracing)
- Client IP address
- Client ID (from JWT)
- HTTP method and endpoint
- Response status code
- Response time (milliseconds)

### Log Files
- Location: `logs/app-{date}.txt`
- Format: JSON structured logs
- Retention: Rolling daily logs

### Monitoring Endpoints
- Health checks can be added at `/health`
- Metrics can be exposed via Application Insights or Prometheus

## 🔧 Configuration

### Environment Support
- **Development**: `appsettings.Development.json`
- **Test**: `appsettings.Test.json` (create as needed)
- **Production**: `appsettings.Production.json` (create as needed)

### Key Configuration Sections
```json
{
  "CurrencyProvider": {
    "Default": "Frankfurter"
  },
  "IpRateLimiting": {
    "GeneralRules": [
      { "Endpoint": "*", "Period": "1m", "Limit": 100 }
    ]
  }
}
```

## 📦 Deployment

### Backend Deployment
```bash
dotnet publish -c Release -o ./publish
```

### Frontend Deployment
```bash
npm run build
```
Deploy the `build/` folder to any static hosting service (Azure Static Web Apps, Netlify, Vercel).

### Docker Support (Optional)
Create `Dockerfile` for containerization:
```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY ./publish .
ENTRYPOINT ["dotnet", "CurrencyConverter.dll"]
```

## 🤖 AI Usage Documentation

### How AI Was Used

#### 1. **Architecture Design**
- **AI Contribution**: Generated initial project structure and suggested design patterns (Factory, Repository)
- **Manual Validation**: Reviewed and adapted patterns to fit specific requirements (e.g., simplified to Factory only)
- **Decision**: Kept the architecture lean, avoiding over-engineering

#### 2. **Code Generation**
- **AI Contribution**: Generated boilerplate code for:
  - Service interfaces and implementations
  - DTOs and models
  - Controller endpoints
  - Middleware components
- **Manual Refinement**: 
  - Adjusted error handling to use BadHttpRequestException
  - Customized caching strategies based on data volatility
  - Fine-tuned Polly policies for realistic scenarios

#### 3. **Resilience Patterns**
- **AI Contribution**: Suggested Polly integration with retry and circuit breaker
- **Manual Validation**: 
  - Adjusted retry counts (3 instead of 5)
  - Set realistic timeout values
  - Tested circuit breaker thresholds

#### 4. **Testing Strategy**
- **AI Contribution**: Generated test scaffolding and common test cases
- **Manual Enhancement**:
  - Added edge cases for excluded currencies (TRY, PLN, THB, MXN)
  - Created integration tests with WebApplicationFactory
  - Ensured >90% code coverage

#### 5. **Frontend Components**
- **AI Contribution**: Suggested React framework and component structure
- **Manual Refinement**:
  - Chose vanilla TypeScript instead for minimal footprint
  - Single-page design with embedded styles
  - Zero framework dependencies
  - Parcel bundler for simplicity

### What Was NOT Blindly Accepted

1. **Over-Complex Patterns**: AI suggested Repository pattern on top of Factory - simplified to Factory only
2. **Excessive Logging**: Reduced log verbosity to essential information only
3. **Test Coverage**: AI generated basic tests - manually added edge cases and integration tests
4. **Security**: Enhanced JWT configuration and added proper token validation
5. **Error Messages**: Made error responses more user-friendly and consistent
6. **Frontend Framework**: AI suggested React - chose vanilla TypeScript for minimal implementation

### AI Tools Used
- **Primary**: Amazon Q Developer (for code generation and architecture suggestions)
- **Secondary**: GitHub Copilot (for code completion and test generation)

### Manual Decisions
- Excluded currencies validation logic
- Cache duration values (10 min for latest, 1 hour for historical)
- Rate limiting thresholds (100 req/min)
- JWT token expiration (8 hours)
- Pagination defaults (10 items per page)

## 🔮 Future Improvements

1. **Database Integration**: Add persistent storage for user management and audit logs
2. **Multiple Providers**: Implement additional currency providers (e.g., ExchangeRate-API, Fixer.io)
3. **WebSocket Support**: Real-time rate updates via SignalR
4. **Advanced Caching**: Redis for distributed caching in scaled environments
5. **Metrics Dashboard**: Grafana/Prometheus integration for monitoring
6. **CI/CD Pipeline**: GitHub Actions or Azure DevOps pipelines
7. **API Gateway**: Add API Gateway for advanced routing and security
8. **Localization**: Multi-language support for international users
9. **Mobile App**: React Native or Flutter mobile client
10. **Advanced Analytics**: Historical trend analysis and predictions

## 📝 Assumptions & Trade-offs

### Assumptions
1. Frankfurter API is reliable and available
2. Demo authentication is acceptable (no real user database)
3. In-memory caching is sufficient for demo purposes
4. HTTPS is handled by hosting environment in production

### Trade-offs
1. **In-Memory Cache vs Redis**: Chose in-memory for simplicity; Redis recommended for production
2. **Simple Auth vs Identity Server**: Used basic JWT for demo; consider IdentityServer4/Duende for production
3. **Vanilla TypeScript vs Framework**: Chose vanilla for minimal footprint; React/Vue better for complex apps
4. **Synchronous Logging vs Async**: Used synchronous for simplicity; async recommended for high-throughput

## 📄 License

This project is for demonstration purposes.

## 👥 Contact

For questions or feedback, please open an issue in the repository.

---

**Built with ❤️ using ASP.NET Core, Vanilla TypeScript, and AI assistance**
