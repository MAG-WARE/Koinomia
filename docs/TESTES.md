# Koinonia API — Casos de Teste Manuais

> **Base URL:** `http://localhost:5000`
> **Content-Type:** `application/json` (em todas as requisições com body)
> **Authorization:** `Bearer <accessToken>` (em todas as rotas protegidas)

---

## Convenções de Resposta de Erro

O middleware global serializa todas as exceções no seguinte formato:

```json
{
  "erro": "<categoria do erro>",
  "detalhes": "<mensagem específica>"
}
```

| Exceção interna       | Status HTTP | Campo `erro`                   |
|-----------------------|-------------|--------------------------------|
| `ValidationException` | 400         | `"Erro de validação"`          |
| `BadRequestException` | 400         | `"Requisição inválida"`        |
| `InvalidOperationException` | 400   | `"Operação inválida"`          |
| `NotFoundException`   | 404         | `"Recurso não encontrado"`     |
| `ConflictException`   | 409         | `"Conflito"`                   |
| `UnauthorizedException` | 401       | `"Não autorizado"`             |
| `ForbiddenException`  | 403         | `"Acesso negado"`              |
| Qualquer outra        | 500         | `"Erro interno do servidor"`   |

---

## Índice

1. [Autenticação](#1-autenticação)
2. [Grupos](#2-grupos)
3. [Convites](#3-convites)
4. [Tokens de Acesso](#4-tokens-de-acesso)
5. [Notificações](#5-notificações)
6. [Fluxo Completo End-to-End](#6-fluxo-completo-end-to-end)

---

## 1. Autenticação

### AUTH-01 — Registro com dados válidos ✅ Happy Path

**Pré-condição:** Nenhum usuário com o e-mail `joao@example.com` cadastrado.

**Requisição:**
```
POST /api/auth/registro
Content-Type: application/json
```
```json
{
  "nome": "João Silva",
  "email": "joao@example.com",
  "senha": "Senha123"
}
```

**Resultado esperado — 200 OK:**
```json
{
  "pessoaID": 1,
  "nome": "João Silva",
  "email": "joao@example.com",
  "accessToken": "<jwt>",
  "refreshToken": "<uuid>"
}
```

---

### AUTH-02 — Registro com e-mail duplicado ❌ Caso de Erro

**Pré-condição:** Já existe uma conta com o e-mail `joao@example.com`.

**Requisição:**
```
POST /api/auth/registro
Content-Type: application/json
```
```json
{
  "nome": "João Outro",
  "email": "joao@example.com",
  "senha": "Senha123"
}
```

**Resultado esperado — 409 Conflict:**
```json
{
  "erro": "Conflito",
  "detalhes": "Já existe uma conta com o e-mail 'joao@example.com'."
}
```

---

### AUTH-03 — Registro com senha sem letra maiúscula ❌ Caso de Erro

**Pré-condição:** Nenhuma.

**Requisição:**
```
POST /api/auth/registro
Content-Type: application/json
```
```json
{
  "nome": "João Silva",
  "email": "joao2@example.com",
  "senha": "senha123"
}
```

**Resultado esperado — 400 Bad Request:**
```json
{
  "erro": "Erro de validação",
  "detalhes": "Senha deve conter pelo menos uma letra maiúscula."
}
```

---

### AUTH-04 — Registro com senha sem número ❌ Caso de Erro

**Pré-condição:** Nenhuma.

**Requisição:**
```
POST /api/auth/registro
Content-Type: application/json
```
```json
{
  "nome": "João Silva",
  "email": "joao3@example.com",
  "senha": "SenhaSemNumero"
}
```

**Resultado esperado — 400 Bad Request:**
```json
{
  "erro": "Erro de validação",
  "detalhes": "Senha deve conter pelo menos um número."
}
```

---

### AUTH-05 — Registro com senha menor que 8 caracteres ❌ Caso de Erro

**Pré-condição:** Nenhuma.

**Requisição:**
```
POST /api/auth/registro
Content-Type: application/json
```
```json
{
  "nome": "João Silva",
  "email": "joao4@example.com",
  "senha": "Ab1"
}
```

**Resultado esperado — 400 Bad Request:**
```json
{
  "erro": "Erro de validação",
  "detalhes": "Senha deve ter no mínimo 8 caracteres."
}
```

---

### AUTH-06 — Registro com nome muito curto ❌ Caso de Erro

**Pré-condição:** Nenhuma.

**Requisição:**
```
POST /api/auth/registro
Content-Type: application/json
```
```json
{
  "nome": "Jo",
  "email": "joao5@example.com",
  "senha": "Senha123"
}
```

**Resultado esperado — 400 Bad Request:**
```json
{
  "erro": "Erro de validação",
  "detalhes": "Nome deve ter no mínimo 3 caracteres."
}
```

---

### AUTH-07 — Registro com e-mail em formato inválido ❌ Caso de Erro

**Pré-condição:** Nenhuma.

**Requisição:**
```
POST /api/auth/registro
Content-Type: application/json
```
```json
{
  "nome": "João Silva",
  "email": "nao-e-um-email",
  "senha": "Senha123"
}
```

**Resultado esperado — 400 Bad Request:**
```json
{
  "erro": "Erro de validação",
  "detalhes": "Email inválido."
}
```

---

### AUTH-08 — Login com credenciais válidas ✅ Happy Path

**Pré-condição:** Usuário `joao@example.com` com senha `Senha123` cadastrado.

**Requisição:**
```
POST /api/auth/login
Content-Type: application/json
```
```json
{
  "email": "joao@example.com",
  "senha": "Senha123"
}
```

**Resultado esperado — 200 OK:**
```json
{
  "pessoaID": 1,
  "nome": "João Silva",
  "email": "joao@example.com",
  "accessToken": "<jwt>",
  "refreshToken": "<uuid>"
}
```

> **Nota:** Todos os refresh tokens anteriores do usuário são revogados antes de emitir o novo par de tokens.

---

### AUTH-09 — Login com senha incorreta ❌ Caso de Erro

**Pré-condição:** Usuário `joao@example.com` cadastrado.

**Requisição:**
```
POST /api/auth/login
Content-Type: application/json
```
```json
{
  "email": "joao@example.com",
  "senha": "SenhaErrada1"
}
```

**Resultado esperado — 401 Unauthorized:**
```json
{
  "erro": "Não autorizado",
  "detalhes": "Credenciais inválidas."
}
```

---

### AUTH-10 — Login com e-mail não cadastrado ❌ Caso de Erro

**Pré-condição:** Nenhum usuário com o e-mail informado.

**Requisição:**
```
POST /api/auth/login
Content-Type: application/json
```
```json
{
  "email": "naoexiste@example.com",
  "senha": "Senha123"
}
```

**Resultado esperado — 401 Unauthorized:**
```json
{
  "erro": "Não autorizado",
  "detalhes": "Credenciais inválidas."
}
```

---

### AUTH-11 — Refresh token válido ✅ Happy Path

**Pré-condição:** `refreshToken` obtido em login/registro anterior, não expirado e não revogado.

**Requisição:**
```
POST /api/auth/refresh
Content-Type: application/json
```
```json
{
  "refreshToken": "d3f1c2a4-b5e6-7890-abcd-ef1234567890"
}
```

**Resultado esperado — 200 OK:**
```json
{
  "pessoaID": 1,
  "nome": "João Silva",
  "email": "joao@example.com",
  "accessToken": "<novo-jwt>",
  "refreshToken": "<novo-uuid>"
}
```

> **Nota:** O token usado é imediatamente revogado (rotação de tokens). Um novo par é emitido.

---

### AUTH-12 — Refresh com token já revogado ❌ Caso de Erro

**Pré-condição:** O `refreshToken` informado já foi usado ou invalidado por logout/novo login.

**Requisição:**
```
POST /api/auth/refresh
Content-Type: application/json
```
```json
{
  "refreshToken": "token-ja-revogado-0000-000000000000"
}
```

**Resultado esperado — 401 Unauthorized:**
```json
{
  "erro": "Não autorizado",
  "detalhes": "Token inválido ou expirado."
}
```

---

### AUTH-13 — Refresh com token expirado ❌ Caso de Erro

**Pré-condição:** O `refreshToken` informado existe no banco, mas `DataExpiracao < DateTime.UtcNow`.

**Requisição:**
```
POST /api/auth/refresh
Content-Type: application/json
```
```json
{
  "refreshToken": "token-expirado-0000-0000-000000000000"
}
```

**Resultado esperado — 401 Unauthorized:**
```json
{
  "erro": "Não autorizado",
  "detalhes": "Token inválido ou expirado."
}
```

---

### AUTH-14 — Logout com token válido ✅ Happy Path

**Pré-condição:** Usuário autenticado com `accessToken` válido.

**Requisição:**
```
POST /api/auth/logout
Authorization: Bearer <accessToken>
```

**Resultado esperado — 204 No Content** (body vazio).

> **Nota:** Todos os refresh tokens do usuário são marcados como revogados.

---

### AUTH-15 — Logout sem token de acesso ❌ Caso de Erro

**Pré-condição:** Nenhuma.

**Requisição:**
```
POST /api/auth/logout
```
*(sem header Authorization)*

**Resultado esperado — 401 Unauthorized** (resposta padrão do ASP.NET para rotas `[Authorize]` sem token).

---

### AUTH-16 — Obter perfil autenticado ✅ Happy Path

**Pré-condição:** Usuário autenticado. Rota deduzida pelo `AuthController` — o controller usa `ObterPessoaId()` internamente.

> **Observação:** Não há endpoint `GET /api/auth/perfil` exposto no `AuthController` — o perfil é atualizado via `PUT`, e lido via o mesmo. Caso a implementação adicione um `GET /api/auth/perfil`, o resultado esperado seria:

```json
{
  "pessoaID": 1,
  "nome": "João Silva",
  "email": "joao@example.com",
  "dataCriacao": "2025-01-15T10:30:00Z"
}
```

---

### AUTH-17 — Atualizar perfil com nome válido ✅ Happy Path

**Pré-condição:** Usuário com `pessoaID = 1` autenticado.

**Requisição:**
```
PUT /api/auth/perfil
Authorization: Bearer <accessToken>
Content-Type: application/json
```
```json
{
  "nome": "João Atualizado"
}
```

**Resultado esperado — 200 OK:**
```json
{
  "pessoaID": 1,
  "nome": "João Atualizado",
  "email": "joao@example.com",
  "dataCriacao": "2025-01-15T10:30:00Z"
}
```

---

### AUTH-18 — Atualizar perfil com nome muito curto ❌ Caso de Erro

**Pré-condição:** Usuário autenticado.

**Requisição:**
```
PUT /api/auth/perfil
Authorization: Bearer <accessToken>
Content-Type: application/json
```
```json
{
  "nome": "Jo"
}
```

**Resultado esperado — 400 Bad Request:**
```json
{
  "erro": "Erro de validação",
  "detalhes": "Nome deve ter no mínimo 3 caracteres."
}
```

---

## 2. Grupos

> Todas as rotas desta seção exigem `Authorization: Bearer <accessToken>`.

### GRP-01 — Criar grupo público com dados válidos ✅ Happy Path

**Pré-condição:** Usuário autenticado (pessoaID = 1).

**Requisição:**
```
POST /api/grupos
Authorization: Bearer <accessToken>
Content-Type: application/json
```
```json
{
  "nome": "Célula Norte",
  "descricao": "Grupo de célula da região norte da cidade",
  "publico": true
}
```

**Resultado esperado — 201 Created** com header `Location: /api/grupos/<grupoID>`:
```json
{
  "grupoID": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
  "nome": "Célula Norte",
  "descricao": "Grupo de célula da região norte da cidade",
  "publico": true,
  "criadorID": 1,
  "dataCriacao": "2025-01-15T10:30:00Z",
  "totalMembros": 1
}
```

> **Nota:** O criador é automaticamente adicionado como membro administrador do grupo.

---

### GRP-02 — Criar grupo privado sem descrição ✅ Happy Path

**Pré-condição:** Usuário autenticado (pessoaID = 1).

**Requisição:**
```
POST /api/grupos
Authorization: Bearer <accessToken>
Content-Type: application/json
```
```json
{
  "nome": "Liderança Interna",
  "publico": false
}
```

**Resultado esperado — 201 Created:**
```json
{
  "grupoID": "b2c3d4e5-f6a7-8901-bcde-f12345678901",
  "nome": "Liderança Interna",
  "descricao": null,
  "publico": false,
  "criadorID": 1,
  "dataCriacao": "2025-01-15T10:31:00Z",
  "totalMembros": 1
}
```

---

### GRP-03 — Criar grupo com nome muito curto ❌ Caso de Erro

**Pré-condição:** Usuário autenticado.

**Requisição:**
```
POST /api/grupos
Authorization: Bearer <accessToken>
Content-Type: application/json
```
```json
{
  "nome": "AB",
  "publico": true
}
```

**Resultado esperado — 400 Bad Request:**
```json
{
  "erro": "Erro de validação",
  "detalhes": "Nome deve ter no mínimo 3 caracteres."
}
```

---

### GRP-04 — Listar grupos do usuário autenticado ✅ Happy Path

**Pré-condição:** Usuário (pessoaID = 1) é membro de ao menos um grupo.

**Requisição:**
```
GET /api/grupos
Authorization: Bearer <accessToken>
```

**Resultado esperado — 200 OK:**
```json
[
  {
    "grupoID": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
    "nome": "Célula Norte",
    "descricao": "Grupo de célula da região norte da cidade",
    "publico": true,
    "criadorID": 1,
    "dataCriacao": "2025-01-15T10:30:00Z",
    "totalMembros": 3
  }
]
```

---

### GRP-05 — Obter detalhe de grupo público sem ser membro ✅ Happy Path

**Pré-condição:** Grupo `grupoID` existe e é `publico: true`. Usuário autenticado não é membro.

**Requisição:**
```
GET /api/grupos/a1b2c3d4-e5f6-7890-abcd-ef1234567890
Authorization: Bearer <accessToken>
```

**Resultado esperado — 200 OK:**
```json
{
  "grupoID": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
  "nome": "Célula Norte",
  "descricao": "Grupo de célula da região norte da cidade",
  "publico": true,
  "criadorID": 1,
  "criadorNome": "João Silva",
  "dataCriacao": "2025-01-15T10:30:00Z",
  "totalMembros": 3,
  "membros": [
    {
      "pessoaID": 1,
      "nome": "João Silva",
      "email": "joao@example.com",
      "administrador": true,
      "dataEntrada": "2025-01-15T10:30:00Z"
    }
  ]
}
```

---

### GRP-06 — Obter detalhe de grupo privado sem ser membro ❌ Caso de Erro

**Pré-condição:** Grupo `grupoID` existe e é `publico: false`. Usuário autenticado não é membro.

**Requisição:**
```
GET /api/grupos/b2c3d4e5-f6a7-8901-bcde-f12345678901
Authorization: Bearer <accessToken>
```

**Resultado esperado — 404 Not Found:**
```json
{
  "erro": "Recurso não encontrado",
  "detalhes": "Grupo 'b2c3d4e5-f6a7-8901-bcde-f12345678901' não encontrado."
}
```

> **Nota:** Para grupos privados, a API retorna 404 (e não 403) para não revelar a existência do grupo.

---

### GRP-07 — Atualizar grupo sendo administrador ✅ Happy Path

**Pré-condição:** Usuário (pessoaID = 1) é administrador do grupo `grupoID`.

**Requisição:**
```
PUT /api/grupos/a1b2c3d4-e5f6-7890-abcd-ef1234567890
Authorization: Bearer <accessToken>
Content-Type: application/json
```
```json
{
  "nome": "Célula Norte Atualizada",
  "descricao": "Descrição nova",
  "publico": false
}
```

**Resultado esperado — 200 OK:**
```json
{
  "grupoID": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
  "nome": "Célula Norte Atualizada",
  "descricao": "Descrição nova",
  "publico": false,
  "criadorID": 1,
  "dataCriacao": "2025-01-15T10:30:00Z",
  "totalMembros": 3
}
```

---

### GRP-08 — Atualizar grupo sem ser administrador ❌ Caso de Erro

**Pré-condição:** Usuário (pessoaID = 2) é membro comum (não admin) do grupo.

**Requisição:**
```
PUT /api/grupos/a1b2c3d4-e5f6-7890-abcd-ef1234567890
Authorization: Bearer <accessToken-do-usuario-2>
Content-Type: application/json
```
```json
{
  "nome": "Nome Não Autorizado",
  "publico": true
}
```

**Resultado esperado — 403 Forbidden:**
```json
{
  "erro": "Acesso negado",
  "detalhes": "Apenas administradores podem atualizar o grupo."
}
```

---

### GRP-09 — Deletar grupo sendo o criador ✅ Happy Path

**Pré-condição:** Usuário (pessoaID = 1) é o criador do grupo.

**Requisição:**
```
DELETE /api/grupos/a1b2c3d4-e5f6-7890-abcd-ef1234567890
Authorization: Bearer <accessToken>
```

**Resultado esperado — 204 No Content** (body vazio).

> **Nota:** Todos os `GrupoPessoa` vinculados ao grupo são removidos antes do grupo.

---

### GRP-10 — Deletar grupo sem ser o criador ❌ Caso de Erro

**Pré-condição:** Usuário (pessoaID = 2) é administrador do grupo, mas não é o criador (pessoaID = 1 é o criador).

**Requisição:**
```
DELETE /api/grupos/a1b2c3d4-e5f6-7890-abcd-ef1234567890
Authorization: Bearer <accessToken-do-usuario-2>
```

**Resultado esperado — 403 Forbidden:**
```json
{
  "erro": "Acesso negado",
  "detalhes": "Apenas o criador pode deletar o grupo."
}
```

---

### GRP-11 — Listar membros do grupo sendo membro ✅ Happy Path

**Pré-condição:** Usuário (pessoaID = 1) é membro do grupo.

**Requisição:**
```
GET /api/grupos/a1b2c3d4-e5f6-7890-abcd-ef1234567890/membros
Authorization: Bearer <accessToken>
```

**Resultado esperado — 200 OK:**
```json
[
  {
    "pessoaID": 1,
    "nome": "João Silva",
    "email": "joao@example.com",
    "administrador": true,
    "dataEntrada": "2025-01-15T10:30:00Z"
  },
  {
    "pessoaID": 2,
    "nome": "Maria Souza",
    "email": "maria@example.com",
    "administrador": false,
    "dataEntrada": "2025-01-16T09:00:00Z"
  }
]
```

---

### GRP-12 — Listar membros sem ser membro do grupo ❌ Caso de Erro

**Pré-condição:** Usuário (pessoaID = 3) não é membro do grupo.

**Requisição:**
```
GET /api/grupos/a1b2c3d4-e5f6-7890-abcd-ef1234567890/membros
Authorization: Bearer <accessToken-do-usuario-3>
```

**Resultado esperado — 404 Not Found:**
```json
{
  "erro": "Recurso não encontrado",
  "detalhes": "Grupo 'a1b2c3d4-e5f6-7890-abcd-ef1234567890' não encontrado."
}
```

---

### GRP-13 — Sair do grupo sendo membro comum ✅ Happy Path

**Pré-condição:** Usuário (pessoaID = 2) é membro comum do grupo. Não é o criador.

**Requisição:**
```
DELETE /api/grupos/a1b2c3d4-e5f6-7890-abcd-ef1234567890/membros/me
Authorization: Bearer <accessToken-do-usuario-2>
```

**Resultado esperado — 204 No Content** (body vazio).

> **Nota:** Os administradores restantes do grupo recebem notificação do tipo `MembroSaiu`.

---

### GRP-14 — Criador tentando sair do grupo ❌ Caso de Erro

**Pré-condição:** Usuário (pessoaID = 1) é o criador do grupo.

**Requisição:**
```
DELETE /api/grupos/a1b2c3d4-e5f6-7890-abcd-ef1234567890/membros/me
Authorization: Bearer <accessToken>
```

**Resultado esperado — 400 Bad Request:**
```json
{
  "erro": "Operação inválida",
  "detalhes": "O criador não pode sair do grupo. Transfira a propriedade ou delete o grupo."
}
```

---

### GRP-15 — Remover membro sendo administrador ✅ Happy Path

**Pré-condição:** Usuário (pessoaID = 1) é administrador do grupo. Usuário (pessoaID = 2) é membro comum e não é o criador.

**Requisição:**
```
DELETE /api/grupos/a1b2c3d4-e5f6-7890-abcd-ef1234567890/membros/2
Authorization: Bearer <accessToken>
```

**Resultado esperado — 204 No Content** (body vazio).

> **Nota:** O membro removido (pessoaID = 2) recebe notificação do tipo `MembroRemovido`.

---

### GRP-16 — Remover membro sem ser administrador ❌ Caso de Erro

**Pré-condição:** Usuário (pessoaID = 2) é membro comum (não admin).

**Requisição:**
```
DELETE /api/grupos/a1b2c3d4-e5f6-7890-abcd-ef1234567890/membros/3
Authorization: Bearer <accessToken-do-usuario-2>
```

**Resultado esperado — 403 Forbidden:**
```json
{
  "erro": "Acesso negado",
  "detalhes": "Apenas administradores podem remover membros."
}
```

---

### GRP-17 — Administrador tentando remover o criador do grupo ❌ Caso de Erro

**Pré-condição:** Usuário (pessoaID = 2) é administrador. Usuário (pessoaID = 1) é o criador do grupo.

**Requisição:**
```
DELETE /api/grupos/a1b2c3d4-e5f6-7890-abcd-ef1234567890/membros/1
Authorization: Bearer <accessToken-do-usuario-2>
```

**Resultado esperado — 403 Forbidden:**
```json
{
  "erro": "Acesso negado",
  "detalhes": "Não é possível remover o criador do grupo."
}
```

---

### GRP-18 — Administrador tentando se remover via endpoint de remoção ❌ Caso de Erro

**Pré-condição:** Usuário (pessoaID = 2) é administrador. Tenta remover a si mesmo via `DELETE /membros/2`.

**Requisição:**
```
DELETE /api/grupos/a1b2c3d4-e5f6-7890-abcd-ef1234567890/membros/2
Authorization: Bearer <accessToken-do-usuario-2>
```

**Resultado esperado — 400 Bad Request:**
```json
{
  "erro": "Operação inválida",
  "detalhes": "Use 'sair do grupo' para remover a si mesmo."
}
```

---

## 3. Convites

> Todas as rotas desta seção exigem `Authorization: Bearer <accessToken>`.

### CNV-01 — Convidar usuário existente sendo administrador ✅ Happy Path

**Pré-condição:** Usuário (pessoaID = 1) é administrador do grupo. `maria@example.com` tem conta cadastrada mas não é membro do grupo e não tem convite pendente.

**Requisição:**
```
POST /api/grupos/a1b2c3d4-e5f6-7890-abcd-ef1234567890/convites
Authorization: Bearer <accessToken>
Content-Type: application/json
```
```json
{
  "email": "maria@example.com"
}
```

**Resultado esperado — 201 Created:**
```json
{
  "conviteID": 1,
  "grupoID": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
  "grupoNome": "Célula Norte",
  "convidadoPorNome": "João Silva",
  "convidadoEmail": "maria@example.com",
  "status": "Pendente",
  "dataCriacao": "2025-01-16T08:00:00Z",
  "dataResposta": null
}
```

> **Nota:** Como `maria@example.com` já possui conta, ela recebe uma notificação do tipo `ConviteRecebido`.

---

### CNV-02 — Convidar e-mail que ainda não tem conta ✅ Happy Path

**Pré-condição:** Usuário (pessoaID = 1) é administrador do grupo. `novo@example.com` não possui conta cadastrada.

**Requisição:**
```
POST /api/grupos/a1b2c3d4-e5f6-7890-abcd-ef1234567890/convites
Authorization: Bearer <accessToken>
Content-Type: application/json
```
```json
{
  "email": "novo@example.com"
}
```

**Resultado esperado — 201 Created:**
```json
{
  "conviteID": 2,
  "grupoID": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
  "grupoNome": "Célula Norte",
  "convidadoPorNome": "João Silva",
  "convidadoEmail": "novo@example.com",
  "status": "Pendente",
  "dataCriacao": "2025-01-16T08:01:00Z",
  "dataResposta": null
}
```

> **Nota:** Não há notificação enviada pois o e-mail ainda não tem conta na plataforma.

---

### CNV-03 — Convidar sem ser administrador do grupo ❌ Caso de Erro

**Pré-condição:** Usuário (pessoaID = 2) é membro comum do grupo.

**Requisição:**
```
POST /api/grupos/a1b2c3d4-e5f6-7890-abcd-ef1234567890/convites
Authorization: Bearer <accessToken-do-usuario-2>
Content-Type: application/json
```
```json
{
  "email": "terceiro@example.com"
}
```

**Resultado esperado — 403 Forbidden:**
```json
{
  "erro": "Acesso negado",
  "detalhes": "Apenas administradores podem convidar membros."
}
```

---

### CNV-04 — Administrador convidando a si mesmo ❌ Caso de Erro

**Pré-condição:** Usuário (pessoaID = 1, e-mail `joao@example.com`) é administrador do grupo.

**Requisição:**
```
POST /api/grupos/a1b2c3d4-e5f6-7890-abcd-ef1234567890/convites
Authorization: Bearer <accessToken>
Content-Type: application/json
```
```json
{
  "email": "joao@example.com"
}
```

**Resultado esperado — 400 Bad Request:**
```json
{
  "erro": "Requisição inválida",
  "detalhes": "Você não pode convidar a si mesmo."
}
```

---

### CNV-05 — Convidar membro já existente no grupo ❌ Caso de Erro

**Pré-condição:** `maria@example.com` (pessoaID = 2) já é membro do grupo.

**Requisição:**
```
POST /api/grupos/a1b2c3d4-e5f6-7890-abcd-ef1234567890/convites
Authorization: Bearer <accessToken>
Content-Type: application/json
```
```json
{
  "email": "maria@example.com"
}
```

**Resultado esperado — 409 Conflict:**
```json
{
  "erro": "Conflito",
  "detalhes": "Esta pessoa já é membro do grupo."
}
```

---

### CNV-06 — Convidar e-mail com convite pendente já existente ❌ Caso de Erro

**Pré-condição:** Já existe um convite com `status: Pendente` para `pedro@example.com` neste grupo.

**Requisição:**
```
POST /api/grupos/a1b2c3d4-e5f6-7890-abcd-ef1234567890/convites
Authorization: Bearer <accessToken>
Content-Type: application/json
```
```json
{
  "email": "pedro@example.com"
}
```

**Resultado esperado — 409 Conflict:**
```json
{
  "erro": "Conflito",
  "detalhes": "Já existe um convite pendente para este email."
}
```

---

### CNV-07 — Listar convites pendentes do usuário logado ✅ Happy Path

**Pré-condição:** Usuário (pessoaID = 2, email `maria@example.com`) possui ao menos um convite pendente.

**Requisição:**
```
GET /api/convites
Authorization: Bearer <accessToken-do-usuario-2>
```

**Resultado esperado — 200 OK:**
```json
[
  {
    "conviteID": 1,
    "grupoID": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
    "grupoNome": "Célula Norte",
    "convidadoPorNome": "João Silva",
    "convidadoEmail": "maria@example.com",
    "status": "Pendente",
    "dataCriacao": "2025-01-16T08:00:00Z",
    "dataResposta": null
  }
]
```

---

### CNV-08 — Aceitar convite pendente ✅ Happy Path

**Pré-condição:** Convite `conviteID = 1` está `Pendente` e pertence ao e-mail do usuário autenticado (pessoaID = 2).

**Requisição:**
```
PUT /api/convites/1
Authorization: Bearer <accessToken-do-usuario-2>
Content-Type: application/json
```
```json
{
  "aceitar": true
}
```

**Resultado esperado — 200 OK:**
```json
{
  "conviteID": 1,
  "grupoID": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
  "grupoNome": "Célula Norte",
  "convidadoPorNome": "João Silva",
  "convidadoEmail": "maria@example.com",
  "status": "Aceito",
  "dataCriacao": "2025-01-16T08:00:00Z",
  "dataResposta": "2025-01-16T09:00:00Z"
}
```

> **Nota:** O usuário é adicionado ao grupo como membro comum (`administrador: false`). Todos os membros do grupo recebem notificação do tipo `MembroEntrou`.

---

### CNV-09 — Recusar convite pendente ✅ Happy Path

**Pré-condição:** Convite `conviteID = 3` está `Pendente` e pertence ao e-mail do usuário autenticado (pessoaID = 3).

**Requisição:**
```
PUT /api/convites/3
Authorization: Bearer <accessToken-do-usuario-3>
Content-Type: application/json
```
```json
{
  "aceitar": false
}
```

**Resultado esperado — 200 OK:**
```json
{
  "conviteID": 3,
  "grupoID": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
  "grupoNome": "Célula Norte",
  "convidadoPorNome": "João Silva",
  "convidadoEmail": "pedro@example.com",
  "status": "Recusado",
  "dataCriacao": "2025-01-16T08:05:00Z",
  "dataResposta": "2025-01-16T09:10:00Z"
}
```

> **Nota:** Quem enviou o convite (João Silva) recebe notificação do tipo `ConviteRecusado`.

---

### CNV-10 — Responder convite que pertence a outro usuário ❌ Caso de Erro

**Pré-condição:** Convite `conviteID = 1` foi enviado para `maria@example.com`. O usuário autenticado é `pedro@example.com` (pessoaID = 3).

**Requisição:**
```
PUT /api/convites/1
Authorization: Bearer <accessToken-do-usuario-3>
Content-Type: application/json
```
```json
{
  "aceitar": true
}
```

**Resultado esperado — 403 Forbidden:**
```json
{
  "erro": "Acesso negado",
  "detalhes": "Este convite não pertence a você."
}
```

---

### CNV-11 — Responder convite já respondido ❌ Caso de Erro

**Pré-condição:** Convite `conviteID = 1` já possui `status: Aceito`.

**Requisição:**
```
PUT /api/convites/1
Authorization: Bearer <accessToken-do-usuario-2>
Content-Type: application/json
```
```json
{
  "aceitar": true
}
```

**Resultado esperado — 400 Bad Request:**
```json
{
  "erro": "Requisição inválida",
  "detalhes": "Este convite já foi respondido."
}
```

---

### CNV-12 — Cancelar convite pendente sendo administrador ✅ Happy Path

**Pré-condição:** Usuário (pessoaID = 1) é administrador do grupo. Convite `conviteID = 2` está `Pendente` e pertence ao grupo.

**Requisição:**
```
DELETE /api/convites/2
Authorization: Bearer <accessToken>
```

**Resultado esperado — 204 No Content** (body vazio).

---

### CNV-13 — Cancelar convite sem ser administrador do grupo ❌ Caso de Erro

**Pré-condição:** Usuário (pessoaID = 2) é membro comum do grupo. Convite `conviteID = 2` está `Pendente`.

**Requisição:**
```
DELETE /api/convites/2
Authorization: Bearer <accessToken-do-usuario-2>
```

**Resultado esperado — 403 Forbidden:**
```json
{
  "erro": "Acesso negado",
  "detalhes": "Apenas administradores podem cancelar convites."
}
```

---

### CNV-14 — Cancelar convite que já foi aceito ❌ Caso de Erro

**Pré-condição:** Convite `conviteID = 1` possui `status: Aceito`.

**Requisição:**
```
DELETE /api/convites/1
Authorization: Bearer <accessToken>
```

**Resultado esperado — 400 Bad Request:**
```json
{
  "erro": "Requisição inválida",
  "detalhes": "Só convites pendentes podem ser cancelados."
}
```

---

### CNV-15 — Listar convites do grupo sendo administrador ✅ Happy Path

**Pré-condição:** Usuário (pessoaID = 1) é administrador do grupo.

**Requisição:**
```
GET /api/grupos/a1b2c3d4-e5f6-7890-abcd-ef1234567890/convites
Authorization: Bearer <accessToken>
```

**Resultado esperado — 200 OK:**
```json
[
  {
    "conviteID": 1,
    "grupoID": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
    "grupoNome": "Célula Norte",
    "convidadoPorNome": "João Silva",
    "convidadoEmail": "maria@example.com",
    "status": "Aceito",
    "dataCriacao": "2025-01-16T08:00:00Z",
    "dataResposta": "2025-01-16T09:00:00Z"
  },
  {
    "conviteID": 2,
    "grupoID": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
    "grupoNome": "Célula Norte",
    "convidadoPorNome": "João Silva",
    "convidadoEmail": "pedro@example.com",
    "status": "Pendente",
    "dataCriacao": "2025-01-16T08:05:00Z",
    "dataResposta": null
  }
]
```

---

## 4. Tokens de Acesso

> Todas as rotas desta seção exigem `Authorization: Bearer <accessToken>`.
> O código gerado segue o padrão `KOI-XXXXXX` (6 caracteres alfanuméricos maiúsculos após o prefixo).

### TKN-01 — Gerar token com expiração e limite de usos ✅ Happy Path

**Pré-condição:** Usuário (pessoaID = 1) é administrador do grupo.

**Requisição:**
```
POST /api/grupos/a1b2c3d4-e5f6-7890-abcd-ef1234567890/tokens
Authorization: Bearer <accessToken>
Content-Type: application/json
```
```json
{
  "expiracaoHoras": 24,
  "limiteUsos": 10
}
```

**Resultado esperado — 201 Created:**
```json
{
  "grupoTokenID": 1,
  "grupoID": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
  "codigo": "KOI-AB12CD",
  "dataCriacao": "2025-01-16T10:00:00Z",
  "dataExpiracao": "2025-01-17T10:00:00Z",
  "ativo": true,
  "usos": 0,
  "limiteUsos": 10
}
```

> **Nota:** Todos os tokens ativos anteriores do grupo são desativados antes de criar o novo.

---

### TKN-02 — Gerar token com defaults (sem body) ✅ Happy Path

**Pré-condição:** Usuário (pessoaID = 1) é administrador do grupo.

**Requisição:**
```
POST /api/grupos/a1b2c3d4-e5f6-7890-abcd-ef1234567890/tokens
Authorization: Bearer <accessToken>
Content-Type: application/json
```
```json
{}
```

**Resultado esperado — 201 Created:**
```json
{
  "grupoTokenID": 2,
  "grupoID": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
  "codigo": "KOI-XY34ZW",
  "dataCriacao": "2025-01-16T10:05:00Z",
  "dataExpiracao": "2025-01-18T10:05:00Z",
  "ativo": true,
  "usos": 0,
  "limiteUsos": null
}
```

> **Nota:** Quando `expiracaoHoras` não é informado, o padrão é **48 horas**. Quando `limiteUsos` não é informado, o token não tem limite de usos (`null`).

---

### TKN-03 — Gerar token sem ser administrador ❌ Caso de Erro

**Pré-condição:** Usuário (pessoaID = 2) é membro comum do grupo.

**Requisição:**
```
POST /api/grupos/a1b2c3d4-e5f6-7890-abcd-ef1234567890/tokens
Authorization: Bearer <accessToken-do-usuario-2>
Content-Type: application/json
```
```json
{}
```

**Resultado esperado — 403 Forbidden:**
```json
{
  "erro": "Acesso negado",
  "detalhes": "Apenas administradores podem gerar tokens de acesso."
}
```

---

### TKN-04 — Gerar token com expiração fora do intervalo permitido ❌ Caso de Erro

**Pré-condição:** Usuário (pessoaID = 1) é administrador do grupo.

**Requisição:**
```
POST /api/grupos/a1b2c3d4-e5f6-7890-abcd-ef1234567890/tokens
Authorization: Bearer <accessToken>
Content-Type: application/json
```
```json
{
  "expiracaoHoras": 800
}
```

**Resultado esperado — 400 Bad Request:**
```json
{
  "erro": "Erro de validação",
  "detalhes": "Expiração deve ser entre 1 e 720 horas (30 dias)."
}
```

---

### TKN-05 — Obter token ativo do grupo sendo administrador ✅ Happy Path

**Pré-condição:** Usuário (pessoaID = 1) é administrador do grupo. Existe um token ativo.

**Requisição:**
```
GET /api/grupos/a1b2c3d4-e5f6-7890-abcd-ef1234567890/tokens/ativo
Authorization: Bearer <accessToken>
```

**Resultado esperado — 200 OK:**
```json
{
  "grupoTokenID": 1,
  "grupoID": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
  "codigo": "KOI-AB12CD",
  "dataCriacao": "2025-01-16T10:00:00Z",
  "dataExpiracao": "2025-01-17T10:00:00Z",
  "ativo": true,
  "usos": 3,
  "limiteUsos": 10
}
```

---

### TKN-06 — Obter token ativo quando não há token ativo ✅ Happy Path (sem dados)

**Pré-condição:** Usuário (pessoaID = 1) é administrador. Nenhum token ativo para o grupo.

**Requisição:**
```
GET /api/grupos/a1b2c3d4-e5f6-7890-abcd-ef1234567890/tokens/ativo
Authorization: Bearer <accessToken>
```

**Resultado esperado — 404 Not Found:**
```json
{
  "erro": "Nenhum token ativo encontrado para este grupo."
}
```

---

### TKN-07 — Revogar token ativo sendo administrador ✅ Happy Path

**Pré-condição:** Usuário (pessoaID = 1) é administrador do grupo. Existe ao menos um token ativo.

**Requisição:**
```
DELETE /api/grupos/a1b2c3d4-e5f6-7890-abcd-ef1234567890/tokens
Authorization: Bearer <accessToken>
```

**Resultado esperado — 204 No Content** (body vazio).

---

### TKN-08 — Revogar token sem ser administrador ❌ Caso de Erro

**Pré-condição:** Usuário (pessoaID = 2) é membro comum do grupo.

**Requisição:**
```
DELETE /api/grupos/a1b2c3d4-e5f6-7890-abcd-ef1234567890/tokens
Authorization: Bearer <accessToken-do-usuario-2>
```

**Resultado esperado — 403 Forbidden:**
```json
{
  "erro": "Acesso negado",
  "detalhes": "Apenas administradores podem revogar tokens de acesso."
}
```

---

### TKN-09 — Entrar no grupo com código válido ✅ Happy Path

**Pré-condição:** Token `KOI-AB12CD` está ativo, não expirado, não atingiu limite de usos. Usuário (pessoaID = 3) não é membro do grupo.

**Requisição:**
```
POST /api/grupos/entrar
Authorization: Bearer <accessToken-do-usuario-3>
Content-Type: application/json
```
```json
{
  "codigo": "KOI-AB12CD"
}
```

**Resultado esperado — 200 OK:**
```json
{
  "grupoID": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
  "grupoNome": "Célula Norte",
  "mensagem": "Você entrou no grupo Célula Norte!"
}
```

> **Nota:** O campo `Usos` do token é incrementado. Os membros do grupo recebem notificação `MembroEntrou`.

---

### TKN-10 — Entrar com código inexistente ❌ Caso de Erro

**Pré-condição:** Nenhuma.

**Requisição:**
```
POST /api/grupos/entrar
Authorization: Bearer <accessToken>
Content-Type: application/json
```
```json
{
  "codigo": "KOI-XXXXXX"
}
```

**Resultado esperado — 404 Not Found:**
```json
{
  "erro": "Recurso não encontrado",
  "detalhes": "Código inválido."
}
```

---

### TKN-11 — Entrar com código revogado ❌ Caso de Erro

**Pré-condição:** O token com código `KOI-AB12CD` foi revogado (`ativo: false`).

**Requisição:**
```
POST /api/grupos/entrar
Authorization: Bearer <accessToken>
Content-Type: application/json
```
```json
{
  "codigo": "KOI-AB12CD"
}
```

**Resultado esperado — 400 Bad Request:**
```json
{
  "erro": "Requisição inválida",
  "detalhes": "Este código foi revogado."
}
```

---

### TKN-12 — Entrar com código expirado ❌ Caso de Erro

**Pré-condição:** O token existe e está ativo, porém `DataExpiracao < DateTime.UtcNow`.

**Requisição:**
```
POST /api/grupos/entrar
Authorization: Bearer <accessToken>
Content-Type: application/json
```
```json
{
  "codigo": "KOI-EX12PI"
}
```

**Resultado esperado — 400 Bad Request:**
```json
{
  "erro": "Requisição inválida",
  "detalhes": "Este código expirou."
}
```

---

### TKN-13 — Entrar com código que atingiu o limite de usos ❌ Caso de Erro

**Pré-condição:** O token `KOI-LM99IT` tem `limiteUsos: 5` e `usos: 5`.

**Requisição:**
```
POST /api/grupos/entrar
Authorization: Bearer <accessToken>
Content-Type: application/json
```
```json
{
  "codigo": "KOI-LM99IT"
}
```

**Resultado esperado — 400 Bad Request:**
```json
{
  "erro": "Requisição inválida",
  "detalhes": "Este código atingiu o limite de usos."
}
```

---

### TKN-14 — Entrar em grupo do qual já é membro ❌ Caso de Erro

**Pré-condição:** Código `KOI-AB12CD` válido. Usuário (pessoaID = 1) já é membro do grupo.

**Requisição:**
```
POST /api/grupos/entrar
Authorization: Bearer <accessToken>
Content-Type: application/json
```
```json
{
  "codigo": "KOI-AB12CD"
}
```

**Resultado esperado — 409 Conflict:**
```json
{
  "erro": "Conflito",
  "detalhes": "Você já é membro deste grupo."
}
```

---

## 5. Notificações

> Todas as rotas desta seção exigem `Authorization: Bearer <accessToken>`.

### NTF-01 — Listar notificações com paginação padrão ✅ Happy Path

**Pré-condição:** Usuário (pessoaID = 2) tem ao menos 2 notificações.

**Requisição:**
```
GET /api/notificacoes
Authorization: Bearer <accessToken-do-usuario-2>
```

**Resultado esperado — 200 OK:**
```json
{
  "total": 2,
  "naoLidas": 1,
  "notificacoes": [
    {
      "notificacaoID": 1,
      "tipo": "ConviteRecebido",
      "titulo": "Novo convite para grupo",
      "mensagem": "João Silva convidou você para o grupo Célula Norte",
      "referenciaID": "5",
      "referenciaTipo": "Convite",
      "lida": false,
      "dataCriacao": "2025-01-16T08:00:00Z"
    },
    {
      "notificacaoID": 2,
      "tipo": "MembroEntrou",
      "titulo": "Novo membro no grupo",
      "mensagem": "Pedro Alves entrou no grupo Célula Norte",
      "referenciaID": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
      "referenciaTipo": "Grupo",
      "lida": true,
      "dataCriacao": "2025-01-16T09:00:00Z"
    }
  ]
}
```

---

### NTF-02 — Listar notificações com paginação customizada ✅ Happy Path

**Pré-condição:** Usuário autenticado.

**Requisição:**
```
GET /api/notificacoes?pagina=2&tamanhoPagina=5
Authorization: Bearer <accessToken>
```

**Resultado esperado — 200 OK:**
```json
{
  "total": 12,
  "naoLidas": 3,
  "notificacoes": [
    /* até 5 notificações da segunda página */
  ]
}
```

---

### NTF-03 — Marcar notificação específica como lida ✅ Happy Path

**Pré-condição:** Notificação `notificacaoID = 1` pertence ao usuário autenticado e está `lida: false`.

**Requisição:**
```
PUT /api/notificacoes/1/lida
Authorization: Bearer <accessToken>
```

**Resultado esperado — 204 No Content** (body vazio).

---

### NTF-04 — Marcar notificação de outro usuário como lida ❌ Caso de Erro

**Pré-condição:** Notificação `notificacaoID = 1` pertence ao usuário 1 (`pessoaID = 1`). O usuário autenticado é o usuário 2 (`pessoaID = 2`).

**Requisição:**
```
PUT /api/notificacoes/1/lida
Authorization: Bearer <accessToken-do-usuario-2>
```

**Resultado esperado — 403 Forbidden:**
```json
{
  "erro": "Acesso negado",
  "detalhes": "Esta notificação não pertence a você."
}
```

---

### NTF-05 — Marcar notificação inexistente como lida ❌ Caso de Erro

**Pré-condição:** Notificação com `notificacaoID = 9999` não existe.

**Requisição:**
```
PUT /api/notificacoes/9999/lida
Authorization: Bearer <accessToken>
```

**Resultado esperado — 404 Not Found:**
```json
{
  "erro": "Recurso não encontrado",
  "detalhes": "Notificação '9999' não encontrado."
}
```

---

### NTF-06 — Marcar todas as notificações como lidas ✅ Happy Path

**Pré-condição:** Usuário autenticado tem ao menos uma notificação não lida.

**Requisição:**
```
PUT /api/notificacoes/lidas
Authorization: Bearer <accessToken>
```

**Resultado esperado — 204 No Content** (body vazio).

> **Nota:** Todas as notificações do usuário autenticado são marcadas como lidas. Notificações de outros usuários não são afetadas.

---

### NTF-07 — Deletar notificação própria ✅ Happy Path

**Pré-condição:** Notificação `notificacaoID = 1` pertence ao usuário autenticado.

**Requisição:**
```
DELETE /api/notificacoes/1
Authorization: Bearer <accessToken>
```

**Resultado esperado — 204 No Content** (body vazio).

---

### NTF-08 — Deletar notificação de outro usuário ❌ Caso de Erro

**Pré-condição:** Notificação `notificacaoID = 1` pertence ao usuário 1. O usuário autenticado é o usuário 2.

**Requisição:**
```
DELETE /api/notificacoes/1
Authorization: Bearer <accessToken-do-usuario-2>
```

**Resultado esperado — 403 Forbidden:**
```json
{
  "erro": "Acesso negado",
  "detalhes": "Esta notificação não pertence a você."
}
```

---

### NTF-09 — Deletar notificação inexistente ❌ Caso de Erro

**Pré-condição:** Notificação com `notificacaoID = 9999` não existe.

**Requisição:**
```
DELETE /api/notificacoes/9999
Authorization: Bearer <accessToken>
```

**Resultado esperado — 404 Not Found:**
```json
{
  "erro": "Recurso não encontrado",
  "detalhes": "Notificação '9999' não encontrado."
}
```

---

## 6. Fluxo Completo End-to-End

### E2E-01 — Fluxo Completo via Convite

Este fluxo simula o ciclo completo: dois usuários se registram, um cria um grupo, convida o outro, e o convidado aceita.

---

**Passo 1 — Registrar o usuário Admin (Alice)**
```
POST /api/auth/registro
Content-Type: application/json
```
```json
{
  "nome": "Alice Admin",
  "email": "alice@example.com",
  "senha": "Alice123"
}
```
Guarde: `alice.accessToken`, `alice.refreshToken`, `alice.pessoaID`

**Resultado esperado — 200 OK:**
```json
{
  "pessoaID": 10,
  "nome": "Alice Admin",
  "email": "alice@example.com",
  "accessToken": "<alice-jwt>",
  "refreshToken": "<alice-refresh>"
}
```

---

**Passo 2 — Registrar o usuário Convidado (Bob)**
```
POST /api/auth/registro
Content-Type: application/json
```
```json
{
  "nome": "Bob Convidado",
  "email": "bob@example.com",
  "senha": "Bob12345"
}
```
Guarde: `bob.accessToken`, `bob.pessoaID`

**Resultado esperado — 200 OK:**
```json
{
  "pessoaID": 11,
  "nome": "Bob Convidado",
  "email": "bob@example.com",
  "accessToken": "<bob-jwt>",
  "refreshToken": "<bob-refresh>"
}
```

---

**Passo 3 — Alice cria um grupo privado**
```
POST /api/grupos
Authorization: Bearer <alice-jwt>
Content-Type: application/json
```
```json
{
  "nome": "Grupo da Alice",
  "descricao": "Grupo criado no fluxo E2E",
  "publico": false
}
```
Guarde: `grupoID`

**Resultado esperado — 201 Created:**
```json
{
  "grupoID": "cccc1111-2222-3333-4444-555555555555",
  "nome": "Grupo da Alice",
  "descricao": "Grupo criado no fluxo E2E",
  "publico": false,
  "criadorID": 10,
  "dataCriacao": "2025-01-20T10:00:00Z",
  "totalMembros": 1
}
```

---

**Passo 4 — Alice convida Bob**
```
POST /api/grupos/cccc1111-2222-3333-4444-555555555555/convites
Authorization: Bearer <alice-jwt>
Content-Type: application/json
```
```json
{
  "email": "bob@example.com"
}
```
Guarde: `conviteID`

**Resultado esperado — 201 Created:**
```json
{
  "conviteID": 50,
  "grupoID": "cccc1111-2222-3333-4444-555555555555",
  "grupoNome": "Grupo da Alice",
  "convidadoPorNome": "Alice Admin",
  "convidadoEmail": "bob@example.com",
  "status": "Pendente",
  "dataCriacao": "2025-01-20T10:01:00Z",
  "dataResposta": null
}
```
> Bob recebe notificação `ConviteRecebido` pois já tem conta na plataforma.

---

**Passo 5 — Bob lista seus convites pendentes**
```
GET /api/convites
Authorization: Bearer <bob-jwt>
```

**Resultado esperado — 200 OK:**
```json
[
  {
    "conviteID": 50,
    "grupoID": "cccc1111-2222-3333-4444-555555555555",
    "grupoNome": "Grupo da Alice",
    "convidadoPorNome": "Alice Admin",
    "convidadoEmail": "bob@example.com",
    "status": "Pendente",
    "dataCriacao": "2025-01-20T10:01:00Z",
    "dataResposta": null
  }
]
```

---

**Passo 6 — Bob aceita o convite**
```
PUT /api/convites/50
Authorization: Bearer <bob-jwt>
Content-Type: application/json
```
```json
{
  "aceitar": true
}
```

**Resultado esperado — 200 OK:**
```json
{
  "conviteID": 50,
  "grupoID": "cccc1111-2222-3333-4444-555555555555",
  "grupoNome": "Grupo da Alice",
  "convidadoPorNome": "Alice Admin",
  "convidadoEmail": "bob@example.com",
  "status": "Aceito",
  "dataCriacao": "2025-01-20T10:01:00Z",
  "dataResposta": "2025-01-20T10:05:00Z"
}
```
> Alice recebe notificação `MembroEntrou`.

---

**Passo 7 — Alice verifica os membros do grupo**
```
GET /api/grupos/cccc1111-2222-3333-4444-555555555555/membros
Authorization: Bearer <alice-jwt>
```

**Resultado esperado — 200 OK:**
```json
[
  {
    "pessoaID": 10,
    "nome": "Alice Admin",
    "email": "alice@example.com",
    "administrador": true,
    "dataEntrada": "2025-01-20T10:00:00Z"
  },
  {
    "pessoaID": 11,
    "nome": "Bob Convidado",
    "email": "bob@example.com",
    "administrador": false,
    "dataEntrada": "2025-01-20T10:05:00Z"
  }
]
```

---

**Passo 8 — Alice verifica suas notificações**
```
GET /api/notificacoes
Authorization: Bearer <alice-jwt>
```

**Resultado esperado — 200 OK:**
```json
{
  "total": 1,
  "naoLidas": 1,
  "notificacoes": [
    {
      "notificacaoID": 20,
      "tipo": "MembroEntrou",
      "titulo": "Novo membro no grupo",
      "mensagem": "Bob Convidado entrou no grupo Grupo da Alice",
      "referenciaID": "cccc1111-2222-3333-4444-555555555555",
      "referenciaTipo": "Grupo",
      "lida": false,
      "dataCriacao": "2025-01-20T10:05:00Z"
    }
  ]
}
```

---

**Passo 9 — Alice marca notificação como lida**
```
PUT /api/notificacoes/20/lida
Authorization: Bearer <alice-jwt>
```

**Resultado esperado — 204 No Content.**

---

**Passo 10 — Bob sai do grupo**
```
DELETE /api/grupos/cccc1111-2222-3333-4444-555555555555/membros/me
Authorization: Bearer <bob-jwt>
```

**Resultado esperado — 204 No Content.**
> Alice recebe notificação `MembroSaiu`.

---

### E2E-02 — Fluxo Completo via Token de Acesso

Este fluxo simula: admin gera um token de acesso com limite de usos, dois usuários usam o código para entrar, um uso é consumido com sucesso e o limite é verificado.

---

**Passo 1 — Carlos se registra e cria um grupo**
```
POST /api/auth/registro
Content-Type: application/json
```
```json
{
  "nome": "Carlos Lider",
  "email": "carlos@example.com",
  "senha": "Carlos12"
}
```
Guarde: `carlos.accessToken`, `carlos.pessoaID = 20`

```
POST /api/grupos
Authorization: Bearer <carlos-jwt>
Content-Type: application/json
```
```json
{
  "nome": "Grupo do Carlos",
  "descricao": "Grupo para acesso via código",
  "publico": true
}
```
Guarde: `grupoID = dddd2222-3333-4444-5555-666666666666`

---

**Passo 2 — Carlos gera token com limite de 2 usos e expiração de 1 hora**
```
POST /api/grupos/dddd2222-3333-4444-5555-666666666666/tokens
Authorization: Bearer <carlos-jwt>
Content-Type: application/json
```
```json
{
  "expiracaoHoras": 1,
  "limiteUsos": 2
}
```

**Resultado esperado — 201 Created:**
```json
{
  "grupoTokenID": 10,
  "grupoID": "dddd2222-3333-4444-5555-666666666666",
  "codigo": "KOI-AB12CD",
  "dataCriacao": "2025-01-20T12:00:00Z",
  "dataExpiracao": "2025-01-20T13:00:00Z",
  "ativo": true,
  "usos": 0,
  "limiteUsos": 2
}
```

---

**Passo 3 — Carlos consulta o token ativo para confirmar o código**
```
GET /api/grupos/dddd2222-3333-4444-5555-666666666666/tokens/ativo
Authorization: Bearer <carlos-jwt>
```

**Resultado esperado — 200 OK:**
```json
{
  "grupoTokenID": 10,
  "grupoID": "dddd2222-3333-4444-5555-666666666666",
  "codigo": "KOI-AB12CD",
  "dataCriacao": "2025-01-20T12:00:00Z",
  "dataExpiracao": "2025-01-20T13:00:00Z",
  "ativo": true,
  "usos": 0,
  "limiteUsos": 2
}
```

---

**Passo 4 — Diana se registra e entra no grupo com o código (1° uso)**
```
POST /api/auth/registro
Content-Type: application/json
```
```json
{
  "nome": "Diana Membro",
  "email": "diana@example.com",
  "senha": "Diana123"
}
```
Guarde: `diana.accessToken`

```
POST /api/grupos/entrar
Authorization: Bearer <diana-jwt>
Content-Type: application/json
```
```json
{
  "codigo": "KOI-AB12CD"
}
```

**Resultado esperado — 200 OK:**
```json
{
  "grupoID": "dddd2222-3333-4444-5555-666666666666",
  "grupoNome": "Grupo do Carlos",
  "mensagem": "Você entrou no grupo Grupo do Carlos!"
}
```
> Carlos recebe notificação `MembroEntrou`. Contador de usos: `usos = 1`.

---

**Passo 5 — Eduardo se registra e entra no grupo com o código (2° uso)**
```
POST /api/auth/registro
Content-Type: application/json
```
```json
{
  "nome": "Eduardo Membro",
  "email": "eduardo@example.com",
  "senha": "Edu12345"
}
```
Guarde: `eduardo.accessToken`

```
POST /api/grupos/entrar
Authorization: Bearer <eduardo-jwt>
Content-Type: application/json
```
```json
{
  "codigo": "KOI-AB12CD"
}
```

**Resultado esperado — 200 OK:**
```json
{
  "grupoID": "dddd2222-3333-4444-5555-666666666666",
  "grupoNome": "Grupo do Carlos",
  "mensagem": "Você entrou no grupo Grupo do Carlos!"
}
```
> Contador de usos: `usos = 2`. Limite atingido.

---

**Passo 6 — Fernanda tenta entrar com o mesmo código (limite esgotado)**
```
POST /api/auth/registro
Content-Type: application/json
```
```json
{
  "nome": "Fernanda Bloqueada",
  "email": "fernanda@example.com",
  "senha": "Fer12345"
}
```

```
POST /api/grupos/entrar
Authorization: Bearer <fernanda-jwt>
Content-Type: application/json
```
```json
{
  "codigo": "KOI-AB12CD"
}
```

**Resultado esperado — 400 Bad Request:**
```json
{
  "erro": "Requisição inválida",
  "detalhes": "Este código atingiu o limite de usos."
}
```

---

**Passo 7 — Carlos gera um novo token (revogando o anterior)**
```
POST /api/grupos/dddd2222-3333-4444-5555-666666666666/tokens
Authorization: Bearer <carlos-jwt>
Content-Type: application/json
```
```json
{
  "expiracaoHoras": 48,
  "limiteUsos": 50
}
```

**Resultado esperado — 201 Created:**
```json
{
  "grupoTokenID": 11,
  "grupoID": "dddd2222-3333-4444-5555-666666666666",
  "codigo": "KOI-EF56GH",
  "dataCriacao": "2025-01-20T12:10:00Z",
  "dataExpiracao": "2025-01-22T12:10:00Z",
  "ativo": true,
  "usos": 0,
  "limiteUsos": 50
}
```
> O token `KOI-AB12CD` (grupoTokenID = 10) é automaticamente desativado.

---

**Passo 8 — Fernanda usa o novo código com sucesso**
```
POST /api/grupos/entrar
Authorization: Bearer <fernanda-jwt>
Content-Type: application/json
```
```json
{
  "codigo": "KOI-EF56GH"
}
```

**Resultado esperado — 200 OK:**
```json
{
  "grupoID": "dddd2222-3333-4444-5555-666666666666",
  "grupoNome": "Grupo do Carlos",
  "mensagem": "Você entrou no grupo Grupo do Carlos!"
}
```

---

**Passo 9 — Carlos revoga manualmente o token**
```
DELETE /api/grupos/dddd2222-3333-4444-5555-666666666666/tokens
Authorization: Bearer <carlos-jwt>
```

**Resultado esperado — 204 No Content.**

---

**Passo 10 — Gustavo tenta usar o código revogado**
```
POST /api/grupos/entrar
Authorization: Bearer <gustavo-jwt>
Content-Type: application/json
```
```json
{
  "codigo": "KOI-EF56GH"
}
```

**Resultado esperado — 400 Bad Request:**
```json
{
  "erro": "Requisição inválida",
  "detalhes": "Este código foi revogado."
}
```

---

*Documento gerado em 2025-03-23. Total de casos de teste: **56** (AUTH: 18 | GRP: 18 | CNV: 15 | TKN: 14 | NTF: 9 | E2E: 2 fluxos com 10 passos cada).*
