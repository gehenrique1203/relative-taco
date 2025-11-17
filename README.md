# Collexa - MVP

Bem-vindo ao Collexa! Esta é a implementação do Produto Mínimo Viável (MVP) de uma aplicação multiplataforma para gerenciamento de coleções.

Este MVP foi construído com foco na simplicidade e na rapidez de desenvolvimento, estabelecendo uma base sólida para futuras expansões.

## Arquitetura

O projeto utiliza os princípios da **Clean Architecture** para garantir uma separação clara de responsabilidades, facilitando a manutenção, testabilidade e escalabilidade.

A solução está dividida nas seguintes camadas:

-   `src/Core/Collexa.Domain`: Contém as entidades principais da aplicação (ex: `Collection`, `Item`) e a lógica de negócio central que é independente de qualquer framework.
-   `src/Core/Collexa.Application`: Orquestra o fluxo de dados e a lógica de negócio. Em uma expansão futura, conteria os casos de uso (use cases) da aplicação.
-   `src/Infrastructure/Collexa.Infrastructure`: Lida com as preocupações externas, como o acesso ao banco de dados. É aqui que o Entity Framework Core e o `ApplicationDbContext` estão configurados.
-   `src/Presentation/Collexa.API`: A camada de apresentação do backend, construída como uma API RESTful com ASP.NET Core. Ela expõe os endpoints para o frontend consumir.
-   `src/Presentation/Collexa.Web`: A camada de apresentação do frontend, construída com Blazor WebAssembly.

## Decisões Técnicas do MVP

Para acelerar o desenvolvimento inicial, foram tomadas as seguintes decisões:

-   **Banco de Dados:** **SQLite**. Foi escolhido por sua simplicidade e por não exigir a configuração de um servidor de banco de dados externo. O projeto cria um arquivo `collexa.db` na pasta da API. A migração para um banco de dados mais robusto como o Azure SQL é um passo futuro natural.
-   **Autenticação:** **ASP.NET Core Identity com JWT local**. Em vez de configurar um serviço externo como o Azure AD B2C, foi implementado um sistema de autenticação local baseado em tokens JWT. Isso é suficiente para o MVP e pode ser facilmente substituído no futuro.
-   **Funcionalidades Adiadas:** Sincronização offline, upload de arquivos, aplicativo móvel (.NET MAUI) e compartilhamento de coleções foram intencionalmente deixados de fora para focar no fluxo principal do usuário.

## Como Executar o Projeto

**Pré-requisitos:**
*   [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
*   Um editor de código como Visual Studio ou VS Code.
*   (Opcional, mas recomendado) Ferramenta de linha de comando do EF Core: `dotnet tool install --global dotnet-ef`

### 1. Iniciar o Backend (API)

Abra um terminal e siga os passos:

```bash
# Navegue até a pasta do projeto da API
cd src/Presentation/Collexa.API

# O comando a seguir criará o banco de dados SQLite e aplicará as tabelas.
# Ele só é necessário na primeira vez ou quando o modelo de dados mudar.
dotnet ef database update

# Inicie o servidor da API
dotnet run
```
Por padrão, a API será executada em `http://localhost:5000` (ou similar). Anote a URL, pois você precisará dela para o frontend.

### 2. Iniciar o Frontend (Blazor)

Abra um **novo terminal** e siga os passos:

```bash
# Navegue até a pasta do projeto Blazor
cd src/Presentation/Collexa.Web
```

**Importante:** Antes de iniciar, verifique o arquivo `src/Presentation/Collexa.Web/Program.cs`. A linha `builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri("http://localhost:5000") });` deve conter a URL correta da sua API.

```bash
# Inicie a aplicação Blazor
dotnet run
```
A aplicação Blazor será executada em uma porta diferente. Abra seu navegador e navegue até a URL fornecida no terminal (ex: `http://localhost:5200`).

Agora você pode registrar um novo usuário, fazer login e começar a criar coleções!

## Próximos Passos

Esta base de código está pronta para ser expandida. Aqui estão algumas sugestões:

1.  **CRUD de Itens e Campos:** Implementar a UI para adicionar/editar/remover itens e campos customizados dentro de uma coleção.
2.  **Migração para a Nuvem:** Migrar o banco de dados para o Azure SQL e hospedar a API e o cliente Blazor no Azure App Service.
3.  **Desenvolvimento Mobile:** Iniciar o desenvolvimento do aplicativo .NET MAUI, reutilizando a lógica do projeto `Collexa.Application`.
4.  **Upload de Arquivos:** Integrar o Azure Blob Storage para permitir o upload de imagens para os itens da coleção.
5.  **Refinar a UI:** Melhorar a experiência do usuário e o design da aplicação web.
