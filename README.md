# KRITIS Template - .NET & Angular Fullstack

A secure fullstack template for critical infrastructure (KRITIS) applications following Zero-Trust Architecture, NIS-2, and BSI compliance standards.

## Architecture Overview

```
kritis-template-dotnet-angular/
├── backend/                          # .NET 9 Backend│   ├── src/
│   │   ├── Kritis.Api/              # ASP.NET Core Web API
│   │   ├── Kritis.Application/      # Business logic, CQRS handlers
│   │   ├── Kritis.Domain/           # Domain entities and interfaces
│   │   ├── Kritis.Infrastructure/   # External services, persistence
│   │   └── Kritis.Shared/           # Cross-cutting concerns
│   └── tests/
│       ├── Kritis.UnitTests/        # Unit tests
│       └── Kritis.IntegrationTests/ # Integration tests
├── frontend/                         # Angular 19 Frontend
│   ├── src/
│   │   ├── app/
│   │   │   ├── core/                # Core module (auth, guards)
│   │   │   ├── shared/              # Shared components
│   │   │   └── features/            # Feature modules
│   │   └── environments/            # Environment configs
│   └── e2e/                         # Cypress E2E tests
├── .azuredevops/                     # CI/CD Pipelines
├── docker/                           # Docker configurations
└── docs/                             # Security documentation
```

## Security Features (KRITIS/NIS-2 Compliant)

### Zero-Trust Architecture
- All requests authenticated and authorized
- No implicit trust between services
- Micro-segmentation support
- Continuous verification

### Authentication & Authorization
- **OAuth2/OpenID Connect** with Keycloak/Azure AD
- **ReBAC (Relationship-Based Access Control)** for fine-grained permissions
- **JWT validation** with audience, issuer, and signature verification
- **Certificate-based authentication** support

### Data Protection
- **Azure Key Vault** integration for secrets management
- **AES-256 encryption** for data at rest
- **TLS 1.3** for data in transit
- **Parameterized queries** (no SQL concatenation)
- **Strong password hashing** with Argon2id

### Logging & Monitoring
- **Structured logging** with Serilog
- **OpenTelemetry** for distributed tracing
- **Audit logging** for security events
- **PII masking** in logs

### CI/CD Security
- **SonarQube** code quality analysis
- **Trivy** vulnerability scanning
- **SAST/DAST** integration
- **Container security** scanning

## Quick Start

### Prerequisites
- .NET 9 SDK
- Node.js 20+
- Docker Desktop
- Azure CLI (for Key Vault)

### Backend
```bash
cd backend
dotnet restore
dotnet run --project src/Kritis.Api
```

### Frontend
```bash
cd frontend
npm install
npm start
```

### Docker Compose
```bash
docker-compose up -d
```

## NIS-2 Compliance Checklist

- [ ] Risk management measures implemented
- [ ] Incident handling procedures documented
- [ ] Business continuity plans in place
- [ ] Supply chain security assessed
- [ ] Security in network acquisition documented
- [ ] Vulnerability handling procedures defined
- [ ] Cybersecurity training completed
- [ ] Cryptography policies implemented
- [ ] HR security measures in place
- [ ] Multi-factor authentication enabled

## License

Internal Use Only - Lekker Code
