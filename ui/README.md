# Permission Management UI

Frontend Angular 20 para gerenciamento de permissões de funcionários.

## 🚀 Tecnologias

- Angular 20
- TypeScript
- Angular Material
- Reactive Forms
- Signals
- Standalone Components
- Lazy Loading

## 📁 Estrutura

```
src/app/
├── core/
│   ├── models/
│   ├── services/
│   └── interceptors/
├── features/
│   ├── permissions/
│   └── permission-types/
└── shared/
```

## ⚙️ Instalação

```bash
npm install
```

## 🚀 Desenvolvimento

```bash
npm start
```

Aplicação em: `http://localhost:4200`
Backend em: `http://localhost:5174`

## 📦 Build

```bash
npm run build
```

## 📋 Endpoints

### Permissões
- GET /api/permissions
- GET /api/permissions/{id}
- POST /api/permissions/request
- PUT /api/permissions/modify

### Tipos
- GET /api/permission-types
- GET /api/permission-types/{id}
- POST /api/permission-types
- PUT /api/permission-types/{id}
- DELETE /api/permission-types/{id}

## 🎯 Funcionalidades

- Listar permissões
- Criar/Editar permissões
- Gerenciar tipos de permissão
- Validação de formulários
- Tratamento de erros
- Loading states
