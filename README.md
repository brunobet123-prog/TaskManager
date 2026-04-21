Tecnologias Utilizadas

  Backend
    ASP.NET Core (.NET 9 Web API)
    Entity Framework Core + Pomelo (MySQL)
    Swagger (OpenAPI)
  Frontend
    Vue.js 3 (Composition API)
    Vite
    Axios
  Banco de Dados
    MySQL
  Containerização (opcional)
    Docker
    Docker Compose


Pré-requisitos

Antes de rodar o projeto, instale:

Obrigatórios
  .NET SDK 9
  Node.js versão 18+
  MySQL versão 8+

Opcional
Docker (para rodar tudo sem instalar dependências manualmente)
Estrutura do Projeto
  src/
    TaskManager.API/             # Controllers, DI, middleware, Swagger
    TaskManager.Application/     # Services, DTOs, regras de aplicação
    TaskManager.Domain/          # Entidades e regras de negócio
    TaskManager.Infrastructure/  # DbContext, Repositórios, Migrations

tests/
  TaskManager.UnitTests/       # Testes unitários (xUnit)

frontend/                      # Aplicação Vue 3

Como Rodar o Projeto (Modo Manual)

Configurar Banco de Dados

Crie o banco:

  CREATE DATABASE taskmanager;

Configure a connection string:

  $env:ConnectionStrings__Default="server=localhost;port=3306;database=taskmanager;user=root;password=SUASENHA"
  
Rodar Migrations
  dotnet tool restore
  dotnet tool run dotnet-ef database update `
    --project src/TaskManager.Infrastructure `
    --startup-project src/TaskManager.Infrastructure `
    --context AppDbContext
 Rodar Backend
  dotnet run --project src/TaskManager.API

URLs:

API: http://localhost:5180
Swagger: http://localhost:5180/swagger

Rodar Frontend
$env:VITE_API_BASE_URL="http://localhost:5180"
npm install --prefix frontend
npm run dev --prefix frontend

Frontend:

http://localhost:5173
🐳 Como Rodar com Docker (Recomendado)
Subir tudo (API + Frontend + MySQL)
docker compose up --build -d
Acessos
Frontend: http://localhost:5173
API: http://localhost:5180
Swagger: http://localhost:5180/swagger
MySQL (host): localhost:3307
Parar
docker compose down

Endpoints Principais

Base URL: http://localhost:5180

Listar tarefas (com filtros e paginação)
GET /api/tasks?status=Pending&text=bug&page=1&pageSize=10

Buscar por ID
GET /api/tasks/{id}

Criar tarefa
POST /api/tasks

Atualizar tarefa
PUT /api/tasks/{id}

Excluir tarefa
DELETE /api/tasks/{id}