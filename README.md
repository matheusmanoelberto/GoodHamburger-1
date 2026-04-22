````md
# Good Hamburger 🍔

Sistema desenvolvido para registrar e gerenciar pedidos da lanchonete **Good Hamburger**, com foco em:

- Clean Architecture
- Domain-Driven Design (DDD)
- Separação de responsabilidades
- API REST + Frontend em Blazor

---

# 🏗️ Arquitetura

```mermaid
graph TD
    WEB[Blazor Web] --> API[GoodHamburger.Api]

    API --> APP[Application Layer]
    APP --> DOMAIN[Domain Layer]

    APP --> REPO[Interfaces]
    INFRA[Infrastructure Layer] --> REPO
    INFRA --> DB[(Database)]
```
````

---

# 🔄 Fluxo do Pedido

```mermaid
sequenceDiagram
    participant UI as Blazor UI
    participant API as API
    participant APP as Application
    participant DOMAIN as Domain
    participant INFRA as Infrastructure

    UI->>API: POST /pedidos/pre-visualizar
    API->>APP: PreVisualizarPedidoUseCase
    APP->>DOMAIN: Criar Pedido (memória)
    DOMAIN->>DOMAIN: Validar + Calcular
    APP-->>API: Resumo

    UI->>API: POST /pedidos
    API->>APP: CriarPedidoUseCase
    APP->>DOMAIN: Criar Pedido
    APP->>INFRA: Persistir
    INFRA-->>APP: OK
    API-->>UI: 201 Created
```

---

# 🧠 Regras de Negócio

```mermaid
flowchart TD
    A[Pedido criado] --> B{Tem sanduíche?}

    B -->|Não| F[Sem desconto]
    B -->|Sim| C{Tem batata?}

    C -->|Sim| D{Tem refrigerante?}
    C -->|Não| E{Tem refrigerante?}

    D -->|Sim| G[20% desconto]
    D -->|Não| H[10% desconto]

    E -->|Sim| I[15% desconto]
    E -->|Não| F
```

---

# 📦 Estrutura do Projeto

```mermaid
graph TD
    ROOT[GoodHamburger]

    ROOT --> BACKEND
    ROOT --> WEB

    BACKEND --> API
    BACKEND --> APP
    BACKEND --> DOMAIN
    BACKEND --> INFRA

    WEB --> BLAZOR[Blazor Web]
```

---

# 🌐 Comunicação Web → API

```mermaid
graph LR
    UI[Blazor Pages] --> SERVICE[PedidoService]
    SERVICE --> HTTP[HttpClient]
    HTTP --> API[ASP.NET API]

    API --> RESPONSE[Response]
    RESPONSE --> UI
```

---

# 🧱 Domínio

```mermaid
classDiagram
    class Pedido {
        +Guid Id
        +StatusPedido Status
        +List<PedidoItem> Itens
        +Atualizar()
        +RemoverItem()
        +Finalizar()
        +CalcularSubtotal()
        +CalcularDesconto()
        +CalcularTotal()
    }

    class PedidoItem {
        +Guid Id
        +Guid ItemCardapioId
        +string NomeItem
        +TipoCategoria Categoria
        +decimal PrecoUnitario
    }
```

---

# 📌 Regras do Sistema

## Cardápio

### Sanduíches

- X Burger — R$ 5,00
- X Egg — R$ 4,50
- X Bacon — R$ 7,00

### Acompanhamentos

- Batata frita — R$ 2,00
- Refrigerante — R$ 2,50

---

## Regras de Desconto

- Sanduíche + batata + refrigerante → **20%**
- Sanduíche + refrigerante → **15%**
- Sanduíche + batata → **10%**

---

## Validações

- Pedido deve conter ao menos um item
- Máximo 1 item por categoria
- Pedido finalizado não pode ser alterado
- Erros retornam mensagens claras

---

# 🔌 Endpoints

## Cardápio

- GET `/api/cardapio`

## Pedidos

- POST `/api/pedidos`
- POST `/api/pedidos/pre-visualizar`
- GET `/api/pedidos`
- GET `/api/pedidos/{id}`
- PUT `/api/pedidos/{id}`
- DELETE `/api/pedidos/{pedidoId}/itens/{pedidoItemId}`
- PATCH `/api/pedidos/{id}/finalizar`
- DELETE `/api/pedidos/{id}`

---

# 📥 Exemplo de requisição

```json
{
  "itensIds": ["guid-sanduiche", "guid-batata", "guid-refrigerante"]
}
```

---

# 📤 Exemplo de resposta

```json
{
  "id": "guid",
  "status": "EmEdicao",
  "itens": [
    {
      "id": "guid",
      "nomeItem": "X Burger",
      "categoria": "Sanduiche",
      "precoUnitario": 5.0
    }
  ],
  "subtotal": 7.0,
  "percentualDesconto": 10,
  "valorDesconto": 0.7,
  "total": 6.3
}
```

---

# ⚙️ Como executar

```bash
dotnet restore
dotnet build
dotnet run --project backend/GoodHamburger.Api
dotnet run --project web/GoodHamburger.Web
```

---

# 🧪 Testes

```bash
dotnet test backend/GoodHamburger.Tests
```
