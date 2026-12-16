# FactoryControll.API

API de gestão de colaboradores e **reembolso de despesas**. Inclui cadastros administrativos (cargos, funções, tipos de despesa),
colaboradores, usuários com perfis e permissões, e o fluxo de reembolso (solicitação → aprovação/reprovação → pagamento).
Os e-mails (convite e recuperação de senha) são enviados por um worker separado, via RabbitMQ.

> 📐 **Padrão de desenvolvimento:** este repositório é a implementação de referência do nosso padrão de APIs .NET.
> Leia [`docs/padroes-de-desenvolvimento.md`](docs/padroes-de-desenvolvimento.md) antes de contribuir.
> Agentes de IA seguem o [`AGENTS.md`](AGENTS.md).
> O documento e os blocos de regras do `AGENTS.md`/`CLAUDE.md` vêm do repositório `igor-rizzi/ai-patterns` e são atualizados
> por PR automático (workflow `sincronizar-padroes`). Não edite as cópias: mude a regra no ai-patterns.

## Stack

.NET 10 (LTS) · ASP.NET Core · EF Core 10 + PostgreSQL · ASP.NET Core Identity + JWT · FluentValidation · RabbitMQ · MailKit · xUnit v3

## Arquitetura

| Projeto | Responsabilidade |
|---|---|
| `FactoryControll.Domain` | Entidades com regras de negócio (sem dependências). |
| `FactoryControll.Application` | Casos de uso, contratos de repositórios e serviços externos, permissões. |
| `FactoryControll.InfraData` | EF Core, repositórios, Unit of Work, Identity, migrations e seed. |
| `FactoryControll.Infrastructure` | Emissão de JWT e publicação de mensagens no RabbitMQ. |
| `FactoryControll.InfraFramework` | Utilitários técnicos (registro de DI por convenção, validação de CPF). |
| `FactoryControll.Contracts` | Mensagens e topologia de filas compartilhadas entre API e workers. |
| `FactoryControll.API` | Endpoints HTTP e composition root. |
| `FactoryControll.EmailWorker` | Consome a fila de e-mails e envia por SMTP (com retentativas e DLQ). |

## Como executar localmente

