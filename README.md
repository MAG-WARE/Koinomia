# Koinonia API

API REST do app de comunhão cristã Koinonia — pedidos de oração e anotações bíblicas compartilhadas.

---

## Sobre o projeto

O Koinonia API é o backend do aplicativo mobile Koinonia, desenvolvido com Clean Architecture em .NET 8. O app permite que grupos cristãos compartilhem pedidos de oração, estudem a Bíblia juntos e interajam com anotações bíblicas em comunidade.

A Fase 0 do backend cobre os módulos fundamentais: **Auth**, **Grupos**, **Convites**, **Tokens de Acesso**, **Notificações** e **Bíblia com Anotações**. A API é totalmente documentada via Swagger e utiliza JWT com refresh token rotativo para autenticação.

---

## Tech Stack

| Tecnologia | Uso |
|---|---|
| .NET 8 | Runtime e SDK |
| ASP.NET Core Web API | Framework HTTP |
| PostgreSQL 16 | Banco de dados |
| Entity Framework Core | ORM (Code First + Migrations) |
| FluentValidation | Validação de requests |
| BCrypt | Hash de senhas |
| JWT + Refresh Token | Autenticação com rotação |
| Docker + docker-compose | Containerização |
| Swagger / OpenAPI | Documentação dos endpoints |

---

## Pré-requisitos

