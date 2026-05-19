# Biblioteca Pessoal

CRUD completo para gerenciamento de livros pessoais, implementado como projeto de teste técnico para vaga Pleno/Sênior .NET + React.

---

## Pré-requisitos

| Ferramenta | Versão mínima |
|---|---|
| .NET SDK | 8.0 |
| Node.js | 20 LTS |
| npm | 10+ |
| dotnet-ef (ferramenta global) | 8.x |

Instalar o EF Core CLI (se necessário):
```bash
dotnet tool install --global dotnet-ef --version 8.*
```

---

## Executar o Backend

```bash
cd back
dotnet run --project BibliotecaPessoal.API
```

- A API sobe em **http://localhost:5000**
- Na primeira execução, a migration é aplicada e o banco `biblioteca.db` é criado automaticamente com 5 livros de seed
- Swagger disponível em **http://localhost:5000/swagger**

### Rodar os testes

```bash
cd back
dotnet test BibliotecaPessoal.Tests
```

---

## Executar o Frontend

```bash
cd front
npm install
npm run dev
```

- Interface disponível em **http://localhost:5173**
- Certifique-se de que o backend está rodando antes de abrir o frontend

---

## Endpoints da API

| Método | Rota | Descrição |
|---|---|---|
| GET | `/api/books` | Lista paginada com filtros opcionais (`pageNumber`, `pageSize`, `genre`, `status`) |
| GET | `/api/books/{id}` | Busca livro por ID |
| POST | `/api/books` | Cria novo livro |
| PUT | `/api/books/{id}` | Atualiza livro completo |
| PATCH | `/api/books/{id}/status` | Atualiza apenas o status de leitura |
| DELETE | `/api/books/{id}` | Exclusão lógica (soft delete) |

---

## Estrutura do Projeto

```
SpassuTeste/
├── back/
│   ├── BibliotecaPessoal.sln
│   ├── BibliotecaPessoal.Core/          # Entidades, DTOs, Interfaces, Service, Validator
│   ├── BibliotecaPessoal.Infrastructure/ # EF Core, SQLite, Repository, Migrations
│   ├── BibliotecaPessoal.API/           # Minimal API Endpoints, Middleware, Program.cs
│   └── BibliotecaPessoal.Tests/         # Testes unitários (xUnit + Moq + FluentAssertions)
└── front/
    └── src/
        ├── types/book.ts                # Interfaces TypeScript (espelham os DTOs)
        ├── services/api.ts              # Axios com baseURL via .env
        ├── hooks/useBooks.ts            # Custom Hook com useReducer
        └── components/                  # BookTable, BookForm, DeleteModal, Toast, Spinner, StatusBadge
```

---

## Decisões Arquiteturais

### Clean Architecture simplificada (3 camadas)

O projeto separa responsabilidades em três projetos distintos:

- **Core** contém exclusivamente lógica de domínio e regras de negócio. Não depende de nada externo — nem de EF Core, nem de ASP.NET. Isso garante que a lógica possa ser testada em isolamento puro, sem precisar subir banco ou servidor.
- **Infrastructure** conhece o Core (via referência) e implementa os contratos definidos pelas interfaces. EF Core, SQLite e o padrão Repository vivem aqui.
- **API** é o adaptador de entrada: recebe HTTP, delega ao Service e devolve HTTP. Nenhuma regra de negócio existe aqui.

### Minimal API (em vez de Controllers)

Minimal API é o modelo idiomático do .NET moderno. Elimina o boilerplate de `ControllerBase`, `[ApiController]` e `[HttpGet]`, mantendo o mesmo poder de roteamento e injeção de dependência. Os endpoints são organizados em `BookEndpoints.cs` como método de extensão de `WebApplication`, o que mantém o `Program.cs` limpo e focado na composição do pipeline.

### Soft Delete

Registros deletados recebem `IsDeleted = true` e `UpdatedAt` atualizado — nenhum dado é destruído fisicamente. O filtro global `HasQueryFilter(b => !b.IsDeleted)` no `AppDbContext` garante que nenhuma query "esqueça" de excluir os deletados: o filtro é aplicado automaticamente pelo EF em todas as consultas que não chamarem `IgnoreQueryFilters()`.

### DTOs separados das entidades

`BookRequest` e `BookResponse` são classes distintas da entidade `Book`. Isso evita expor campos internos (como `IsDeleted`, `CreatedAt`) na entrada, impede que o cliente controle campos que devem ser gerenciados pelo servidor, e permite que a entidade evolua sem quebrar o contrato da API.

### FluentValidation na camada Core

O validator `BookRequestValidator` vive no Core — não no middleware nem no controller — porque validação é regra de negócio. O Service chama `ValidateAndThrowAsync` antes de qualquer persistência. O middleware global de exceções intercepta o `ValidationException` resultante e o converte em resposta `422 Unprocessable Entity` com corpo ProblemDetails (RFC 7807).

### Custom Hook com useReducer (Frontend)

`useBooks` centraliza todo o estado da listagem (dados, loading, error, filtros) num único `useReducer`. Isso evita múltiplos `useState` desconexos e deixa as transições de estado explícitas e previsíveis. Os componentes visuais recebem dados e callbacks via props — sem lógica de negócio, sem chamadas de API diretamente neles.

### SQLite — zero configuração externa

SQLite persiste num arquivo local (`biblioteca.db`) criado automaticamente na pasta do projeto na primeira execução. Não requer instalação de servidor, variáveis de ambiente de conexão ou Docker. Ideal para avaliação local de projetos.
