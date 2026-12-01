# Implementation Plan: Controle básico da produção

**Branch**: `001-controle-producao` | **Date**: 2026-11-30 | **Spec**: [spec.md](./spec.md)

**Input**: Feature specification from `/specs/001-controle-producao/spec.md`

## Summary

O planejador passa a cadastrar itens, a estrutura vigente do produto fabricado, linhas e recursos, e a acompanhar a ordem de fabricação do rascunho até a conclusão ou o cancelamento. Cada ordem guarda uma cópia congelada da estrutura da criação. Quantidades usam no máximo 3 casas decimais. Os dados de uma empresa não aparecem para outra.

A implementação é um monólito modular em .NET 10. Quatro projetos separam interface, casos de uso, domínio e persistência. Cada recurso HTTP tem um único controller. O `LinkService` do recurso executa o caso de uso. O domínio recusa estado inválido. O EF Core fala com SQLite nesta versão; a troca para PostgreSQL fica na composição da infraestrutura, sem mudar regra de negócio.

Fora deste plano, porque a spec não os define: catálogo próprio de unidades, histórico de versões da estrutura além da cópia da ordem, datas de início e término, ordem atrasada, apontamento parcial, perda, refugo e cadastro comercial da empresa.

## Technical Context

**Language/Version**: C# em .NET 10 (`net10.0`), ASP.NET Core MVC

**Primary Dependencies**: ASP.NET Core MVC, Entity Framework Core 10, provider `Microsoft.EntityFrameworkCore.Sqlite`, xUnit, `Microsoft.AspNetCore.Mvc.Testing`, `Microsoft.Extensions.Identity.Core` para hash de senha. Justificativa na seção seguinte.

**Storage**: SQLite por arquivo nesta versão. O modelo EF é relacional e portátil. PostgreSQL entra depois pelo provider Npgsql, com um conjunto novo de migrations. O provider ativo é configuração, não referência dos projetos de domínio e aplicação.

**Testing**: xUnit. Regras de domínio e casos de uso sem host HTTP e sem banco. Cada endpoint `/api` tem teste de integração pelo pipeline HTTP, com SQLite isolado por teste.

**Target Platform**: Servidor Kestrel em Windows ou Linux. Um processo. Sem microsserviço.

**Project Type**: Monólito modular web: API JSON e interface Razor no mesmo host.

**Performance Goals**: Com até 1.000 itens, 500 produtos estruturados e 2.000 ordens na mesma empresa, localizar um registro conhecido por código ou nome em até 3 segundos (SC-007). Meta de desenvolvimento: a consulta indexada responde em menos de 300 ms nesse volume, no ambiente local.

**Constraints**: Mensagem ao usuário em pt-BR. Nome de tipo, arquivo, rota e identificador em inglês. Quantidade com no máximo 3 casas decimais, sem arredondar para caber. Isolamento por empresa. SQL apenas na infraestrutura. Endpoint não acessa `DbContext`. Regra não vive no controller nem na page Razor. Token de concorrência gerado pelo banco é proibido: o SQLite não o preenche e a atualização concorrente passaria em silêncio.

**Scale/Scope**: Um usuário autenticado enxerga uma empresa. Sem papéis. Volumes-alvo da SC-007 por empresa. Seis recursos HTTP de negócio mais a sessão. A solução nasce na raiz deste repositório, que já é o produto Ordemix.

## Dependency Justification

| Dependência | Problema que resolve | Por que o que já está no stack não basta |
|-------------|----------------------|------------------------------------------|
| `Microsoft.EntityFrameworkCore.Sqlite` 10 | Persistência desta versão e banco dos testes de integração | O shared framework não inclui provider EF |
| `Microsoft.EntityFrameworkCore.Design` 10 e ferramenta `dotnet-ef` 10 | Gerar e aplicar migrations no projeto de infraestrutura | O runtime do EF não inclui os alvos de design |
| `Microsoft.Extensions.Identity.Core` | `PasswordHasher` para a senha do usuário já provisionado | Implementar hash próprio é desnecessário e inseguro; o pacote não traz o cadastro comercial que a spec deixou de fora |
| `xunit`, `xunit.runner.visualstudio`, `Microsoft.NET.Test.Sdk` | Teste unitário obrigatório da constituição | Não há outro framework de teste unitário aceito |
| `Microsoft.AspNetCore.Mvc.Testing` | `WebApplicationFactory` para o caminho feliz de cada endpoint | Teste de controller em memória não passa pelo pipeline HTTP |