Pré-requisitos: [.NET SDK 10](https://dotnet.microsoft.com/download) e Docker.

```bash
docker compose up -d                                   # Postgres, RabbitMQ e Mailpit
dotnet run --project src/FactoryControll.API           # http://localhost:5137/swagger
dotnet run --project src/FactoryControll.EmailWorker   # em outro terminal
```

- Em Development, as migrations e o seed rodam na subida.
- O admin inicial é `admin@factorycontroll.local` / `Admin@Local123`. São credenciais **locais**, definidas em `appsettings.Development.json`.
- Os e-mails enviados aparecem no Mailpit: <http://localhost:8025>.
- Há exemplos de requisição em [`src/FactoryControll.API/FactoryControll.API.http`](src/FactoryControll.API/FactoryControll.API.http).

## Configuração

Valores sensíveis **não** ficam no repositório. Fora de Development, informe-os por variáveis de ambiente (separador `__`) ou por um cofre de segredos.
Em desenvolvimento, você também pode usar `dotnet user-secrets`.

| Chave | Obrigatória | Descrição |
|---|---|---|
| `ConnectionStrings:FactoryControllDbContext` | sim | Conexão PostgreSQL. |
| `Jwt:Chave` | sim | Chave HMAC com no mínimo 32 caracteres (a API não sobe sem ela). |
| `Jwt:Emissor`, `Jwt:Audiencia`, `Jwt:ExpiracaoEmMinutos` | não | Têm padrão no `appsettings.json`. |
| `FrontEnd:UrlDefinicaoSenha` | sim | Página do front que recebe `?email=&token=` para definir a senha. |
| `RabbitMQ:Host`, `Porta`, `Usuario`, `Senha`, `VirtualHost` | sim | Conexão com o broker (API e worker). |
| `Smtp:Host`, `Porta`, `Seguranca`, `Usuario`, `Senha`, `EmailRemetente` | sim (worker) | Servidor de e-mail. |
| `SeedAdmin:Email`, `SeedAdmin:Senha` | não | Cria o administrador inicial, se ainda não existir. |
| `Database:AplicarMigrationsNaInicializacao` | não | `true` só em dev/testes. Em produção, aplique as migrations no deploy. |
| `Cors:OrigensPermitidas` | não | Lista de origens do front-end. |
| `RateLimiting:Autenticacao:RequisicoesPorMinuto` | não | Limite por IP nos endpoints de autenticação (padrão 10). |

## Endpoints

Todas as rotas exigem `Authorization: Bearer <token>`, exceto as de autenticação e `/health`.
Erros seguem **ProblemDetails** (`application/problem+json`). Listagens aceitam `?pagina=1&tamanhoPagina=20` (máximo 100) e devolvem
`{ itens, total, pagina, tamanhoPagina, totalPaginas }`.

| Rota | Permissão |
|---|---|
| `POST /api/autenticacao/login` · `recuperar-senha` · `redefinir-senha` | pública (com rate limiting) |
| `GET/POST /api/cargos`, `GET/PUT/DELETE /api/cargos/{id}` | AcessoTotal |
| idem para `/api/funcoes`, `/api/tipos-despesa`, `/api/colaboradores`, `/api/usuarios` | AcessoTotal |
| `GET /api/reembolsos`, `GET /api/reembolsos/{id}`, `GET /api/reembolsos/{id}/comprovante` | Reembolso:Listar (colaborador vê só os próprios) |
| `POST /api/reembolsos` | Reembolso:Criar |
| `PUT /api/reembolsos/{id}` | Reembolso:Editar (apenas pendentes) |
| `DELETE /api/reembolsos/{id}` | Reembolso:Cancelar (apenas pendentes) |
| `POST /api/reembolsos/{id}/aprovar` · `/reprovar` | Reembolso:Aprovar |
| `POST /api/reembolsos/{id}/pagar` | AcessoTotal |
| `GET /health` | pública |

### Perfis

| Perfil | Permissões |
|---|---|
| Administrador | AcessoTotal |
| AnalistaFinanceiro | Reembolso:Listar, Reembolso:Visualizar, Reembolso:Aprovar, Relatorio:Visualizar |
| Colaborador | Reembolso:Listar, Reembolso:Criar, Reembolso:Editar, Reembolso:Cancelar |

### Acesso de novos usuários

Ao cadastrar um colaborador ou usuário, a API cria o acesso **sem senha** e envia um convite por e-mail. O link leva à página
`FrontEnd:UrlDefinicaoSenha`, onde o usuário define a própria senha (`POST /api/autenticacao/redefinir-senha`). O link vale 24 h.
"Esqueci minha senha" usa o mesmo fluxo. A conta é bloqueada por 15 minutos após 5 senhas erradas.

## Testes

```bash
dotnet test --project tests/FactoryControll.UnitTests
dotnet test --project tests/FactoryControll.IntegrationTests
```

Os testes de integração sobem a API real contra um PostgreSQL real. Por padrão usam Testcontainers (requer Docker).
Para usar um PostgreSQL já existente:

```bash
FACTORYCONTROLL_TESTES_POSTGRES="Host=localhost;Port=5432;Username=postgres;Password=postgres" \
  dotnet test --project tests/FactoryControll.IntegrationTests
```

## Migrations

```bash
dotnet tool restore
dotnet tool run dotnet-ef migrations add <Nome> --project src/FactoryControll.InfraData \
  --startup-project src/FactoryControll.InfraData --output-dir Migrations
dotnet tool run dotnet-ef migrations script <MigrationAnterior> --project src/FactoryControll.InfraData   # revise o SQL
```

## Pendências conhecidas

- **Refresh token** (`POST /api/autenticacao/refresh-token`), previsto na especificação do front-end, ainda não foi implementado.
- Ao mudar o perfil de um usuário, as permissões passam a valer no **próximo login** (o JWT emitido continua válido até expirar).
