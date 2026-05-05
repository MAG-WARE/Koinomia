# Koinonia API — Documentação de Referência

> Gerado em: 2026-03-23

---

## Sumário

1. [Introdução](#1-introdução)
2. [Autenticação](#2-autenticação)
3. [Perfil](#3-perfil)
4. [Grupos](#4-grupos)
5. [Convites](#5-convites)
6. [Tokens de Acesso](#6-tokens-de-acesso)
7. [Notificações](#7-notificações)

---

## 1. Introdução

### Base URL

```
https://<host>/api
```

### Autenticação

A API utiliza **JWT Bearer Token**. Todos os endpoints marcados como autenticados exigem o header:

```
Authorization: Bearer <access_token>
```

O `access_token` é obtido nos endpoints de `/api/auth/login` ou `/api/auth/registro` e possui validade curta. Quando expirado, utilize `/api/auth/refresh` com o `refreshToken` para obter um novo par de tokens (rotação de refresh token).

### Formato de Erros

Erros de domínio retornam um objeto JSON padronizado. O formato exato depende do middleware configurado, mas o padrão observado nos controllers é:

```json
{
  "erro": "Mensagem descritiva do erro."
}
```

Erros de validação de model (400) retornam o formato padrão do ASP.NET Core:

```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.1",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": {
    "Campo": ["Mensagem de validação."]
  }
}
```

### Códigos HTTP Globais

| Código | Significado                                              |
|--------|----------------------------------------------------------|
| `200`  | Sucesso com corpo de resposta                            |
| `201`  | Recurso criado com sucesso                               |
| `204`  | Sucesso sem corpo de resposta                            |
| `400`  | Dados de entrada inválidos / regra de negócio violada    |
| `401`  | Token ausente, inválido ou expirado                      |
| `403`  | Usuário autenticado, mas sem permissão para a operação   |
| `404`  | Recurso não encontrado                                   |
| `409`  | Conflito (ex.: e-mail já cadastrado, convite duplicado)  |
| `500`  | Erro interno inesperado no servidor                      |

---

## 2. Autenticação

**Base path:** `/api/auth`

Todos os endpoints desta seção são **públicos** (não requerem token), exceto `/logout`.

---

### 2.1 Registrar usuário

| Campo         | Valor                   |
|---------------|-------------------------|
| **Método**    | `POST`                  |
| **Rota**      | `/api/auth/registro`    |
| **Autenticação** | Não                  |

**Descrição:** Cria uma nova conta de usuário e retorna os tokens de acesso imediatamente, dispensando login separado.

#### Body da Requisição

```json
{
  "nome": "João da Silva",
  "email": "joao@exemplo.com",
  "senha": "SenhaForte@123"
}
```

| Campo   | Tipo     | Obrigatório | Descrição              |
|---------|----------|-------------|------------------------|
| `nome`  | `string` | Sim         | Nome completo do usuário |
| `email` | `string` | Sim         | E-mail único do usuário  |
| `senha` | `string` | Sim         | Senha da conta           |

#### Resposta de Sucesso — `200 OK`

```json
{
  "pessoaID": 42,
  "nome": "João da Silva",
  "email": "joao@exemplo.com",
  "accessToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "refreshToken": "d4f8a3b2-1c7e-4e9d-b5f0-123456789abc"
}
```

| Campo          | Tipo      | Descrição                               |
|----------------|-----------|-----------------------------------------|
| `pessoaID`     | `integer` | Identificador único do usuário          |
| `nome`         | `string`  | Nome do usuário                         |
| `email`        | `string`  | E-mail do usuário                       |
| `accessToken`  | `string`  | JWT de curta duração para autenticação  |
| `refreshToken` | `string`  | Token opaco para renovação do acesso    |

#### Códigos de Status

| Código | Quando ocorre                                      |
|--------|----------------------------------------------------|
| `200`  | Usuário criado e tokens gerados com sucesso        |
| `400`  | Dados inválidos (campos faltando, formato errado)  |
| `409`  | E-mail já cadastrado                               |

---

### 2.2 Login

| Campo         | Valor              |
|---------------|--------------------|
| **Método**    | `POST`             |
| **Rota**      | `/api/auth/login`  |
| **Autenticação** | Não             |

**Descrição:** Autentica um usuário com e-mail e senha, retornando um par de tokens (access + refresh).

#### Body da Requisição

```json
{
  "email": "joao@exemplo.com",
  "senha": "SenhaForte@123"
}
```

| Campo   | Tipo     | Obrigatório | Descrição      |
|---------|----------|-------------|----------------|
| `email` | `string` | Sim         | E-mail do usuário |
| `senha` | `string` | Sim         | Senha da conta    |

#### Resposta de Sucesso — `200 OK`

```json
{
  "pessoaID": 42,
  "nome": "João da Silva",
  "email": "joao@exemplo.com",
  "accessToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "refreshToken": "d4f8a3b2-1c7e-4e9d-b5f0-123456789abc"
}
```

#### Códigos de Status

| Código | Quando ocorre                                   |
|--------|-------------------------------------------------|
| `200`  | Autenticação bem-sucedida, tokens retornados    |
| `400`  | Campos ausentes ou mal formatados               |
| `401`  | E-mail não encontrado ou senha incorreta        |

---

### 2.3 Renovar token (Refresh)

| Campo         | Valor                 |
|---------------|-----------------------|
| **Método**    | `POST`                |
| **Rota**      | `/api/auth/refresh`   |
| **Autenticação** | Não                |

**Descrição:** Usa o `refreshToken` para emitir um novo par de tokens (rotação). O token anterior é invalidado após o uso.

#### Body da Requisição

```json
{
  "refreshToken": "d4f8a3b2-1c7e-4e9d-b5f0-123456789abc"
}
```

| Campo          | Tipo     | Obrigatório | Descrição                                |
|----------------|----------|-------------|------------------------------------------|
| `refreshToken` | `string` | Sim         | Refresh token obtido no login/registro   |

#### Resposta de Sucesso — `200 OK`

```json
{
  "pessoaID": 42,
  "nome": "João da Silva",
  "email": "joao@exemplo.com",
  "accessToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "refreshToken": "f9c1d2e3-5a6b-7c8d-9e0f-abcdef012345"
}
```

#### Códigos de Status

| Código | Quando ocorre                                              |
|--------|------------------------------------------------------------|
| `200`  | Token renovado com sucesso, novo par retornado             |
| `400`  | `refreshToken` ausente                                     |
| `401`  | Token inválido, expirado, já utilizado ou revogado         |

---

### 2.4 Logout

| Campo         | Valor                |
|---------------|----------------------|
| **Método**    | `POST`               |
| **Rota**      | `/api/auth/logout`   |
| **Autenticação** | **Sim**           |

**Descrição:** Encerra a sessão do usuário revogando todos os seus refresh tokens ativos. O access token continua válido até expirar naturalmente (stateless), mas nenhuma renovação será possível.

#### Body da Requisição

Nenhum.

#### Resposta de Sucesso — `204 No Content`

Sem corpo.

#### Códigos de Status

| Código | Quando ocorre                                 |
|--------|-----------------------------------------------|
| `204`  | Logout realizado, tokens revogados            |
| `401`  | Token de acesso ausente ou inválido           |

---

## 3. Perfil

**Base path:** `/api/perfil`

Todos os endpoints desta seção requerem autenticação.

---

### 3.1 Obter perfil

| Campo         | Valor          |
|---------------|----------------|
| **Método**    | `GET`          |
| **Rota**      | `/api/perfil`  |
| **Autenticação** | **Sim**     |

**Descrição:** Retorna os dados do perfil do usuário autenticado.

#### Body da Requisição

Nenhum.

#### Resposta de Sucesso — `200 OK`

```json
{
  "pessoaID": 42,
  "nome": "João da Silva",
  "email": "joao@exemplo.com",
  "dataCriacao": "2025-01-15T10:30:00Z"
}
```

| Campo         | Tipo       | Descrição                              |
|---------------|------------|----------------------------------------|
| `pessoaID`    | `integer`  | Identificador único do usuário         |
| `nome`        | `string`   | Nome do usuário                        |
| `email`       | `string`   | E-mail do usuário                      |
| `dataCriacao` | `datetime` | Data e hora em que a conta foi criada  |

#### Códigos de Status

| Código | Quando ocorre                          |
|--------|----------------------------------------|
| `200`  | Perfil retornado com sucesso           |
| `401`  | Token de acesso ausente ou inválido    |
| `404`  | Usuário não encontrado (raro)          |

---

### 3.2 Atualizar perfil

| Campo         | Valor          |
|---------------|----------------|
| **Método**    | `PUT`          |
| **Rota**      | `/api/perfil`  |
| **Autenticação** | **Sim**     |

**Descrição:** Atualiza o nome do usuário autenticado.

#### Body da Requisição

```json
{
  "nome": "João Silva Atualizado"
}
```

| Campo  | Tipo     | Obrigatório | Descrição        |
|--------|----------|-------------|------------------|
| `nome` | `string` | Sim         | Novo nome do usuário |

#### Resposta de Sucesso — `200 OK`

```json
{
  "pessoaID": 42,
  "nome": "João Silva Atualizado",
  "email": "joao@exemplo.com",
  "dataCriacao": "2025-01-15T10:30:00Z"
}
```

#### Códigos de Status

| Código | Quando ocorre                             |
|--------|-------------------------------------------|
| `200`  | Perfil atualizado, dados atualizados retornados |
| `400`  | Campo `nome` ausente ou inválido          |
| `401`  | Token de acesso ausente ou inválido       |

---

## 4. Grupos

**Base path:** `/api/grupos`

Todos os endpoints desta seção requerem autenticação.

---

### 4.1 Criar grupo

| Campo         | Valor           |
|---------------|-----------------|
| **Método**    | `POST`          |
| **Rota**      | `/api/grupos`   |
| **Autenticação** | **Sim**      |

**Descrição:** Cria um novo grupo. O usuário autenticado torna-se automaticamente o criador e administrador do grupo.

#### Body da Requisição

```json
{
  "nome": "Célula Norte",
  "descricao": "Grupo de célula da região norte da cidade.",
  "publico": false
}
```

| Campo       | Tipo      | Obrigatório | Descrição                                            |
|-------------|-----------|-------------|------------------------------------------------------|
| `nome`      | `string`  | Sim         | Nome do grupo                                        |
| `descricao` | `string`  | Não         | Descrição opcional do grupo                          |
| `publico`   | `boolean` | Sim         | `true` se o grupo é visível publicamente; `false` caso contrário |

#### Resposta de Sucesso — `201 Created`

O header `Location` aponta para `/api/grupos/{grupoId}`.

```json
{
  "grupoID": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
  "nome": "Célula Norte",
  "descricao": "Grupo de célula da região norte da cidade.",
  "publico": false,
  "criadorID": 42,
  "dataCriacao": "2026-03-23T14:00:00Z",
  "totalMembros": 1
}
```

| Campo         | Tipo       | Descrição                              |
|---------------|------------|----------------------------------------|
| `grupoID`     | `guid`     | Identificador único do grupo           |
| `nome`        | `string`   | Nome do grupo                          |
| `descricao`   | `string?`  | Descrição do grupo (pode ser `null`)   |
| `publico`     | `boolean`  | Visibilidade do grupo                  |
| `criadorID`   | `integer`  | ID do usuário que criou o grupo        |
| `dataCriacao` | `datetime` | Data e hora de criação                 |
| `totalMembros`| `integer`  | Quantidade atual de membros            |

#### Códigos de Status

| Código | Quando ocorre                            |
|--------|------------------------------------------|
| `201`  | Grupo criado com sucesso                 |
| `400`  | Dados inválidos (ex.: nome ausente)      |
| `401`  | Token de acesso ausente ou inválido      |

---

### 4.2 Listar meus grupos

| Campo         | Valor           |
|---------------|-----------------|
| **Método**    | `GET`           |
| **Rota**      | `/api/grupos`   |
| **Autenticação** | **Sim**      |

**Descrição:** Retorna todos os grupos dos quais o usuário autenticado é membro (incluindo os que ele criou).

#### Body da Requisição

Nenhum.

#### Resposta de Sucesso — `200 OK`

```json
[
  {
    "grupoID": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
    "nome": "Célula Norte",
    "descricao": "Grupo de célula da região norte da cidade.",
    "publico": false,
    "criadorID": 42,
    "dataCriacao": "2026-03-23T14:00:00Z",
    "totalMembros": 5
  },
  {
    "grupoID": "b2c3d4e5-f6a7-8901-bcde-f12345678901",
    "nome": "Louvor Geral",
    "descricao": null,
    "publico": true,
    "criadorID": 10,
    "dataCriacao": "2025-12-01T09:00:00Z",
    "totalMembros": 23
  }
]
```

#### Códigos de Status

| Código | Quando ocorre                                 |
|--------|-----------------------------------------------|
| `200`  | Lista retornada (pode ser um array vazio `[]`) |
| `401`  | Token de acesso ausente ou inválido            |

---

### 4.3 Obter grupo por ID

| Campo         | Valor                         |
|---------------|-------------------------------|
| **Método**    | `GET`                         |
| **Rota**      | `/api/grupos/{grupoId}`       |
| **Autenticação** | **Sim**                    |

**Descrição:** Retorna os detalhes completos de um grupo, incluindo a lista de membros. O usuário deve ser membro do grupo para acessar.

#### Parâmetros de Rota

| Parâmetro | Tipo   | Descrição                  |
|-----------|--------|----------------------------|
| `grupoId` | `guid` | Identificador único do grupo |

#### Body da Requisição

Nenhum.

#### Resposta de Sucesso — `200 OK`

```json
{
  "grupoID": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
  "nome": "Célula Norte",
  "descricao": "Grupo de célula da região norte da cidade.",
  "publico": false,
  "criadorID": 42,
  "criadorNome": "João da Silva",
  "dataCriacao": "2026-03-23T14:00:00Z",
  "totalMembros": 2,
  "membros": [
    {
      "pessoaID": 42,
      "nome": "João da Silva",
      "email": "joao@exemplo.com",
      "administrador": true,
      "dataEntrada": "2026-03-23T14:00:00Z"
    },
    {
      "pessoaID": 55,
      "nome": "Maria Souza",
      "email": "maria@exemplo.com",
      "administrador": false,
      "dataEntrada": "2026-03-23T15:30:00Z"
    }
  ]
}
```

| Campo         | Tipo                  | Descrição                              |
|---------------|-----------------------|----------------------------------------|
| `grupoID`     | `guid`                | Identificador único do grupo           |
| `nome`        | `string`              | Nome do grupo                          |
| `descricao`   | `string?`             | Descrição do grupo                     |
| `publico`     | `boolean`             | Visibilidade do grupo                  |
| `criadorID`   | `integer`             | ID do criador                          |
| `criadorNome` | `string`              | Nome do criador                        |
| `dataCriacao` | `datetime`            | Data e hora de criação                 |
| `totalMembros`| `integer`             | Quantidade de membros                  |
| `membros`     | `MembroResponse[]`    | Lista completa de membros              |

**Objeto `MembroResponse`:**

| Campo           | Tipo       | Descrição                                       |
|-----------------|------------|-------------------------------------------------|
| `pessoaID`      | `integer`  | ID do membro                                    |
| `nome`          | `string`   | Nome do membro                                  |
| `email`         | `string`   | E-mail do membro                                |
| `administrador` | `boolean`  | `true` se o membro tem permissões de admin      |
| `dataEntrada`   | `datetime` | Data em que o membro entrou no grupo            |

#### Códigos de Status

| Código | Quando ocorre                                        |
|--------|------------------------------------------------------|
| `200`  | Detalhes do grupo retornados com sucesso             |
| `401`  | Token de acesso ausente ou inválido                  |
| `403`  | Usuário não é membro do grupo                        |
| `404`  | Grupo não encontrado                                 |

---

### 4.4 Atualizar grupo

| Campo         | Valor                         |
|---------------|-------------------------------|
| **Método**    | `PUT`                         |
| **Rota**      | `/api/grupos/{grupoId}`       |
| **Autenticação** | **Sim** (somente admin)    |

**Descrição:** Atualiza o nome, descrição e visibilidade de um grupo. Apenas administradores do grupo podem executar esta operação.

#### Parâmetros de Rota

| Parâmetro | Tipo   | Descrição                  |
|-----------|--------|----------------------------|
| `grupoId` | `guid` | Identificador único do grupo |

#### Body da Requisição

```json
{
  "nome": "Célula Norte — Atualizado",
  "descricao": "Nova descrição do grupo.",
  "publico": true
}
```

| Campo       | Tipo      | Obrigatório | Descrição             |
|-------------|-----------|-------------|-----------------------|
| `nome`      | `string`  | Sim         | Novo nome do grupo    |
| `descricao` | `string`  | Não         | Nova descrição        |
| `publico`   | `boolean` | Sim         | Nova visibilidade     |

#### Resposta de Sucesso — `200 OK`

```json
{
  "grupoID": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
  "nome": "Célula Norte — Atualizado",
  "descricao": "Nova descrição do grupo.",
  "publico": true,
  "criadorID": 42,
  "dataCriacao": "2026-03-23T14:00:00Z",
  "totalMembros": 2
}
```

#### Códigos de Status

| Código | Quando ocorre                                |
|--------|----------------------------------------------|
| `200`  | Grupo atualizado com sucesso                 |
| `400`  | Dados inválidos                              |
| `401`  | Token de acesso ausente ou inválido          |
| `403`  | Usuário não é administrador do grupo         |
| `404`  | Grupo não encontrado                         |

---

### 4.5 Deletar grupo

| Campo         | Valor                         |
|---------------|-------------------------------|
| **Método**    | `DELETE`                      |
| **Rota**      | `/api/grupos/{grupoId}`       |
| **Autenticação** | **Sim** (somente criador)  |

**Descrição:** Remove permanentemente um grupo e todos os seus dados associados. Apenas o criador original do grupo pode realizar esta operação.

#### Parâmetros de Rota

| Parâmetro | Tipo   | Descrição                  |
|-----------|--------|----------------------------|
| `grupoId` | `guid` | Identificador único do grupo |

#### Body da Requisição

Nenhum.

#### Resposta de Sucesso — `204 No Content`

Sem corpo.

#### Códigos de Status

| Código | Quando ocorre                                 |
|--------|-----------------------------------------------|
| `204`  | Grupo deletado com sucesso                    |
| `401`  | Token de acesso ausente ou inválido           |
| `403`  | Usuário não é o criador do grupo              |
| `404`  | Grupo não encontrado                          |

---

### 4.6 Listar membros do grupo

| Campo         | Valor                               |
|---------------|-------------------------------------|
| **Método**    | `GET`                               |
| **Rota**      | `/api/grupos/{grupoId}/membros`     |
| **Autenticação** | **Sim**                          |

**Descrição:** Retorna a lista de todos os membros de um grupo específico. O usuário deve ser membro para acessar.

#### Parâmetros de Rota

| Parâmetro | Tipo   | Descrição                  |
|-----------|--------|----------------------------|
| `grupoId` | `guid` | Identificador único do grupo |

#### Body da Requisição

Nenhum.

#### Resposta de Sucesso — `200 OK`

```json
[
  {
    "pessoaID": 42,
    "nome": "João da Silva",
    "email": "joao@exemplo.com",
    "administrador": true,
    "dataEntrada": "2026-03-23T14:00:00Z"
  },
  {
    "pessoaID": 55,
    "nome": "Maria Souza",
    "email": "maria@exemplo.com",
    "administrador": false,
    "dataEntrada": "2026-03-23T15:30:00Z"
  }
]
```

#### Códigos de Status

| Código | Quando ocorre                                 |
|--------|-----------------------------------------------|
| `200`  | Lista de membros retornada com sucesso        |
| `401`  | Token de acesso ausente ou inválido           |
| `403`  | Usuário não é membro do grupo                 |
| `404`  | Grupo não encontrado                          |

---

### 4.7 Sair do grupo

| Campo         | Valor                                   |
|---------------|-----------------------------------------|
| **Método**    | `DELETE`                                |
| **Rota**      | `/api/grupos/{grupoId}/membros/me`      |
| **Autenticação** | **Sim**                              |

**Descrição:** Remove o próprio usuário autenticado do grupo. O criador do grupo não pode sair — ele deve deletar o grupo caso queira encerrá-lo.

#### Parâmetros de Rota

| Parâmetro | Tipo   | Descrição                  |
|-----------|--------|----------------------------|
| `grupoId` | `guid` | Identificador único do grupo |

#### Body da Requisição

Nenhum.

#### Resposta de Sucesso — `204 No Content`

Sem corpo.

#### Códigos de Status

| Código | Quando ocorre                                         |
|--------|-------------------------------------------------------|
| `204`  | Usuário removido do grupo com sucesso                 |
| `400`  | O criador do grupo tentou sair (operação não permitida) |
| `401`  | Token de acesso ausente ou inválido                   |
| `404`  | Grupo não encontrado ou usuário não é membro          |

---

### 4.8 Remover membro do grupo

| Campo         | Valor                                          |
|---------------|------------------------------------------------|
| **Método**    | `DELETE`                                       |
| **Rota**      | `/api/grupos/{grupoId}/membros/{membroId}`     |
| **Autenticação** | **Sim** (somente admin)                     |

**Descrição:** Remove um membro específico do grupo. Apenas administradores podem executar esta operação.

#### Parâmetros de Rota

| Parâmetro  | Tipo      | Descrição                       |
|------------|-----------|---------------------------------|
| `grupoId`  | `guid`    | Identificador único do grupo    |
| `membroId` | `integer` | ID da pessoa a ser removida     |

#### Body da Requisição

Nenhum.

#### Resposta de Sucesso — `204 No Content`

Sem corpo.

#### Códigos de Status

| Código | Quando ocorre                                      |
|--------|----------------------------------------------------|
| `204`  | Membro removido com sucesso                        |
| `401`  | Token de acesso ausente ou inválido                |
| `403`  | Usuário não é administrador do grupo               |
| `404`  | Grupo não encontrado ou membro não pertence ao grupo |

---

## 5. Convites

Todos os endpoints desta seção requerem autenticação.

---

### 5.1 Enviar convite

| Campo         | Valor                                       |
|---------------|---------------------------------------------|
| **Método**    | `POST`                                      |
| **Rota**      | `/api/grupos/{grupoId}/convites`            |
| **Autenticação** | **Sim** (somente admin do grupo)         |

**Descrição:** Envia um convite por e-mail para que uma pessoa entre no grupo. Apenas administradores do grupo podem convidar.

#### Parâmetros de Rota

| Parâmetro | Tipo   | Descrição                  |
|-----------|--------|----------------------------|
| `grupoId` | `guid` | Identificador único do grupo |

#### Body da Requisição

```json
{
  "email": "novomembro@exemplo.com"
}
```

| Campo   | Tipo     | Obrigatório | Descrição                          |
|---------|----------|-------------|------------------------------------|
| `email` | `string` | Sim         | E-mail da pessoa a ser convidada   |

#### Resposta de Sucesso — `201 Created`

```json
{
  "conviteID": 7,
  "grupoID": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
  "grupoNome": "Célula Norte",
  "convidadoPorNome": "João da Silva",
  "convidadoEmail": "novomembro@exemplo.com",
  "status": "Pendente",
  "dataCriacao": "2026-03-23T16:00:00Z",
  "dataResposta": null
}
```

| Campo              | Tipo        | Descrição                                        |
|--------------------|-------------|--------------------------------------------------|
| `conviteID`        | `integer`   | Identificador único do convite                   |
| `grupoID`          | `guid`      | ID do grupo ao qual o convite pertence           |
| `grupoNome`        | `string`    | Nome do grupo                                    |
| `convidadoPorNome` | `string`    | Nome de quem enviou o convite                    |
| `convidadoEmail`   | `string`    | E-mail do convidado                              |
| `status`           | `string`    | Status atual: `Pendente`, `Aceito` ou `Recusado` |
| `dataCriacao`      | `datetime`  | Data e hora em que o convite foi criado          |
| `dataResposta`     | `datetime?` | Data em que o convite foi respondido (`null` se pendente) |

#### Códigos de Status

| Código | Quando ocorre                                         |
|--------|-------------------------------------------------------|
| `201`  | Convite criado e enviado com sucesso                  |
| `400`  | E-mail inválido ou ausente                            |
| `401`  | Token de acesso ausente ou inválido                   |
| `403`  | Usuário não é administrador do grupo                  |
| `404`  | Grupo não encontrado                                  |
| `409`  | Já existe um convite pendente para este e-mail neste grupo, ou o e-mail já é membro |

---

### 5.2 Listar convites do grupo

| Campo         | Valor                                       |
|---------------|---------------------------------------------|
| **Método**    | `GET`                                       |
| **Rota**      | `/api/grupos/{grupoId}/convites`            |
| **Autenticação** | **Sim** (somente admin do grupo)         |

**Descrição:** Lista todos os convites (em todos os status) de um grupo. Apenas administradores têm acesso.

#### Parâmetros de Rota

| Parâmetro | Tipo   | Descrição                  |
|-----------|--------|----------------------------|
| `grupoId` | `guid` | Identificador único do grupo |

#### Body da Requisição

Nenhum.

#### Resposta de Sucesso — `200 OK`

```json
[
  {
    "conviteID": 7,
    "grupoID": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
    "grupoNome": "Célula Norte",
    "convidadoPorNome": "João da Silva",
    "convidadoEmail": "novomembro@exemplo.com",
    "status": "Pendente",
    "dataCriacao": "2026-03-23T16:00:00Z",
    "dataResposta": null
  }
]
```

#### Códigos de Status

| Código | Quando ocorre                                 |
|--------|-----------------------------------------------|
| `200`  | Lista retornada (pode ser array vazio `[]`)   |
| `401`  | Token de acesso ausente ou inválido           |
| `403`  | Usuário não é administrador do grupo          |
| `404`  | Grupo não encontrado                          |

---

### 5.3 Listar meus convites

| Campo         | Valor               |
|---------------|---------------------|
| **Método**    | `GET`               |
| **Rota**      | `/api/convites`     |
| **Autenticação** | **Sim**          |

**Descrição:** Retorna os convites pendentes endereçados ao e-mail do usuário autenticado.

#### Body da Requisição

Nenhum.

#### Resposta de Sucesso — `200 OK`

```json
[
  {
    "conviteID": 7,
    "grupoID": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
    "grupoNome": "Célula Norte",
    "convidadoPorNome": "João da Silva",
    "convidadoEmail": "novomembro@exemplo.com",
    "status": "Pendente",
    "dataCriacao": "2026-03-23T16:00:00Z",
    "dataResposta": null
  }
]
```

#### Códigos de Status

| Código | Quando ocorre                                     |
|--------|---------------------------------------------------|
| `200`  | Lista retornada (pode ser array vazio `[]`)       |
| `401`  | Token de acesso ausente ou inválido               |

---

### 5.4 Responder convite (aceitar ou recusar)

| Campo         | Valor                          |
|---------------|--------------------------------|
| **Método**    | `PUT`                          |
| **Rota**      | `/api/convites/{conviteId}`    |
| **Autenticação** | **Sim**                     |

**Descrição:** Aceita ou recusa um convite pendente. Apenas o destinatário do convite pode respondê-lo.

#### Parâmetros de Rota

| Parâmetro   | Tipo      | Descrição                    |
|-------------|-----------|------------------------------|
| `conviteId` | `integer` | Identificador único do convite |

#### Body da Requisição

```json
{
  "aceitar": true
}
```

| Campo     | Tipo      | Obrigatório | Descrição                                      |
|-----------|-----------|-------------|------------------------------------------------|
| `aceitar` | `boolean` | Sim         | `true` para aceitar; `false` para recusar      |

#### Resposta de Sucesso — `200 OK`

```json
{
  "conviteID": 7,
  "grupoID": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
  "grupoNome": "Célula Norte",
  "convidadoPorNome": "João da Silva",
  "convidadoEmail": "novomembro@exemplo.com",
  "status": "Aceito",
  "dataCriacao": "2026-03-23T16:00:00Z",
  "dataResposta": "2026-03-23T17:00:00Z"
}
```

#### Códigos de Status

| Código | Quando ocorre                                              |
|--------|------------------------------------------------------------|
| `200`  | Convite respondido, estado atualizado retornado            |
| `400`  | Convite já foi respondido anteriormente ou está cancelado  |
| `401`  | Token de acesso ausente ou inválido                        |
| `403`  | O usuário autenticado não é o destinatário do convite      |
| `404`  | Convite não encontrado                                     |

---

### 5.5 Cancelar convite

| Campo         | Valor                          |
|---------------|--------------------------------|
| **Método**    | `DELETE`                       |
| **Rota**      | `/api/convites/{conviteId}`    |
| **Autenticação** | **Sim** (somente admin do grupo) |

**Descrição:** Cancela um convite pendente. Apenas administradores do grupo ao qual o convite pertence podem cancelar.

#### Parâmetros de Rota

| Parâmetro   | Tipo      | Descrição                    |
|-------------|-----------|------------------------------|
| `conviteId` | `integer` | Identificador único do convite |

#### Body da Requisição

Nenhum.

#### Resposta de Sucesso — `204 No Content`

Sem corpo.

#### Códigos de Status

| Código | Quando ocorre                                         |
|--------|-------------------------------------------------------|
| `204`  | Convite cancelado com sucesso                         |
| `400`  | Convite já foi respondido e não pode ser cancelado    |
| `401`  | Token de acesso ausente ou inválido                   |
| `403`  | Usuário não é administrador do grupo                  |
| `404`  | Convite não encontrado                                |

---

## 6. Tokens de Acesso

Tokens de acesso são códigos de curta duração que permitem que qualquer pessoa entre em um grupo sem precisar de um convite direto.

Todos os endpoints desta seção requerem autenticação.

---

### 6.1 Gerar token de acesso

| Campo         | Valor                                    |
|---------------|------------------------------------------|
| **Método**    | `POST`                                   |
| **Rota**      | `/api/grupos/{grupoId}/tokens`           |
| **Autenticação** | **Sim** (somente admin do grupo)      |

**Descrição:** Gera um novo código de acesso para o grupo. Tokens anteriores são automaticamente revogados na geração de um novo. Apenas administradores podem gerar tokens.

#### Parâmetros de Rota

| Parâmetro | Tipo   | Descrição                  |
|-----------|--------|----------------------------|
| `grupoId` | `guid` | Identificador único do grupo |

#### Body da Requisição

```json
{
  "expiracaoHoras": 24,
  "limiteUsos": 10
}
```

| Campo           | Tipo       | Obrigatório | Descrição                                                       |
|-----------------|------------|-------------|-----------------------------------------------------------------|
| `expiracaoHoras`| `integer?` | Não         | Horas até o token expirar. `null` para sem expiração definida  |
| `limiteUsos`    | `integer?` | Não         | Número máximo de usos. `null` para usos ilimitados             |

#### Resposta de Sucesso — `201 Created`

```json
{
  "grupoTokenID": 3,
  "grupoID": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
  "codigo": "XKJP-9QRT",
  "dataCriacao": "2026-03-23T14:00:00Z",
  "dataExpiracao": "2026-03-24T14:00:00Z",
  "ativo": true,
  "usos": 0,
  "limiteUsos": 10
}
```

| Campo           | Tipo        | Descrição                                      |
|-----------------|-------------|------------------------------------------------|
| `grupoTokenID`  | `integer`   | Identificador único do token                   |
| `grupoID`       | `guid`      | ID do grupo ao qual o token pertence           |
| `codigo`        | `string`    | Código de acesso a ser compartilhado           |
| `dataCriacao`   | `datetime`  | Data e hora de criação do token                |
| `dataExpiracao` | `datetime`  | Data e hora de expiração                       |
| `ativo`         | `boolean`   | `true` enquanto o token pode ser utilizado     |
| `usos`          | `integer`   | Quantidade de vezes que o token foi utilizado  |
| `limiteUsos`    | `integer?`  | Limite máximo de usos (`null` = ilimitado)     |

#### Códigos de Status

| Código | Quando ocorre                                    |
|--------|--------------------------------------------------|
| `201`  | Token gerado com sucesso                         |
| `401`  | Token de acesso ausente ou inválido              |
| `403`  | Usuário não é administrador do grupo             |
| `404`  | Grupo não encontrado                             |

---

### 6.2 Obter token ativo do grupo

| Campo         | Valor                                         |
|---------------|-----------------------------------------------|
| **Método**    | `GET`                                         |
| **Rota**      | `/api/grupos/{grupoId}/tokens/ativo`          |
| **Autenticação** | **Sim** (somente admin do grupo)           |

**Descrição:** Retorna o token de acesso atualmente ativo do grupo. Apenas administradores podem consultar.

#### Parâmetros de Rota

| Parâmetro | Tipo   | Descrição                  |
|-----------|--------|----------------------------|
| `grupoId` | `guid` | Identificador único do grupo |

#### Body da Requisição

Nenhum.

#### Resposta de Sucesso — `200 OK`

```json
{
  "grupoTokenID": 3,
  "grupoID": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
  "codigo": "XKJP-9QRT",
  "dataCriacao": "2026-03-23T14:00:00Z",
  "dataExpiracao": "2026-03-24T14:00:00Z",
  "ativo": true,
  "usos": 2,
  "limiteUsos": 10
}
```

#### Códigos de Status

| Código | Quando ocorre                                         |
|--------|-------------------------------------------------------|
| `200`  | Token ativo encontrado e retornado                    |
| `401`  | Token de acesso ausente ou inválido                   |
| `403`  | Usuário não é administrador do grupo                  |
| `404`  | Nenhum token ativo encontrado para este grupo         |

---

### 6.3 Revogar tokens do grupo

| Campo         | Valor                                    |
|---------------|------------------------------------------|
| **Método**    | `DELETE`                                 |
| **Rota**      | `/api/grupos/{grupoId}/tokens`           |
| **Autenticação** | **Sim** (somente admin do grupo)      |

**Descrição:** Revoga todos os tokens de acesso ativos do grupo, impedindo novas entradas por código. Apenas administradores podem revogar.

#### Parâmetros de Rota

| Parâmetro | Tipo   | Descrição                  |
|-----------|--------|----------------------------|
| `grupoId` | `guid` | Identificador único do grupo |

#### Body da Requisição

Nenhum.

#### Resposta de Sucesso — `204 No Content`

Sem corpo.

#### Códigos de Status

| Código | Quando ocorre                                    |
|--------|--------------------------------------------------|
| `204`  | Tokens revogados com sucesso                     |
| `401`  | Token de acesso ausente ou inválido              |
| `403`  | Usuário não é administrador do grupo             |
| `404`  | Grupo não encontrado                             |

---

### 6.4 Entrar em grupo com código

| Campo         | Valor                       |
|---------------|-----------------------------|
| **Método**    | `POST`                      |
| **Rota**      | `/api/grupos/entrar`        |
| **Autenticação** | **Sim**                  |

**Descrição:** Permite que o usuário entre em um grupo informando um código de acesso válido, sem precisar de convite.

#### Body da Requisição

```json
{
  "codigo": "XKJP-9QRT"
}
```

| Campo    | Tipo     | Obrigatório | Descrição                           |
|----------|----------|-------------|-------------------------------------|
| `codigo` | `string` | Sim         | Código de acesso fornecido pelo admin do grupo |

#### Resposta de Sucesso — `200 OK`

```json
{
  "grupoID": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
  "grupoNome": "Célula Norte",
  "mensagem": "Você entrou no grupo com sucesso."
}
```

| Campo      | Tipo     | Descrição                                  |
|------------|----------|--------------------------------------------|
| `grupoID`  | `guid`   | ID do grupo que o usuário ingressou        |
| `grupoNome`| `string` | Nome do grupo                              |
| `mensagem` | `string` | Mensagem de confirmação                    |

#### Códigos de Status

| Código | Quando ocorre                                                        |
|--------|----------------------------------------------------------------------|
| `200`  | Usuário adicionado ao grupo com sucesso                              |
| `400`  | Código inválido, expirado, sem usos disponíveis ou já é membro       |
| `401`  | Token de acesso ausente ou inválido                                  |
| `404`  | Nenhum grupo encontrado para o código informado                      |

---

## 7. Notificações

**Base path:** `/api/notificacoes`

Todos os endpoints desta seção requerem autenticação.

---

### 7.1 Listar notificações

| Campo         | Valor                    |
|---------------|--------------------------|
| **Método**    | `GET`                    |
| **Rota**      | `/api/notificacoes`      |
| **Autenticação** | **Sim**               |

**Descrição:** Lista as notificações do usuário autenticado com suporte a paginação. Retorna também um resumo com o total e quantidade de não lidas.

#### Parâmetros de Query

| Parâmetro      | Tipo      | Padrão | Descrição                                  |
|----------------|-----------|--------|--------------------------------------------|
| `pagina`       | `integer` | `1`    | Número da página (1-based)                 |
| `tamanhoPagina`| `integer` | `20`   | Quantidade de itens por página             |

**Exemplo de requisição:** `GET /api/notificacoes?pagina=1&tamanhoPagina=10`

#### Body da Requisição

Nenhum.

#### Resposta de Sucesso — `200 OK`

```json
{
  "total": 15,
  "naoLidas": 3,
  "notificacoes": [
    {
      "notificacaoID": 101,
      "tipo": "Convite",
      "titulo": "Você recebeu um convite",
      "mensagem": "João da Silva convidou você para o grupo Célula Norte.",
      "referenciaID": "7",
      "referenciaTipo": "Convite",
      "lida": false,
      "dataCriacao": "2026-03-23T16:00:00Z"
    },
    {
      "notificacaoID": 98,
      "tipo": "Grupo",
      "titulo": "Novo membro no grupo",
      "mensagem": "Maria Souza entrou no grupo Célula Norte.",
      "referenciaID": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
      "referenciaTipo": "Grupo",
      "lida": true,
      "dataCriacao": "2026-03-22T10:00:00Z"
    }
  ]
}
```

| Campo           | Tipo                      | Descrição                                               |
|-----------------|---------------------------|---------------------------------------------------------|
| `total`         | `integer`                 | Total de notificações do usuário (considerando a página) |
| `naoLidas`      | `integer`                 | Quantidade de notificações não lidas                    |
| `notificacoes`  | `NotificacaoResponse[]`   | Lista de notificações da página atual                   |

**Objeto `NotificacaoResponse`:**

| Campo           | Tipo        | Descrição                                                     |
|-----------------|-------------|---------------------------------------------------------------|
| `notificacaoID` | `integer`   | Identificador único da notificação                            |
| `tipo`          | `string`    | Categoria da notificação (ex.: `Convite`, `Grupo`)            |
| `titulo`        | `string`    | Título resumido da notificação                                |
| `mensagem`      | `string?`   | Texto completo da notificação (pode ser `null`)               |
| `referenciaID`  | `string?`   | ID do recurso relacionado (ex.: ID do convite ou do grupo)    |
| `referenciaTipo`| `string?`   | Tipo do recurso referenciado (ex.: `Convite`, `Grupo`)        |
| `lida`          | `boolean`   | `true` se a notificação já foi marcada como lida              |
| `dataCriacao`   | `datetime`  | Data e hora em que a notificação foi gerada                   |

#### Códigos de Status

| Código | Quando ocorre                                     |
|--------|---------------------------------------------------|
| `200`  | Lista retornada com sucesso                       |
| `400`  | Parâmetros de paginação inválidos (ex.: página 0) |
| `401`  | Token de acesso ausente ou inválido               |

---

### 7.2 Marcar notificação como lida

| Campo         | Valor                                         |
|---------------|-----------------------------------------------|
| **Método**    | `PUT`                                         |
| **Rota**      | `/api/notificacoes/{notificacaoId}/lida`      |
| **Autenticação** | **Sim**                                    |

**Descrição:** Marca uma notificação específica como lida. Apenas o dono da notificação pode realizar esta operação.

#### Parâmetros de Rota

| Parâmetro       | Tipo      | Descrição                        |
|-----------------|-----------|----------------------------------|
| `notificacaoId` | `integer` | Identificador único da notificação |

#### Body da Requisição

Nenhum.

#### Resposta de Sucesso — `204 No Content`

Sem corpo.

#### Códigos de Status

| Código | Quando ocorre                                           |
|--------|---------------------------------------------------------|
| `204`  | Notificação marcada como lida com sucesso               |
| `401`  | Token de acesso ausente ou inválido                     |
| `403`  | A notificação não pertence ao usuário autenticado       |
| `404`  | Notificação não encontrada                              |

---

### 7.3 Marcar todas as notificações como lidas

| Campo         | Valor                          |
|---------------|--------------------------------|
| **Método**    | `PUT`                          |
| **Rota**      | `/api/notificacoes/lidas`      |
| **Autenticação** | **Sim**                     |

**Descrição:** Marca todas as notificações do usuário autenticado como lidas em uma única operação.

#### Body da Requisição

Nenhum.

#### Resposta de Sucesso — `204 No Content`

Sem corpo.

#### Códigos de Status

| Código | Quando ocorre                             |
|--------|-------------------------------------------|
| `204`  | Todas as notificações marcadas como lidas |
| `401`  | Token de acesso ausente ou inválido       |

---

### 7.4 Deletar notificação

| Campo         | Valor                                    |
|---------------|------------------------------------------|
| **Método**    | `DELETE`                                 |
| **Rota**      | `/api/notificacoes/{notificacaoId}`      |
| **Autenticação** | **Sim**                               |

**Descrição:** Remove permanentemente uma notificação específica do usuário. Apenas o dono da notificação pode deletá-la.

#### Parâmetros de Rota

| Parâmetro       | Tipo      | Descrição                        |
|-----------------|-----------|----------------------------------|
| `notificacaoId` | `integer` | Identificador único da notificação |

#### Body da Requisição

Nenhum.

#### Resposta de Sucesso — `204 No Content`

Sem corpo.

#### Códigos de Status

| Código | Quando ocorre                                      |
|--------|----------------------------------------------------|
| `204`  | Notificação deletada com sucesso                   |
| `401`  | Token de acesso ausente ou inválido                |
| `403`  | A notificação não pertence ao usuário autenticado  |
| `404`  | Notificação não encontrada                         |

---

## Apêndice — Resumo de Rotas

| Método   | Rota                                             | Autenticação     | Descrição                                     |
|----------|--------------------------------------------------|------------------|-----------------------------------------------|
| `POST`   | `/api/auth/registro`                             | Não              | Registrar novo usuário                        |
| `POST`   | `/api/auth/login`                                | Não              | Autenticar usuário                            |
| `POST`   | `/api/auth/refresh`                              | Não              | Renovar access token                          |
| `POST`   | `/api/auth/logout`                               | Sim              | Encerrar sessão                               |
| `GET`    | `/api/perfil`                                    | Sim              | Obter perfil do usuário autenticado           |
| `PUT`    | `/api/perfil`                                    | Sim              | Atualizar nome do usuário                     |
| `POST`   | `/api/grupos`                                    | Sim              | Criar grupo                                   |
| `GET`    | `/api/grupos`                                    | Sim              | Listar grupos do usuário                      |
| `GET`    | `/api/grupos/{grupoId}`                          | Sim              | Obter detalhes de um grupo                    |
| `PUT`    | `/api/grupos/{grupoId}`                          | Sim (admin)      | Atualizar grupo                               |
| `DELETE` | `/api/grupos/{grupoId}`                          | Sim (criador)    | Deletar grupo                                 |
| `GET`    | `/api/grupos/{grupoId}/membros`                  | Sim              | Listar membros do grupo                       |
| `DELETE` | `/api/grupos/{grupoId}/membros/me`               | Sim              | Sair do grupo                                 |
| `DELETE` | `/api/grupos/{grupoId}/membros/{membroId}`       | Sim (admin)      | Remover membro do grupo                       |
| `POST`   | `/api/grupos/{grupoId}/convites`                 | Sim (admin)      | Enviar convite por e-mail                     |
| `GET`    | `/api/grupos/{grupoId}/convites`                 | Sim (admin)      | Listar convites do grupo                      |
| `GET`    | `/api/convites`                                  | Sim              | Listar convites pendentes do usuário          |
| `PUT`    | `/api/convites/{conviteId}`                      | Sim              | Aceitar ou recusar convite                    |
| `DELETE` | `/api/convites/{conviteId}`                      | Sim (admin)      | Cancelar convite pendente                     |
| `POST`   | `/api/grupos/{grupoId}/tokens`                   | Sim (admin)      | Gerar token de acesso                         |
| `GET`    | `/api/grupos/{grupoId}/tokens/ativo`             | Sim (admin)      | Obter token ativo do grupo                    |
| `DELETE` | `/api/grupos/{grupoId}/tokens`                   | Sim (admin)      | Revogar tokens do grupo                       |
| `POST`   | `/api/grupos/entrar`                             | Sim              | Entrar em grupo com código                    |
| `GET`    | `/api/notificacoes`                              | Sim              | Listar notificações com paginação             |
| `PUT`    | `/api/notificacoes/{notificacaoId}/lida`         | Sim              | Marcar notificação como lida                  |
| `PUT`    | `/api/notificacoes/lidas`                        | Sim              | Marcar todas as notificações como lidas       |
| `DELETE` | `/api/notificacoes/{notificacaoId}`              | Sim              | Deletar notificação                           |
