# Permission Management System

Sistema completo de gerenciamento de permissões de funcionários com frontend Angular 20 e backend .NET 9.0.

## 🏗️ Arquitetura

```
permission/
├── api/          # Backend .NET 9.0 + Clean Architecture
└── ui/           # Frontend Angular 20 + Material UI
```

## 🚀 Stack Tecnológica

### Backend
- .NET 9.0 + Clean Architecture
- Entity Framework Core 9.0
- SQL Server
- Apache Kafka
- Elasticsearch
- MediatR (CQRS)
- FluentValidation
- Swagger/OpenAPI

### Frontend
- Angular 20.3
- TypeScript (Strict Mode)
- Angular Material 20.2
- Standalone Components
- Signals
- Reactive Forms

## ⚡ Quick Start

### Pré-requisitos
- .NET 9.0 SDK
- Node.js 18+ e npm
- Docker Desktop

### 1. Clonar o Repositório
```bash
git clone <repository-url>
cd permission
```

### 2. Iniciar Backend
```bash
cd api

# Iniciar infraestrutura (Docker)
docker-compose up -d

# Aplicar migrations
dotnet ef database update \
    --project src/PermissionManagement.Infrastructure \
    --startup-project src/PermissionManagement.WebAPI

# Executar API
dotnet run --project src/PermissionManagement.WebAPI
```

Backend disponível em: `http://localhost:5174`

### 3. Iniciar Frontend
```bash
cd ui

# Instalar dependências
npm install

# Executar aplicação
npm start
```

Frontend disponível em: `http://localhost:4200`

## 📡 Endpoints da API

### Permissões
- `GET /api/permissions` - Listar todas
- `GET /api/permissions/{id}` - Buscar por ID
- `POST /api/permissions/request` - Criar permissão
- `PUT /api/permissions/modify` - Modificar permissão
- `DELETE /api/permissions/{id}` - Deletar permissão

### Tipos de Permissão
- `GET /api/permission-types` - Listar tipos
- `GET /api/permission-types/{id}` - Buscar por ID
- `POST /api/permission-types` - Criar tipo
- `PUT /api/permission-types/{id}` - Modificar tipo
- `DELETE /api/permission-types/{id}` - Deletar tipo

## 🐳 Serviços Docker

| Serviço | Porta | Acesso |
|---------|-------|--------|
| API | 5174 | http://localhost:5174 |
| Frontend | 4200 | http://localhost:4200 |
| SQL Server | 1433 | sa / YourStrong@Passw0rd |
| Kafka | 9092 | - |
| Kafka UI | 8080 | http://localhost:8080 |
| Elasticsearch | 9200 | http://localhost:9200 |
| Kibana | 5601 | http://localhost:5601 |

## 📚 Documentação

- **API Swagger**: http://localhost:5174/swagger
- **Backend README**: [api/README.md](./api/README.md)
- **Frontend README**: [ui/README.md](./ui/README.md)

## 🧪 Testes

### Backend
```bash
cd api
dotnet test
```

### Frontend
```bash
cd ui
npm test
```

## 🎯 Funcionalidades

- ✅ CRUD completo de Permissões
- ✅ CRUD completo de Tipos de Permissão
- ✅ Validação de formulários
- ✅ Tratamento de erros
- ✅ Loading states
- ✅ Mensageria com Kafka
- ✅ Indexação com Elasticsearch
- ✅ Documentação Swagger
- ✅ Material Design UI
- ✅ Responsive Design

## 🔧 Desenvolvimento

### Backend
```bash
cd api
dotnet watch run --project src/PermissionManagement.WebAPI
```

### Frontend
```bash
cd ui
npm start
```

## 📦 Build de Produção

### Backend
```bash
cd api
dotnet publish -c Release -o ./publish
```

### Frontend
```bash
cd ui
npm run build
```

Arquivos em: `ui/dist/permission-ui/browser/`

## 🛠️ Tecnologias e Padrões

- Clean Architecture
- CQRS Pattern
- Repository Pattern
- Dependency Injection
- Signals (Angular)
- Lazy Loading
- HTTP Interceptors
- Global Error Handling
- Idempotent Kafka Producer

## 📄 Licença

Este projeto é proprietário.
