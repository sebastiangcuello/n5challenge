# N5Challenge

Implementación full-stack del challenge técnico de N5Now, con el Backend desarrollado en .NET 10 y el Frontend en React 19.

## 🚀 Descripción General

La solución está orquestada mediante Docker, integrando los siguientes servicios:
- **Backend API**: .NET 10 Web API
- **Frontend Web**: React + TypeScript + Material UI
- **Base de Datos**: SQL Server 2022
- **Mensajería**: Apache Kafka
- **Búsqueda**: Elasticsearch

## 🛠 Tecnologías

### Frontend (`N5Challenge.Frontend`)
- **Framework**: React 19, TypeScript, Vite
- **UI Library**: Material UI (MUI)
- **Cliente HTTP**: Axios
- **Testing**: Vitest, React Testing Library

### Backend (`N5Challenge.Backend`)
- **Framework**: .NET 10 (ASP.NET Core)
- **Arquitectura**: Clean Architecture (Domain, Application, Infrastructure, API)
- **Patrones**: CQRS (MediatR), Repository, Unit of Work
- **Datos**: Entity Framework Core, SQL Server
- **Integración**: Kafka (Producer), Elasticsearch
- **Testing**: xUnit, FluentAssertions, Moq

### Infraestructura
- **Contenedores**: Docker
- **Monitoreo**: Kibana (Elasticsearch UI), Kafdrop (Kafka UI)

## 📋 Prerrequisitos

- [Docker Desktop](https://www.docker.com/products/docker-desktop)
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [Node.js 18+](https://nodejs.org/)

### Ejecutar la Aplicación
```bash
# Clonar el repositorio
git clone https://github.com/sebastiangcuello/n5challenge.git
cd n5challenge

# Levantar todos los servicios
docker-compose up -d --build
```

> ⏳ **Nota**: La primera vez puede tomar unos minutos mientras se descargan las imágenes y se construyen los contenedores.

### Acceso a los Servicios

| Servicio | URL |
|----------|-----|
| Frontend App | [http://localhost:3000](http://localhost:3000) |
| Backend API (Swagger) | [http://localhost:5033/swagger](http://localhost:5033/swagger) |
| Kibana (Elasticsearch UI) | [http://localhost:5601](http://localhost:5601) |
| Kafdrop (Kafka UI) | [http://localhost:9000](http://localhost:9000) |

## 📁 Estructura del Proyecto
```
n5challenge/
├── N5Challenge.Backend/
│   ├── N5Challenge.API/           # Web API (Controllers, Middleware, Program.cs)
│   ├── N5Challenge.Application/   # CQRS (Commands, Queries, Handlers, DTOs, Validators)
│   ├── N5Challenge.Domain/        # Entidades e Interfaces
│   ├── N5Challenge.Infrastructure/# EF Core, Repositories, Kafka, Elasticsearch
│   └── N5Challenge.Tests/         # Unit & Integration Tests
├── N5Challenge.Frontend/          # React + TypeScript + MUI
├── docker-compose.yml
└── README.md
```

## 🧪 Testing

### Tests del Backend
```bash
dotnet test N5Challenge.Backend/N5Challenge.Tests
```

### Tests del Frontend
```bash
cd N5Challenge.Frontend
npm install
npm run test
```