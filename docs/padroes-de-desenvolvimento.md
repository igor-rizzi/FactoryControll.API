# Padrão de desenvolvimento — APIs .NET

Este documento é a **referência oficial** de arquitetura, código, segurança e testes dos nossos projetos de back-end .NET.
A implementação de referência é o [FactoryControll.API](https://github.com/igor-rizzi/FactoryControll.API): os exemplos deste
documento (`Reembolso`, `Colaborador`, `Cargo`...) vêm dele e, quando houver dúvida, o código dele mostra o padrão aplicado.

Ele vale igualmente para pessoas e para ferramentas de IA. Os agentes leem as regras resumidas em [`AGENTS.md`](../AGENTS.md),
que aponta para cá.

> **Fonte única:** este documento e o bloco de regras do `AGENTS.md` e do `CLAUDE.md` são mantidos no repositório
> [`igor-rizzi/ai-patterns`](https://github.com/igor-rizzi/ai-patterns) e sincronizados em cada projeto por um PR automático.
> **Não edite a cópia de um projeto:** altere no ai-patterns, e a mudança chega a todos os projetos.

> Palavras-chave: **DEVE** = obrigatório; **NÃO DEVE** = proibido; **DEVERIA** = recomendado, desvios precisam de justificativa no PR.

---

## Sumário

1. [Stack de referência](#1-stack-de-referência)
2. [Estrutura da solução](#2-estrutura-da-solução)
3. [Arquitetura em camadas](#3-arquitetura-em-camadas)
4. [Nomenclatura e estilo de código](#4-nomenclatura-e-estilo-de-código)
5. [Injeção de dependência por convenção](#5-injeção-de-dependência-por-convenção)
6. [Domínio](#6-domínio)
7. [Application (casos de uso)](#7-application-casos-de-uso)
8. [Persistência (EF Core)](#8-persistência-ef-core)
9. [API HTTP](#9-api-http)
10. [Validação: quem valida o quê](#10-validação-quem-valida-o-quê)
11. [Erros e códigos HTTP](#11-erros-e-códigos-http)
12. [Segurança](#12-segurança)
13. [Mensageria e workers](#13-mensageria-e-workers)
14. [Configuração e ambientes](#14-configuração-e-ambientes)
15. [Testes](#15-testes)
16. [Receitas passo a passo](#16-receitas-passo-a-passo)
17. [Dependências: aprovadas e a evitar](#17-dependências-aprovadas-e-a-evitar)
18. [Uso de IA no desenvolvimento](#18-uso-de-ia-no-desenvolvimento)
19. [Definition of Done (checklist de PR)](#19-definition-of-done-checklist-de-pr)
20. [Como iniciar um projeto novo com este padrão](#20-como-iniciar-um-projeto-novo-com-este-padrão)

---

## 1. Stack de referência

| Item | Padrão | Observação |
|---|---|---|
| Runtime | **.NET 10 (LTS)** | Use sempre uma versão LTS com suporte vigente. O .NET 9 (STS) perdeu suporte em 10/11/2026. |
| Web | ASP.NET Core (controllers) | Controllers + `[ApiController]`. |
| Banco | PostgreSQL + EF Core 10 (Npgsql) | Mapeamento só por Fluent API. |
| Identidade | ASP.NET Core Identity (`AddIdentityCore`) + JWT Bearer | Permissões como claims dos perfis. |
| Validação | FluentValidation (filtro global) | Nada de validação manual em controller. |
| Documentação da API | `Microsoft.AspNetCore.OpenApi` + Swagger UI | Somente em Development. |
| Mensageria | RabbitMQ (`RabbitMQ.Client` 7) | Contratos e topologia num projeto `Contracts`. |
| Testes | xUnit v3 + Microsoft.Testing.Platform, `WebApplicationFactory`, PostgreSQL real | Testcontainers como alternativa local. |
| Solução | `.slnx`, Central Package Management, `Directory.Build.props` | Ver seção 2. |

---

## 2. Estrutura da solução

```
/
├── AGENTS.md                      # regras para agentes de IA: parte local + bloco sincronizado do ai-patterns
├── CLAUDE.md                      # importa o AGENTS.md (Claude Code); bloco sincronizado do ai-patterns
├── Directory.Build.props          # TargetFramework, Nullable, warnings como erro, auditoria NuGet...
├── Directory.Packages.props       # versão de TODOS os pacotes (Central Package Management)
├── .editorconfig                  # estilo aplicado no build
├── global.json                    # versão do SDK e runner de testes (Microsoft.Testing.Platform)
├── dotnet-tools.json              # ferramentas locais (dotnet-ef)
├── docker-compose.yml             # dependências locais (Postgres, RabbitMQ, Mailpit)
├── <Projeto>.slnx
├── .github/workflows/             # CI e sincronizar-padroes.yml (PR automático com as regras do ai-patterns)
├── docs/                          # padroes-de-desenvolvimento.md (sincronizado do ai-patterns)
├── src/
│   ├── <Projeto>.Domain/          # regras de negócio puras
│   ├── <Projeto>.Application/     # casos de uso + contratos (interfaces) que a infraestrutura implementa
│   ├── <Projeto>.InfraData/       # EF Core, repositórios, Unit of Work, Identity, migrations, seed
│   ├── <Projeto>.Infrastructure/  # integrações externas (JWT, RabbitMQ, e-mail, storage, APIs de terceiros)
│   ├── <Projeto>.InfraFramework/  # utilitários técnicos transversais (convenções de DI, validação de CPF)
│   ├── <Projeto>.Contracts/       # mensagens e topologia de filas compartilhadas com os workers
│   ├── <Projeto>.API/             # HTTP + composition root
│   └── <Projeto>.<Nome>Worker/    # processos em background (consumidores de fila)
└── tests/
    ├── <Projeto>.UnitTests/
    └── <Projeto>.IntegrationTests/
```

Regras de build:

- Os `.csproj` **NÃO DEVEM** repetir `TargetFramework`, `Nullable`, `ImplicitUsings`, `LangVersion`: isso fica no `Directory.Build.props`.
- `PackageReference` **NÃO DEVE** ter `Version`: a versão fica no `Directory.Packages.props`.
- `TreatWarningsAsErrors` está ligado: **o build com aviso é um build quebrado**. Isso vale para nulabilidade, estilo (`.editorconfig`) e pacotes com vulnerabilidade conhecida (`NuGetAudit`).
- Vulnerabilidade em dependência **transitiva**: fixe a versão corrigida no `Directory.Packages.props`, na seção "Pins de segurança", com um comentário explicando o motivo. `CentralPackageTransitivePinningEnabled` já está ligado.
- Cada `.csproj` tem um comentário de uma linha dizendo **o que a camada faz e o que não pode referenciar**.

### 2.1 Pastas dentro dos projetos

Na **Application**, na **Infrastructure** e nos **workers**, cada pasta de feature ou assunto separa os arquivos pelo papel de cada um:

| Subpasta | Contém | Exemplo |
|---|---|---|
| `Interfaces/` | somente interfaces | `Reembolsos/Interfaces/IReembolsoService.cs` |
| `Models/` | dados sem comportamento relevante: records, comandos, modelos de leitura, resultados, `Options` | `Reembolsos/Models/ComandosReembolso.cs` |
| `Services/` | classes que executam o trabalho: serviços, implementações de interfaces, consumidores | `Reembolsos/Services/ReembolsoService.cs` |

- Uma interface **NUNCA** fica na mesma pasta da sua implementação. Nomes parecidos lado a lado (`IReembolsoService` e `ReembolsoService`) confundem; a pasta diz o papel do arquivo antes do nome.
- `Common/` segue a mesma regra (`Common/Interfaces/IUnitOfWork.cs`, `Common/Models/ResultadoPaginado.cs`, `Common/Services/ModelosEmail.cs`).
- Tipo que não é interface, model nem service vai para uma pasta com o nome do tipo: `Constantes/` (`Permissoes`, `Perfis`, `TiposDeClaim`) e `Excecoes/`.
- Crie apenas as subpastas que tiverem arquivos.
- O `namespace` acompanha a pasta: `<Projeto>.Application.Reembolsos.Services`, `<Projeto>.Infrastructure.Mensageria.Interfaces`.

As demais camadas têm organização própria:

| Camada | Organização |
|---|---|
| Domain | `Entities/<Area>/` (enums em `Enums/`) e `Common/` (base de entidade, guardas, exceção de regra) |
| InfraData | por papel técnico: `Configuracoes/`, `Contexto/`, `Repositorios/`, `Persistencia/`, `Identidade/`, `Inicializacao/`, `Migrations/` |
| Contracts | por assunto: `Emails/`, `Mensageria/` |
| API | `Features/<Area>/<Recurso>/` com as classes do recurso juntas (controller, contratos, mapper, validators), mais `Common/` e `Configuracao/` |

---

## 3. Arquitetura em camadas

### 3.1 Direção das dependências

```
                 ┌──────────────┐
                 │     API      │  composition root (conhece todos)
                 └──────┬───────┘
          ┌─────────────┼──────────────────┐
          ▼             ▼                  ▼
   ┌────────────┐ ┌────────────┐   ┌────────────────┐
   │ InfraData  │ │Application │◄──│ Infrastructure │
   └─────┬──────┘ └─────┬──────┘   └───────┬────────┘
         │              │                  │
         └──────►───────┤                  ▼
                        ▼            ┌───────────┐
               ┌─────────────────┐   │ Contracts │◄── Workers
               │     Domain      │   └───────────┘
               └─────────────────┘
               ┌─────────────────┐
               │ InfraFramework  │  (usado por Application, InfraData, Infrastructure e API)
               └─────────────────┘
```

- **Domain** não referencia nenhum projeto nem pacote de infraestrutura.
- **Application** referencia apenas Domain e InfraFramework (mais abstrações `Microsoft.Extensions.*`). **NÃO DEVE** referenciar EF Core, Npgsql, Identity, RabbitMQ ou ASP.NET Core.
- **InfraData** e **Infrastructure** implementam as interfaces declaradas na Application (*Dependency Inversion*).
- **API** é o *composition root*: o único projeto que conhece todos. Fora do `Program.cs` e da pasta `Configuracao/`, ela fala **somente** com a Application. Controller nunca usa `DbContext`, `UserManager` ou repositório.
- **Workers** são processos separados: dependem só de `Contracts` (e das próprias integrações). Nunca referenciam a API nem a InfraData de outro processo.

### 3.2 Responsabilidade de cada camada

| Camada | Faz | Não faz |
|---|---|---|
| **Domain** | Entidades com invariantes (construtores e métodos de comportamento), enums, `RegraDeNegocioException`. | Acesso a dados, DTOs, atributos de persistência, referências a frameworks. |
| **Application** | Casos de uso (serviços), interfaces de repositório/serviços externos, exceções de aplicação, autorização de **dados** (quem vê o quê), orquestração de transações. | SQL/LINQ to Entities, HTTP, serialização, detalhes de Identity/RabbitMQ. |
| **InfraData** | `DbContext`, configurações Fluent, repositórios, Unit of Work, migrations, Identity, seed. | Regra de negócio. |
| **Infrastructure** | JWT, filas, SMTP, armazenamento de arquivos, clientes de APIs externas. | Regra de negócio. |
| **InfraFramework** | Utilitários técnicos reutilizáveis (convenção de DI, validação de CPF). | Qualquer coisa que dependa do negócio do projeto. |
| **API** | Rotas, contratos HTTP (request/response), mapeamento, validação de entrada, autenticação e políticas, ProblemDetails, OpenAPI, CORS, rate limiting. | Regra de negócio, acesso direto a dados, try/catch para traduzir erro. |

### 3.3 Fluxo de uma requisição

```
HTTP → [Rate limit] → [JWT] → [Policy de permissão] → [FiltroDeValidacao (FluentValidation)]
     → Controller (mapeia request → entidade/comando)
     → Serviço da Application (regras, escopo de dados, transação)
     → Domínio (invariantes)            → Repositório/UnitOfWork (EF Core)
     ← Controller (mapeia → response)   ← exceções viram ProblemDetails no TratadorGlobalDeExcecoes
```

---

## 4. Nomenclatura e estilo de código

### 4.1 Idioma

- **Domínio e regras de negócio em português** (nomes de entidades, métodos, propriedades, rotas, mensagens): `Reembolso.Aprovar()`, `/api/tipos-despesa`.
- **Termos técnicos consagrados em inglês** quando forem o nome do padrão ou da API do framework: `Repository`, `UnitOfWork`, `Controller`, `Options`, `Request`/`Response`, `DependencyInjection`, `CancellationToken`.
- Sem acentos em identificadores C#; com acentos em mensagens e documentação.
- Arquivos de texto em **UTF-8**.

### 4.2 Sufixos e nomes

| Tipo | Padrão | Exemplo |
|---|---|---|
| Interface | `I` + nome | `IReembolsoService` |
| Serviço da Application | `<Recurso>Service` | `ReembolsoService` |
| Repositório | `<Entidade>Repository` | `UsuarioRepository` |
| Controller | plural do recurso + `Controller` | `ReembolsosController` |
| Contratos HTTP | `<Recurso>Request` / `<Recurso>Response`, ou verbo + `Request` | `CargoRequest`, `SolicitarReembolsoRequest` |
| Validador | `<Tipo>Validator` | `CargoRequestValidator` |
| Mapper | `<Entidade>Mapper` | `ColaboradorMapper` |
| Options | `<Assunto>Options` com `const string Secao` | `JwtOptions.Secao = "Jwt"` |
| Configuração EF | `<Entidade>Configuration` | `ReembolsoConfiguration` |
| Exceção | sufixo `Exception` | `ConflitoException` |
| Teste | `<Classe>Tests`, método em frase: `Acao_condicao_resultado` | `Reembolso_aprovado_nao_pode_ser_editado_nem_cancelado` |

### 4.3 Estilo (aplicado pelo `.editorconfig` no build e na revisão)

- `namespace` com escopo de arquivo; `using` fora do namespace; sem `using` desnecessário.
- **Um tipo por arquivo**. Exceção: os contratos HTTP de um recurso (`<Recurso>Contratos.cs`) e os comandos de um caso de uso (`Models/Comandos<Recurso>.cs`), que são records pequenos e lidos juntos.
- Pastas e `namespace` conforme a seção 2.1: interface **nunca** na mesma pasta da implementação.
- `sealed` por padrão em classes concretas; `internal` para implementações fora da Application (o registro por convenção enxerga tipos internos).
- Construtores primários para injeção de dependência.
- `async` até o fim: todo método de I/O é `async`, recebe e **repassa** `CancellationToken` (CA2016 é erro de build).
- Logs com `[LoggerMessage]` (source generator) e templates constantes (CA2254). **Nunca** interpolar string em log.
- `#region` é permitido para agrupar membros, **desde que tudo o que estiver dentro dela corresponda ao que o nome indica**. Exemplo: `#region Private Methods` contém **apenas** métodos privados. Uma região com conteúdo diferente do nome deve ser corrigida (mova o membro ou renomeie a região).
- Nada de código comentado ou `TODO` sem issue.
- Comentários explicam **por quê**, não o quê. Comentário XML (`///`) em contratos públicos que não sejam óbvios.

---

## 5. Injeção de dependência por convenção

Cada camada expõe **um** método de extensão (`AddApplication`, `AddInfraData`, `AddInfrastructure`, `AddApi`) chamado no `Program.cs`.
Dentro dele, as classes são registradas **por marcador** (Scrutor), sem listas manuais de `AddScoped`:

| Marcador | Tempo de vida | Use para |
|---|---|---|
| `IScopedDependency` | Scoped (por requisição) | Serviços, repositórios, Unit of Work, qualquer coisa que use `DbContext`. |
| `ISingletonDependency` | Singleton | Componentes sem estado ou thread-safe: mappers, gerador de JWT, conexão RabbitMQ. |

```csharp
internal sealed class ReembolsoRepository(FactoryControllDbContext contexto)
    : Repository<Reembolso>(contexto), IReembolsoRepository;   // herdou IScopedDependency

services.AdicionarDependenciasPorConvencao(typeof(DependencyInjection).Assembly);
```

Regras:

- A classe é registrada como **todas as interfaces que implementa** (exceto o marcador).
- **Genéricos abertos** (`CrudService<T>`, `Repository<T>`) funcionam como *fallback*. Uma implementação fechada (`UsuarioService : CrudService<Usuario>`) tem prioridade automaticamente.
- Cada camada registra **só o próprio assembly**.
- **NUNCA** injete um serviço Scoped em um Singleton (*captive dependency*). Em caso de dúvida, use Scoped.
- O teste `RegistroDeDependenciasTests` garante a convenção. Ao criar um serviço especializado, inclua um caso nesse teste.
- **NÃO** use Service Locator (`IServiceProvider.GetService` em código de negócio) nem reflexão para acessar campos privados.

---

## 6. Domínio

- **Entidades ricas**: setters `private`, construtor público que recebe tudo o que é obrigatório, construtor `private` sem parâmetros só para o EF.
- Alterações acontecem por **métodos com intenção** (`Atualizar`, `Aprovar`, `SubstituirComprovante`), nunca atribuindo propriedades de fora.
- Toda regra que torna o objeto inválido lança `RegraDeNegocioException`, que vira **422**. Guardas comuns ficam em `Guarda` (texto obrigatório, tamanho, e-mail, enum, id).
- Tamanhos máximos são **constantes da entidade** (`Cargo.NomeTamanhoMaximo`), usadas pelos validadores da API e pelo mapeamento EF: uma única fonte de verdade.
- Use `DateOnly` para datas de calendário (nascimento, admissão, data da despesa) e `DateTime` UTC para instantes (`DataCriacao`). A hora atual vem de `TimeProvider`, nunca de `DateTime.Now`.
- Valores derivados são **métodos** e não colunas: por exemplo, `Colaborador.EstaAtivoEm(data)`.
- Navegações bidirecionais só se forem usadas. Prefira referência por Id + navegação opcional.

```csharp
public void Aprovar()
{
    GarantirPendente("aprovado");
    Status = StatusReembolso.Aprovado;
}
```

---

## 7. Application (casos de uso)

### 7.1 CRUD genérico × serviço especializado

| Situação | Use |
|---|---|
| Cadastro simples (só valida campos e grava) | `CrudService<T>` genérico: **não crie classe nenhuma**, o fallback resolve `ICrudService<T>`. |
| Cadastro com regras (referências, unicidade com mensagem, efeitos colaterais) | Classe que herda `CrudService<T>` e sobrescreve `ValidarAntesDeSalvarAsync` / `InserirAsync` / `AtualizarAsync` / `RemoverAsync` (ex.: `ColaboradorService`). |
| Fluxo que não é CRUD (estados, permissões por registro, arquivos) | Serviço explícito com interface própria (ex.: `IReembolsoService`) e **comandos** como entrada (`SolicitacaoReembolso`). |

### 7.2 Regras

- Cada feature se organiza em `Interfaces/`, `Models/` e `Services/` (seção 2.1). Ex.: `Reembolsos/Interfaces/IReembolsoRepository.cs`, `Reembolsos/Models/ReembolsoResumo.cs`, `Reembolsos/Services/ReembolsoService.cs`.
- Serviços recebem **entidades ou comandos** e devolvem **entidades ou modelos de leitura**. Nunca DTOs HTTP.
- Validações que precisam do banco ficam aqui:
  - referência inexistente → `ValidacaoException("campoId", "...")` → **400** com o campo;
  - duplicidade → `ConflitoException` → **409**.
- Recurso inexistente → `NaoEncontradoException.Para<T>(id)` → **404**.
- **Escopo de dados** (quem pode ver ou alterar cada registro) é responsabilidade da Application, via `IUsuarioAtual`. Recurso de outro usuário responde **404** e não 403, para não revelar que existe.
- Operações que gravam em mais de um lugar (ex.: usuário + acesso no Identity) **DEVEM** usar `IUnitOfWork.ExecutarEmTransacaoAsync`. Chamadas aninhadas reaproveitam a transação.
- Efeitos externos que **não** podem ser desfeitos (enviar e-mail, publicar mensagem) acontecem **depois** do commit. Se a falha não deve desfazer a operação, registre em log (ex.: convite).
- Repositórios retornam dados **materializados** (`Task<T>`, `ResultadoPaginado<T>`), **nunca** `IQueryable`. Consultas específicas ganham método numa interface derivada (`IReembolsoRepository.ListarResumosAsync`).
- Paginação padrão: `ResultadoPaginado<T>(Itens, Total, Pagina, TamanhoPagina)` + `TotalPaginas`; tamanho padrão 20, máximo 100.

---

## 8. Persistência (EF Core)

- **Somente Fluent API** em `InfraData/Configuracoes/<Entidade>Configuration.cs`, usando as constantes do domínio para tamanhos.
- Toda FK com `OnDelete(DeleteBehavior.Restrict)`, salvo exceção justificada. A violação vira **409** no `UnitOfWork`.
- **Concorrência otimista** em todas as entidades (shadow property mapeada para `xmin` do PostgreSQL). Conflito → `DbUpdateConcurrencyException` → **409**.
- Leituras de listagem: `AsNoTracking()` + **projeção** (`Select`) quando a entidade tem colunas pesadas (ex.: o comprovante do reembolso nunca é lido na listagem).
- `ObterPorIdAsync` rastreia a entidade: altere via métodos de domínio e chame `SalvarAlteracoesAsync`. **NÃO** use `Update()`/`Attach()`.
- Contagem total da paginação é feita **antes** de `Skip/Take` (`PaginacaoExtensions.PaginarAsync`).
- Migrations:
  - gere com `dotnet tool run dotnet-ef migrations add <Nome> --project src/<Projeto>.InfraData --startup-project src/<Projeto>.InfraData --output-dir Migrations`;
  - **revise o SQL** (`dotnet ef migrations script <anterior>`) antes de commitar, principalmente se aparecer o aviso de perda de dados;
  - nunca edite uma migration já aplicada em outro ambiente: crie outra.
- Aplicar migrations na subida (`Database:AplicarMigrationsNaInicializacao`) **só em Development/Testes**. Em produção, aplique no pipeline (`dotnet ef migrations bundle` ou script idempotente).
- Seed é **idempotente** e declarativo ("estado desejado"): perfis e permissões refletem exatamente `Permissoes.PorPerfil`, inclusive removendo o que saiu.
- **NÃO** habilite `EnableRetryOnFailure` sem adaptar `ExecutarEmTransacaoAsync` para a *execution strategy*.

---

## 9. API HTTP

### 9.1 Convenções REST

| Operação | Verbo e rota | Sucesso |
|---|---|---|
| Listar (paginado) | `GET /api/<recursos>?pagina=1&tamanhoPagina=20` | 200 `{ itens, total, pagina, tamanhoPagina, totalPaginas }` |
| Obter | `GET /api/<recursos>/{id}` | 200 |
| Criar | `POST /api/<recursos>` | **201** + header `Location` + corpo |
| Atualizar | `PUT /api/<recursos>/{id}` | 200 + corpo |
| Remover | `DELETE /api/<recursos>/{id}` | **204** |
| Ação de negócio | `POST /api/<recursos>/{id}/<acao>` (ex.: `/aprovar`) | 200 + corpo |
| Processamento assíncrono | `POST ...` | **202** |

- Rotas em **minúsculas, plural, kebab-case** (`/api/tipos-despesa`). Nada de verbos na rota de CRUD (`/listar`, `/inserir`).
- Id na rota com restrição de tipo (`{id:long}`).
- JSON em camelCase; **enums como texto** (`"Aprovado"`); datas `DateOnly` como `"yyyy-MM-dd"`; instantes em ISO 8601 UTC.
- Toda action recebe `CancellationToken`.

### 9.2 Contratos e mapeamento

- **Request e Response separados** (`records` imutáveis). A entidade **nunca** é exposta nem recebida diretamente. Isso elimina *overposting*: campos como `status` ou `senha` simplesmente não existem no request.
- Mapeamento **manual e explícito**:
  - CRUD: `<Entidade>Mapper` implementando `ICrudMapper<TEntity, TRequest, TResponse>` (`ParaResposta`, `Criar`, `Aplicar`), registrado como `ISingletonDependency`;
  - fluxos explícitos: classe estática `<Entidade>Mapper` com métodos de extensão (`ReembolsoMapper.ParaComando()`).
- Criar e alterar sempre passam pelo **construtor e métodos do domínio**.

### 9.3 Controllers

- **CRUD**: herde `CrudController<TEntity, TRequest, TResponse>` e declare só `[Route]` e `[Authorize(Policy = ...)]`. O controller fica com 3 a 5 linhas.
- **Fluxos próprios**: controller explícito, mas igualmente fino: recebe o request, chama **um** método do serviço e mapeia a resposta.
- Controller **NÃO DEVE** ter `try/catch`, `if` de regra de negócio, acesso a dados ou validação manual.
- Organização **por funcionalidade**: `Features/<Area>/<Recurso>/` contém controller, contratos, mapper e validadores.

---

## 10. Validação: quem valida o quê

| Nível | Onde | O quê | Resposta |
|---|---|---|---|
| 1. Entrada | `*RequestValidator` (FluentValidation), executado pelo `FiltroDeValidacao` global | Formato, obrigatoriedade, tamanhos, faixas, CPF, e-mail, tipo/tamanho de arquivo, coerência entre campos. | 400 com `errors` por campo (camelCase) |
| 2. Aplicação | Serviço (`ValidarAntesDeSalvarAsync` ou métodos explícitos) | Regras que dependem do banco: referência existe? e-mail já usado? | 400 (`ValidacaoException`) / 409 (`ConflitoException`) |
| 3. Domínio | Construtores e métodos das entidades | Invariantes que **sempre** valem, mesmo se as camadas acima falharem: valor > 0, transições de status, datas coerentes. | 422 (`RegraDeNegocioException`) |

O domínio **não confia** na validação da API: as regras essenciais existem nos dois lugares, porque a API dá a mensagem por campo e o domínio dá a garantia.

---

## 11. Erros e códigos HTTP

Todas as respostas de erro são **ProblemDetails (RFC 9457)**, `application/problem+json`, com `traceId`.
O `TratadorGlobalDeExcecoes` (`IExceptionHandler`) faz a tradução, e `UseStatusCodePages` cobre 401/403/404 sem corpo.

| Exceção / situação | Status |
|---|---|
| Falha de validação (FluentValidation, `ValidacaoException`, JSON inválido) | 400 |
| Sem token / token inválido / login recusado | 401 |
| Sem a permissão da policy / `AcessoNegadoException` | 403 |
| `NaoEncontradoException` ou recurso fora do escopo do usuário | 404 |
| `ConflitoException` (unicidade, FK, concorrência) | 409 |
| `RegraDeNegocioException` | 422 |
| Rate limit excedido | 429 |
| Erro inesperado | 500 **sem detalhes** fora de Development (registrado em log com stack trace) |

Regras: **não** crie novos tipos de exceção sem necessidade. **Não** capture `Exception` para devolver 400. **Não** devolva mensagens internas (SQL, stack trace) ao cliente.

---

## 12. Segurança

### 12.1 Autenticação e autorização

- JWT Bearer com emissor, audiência, assinatura e expiração validados; `MapInboundClaims = false` (claims curtas: `sub`, `name`, `email`, `role`, `permissao`, `usuario_id`, `colaborador_id`).
- **Seguro por padrão**: a `FallbackPolicy` exige usuário autenticado. Rota pública precisa de `[AllowAnonymous]` **explícito**.
- Autorização **por permissão**, não por perfil:
  - cada constante de `Permissoes` é uma policy (`[Authorize(Policy = Permissoes.ReembolsoAprovar)]`);
  - `AcessoTotal` satisfaz todas;
  - perfis apenas agrupam permissões (`Permissoes.PorPerfil`), e o seed sincroniza o banco.
- Nomes de perfis, permissões e claims vêm **sempre das constantes** (`Perfis`, `Permissoes`, `TiposDeClaim`). Nada de strings soltas.
- Autorização de **dados** (o colaborador só vê os próprios reembolsos) é feita na Application e testada.

### 12.2 Senhas e contas

- A API **nunca recebe, gera, armazena em texto ou envia senha por e-mail**. Novo usuário recebe um **convite com link e token** (24 h) e define a própria senha. "Esqueci minha senha" usa o mesmo fluxo.
- Recuperação de senha responde **202 sempre**, exista ou não o e-mail (não enumera contas). Login responde a mesma mensagem para e-mail inexistente, senha errada e conta bloqueada.
- Bloqueio após **5 tentativas** (15 min). Política mínima de senha: 8 caracteres, com maiúscula, minúscula, número e símbolo.
- Endpoints de autenticação com **rate limiting** por IP (`RateLimiting:Autenticacao:RequisicoesPorMinuto`).

### 12.3 Segredos e configuração

- **Nenhum segredo real versionado**: chave JWT, senhas de banco/SMTP/RabbitMQ e credenciais do admin inicial vêm de `dotnet user-secrets` (desenvolvimento) ou variáveis de ambiente / cofre de segredos (demais ambientes).
- `appsettings.Development.json` pode conter valores **exclusivamente locais** (Docker Compose), claramente identificados como tal.
- Options críticas são validadas na subida (`ValidateDataAnnotations().ValidateOnStart()`): a aplicação **não sobe** com chave JWT curta ou URL inválida.
- Segredo que vazou no histórico do git **DEVE** ser trocado. Apagar o commit não basta.

### 12.4 Entrada e saída de dados

- Uploads: lista de **tipos permitidos** e **tamanho máximo** validados na entrada (comprovante: PDF/PNG/JPEG, 5 MB). Arquivo é servido por endpoint próprio, com o `Content-Type` salvo.
- Todo texto do usuário que vai para HTML (e-mails) passa por `WebUtility.HtmlEncode`.
- CORS com **origens explícitas** (`Cors:OrigensPermitidas`); nunca `AllowAnyOrigin` com credenciais.
- Logs **sem** senhas, tokens, conteúdo de arquivos ou dados sensíveis.
- HTTPS + HSTS fora de Development.
- Pacotes com vulnerabilidade conhecida quebram o build (`NuGetAudit`).

---

## 13. Mensageria e workers

- Mensagens, nomes de fila e topologia ficam em `<Projeto>.Contracts`. Publicador e consumidor chamam o **mesmo** `Topologia*.DeclararAsync` (declaração idempotente).
- **Uma conexão por processo** (singleton) e canais de curta duração. Publicação com mensagens **persistentes** e **publisher confirms**.
- Consumidor com `autoAck: false`, `prefetch` limitado e **ack somente após o processamento**.
- Falha transitória: algumas tentativas com *backoff*. Falha definitiva ou mensagem inválida: `nack(requeue: false)` → **DLQ** (`<fila>.dlq`). **Nunca** devolva para a mesma fila em loop.
- Contratos evoluem de forma compatível: só **adicione** propriedades opcionais. Mudança incompatível = nova mensagem/fila.
- A API sobe mesmo com o broker fora do ar (conexão sob demanda); o worker tenta reconectar.

---

## 14. Configuração e ambientes

- Padrão **Options**: uma classe `<Assunto>Options` com `const string Secao`, registrada com `AddOptions<T>().Bind(...)`, validada na subida quando for crítica. Nunca leia `IConfiguration["..."]` espalhado pelo código.
- Ambientes: `Development` (local), `Testing` (testes de integração), `Production`. Variáveis de ambiente usam `__` como separador (`ConnectionStrings__<Projeto>DbContext`, `Jwt__Chave`).
- `docker compose up -d` sobe tudo o que é preciso localmente (Postgres, RabbitMQ, Mailpit para ver os e-mails em `http://localhost:8025`).
- Health check em `/health` (anônimo), incluindo o banco.

---

## 15. Testes

### 15.1 Estratégia

| Tipo | Projeto | Cobre | Regras |
|---|---|---|---|
| Unitário | `UnitTests` | Domínio, lógica pura da Application, utilitários, convenções de DI. | Sem banco, rede ou disco. Milissegundos. |
| Integração / ponta a ponta | `IntegrationTests` | Contrato HTTP completo: rotas, status, autenticação, permissões, validação, persistência real, migrations, seed. | `WebApplicationFactory<Program>` + **PostgreSQL real** (banco exclusivo por execução). Só fronteiras externas são substituídas (ex.: `FilaEmailFake`). |

- **Sem mocks de repositório ou DbContext.** O banco em memória do EF **não** é usado (comportamento diferente do PostgreSQL).
- Dados de teste são criados **pela API**, como um cliente faria (helpers em `ApiTestBase`), com valores únicos (`EmailUnico`, `CpfAleatorio`) para os testes não interferirem entre si.
- Nome do teste descreve o comportamento em português: `Colaborador_so_enxerga_os_proprios_reembolsos`.
- Asserts sobre **comportamento observável** (status, corpo, efeito no próximo login), não sobre detalhes internos.

### 15.2 TDD e prova de que o teste funciona

- Bug corrigido = **teste que reproduz o bug primeiro** (vermelho), depois a correção (verde).
- Para regras críticas (permissão, escopo de dados, paginação, exposição de dados), faça uma **verificação por mutação**: quebre a regra de propósito, confirme que algum teste falha e desfaça.

### 15.3 Comandos

```bash
dotnet build <Projeto>.slnx                                # deve terminar com 0 avisos
dotnet test --project tests/<Projeto>.UnitTests
# Integração: usa Testcontainers (Docker) ou um PostgreSQL existente:
<PROJETO>_TESTES_POSTGRES="Host=localhost;Port=5432;Username=postgres;Password=postgres" \
  dotnet test --project tests/<Projeto>.IntegrationTests
```

Os comandos exatos de cada projeto ficam na seção "Comandos" do `AGENTS.md` dele.

---

## 16. Receitas passo a passo

### 16.1 Novo cadastro simples (ex.: `CentroDeCusto`)

1. **Domain**: `Entities/<Area>/CentroDeCusto.cs` com constantes de tamanho, construtor, `Atualizar(...)` e testes unitários das regras.
2. **InfraData**: `Configuracoes/CentroDeCustoConfiguration.cs` + migration (`dotnet ef migrations add AdicionaCentroDeCusto ...`). Revise o SQL.
3. **API**: `Features/<Area>/CentrosDeCusto/`, com:
   - `CentroDeCustoContratos.cs` (`CentroDeCustoRequest`, `CentroDeCustoResponse`);
   - `CentroDeCustoMapper.cs` (`ICrudMapper<...>, ISingletonDependency`);
   - `CentroDeCustoRequestValidator.cs`;
   - `CentrosDeCustoController.cs` (`[Route("api/centros-de-custo")]`, `[Authorize(Policy = ...)]`, herda `CrudController`).
4. **Application**: nada. O `CrudService<T>` genérico já atende.
5. **Testes de integração**: CRUD + validação + permissão (copie o padrão do teste listado em "Arquivos de referência" no `AGENTS.md`; no projeto de referência, `CargosTests`).
6. Atualize o arquivo `.http`.

### 16.2 Cadastro com regra extra

Igual ao anterior, mais uma classe `CentroDeCustoService : CrudService<CentroDeCusto>` em `Application/CentrosDeCusto/Services/`, sobrescrevendo `ValidarAntesDeSalvarAsync` (ou o método necessário). Adicione o caso em `RegistroDeDependenciasTests`.

### 16.3 Nova permissão

1. Constante em `Application/Common/Constantes/Permissoes.cs` (+ `Todas`) e associação em `Permissoes.PorPerfil`.
2. Use em `[Authorize(Policy = Permissoes.NovaPermissao)]`: a policy é criada automaticamente.
3. O seed sincroniza o banco na próxima subida. Usuários recebem a permissão no **próximo login**.
4. Teste de integração cobrindo quem pode (200) e quem não pode (403).

### 16.4 Nova integração externa (ex.: armazenamento de arquivos)

1. Interface na **Application**: `Common/Interfaces/IArmazenamentoArquivos.cs` (ou `<Feature>/Interfaces/`, se só uma feature usa).
2. Implementação `internal sealed` na **Infrastructure**, em `Armazenamento/Services/`, com `ArmazenamentoOptions` em `Armazenamento/Models/`, validado na subida.
3. Nos testes de integração, substitua por um fake em `ConfigureTestServices`, como a fila de e-mails.

---

## 17. Dependências: aprovadas e a evitar

Antes de adicionar um pacote, verifique: **licença**, manutenção ativa, vulnerabilidades e se o próprio .NET já resolve o problema.

| Aprovadas | Uso |
|---|---|
| FluentValidation | Validação de entrada |
| Scrutor | Registro por convenção |
| Npgsql.EntityFrameworkCore.PostgreSQL | Provider EF |
| MailKit | SMTP |
| RabbitMQ.Client | Mensageria |
| Swashbuckle.AspNetCore.SwaggerUI | Somente a interface; o documento vem do `Microsoft.AspNetCore.OpenApi` |
| xunit.v3, Microsoft.AspNetCore.Mvc.Testing, Testcontainers | Testes |

| Evitar | Motivo | Alternativa |
|---|---|---|
| AutoMapper | v15+ com licença comercial; v14 com vulnerabilidade conhecida; esconde erros de mapeamento | Mapeamento manual (`<Entidade>Mapper`, `ICrudMapper`) |
| MediatR | v13+ com licença comercial; indireção desnecessária para este porte | Serviços da Application injetados diretamente |
| FluentAssertions | v8+ com licença comercial | `Assert` do xUnit |
| MassTransit | v9+ com licença comercial | `RabbitMQ.Client` + `Contracts` |
| Moq / mocks de infraestrutura | Testes acoplados à implementação | Fakes manuais só nas fronteiras externas + banco real |
| EF Core InMemory / SQLite para testar Postgres | Comportamento diferente do banco real | PostgreSQL real / Testcontainers |

---

## 18. Uso de IA no desenvolvimento

As ferramentas de IA (Claude Code, Copilot, Cursor etc.) seguem **este mesmo padrão**. O arquivo [`AGENTS.md`](../AGENTS.md) é o contrato
lido automaticamente pelos agentes. O `CLAUDE.md` apenas o importa. Os dois têm um bloco sincronizado do `igor-rizzi/ai-patterns`
(entre os marcadores `<!-- ai-patterns:inicio -->` e `<!-- ai-patterns:fim -->`) e uma parte local, do projeto: descrição,
comandos e arquivos de referência. Regras para quem usa IA:

- A pessoa que abre o PR é **responsável** pelo código gerado. Revise como se fosse código de outra pessoa.
- Peça à IA para **seguir as receitas da seção 16** e citar os arquivos de referência listados no `AGENTS.md` ("faça igual a `CargosController`").
- Exija **evidência**: build sem avisos e testes verdes, executados na sessão. "Deve funcionar" não é evidência.
- Não aceite: pacote novo sem justificativa, exceções engolidas, testes removidos ou enfraquecidos para passar, segredos em arquivos, mudança de arquitetura sem atualizar este documento.
- Mudança de padrão: primeiro altere este documento e o bloco do `AGENTS.md` no `igor-rizzi/ai-patterns`; a sincronização leva a mudança
  aos projetos. Depois ajuste o código.

---

## 19. Definition of Done (checklist de PR)

- [ ] `dotnet build` sem erros **e sem avisos**.
- [ ] Testes unitários e de integração verdes; comportamento novo tem teste (bug corrigido tem teste que falhava antes).
- [ ] Camadas respeitadas (seção 3); controller fino; nenhuma regra de negócio na API.
- [ ] Pastas e namespaces conforme a seção 2.1 (`Interfaces/`, `Models/`, `Services/`).
- [ ] Contratos Request/Response; nenhuma entidade exposta; nenhum campo sensível na resposta.
- [ ] Endpoint novo com `[Authorize(Policy = ...)]` ou `[AllowAnonymous]` justificado; escopo de dados testado.
- [ ] Erros via exceções padronizadas (seção 11); nenhum `try/catch` traduzindo erro em controller.
- [ ] Migration revisada (SQL) quando houver mudança de modelo.
- [ ] Nenhum segredo versionado; configuração nova documentada no `appsettings.json` (sem valor) e no README.
- [ ] `.http` e README atualizados quando o comportamento mudar. Mudança de padrão é feita no `igor-rizzi/ai-patterns`, nunca só na cópia do projeto.
- [ ] Commits no formato [Conventional Commits](https://www.conventionalcommits.org/pt-br/) (`feat:`, `fix:`, `refactor:`, `test:`, `docs:`, `chore:`).

---

## 20. Como iniciar um projeto novo com este padrão

1. Copie do projeto de referência a estrutura de raiz: `Directory.Build.props`, `Directory.Packages.props`, `.editorconfig`, `global.json`, `dotnet-tools.json`, `.gitignore` e `docker-compose.yml`.
2. Adote o `igor-rizzi/ai-patterns` (veja o README dele): o script cria o `AGENTS.md`, o `CLAUDE.md` e este documento.
   Preencha a parte local do `AGENTS.md` (projeto, comandos, arquivos de referência) e adicione o workflow `sincronizar-padroes.yml`.
3. Crie os projetos em `src/` e `tests/` com os nomes `<NovoProjeto>.<Camada>` e as mesmas referências entre eles (seção 3.1).
4. Copie a base técnica do projeto de referência e troque os namespaces:
   - **InfraFramework** inteiro;
   - na **Application**: `Common/`, `Crud/`, `Identidade/`, `DependencyInjection.cs`;
   - na **InfraData**: `Contexto/`, `Repositorios/Repository.cs`, `PaginacaoExtensions.cs`, `Persistencia/`, `Identidade/`, `Inicializacao/`, `DependencyInjection.cs`;
   - na **Infrastructure**: `Autenticacao/` e, se houver filas, `Mensageria/`;
   - na **API**: `Common/`, `Configuracao/`, `Features/Autenticacao/`, `Program.cs`;
   - nos **testes**: `Infraestrutura/`.
5. Ajuste `Perfis` e `Permissoes` ao novo negócio.
6. Gere a migration inicial, suba o `docker compose` e confirme que build e testes estão verdes **antes** de escrever a primeira funcionalidade.