- [Docker](https://docs.docker.com/get-docker/) e docker-compose
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (para migrations e desenvolvimento local)
- Git

---

## Rodando o projeto

### Passo a passo completo

**1. Clonar o repositório:**
```bash
git clone <url-do-repo>
cd Koinomia
```

**2. Subir os containers:**
```bash
docker-compose up --build
```
Na primeira vez demora alguns minutos (baixa as imagens do .NET e do PostgreSQL).

**3. Aplicar as migrations** (em outro terminal, com os containers rodando):
```bash
export PATH="$PATH:$HOME/.dotnet/tools"
dotnet ef database update --project src/Koinonia.Infrastructure --startup-project src/Koinonia.API
```

**4. Verificar:**
- Swagger: `http://localhost:5000/swagger`
- Containers: `docker ps` deve mostrar 2 containers rodando (`api` e `db`)

---

### Comandos úteis

| Comando | O que faz |
|---|---|
| `docker-compose up --build` | Sobe e rebuilda os containers |
| `docker-compose up -d` | Sobe em background |
| `docker-compose down` | Para os containers |
| `docker-compose down -v` | Para e apaga os dados do banco |
| `docker-compose logs -f api` | Acompanha os logs da API |

---

## ⚠️ Observações importantes sobre o PostgreSQL

### Autenticação md5

O PostgreSQL 16 usa `scram-sha-256` por padrão para armazenar senhas. Isso causa falha de autenticação com versões mais antigas do Npgsql. O projeto está configurado para forçar `md5` via `docker-compose.yml`:

```yaml
environment:
  - POSTGRES_HOST_AUTH_METHOD=md5
command: postgres -c password_encryption=md5
```

Se você trocar a versão do PostgreSQL ou recriar o volume sem essas configurações, a autenticação vai falhar.

### Senha no appsettings

O `appsettings.Development.json` deve ter `Password=postgres` na connection string, correspondendo ao `POSTGRES_PASSWORD=postgres` do `docker-compose.yml`. Qualquer divergência entre os dois causa erro de autenticação.

### Recriar o banco do zero

```bash
docker-compose down -v   # apaga o volume com todos os dados
docker-compose up --build
# depois aplicar as migrations novamente
dotnet ef database update --project src/Koinonia.Infrastructure --startup-project src/Koinonia.API
```

---

## Estrutura do projeto

```
src/
├── Koinonia.Domain/          # Entidades, interfaces, enums, exceções
│   ├── Entities/             # Pessoa, Grupo, Convite, Anotacao, etc.
│   ├── Interfaces/           # IRepositorioBase, IUnitOfWork, repositórios
│   ├── Enums/                # StatusConvite, TipoReacao, etc.
│   └── Exceptions/           # NotFoundException, ForbiddenException, etc.
├── Koinonia.Application/     # Casos de uso, DTOs, validators
│   ├── DTOs/                 # Request/Response por feature
│   ├── Interfaces/           # Interfaces de serviço
│   └── Validators/           # FluentValidation
├── Koinonia.Infrastructure/  # Implementações concretas
│   ├── Data/                 # DbContext, Configurations, Migrations
│   ├── Repositories/         # Repositórios EF Core + UnitOfWork
│   └── Services/             # Implementações dos serviços
├── Koinonia.API/             # Controllers, Program.cs, Dockerfile
│   └── Controllers/          # Endpoints REST
└── tests/
    └── Koinonia.Tests/       # Testes unitários
```

---

## Arquitetura

O projeto segue **Clean Architecture**, garantindo que as regras de negócio sejam independentes de frameworks e infraestrutura.

| Camada | Responsabilidade |
|---|---|
| **Domain** | Regras de negócio puras, sem dependências externas |
| **Application** | Orquestra os casos de uso, define interfaces de serviço |
| **Infrastructure** | Implementa persistência (EF Core), serviços externos |
| **API** | Entrada HTTP, controllers, middleware, injeção de dependência |

**Fluxo de uma request:**
```
Controller → Service (Application) → Repository (Infrastructure) → Banco
```

---

## Endpoints

A documentação completa e interativa está disponível no Swagger: `http://localhost:5000/swagger`

### Auth
| Método | Rota | Descrição |
|---|---|---|
| `POST` | `/api/auth/registro` | Cadastro de novo usuário |
| `POST` | `/api/auth/login` | Login (retorna JWT + refresh token) |
| `POST` | `/api/auth/refresh` | Renovar access token |
| `POST` | `/api/auth/logout` | Logout (revoga refresh tokens) |

### Perfil
| Método | Rota | Descrição |
|---|---|---|
| `GET` | `/api/perfil` | Dados do usuário autenticado |
| `PUT` | `/api/perfil` | Atualizar perfil |

### Grupos
| Método | Rota | Descrição |
|---|---|---|
| `GET` | `/api/grupos` | Listar meus grupos |
| `POST` | `/api/grupos` | Criar grupo |
| `GET` | `/api/grupos/{id}` | Detalhe do grupo |
| `PUT` | `/api/grupos/{id}` | Editar grupo |
| `DELETE` | `/api/grupos/{id}` | Deletar grupo |
| `GET` | `/api/grupos/{id}/membros` | Membros do grupo |
| `POST` | `/api/grupos/entrar` | Entrar por código de acesso |

### Convites
| Método | Rota | Descrição |
|---|---|---|
| `GET` | `/api/grupos/{id}/convites` | Listar convites do grupo |
| `POST` | `/api/grupos/{id}/convites` | Convidar por e-mail |
| `GET` | `/api/convites` | Meus convites recebidos |
| `PUT` | `/api/convites/{id}` | Responder convite (aceitar/recusar) |
| `DELETE` | `/api/convites/{id}` | Cancelar convite |

### Tokens de Acesso
| Método | Rota | Descrição |
|---|---|---|
| `GET` | `/api/grupos/{id}/tokens` | Listar tokens do grupo |
| `POST` | `/api/grupos/{id}/tokens` | Gerar token de acesso |
| `DELETE` | `/api/grupos/{id}/tokens/{tokenId}` | Revogar token |

### Notificações
| Método | Rota | Descrição |
|---|---|---|
| `GET` | `/api/notificacoes` | Listar notificações |
| `PUT` | `/api/notificacoes/{id}/lida` | Marcar como lida |
| `PUT` | `/api/notificacoes/lidas` | Marcar todas como lidas |
| `DELETE` | `/api/notificacoes/{id}` | Deletar notificação |

### Anotações Bíblicas
| Método | Rota | Descrição |
|---|---|---|
| `GET` | `/api/anotacoes` | Listar anotações públicas |
| `POST` | `/api/anotacoes` | Criar anotação |
| `GET` | `/api/anotacoes/minhas` | Minhas anotações |
| `GET` | `/api/anotacoes/versiculo` | Anotações de um versículo |
| `PUT` | `/api/anotacoes/{id}` | Editar anotação |
| `DELETE` | `/api/anotacoes/{id}` | Deletar anotação |
| `POST` | `/api/anotacoes/{id}/reacoes` | Toggle de reação |
| `GET` | `/api/grupos/{id}/anotacoes` | Anotações do grupo |

---

## Autenticação

O projeto usa **JWT** com **refresh token rotativo**.

- O login retorna um `accessToken` (curta duração) e um `refreshToken` (validade de 90 dias)
- Todas as rotas — exceto `/api/auth/registro` e `/api/auth/login` — exigem o header:
  ```
  Authorization: Bearer {accessToken}
  ```
- Quando o access token expira, chame `POST /api/auth/refresh` com o refresh token para obter um novo par de tokens
- **Rotação:** a cada uso do refresh token, um novo é gerado e o anterior é invalidado imediatamente

---

## Variáveis de ambiente

| Variável | Valor padrão | Descrição |
|---|---|---|
| `ConnectionStrings__DefaultConnection` | (ver docker-compose) | Connection string do PostgreSQL |
| `ASPNETCORE_ENVIRONMENT` | `Development` | Ambiente da aplicação |
| `POSTGRES_DB` | `koinonia` | Nome do banco |
| `POSTGRES_USER` | `postgres` | Usuário do banco |
| `POSTGRES_PASSWORD` | `postgres` | Senha do banco |
| `POSTGRES_HOST_AUTH_METHOD` | `md5` | Método de autenticação do PostgreSQL |

> **Importante:** não commite senhas reais. Para produção, use variáveis de ambiente externas ou um secret manager (ex: AWS Secrets Manager, Azure Key Vault).

---

## Desenvolvimento local (sem Docker)

Para rodar a API diretamente na máquina (requer PostgreSQL instalado e configurado):

```bash
cd src/Koinonia.API
dotnet run
```

Certifique-se de que a connection string em `appsettings.Development.json` aponta para o banco local com as credenciais corretas.

---

## Colaboradores

| Nome | Contribuição |
|---|---|
| Marcos | Backend — Fase 0 + Pedidos de Oração |
| Gustavo | Frontend + Backend — Bíblia com Anotações |

---

## Licença

Privado.
