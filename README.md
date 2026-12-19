# Clean Catalog

Catálogo de produtos de uma papelaria em .NET, com um site e uma API que usam as mesmas regras e o mesmo banco.

- **Duas entradas, uma regra só.** O site e a API chamam os mesmos casos de uso, então nada é validado de dois jeitos.
- **Cada um faz o que pode.** Visitantes veem os produtos, quem entra cadastra e altera, e só o administrador apaga.
- **Sem bibliotecas mágicas.** Os comandos e consultas (CQRS) são classes simples, fáceis de seguir no editor.
- **Testado de verdade.** 64 testes na API e no site, com SQL Server real e 100% de cobertura. Abaixo disso o build falha.

![O catálogo no computador e no celular](docs/screen.jpg)

## Arquitetura

Clean Architecture: as dependências apontam sempre para o domínio, que não conhece banco nem web.

```mermaid
flowchart LR
    Pessoa([Navegador]) -->|login com cookie| Web[Web, ASP.NET Core MVC]
    Cliente([Cliente da API]) -->|login com token| Api[Api]
    Web --> App[Application]
    Api --> App
    App --> Dominio[Domain]
    Infra[Infrastructure] -.->|implementa os contratos| App
    Infra -->|Entity Framework Core| Banco[(SQL Server)]
```

Um comando passa pelo domínio. Uma consulta vai direto das tabelas para a tela.

```mermaid
sequenceDiagram
    participant C as Controller
    participant H as Handler
    participant D as Domain
    participant B as SQL Server
    C->>H: CreateProduct
    H->>B: a categoria existe?
    H->>D: new Product(...), que confere as regras
    H->>B: grava
    H-->>C: id do produto
    C->>H: FindProduct
    H->>B: lê só o que a tela mostra
    H-->>C: ProductDto
```

```mermaid
erDiagram
    Categories ||--o{ Products : agrupa
    AspNetUsers ||--o{ AspNetUserRoles : tem
    AspNetRoles ||--o{ AspNetUserRoles : define
    Categories {
        int Id PK
        nvarchar Name
    }
    Products {
        int Id PK
        int CategoryId FK
        nvarchar Name
        nvarchar Description
        decimal Price
        int Stock
        nvarchar Image
    }
```

| Projeto | Conteúdo |
|---|---|
| `CleanCatalog.Domain` | Produto e categoria, com as regras, e o contrato do repositório |
| `CleanCatalog.Application` | Comandos, consultas e os dados que entram e saem |
| `CleanCatalog.Infrastructure` | Banco, migrações e contas de usuário |
| `CleanCatalog.Api` | Endpoints, tokens e Swagger |
| `CleanCatalog.Web` | Páginas, estilo e imagens |
| `CleanCatalog.Tests` | Testes do domínio, da API e do site |

## Tecnologias

| Tecnologia | Uso |
|---|---|
| .NET 10 e C# 14 | Base da aplicação |
| ASP.NET Core MVC e Razor | Site e API |
| ASP.NET Core Identity | Contas, permissões e bloqueio após cinco senhas erradas |
| JWT | Login da API |
| Entity Framework Core | Acesso ao banco e migrações |
| SQL Server 2022 | Banco |
| Swagger | Documentação da API |
| xUnit, Testcontainers e Coverlet | Testes com SQL Server real e cobertura |
| Docker Compose | Ambiente completo |
| GitHub Actions | Testes a cada envio |

## Rodar

Precisa apenas do Docker.

```bash
docker compose up --build
```

| Endereço | O que é |
|---|---|
| http://localhost:8080 | Site |
| http://localhost:8081 | API, com Swagger |

A conta de administrador é `admin@localhost`, com a senha `Local-admin-1`. Ela só vale para o seu computador. Para mudar senhas e portas, copie `.env.example` para `.env`.

Para programar com o site e a API fora do Docker, com .NET 10:

```bash
docker compose up database --wait
dotnet run --project src/CleanCatalog.Api
dotnet run --project src/CleanCatalog.Web
```

Nesse caso eles abrem em http://localhost:8082 (API) e http://localhost:8083 (site).

## Endpoints

| Método | Caminho | O que faz |
|---|---|---|
| `POST` | `/api/token/loginuser` | Troca e-mail e senha por um token de 10 minutos |
| `POST` | `/api/token/createuser` | Cadastra outro usuário |
| `GET` | `/api/products` e `/api/categories` | Lista |
| `GET` | `/api/products/{id}` e `/api/categories/{id}` | Mostra um |
| `POST` | `/api/products` e `/api/categories` | Cria |
| `PUT` | `/api/products/{id}` e `/api/categories/{id}` | Altera |
| `DELETE` | `/api/products/{id}` e `/api/categories/{id}` | Apaga, só para administradores |

```bash
API=http://localhost:8081/api
TOKEN=$(curl -s $API/token/loginuser -H 'Content-Type: application/json' \
  -d '{"email":"admin@localhost","password":"Local-admin-1"}' | sed 's/.*"token":"\([^"]*\)".*/\1/')

curl $API/products -H 'Content-Type: application/json' -H "Authorization: Bearer $TOKEN" \
  -d '{"name":"Lápis","description":"Lápis preto número 2","price":1.5,"stock":200,"categoryId":1}'
curl $API/products -H "Authorization: Bearer $TOKEN"
```

## Testes

```bash
dotnet test
```

Precisa do .NET 10 e do Docker ligado, porque os testes sobem um SQL Server.