`Npgsql.EntityFrameworkCore.PostgreSQL` não entra nesta feature. A troca de provider é decisão futura e só se justifica quando o PostgreSQL for o banco ativo.

Não entram FluentValidation, MediatR, AutoMapper nem biblioteca de Result. Validação e mapeamento ficam no `LinkService` e nos tipos do domínio. O número de casos de uso desta versão não paga o custo dessas dependências.

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

| Princípio | Antes da pesquisa | Depois do desenho |
|-----------|-------------------|-------------------|
| I. Application Service Boundary | Passa. Controller e page chamam `LinkService`. | Passa. Nenhum contrato expõe `DbContext`. |
| II. Business Rules Outside HTTP | Passa. Estado inválido fica no domínio; política do caso de uso fica no `LinkService`. | Passa. Contratos descrevem o comportamento, não a regra dentro do handler. |
| III. Persistence via EF Core | Passa. SQLite agora, provider trocável, SQL só na infraestrutura. | Passa. `research.md` registra as limitações do SQLite que o modelo não pode ignorar. |
| IV. Unit Tests for Business Rules | Passa. xUnit em `Ordemix.Domain.Tests` e `Ordemix.Application.Tests`, sem host e sem banco. | Passa. O quickstart lista essas suítes como prova das regras. |
| V. Endpoint Integration Tests | Passa para a API. Cada controller de recurso terá o caminho feliz pelo pipeline, conferindo status e envelope. | Passa para `/api`. Pages Razor são a exceção justificada abaixo: devolvem HTML, não o envelope. |
| VI. Validation Error Contract | Passa. Recusa de validação e de regra de negócio voltam HTTP 400 com ProblemDetails emitido pela base controller. | Passa. Conflito de concorrência é HTTP 409, também ProblemDetails, e não é erro de validação. |
| VII. Base Controller and Response Envelope | Passa para todo controller. | Passa para todo controller. A interface humana usa Razor Pages, que não são controllers e não redefinem o corpo JSON. |
| VIII. Justified Dependencies | Passa. Tabela desta seção. | Passa. Nenhuma dependência nova apareceu no desenho. |

Exceção escrita, princípio V, apenas para pages Razor: o teste de integração da page confere HTML autenticado e a ausência de acesso direto a banco. Não confere o envelope JSON, porque a page não é o contrato da API. Os endpoints `/api` continuam obrigados ao envelope e ao caminho feliz.

## Project Structure

### Documentation (this feature)

```text
specs/001-controle-producao/
├── plan.md
├── research.md
├── data-model.md
├── quickstart.md
├── contracts/
│   ├── http.md
│   ├── auth.md
│   ├── items.md
│   ├── product-structures.md
│   ├── production-lines.md
│   ├── production-resources.md
│   ├── production-orders.md
│   ├── production-overview.md
│   └── ui.md
└── tasks.md              # gerado por /speckit-tasks, não por este comando
```

### Source Code (repository root)

