# AGENTS.md — regras para agentes de IA

## Projeto

API .NET 10 (ASP.NET Core + EF Core/PostgreSQL + Identity/JWT) para cadastros administrativos, colaboradores e reembolsos,
mais um worker de e-mails (RabbitMQ + SMTP). Arquitetura em camadas: `Domain`, `Application`, `InfraData`, `Infrastructure`,
`InfraFramework`, `Contracts`, `API`, `EmailWorker`.

## Comandos

```bash
dotnet build FactoryControll.slnx                       # DEVE terminar com 0 avisos (warnings são erros)
dotnet test --project tests/FactoryControll.UnitTests
FACTORYCONTROLL_TESTES_POSTGRES="Host=localhost;Port=5432;Username=postgres;Password=postgres" \
  dotnet test --project tests/FactoryControll.IntegrationTests   # sem a variável, usa Testcontainers (Docker)
docker compose up -d                                    # Postgres, RabbitMQ e Mailpit locais
dotnet tool restore && dotnet tool run dotnet-ef migrations add <Nome> \
  --project src/FactoryControll.InfraData --startup-project src/FactoryControll.InfraData --output-dir Migrations
```

## Arquivos de referência

- CRUD simples: `src/FactoryControll.API/Features/Administracao/Cargos/*`.
- CRUD com regra: `src/FactoryControll.Application/Colaboradores/Services/ColaboradorService.cs`.
- Fluxo próprio com escopo por usuário: `src/FactoryControll.API/Features/Reembolsos/ReembolsosController.cs`
  + `src/FactoryControll.Application/Reembolsos/Services/ReembolsoService.cs`.
- Testes de integração: `tests/FactoryControll.IntegrationTests/Cenarios/CargosTests.cs`.

<!-- ai-patterns:inicio · bloco sincronizado de igor-rizzi/ai-patterns: não edite entre os marcadores, altere no ai-patterns -->
## Padrão de desenvolvimento

Este arquivo é lido automaticamente por agentes de código (Claude Code, Codex, Copilot, Cursor etc.).
A referência completa, com o porquê de cada regra, está em [`docs/padroes-de-desenvolvimento.md`](docs/padroes-de-desenvolvimento.md).
**Em caso de conflito, o documento de padrões prevalece.** O documento e este bloco vêm do repositório `igor-rizzi/ai-patterns`:
para mudar uma regra, altere lá, nunca só a cópia deste projeto. As seções fora deste bloco são do projeto.

## Regras obrigatórias

### Arquitetura
- `Domain` não referencia nada. `Application` só referencia `Domain`/`InfraFramework` (nada de EF, Identity, RabbitMQ, ASP.NET).
- Controllers falam **apenas** com serviços da Application. Nunca injete `DbContext`, `UserManager` ou repositório em controller.
- Regra de negócio fica no **domínio** (invariantes) ou na **Application** (regras que dependem de dados, escopo do usuário, transações). Nunca na API.
- Repositórios devolvem dados materializados, **nunca `IQueryable`**.
- Registro de DI **por convenção**: implemente `IScopedDependency` (padrão) ou `ISingletonDependency`. Não adicione `AddScoped` manual para serviços da aplicação.
- Pastas na Application, Infrastructure e workers: cada feature/assunto, **inclusive `Common/`**, separa os arquivos em `Interfaces/`, `Models/` e `Services/`.
  Outros tipos ficam em pasta com o nome do tipo (`Constantes/`, `Excecoes/`). Interface **nunca** na mesma pasta da implementação. O `namespace` acompanha a pasta.

### Código
- Domínio em português, termos técnicos em inglês (`Repository`, `Controller`, `Request`, `Options`).
- Entidades com setters `private`; altere por métodos de domínio. Tamanhos máximos como constantes da entidade.
- `namespace` com escopo de arquivo, um tipo por arquivo (exceto `*Contratos.cs` e `Comandos*.cs`), classes `sealed`, implementações de infraestrutura `internal`.
- Todo I/O é `async` e repassa `CancellationToken`. Hora atual via `TimeProvider`. Datas de calendário com `DateOnly`.
- `#region` é permitido somente se todo o conteúdo corresponder ao nome (ex.: `#region Private Methods` só com métodos privados).
- Logs com `[LoggerMessage]`; nunca registre senhas, tokens ou conteúdo de arquivos.
- Versões de pacotes só em `Directory.Packages.props`. Não use AutoMapper, MediatR, FluentAssertions, MassTransit, Moq nem EF InMemory.

### API
- CRUD: herde `CrudController<TEntity, TRequest, TResponse>` e crie `Contratos`, `<Entidade>Mapper` (`ICrudMapper`) e `RequestValidator` em `Features/<Area>/<Recurso>/`.
- Rotas `api/<recursos-no-plural-kebab-case>`; POST → 201 + Location; DELETE → 204; ações de negócio → `POST /{id}/<acao>`.
- Request e Response separados; **nunca** exponha ou receba entidades. Mapeamento manual.
- Validação de entrada só com FluentValidation (o filtro global já executa). Sem `try/catch` nem `if (!ModelState.IsValid)` em controller.
- Erros: lance `ValidacaoException` (400), `NaoEncontradoException` (404), `ConflitoException` (409), `AcessoNegadoException` (403) ou `RegraDeNegocioException` (422). O tratador global gera o ProblemDetails.
- Todo endpoint tem `[Authorize(Policy = Permissoes.X)]`; anônimo só com `[AllowAnonymous]` explícito e justificado. Use as constantes `Permissoes`, `Perfis` e `TiposDeClaim`.
- Recurso que o usuário não pode ver responde 404 (não 403).

### Segurança
- Nunca versione segredos (chave JWT, senhas). Use `dotnet user-secrets` ou variáveis de ambiente. `appsettings.json` não tem segredos.
- A API nunca recebe, gera ou envia senha por e-mail: acesso por convite/link com token.
- Texto do usuário em HTML sempre com `WebUtility.HtmlEncode`. Uploads com lista de tipos e tamanho máximo.

### Testes
- Comportamento novo ou bug corrigido **exige teste**. Para bug, escreva o teste que falha antes da correção.
- Testes de integração usam a API real (`WebApplicationFactory`) e PostgreSQL real. Crie dados pela API (`ApiTestBase`). Não use mocks de repositório/DbContext.
- Nunca apague, ignore (`Skip`) ou enfraqueça um teste para fazer o build passar.

## Antes de dizer "pronto"
1. Build da solução (seção "Comandos") com **0 avisos**.
2. Testes unitários **e** de integração verdes, executados nesta sessão (mostre o resumo).
3. Migration gerada e o SQL revisado, se o modelo mudou.
4. `.http` e README atualizados se o contrato mudou. Mudança de padrão é feita no `igor-rizzi/ai-patterns`.
5. Relate claramente o que **não** foi verificado.

## Receitas
Veja a seção 16 de [`docs/padroes-de-desenvolvimento.md`](docs/padroes-de-desenvolvimento.md):
novo cadastro, cadastro com regra, nova permissão, nova integração externa.
Use como modelo os arquivos listados em "Arquivos de referência" neste `AGENTS.md`.
<!-- ai-patterns:fim -->
