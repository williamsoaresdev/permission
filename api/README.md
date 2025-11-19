# Permission Management API

API RESTful para gerenciamento de permissões de funcionários, desenvolvida com ASP.NET Core 9.0 seguindo Clean Architecture e CQRS.

## 🏗️ Arquitetura

**Clean Architecture** com 4 camadas:
- **Domain**: Entidades e interfaces de repositório
- **Application**: CQRS (Commands/Queries), Handlers, DTOs, Validação
- **Infrastructure**: EF Core, Repositórios, Kafka, Elasticsearch
- **WebAPI**: Controllers, Configuração DI, Middleware

**Padrões Implementados**:
- CQRS Pattern (MediatR)
- Repository Pattern + Unit of Work
- Dependency Injection
- FluentValidation
- Global Exception Handler

## 🛠️ Stack Tecnológica

- .NET 9.0
- Entity Framework Core 9.0 (SQL Server)
- Apache Kafka (Mensageria)
- Elasticsearch (Indexação)
- Swagger/OpenAPI (Documentação)

## 🚀 Iniciar o Ambiente

### Pré-requisitos
- .NET 9.0 SDK
- Docker Desktop

### Setup Rápido (PowerShell)

```powershell
# 1. Iniciar infraestrutura
.\setup-environment.ps1

# 2. Executar API
dotnet run --project src/PermissionManagement.WebAPI
```

### Setup Manual

```bash
# 1. Iniciar containers
docker-compose up -d

# 2. Aguardar serviços (30s)
docker-compose ps

# 3. Criar tópico Kafka
docker exec -it permission-kafka kafka-topics --create \
    --topic permission-operations \
    --bootstrap-server localhost:9092 \
    --partitions 1 \
    --replication-factor 1

# 4. Aplicar migrations
dotnet ef database update \
    --project src/PermissionManagement.Infrastructure \
    --startup-project src/PermissionManagement.WebAPI

# 5. Executar API
dotnet run --project src/PermissionManagement.WebAPI
```

## 📡 Endpoints

API disponível em: `http://localhost:5174`  
Swagger UI: `http://localhost:5174/swagger`

### Permissions

| Método | Endpoint | Descrição |
|--------|----------|-----------|
| POST | `/api/permissions/request` | Criar permissão |
| PUT | `/api/permissions/modify` | Modificar permissão |
| GET | `/api/permissions` | Listar todas |
| GET | `/api/permissions/{id}` | Buscar por ID |

### Permission Types

| Método | Endpoint | Descrição |
|--------|----------|-----------|
| POST | `/api/permission-types` | Criar tipo |
| PUT | `/api/permission-types/{id}` | Modificar tipo |
| GET | `/api/permission-types` | Listar tipos |
| GET | `/api/permission-types/{id}` | Buscar por ID |
| DELETE | `/api/permission-types/{id}` | Remover tipo |

### Exemplo: Criar Permissão

```bash
curl -X POST "http://localhost:5174/api/permissions/request" \
  -H "Content-Type: application/json" \
  -d '{
    "nombreEmpleado": "João",
    "apellidoEmpleado": "Silva",
    "tipoPermiso": 1,
    "fechaPermiso": "2025-11-20T10:00:00Z"
  }'
```

## 🐳 Serviços Docker

| Serviço | Porta | Credenciais |
|---------|-------|-------------|
| SQL Server | 1433 | sa / YourStrong@Passw0rd |
| Kafka | 9092 | - |
| Kafka UI | 8080 | - |
| Elasticsearch | 9200 | - |
| Kibana | 5601 | - |

## 🧪 Testes

```bash
# Todos os testes
dotnet test

# Apenas unitários
dotnet test tests/PermissionManagement.UnitTests

# Apenas integração
dotnet test tests/PermissionManagement.IntegrationTests
```

## 📦 Collections de Teste

Importe a collection do Postman:
```
collections/PermissionManagement.postman_collection.json
```

Ou use REST Client (VS Code):
```
collections/PermissionManagement.http
```

## 📊 Monitoramento

- **Kafka UI**: http://localhost:8080
- **Kibana**: http://localhost:5601
- **Elasticsearch**: http://localhost:9200/permissions/_search?pretty

## 🔧 Comandos Úteis

```bash
# Build
dotnet build

# Limpar
dotnet clean

# Parar containers
docker-compose down -v

# Logs dos containers
docker-compose logs -f

# Status dos containers
docker-compose ps
```

## 📂 Estrutura do Projeto

```
api/
├── src/
│   ├── PermissionManagement.Domain/          # Entidades, Interfaces
│   ├── PermissionManagement.Application/     # CQRS, Handlers, DTOs
│   ├── PermissionManagement.Infrastructure/  # EF Core, Kafka, Elasticsearch
│   └── PermissionManagement.WebAPI/          # Controllers, Startup
├── tests/
│   ├── PermissionManagement.UnitTests/
│   └── PermissionManagement.IntegrationTests/
├── collections/                              # Postman/REST Client
├── docker-compose.yml                        # Infraestrutura
└── setup-environment.ps1                     # Script de setup
```

## 🎯 Tipos de Permissão (Seed Data)

| ID | Tipo | Descrição |
|----|------|-----------|
| 1 | Vacaciones | Férias |
| 2 | Licencia Médica | Atestado médico |
| 3 | Permiso Personal | Permissão pessoal |
| 4 | Día Libre | Dia de folga |
| 5 | Permiso de Estudio | Permissão para estudos |

## 📝 Integrações

### Elasticsearch
Cada operação indexa automaticamente no índice `permissions`:
```bash
curl http://localhost:9200/permissions/_search?pretty
```

### Kafka
Cada operação publica mensagem no tópico `permission-operations`:
```bash
docker exec -it permission-kafka kafka-console-consumer \
    --topic permission-operations \
    --from-beginning \
    --bootstrap-server localhost:9092
```

## 📄 Connection String

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost,1433;Database=PermissionManagementDb;User Id=sa;Password=YourStrong@Passw0rd;TrustServerCertificate=True"
  }
}