```text
src/
├── Ordemix.Domain/
│   ├── Common/                         # Quantity e resultado tipado de recusa
│   ├── Basics/                         # Company, UserAccount, Item, ProductionLine, ProductionResource
│   ├── ProductEngineering/             # StructureLine, StructureGraph
│   └── ProductionOrders/               # ProductionOrder, FrozenComponent, OrderStatus
├── Ordemix.Application/
│   ├── Common/                         # ICurrentUser e portas de repositório
│   ├── Basics/
│   ├── ProductEngineering/
│   ├── ProductionOrders/
│   ├── ProductionExecution/
│   └── Indicators/
├── Ordemix.Infrastructure/
│   ├── Persistence/                    # OrdemixDbContext, configurações, repositórios, migrations SQLite
│   ├── Identity/
│   └── DependencyInjection/
├── Ordemix.Web/
│   ├── Controllers/                    # um arquivo por recurso, todos herdam OrdemixController
│   │   ├── OrdemixController.cs
│   │   ├── AuthController.cs
│   │   ├── ItemsController.cs
│   │   ├── ProductStructuresController.cs
│   │   ├── ProductionLinesController.cs
│   │   ├── ProductionResourcesController.cs
│   │   ├── ProductionOrdersController.cs
│   │   └── ProductionOverviewController.cs
│   ├── Pages/                          # Razor Pages da interface; só chamam LinkService
│   └── Program.cs                      # único ponto que registra a infraestrutura
tests/
├── Ordemix.Domain.Tests/
├── Ordemix.Application.Tests/
└── Ordemix.Integration.Tests/
docs/
Ordemix.sln
Directory.Build.props
README.md
```

**Structure Decision**: Monólito modular na raiz do repositório. A pasta `Ordemix/` descrita na arquitetura é este repositório; não há um segundo aninhamento.

Dependências de compilação:

- `Ordemix.Domain` não referencia nenhum outro projeto.
- `Ordemix.Application` referencia somente `Ordemix.Domain`.
- `Ordemix.Infrastructure` referencia `Ordemix.Application` e `Ordemix.Domain`, e é o único projeto com pacote EF.
- `Ordemix.Web` referencia `Ordemix.Application` e `Ordemix.Infrastructure`. `Program.cs` chama `AddOrdemixInfrastructure`. Controller e Razor Page recebem apenas serviços da aplicação.
- `Ordemix.Domain.Tests` referencia `Ordemix.Domain`.
- `Ordemix.Application.Tests` referencia `Ordemix.Application` e usa repositórios falsos.
- `Ordemix.Integration.Tests` referencia `Ordemix.Web` e sobe o host de teste.

`Directory.Build.props` fixa `net10.0`, nullable, implicit usings e warnings como erro. Chaves são `Guid` criados na aplicação (`Guid.CreateVersion7`). Não há `IDENTITY` nem sequence de banco, porque o SQLite não oferece sequence e o PostgreSQL a ofereceria de outro jeito.

Módulos de negócio, todos dentro dos quatro projetos:

| Módulo | Nesta feature | Dono |
|--------|---------------|------|
| 01 Cadastros | Empresa e usuário provisionados, item, linha e recurso. Unidade de medida é texto do item. | `ItemLinkService`, `ProductionLineLinkService`, `ProductionResourceLinkService` |
| 02 Engenharia | Estrutura vigente multinível e consulta. Sem tabela de versões. | `ProductStructureLinkService` e `StructureGraph` |
| 03 Ordens | Rascunho, liberação e cópia congelada. Sem datas. | `ProductionOrderLinkService` |
| 04 Execução | Total produzido, conclusão e cancelamento. Sem perda nem histórico de apontamentos. | `ProductionExecutionLinkService` |
| 05 Indicadores | Contagem por situação e soma de planejado versus realizado. Sem atrasadas. | `ProductionOverviewLinkService` |

## Complexity Tracking

> A interface HTML não cabe no envelope JSON. O restante da constituição permanece obrigatório.

| Violation | Why Needed | Simpler Alternative Rejected Because |
|-----------|------------|-------------------------------------|
| Princípio V, somente pages Razor | A spec é usada por um planejador numa tela. A page devolve HTML e chama o mesmo `LinkService`. | Tratar a page como endpoint JSON obrigaria o corpo HTML a ser o envelope, o que não é uma tela. Uma SPA nova seria outra aplicação e outra dependência, contra a escolha de ASP.NET MVC com Views. Os controllers `/api` não usam esta exceção. |
