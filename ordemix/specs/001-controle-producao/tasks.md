---
description: "Task list for Controle básico da produção"
---

# Tasks: Controle básico da produção

**Input**: Design documents from `/specs/001-controle-producao/`

**Prerequisites**: plan.md, spec.md, research.md, data-model.md, contracts/, quickstart.md

**Tests**: Incluídos. A constituição (princípios IV e V), `research.md` (decisão 12) e `quickstart.md` exigem xUnit sem host e sem banco para regra de domínio e caso de uso, e o caminho feliz de cada rota `/api` pelo pipeline HTTP, com status e envelope. Cada page Razor tem teste de integração com HTML autenticado, ou o formulário de `/sign-in` sem sessão, e a page não referencia `DbContext` nem repositório, conforme a exceção do princípio V em `plan.md`.

**Organization**: Tarefas agrupadas por história de usuário para implementação e teste independentes.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: Pode executar em paralelo (arquivos diferentes, sem dependência de tarefa incompleta)
- **[Story]**: História à qual a tarefa pertence (US1, US2, US3, US4)
- Cada descrição cita o caminho do arquivo

## Path Conventions

- Monólito modular na raiz do repositório: `src/Ordemix.Domain/`, `src/Ordemix.Application/`, `src/Ordemix.Infrastructure/`, `src/Ordemix.Web/`, `tests/`
- Nomes de tipo, arquivo, rota e identificador em inglês. Mensagem ao usuário em pt-BR.
- Chaves `Guid` criadas na aplicação com `Guid.CreateVersion7`.

## Phase 1: Setup (Shared Infrastructure)

**Purpose**: Solução, projetos e configuração local

- [ ] T001 Criar `Ordemix.sln` e `Directory.Build.props` (`net10.0`, nullable, implicit usings, warnings como erro) e os projetos `src/Ordemix.Domain`, `src/Ordemix.Application`, `src/Ordemix.Infrastructure`, `src/Ordemix.Web`, `tests/Ordemix.Domain.Tests`, `tests/Ordemix.Application.Tests` e `tests/Ordemix.Integration.Tests`, com as referências de compilação de `plan.md`
- [ ] T002 Adicionar aos `.csproj` os pacotes justificados em `plan.md`: `Microsoft.EntityFrameworkCore.Sqlite` 10 e `Microsoft.EntityFrameworkCore.Design` 10 em `src/Ordemix.Infrastructure`, `Microsoft.Extensions.Identity.Core` em `src/Ordemix.Infrastructure`, `xunit`, `xunit.runner.visualstudio` e `Microsoft.NET.Test.Sdk` nos três projetos de teste, e `Microsoft.AspNetCore.Mvc.Testing` em `tests/Ordemix.Integration.Tests`
- [ ] T003 [P] Configurar `Database:Provider` como `Sqlite` e a connection string em `src/Ordemix.Web/appsettings.json` e `src/Ordemix.Web/appsettings.Development.json`
- [ ] T004 [P] Documentar em `README.md` o restore, a migration SQLite, a execução e as três suítes de `specs/001-controle-producao/quickstart.md`, incluindo o seed de Development com duas empresas

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: Sessão, empresa, quantidade, persistência e contrato HTTP comum. Nenhuma história começa antes desta fase.

**⚠️ CRITICAL**: Nenhuma história de usuário começa antes desta fase.

- [ ] T005 [P] Escrever testes de `Quantity` que falhem antes da implementação em `tests/Ordemix.Domain.Tests/QuantityTests.cs`, sem host HTTP e sem banco
- [ ] T006 [P] Escrever testes de `AuthLinkService` que falhem antes da implementação em `tests/Ordemix.Application.Tests/AuthLinkServiceTests.cs`, com repositório falso e sem banco, cobrindo entrada válida e a recusa "E-mail ou senha inválidos."
- [ ] T007 Criar o resultado tipado de recusa, sem texto de tela, em `src/Ordemix.Domain/Common/DomainRefusal.cs`
- [ ] T008 [P] Implementar `Quantity` em `src/Ordemix.Domain/Common/Quantity.cs` conforme `data-model.md` `Quantity`
- [ ] T009 [P] Criar `Company` e `UserAccount` em `src/Ordemix.Domain/Basics/Company.cs` e `src/Ordemix.Domain/Basics/UserAccount.cs` com os campos de `data-model.md`: `Company.Id`, `Company.Name`, `UserAccount.Id`, `UserAccount.CompanyId`, `UserAccount.Name`, `UserAccount.Email`, `UserAccount.PasswordHash`
- [ ] T010 Definir `ICurrentUser` com `UserId` e `CompanyId` em `src/Ordemix.Application/Common/ICurrentUser.cs`
- [ ] T011 Definir `IUserAccountRepository` em `src/Ordemix.Application/Common/IUserAccountRepository.cs`, com busca de login que ignora o filtro de empresa porque a sessão ainda não existe
- [ ] T012 Criar `OrdemixDbContext` em `src/Ordemix.Infrastructure/Persistence/OrdemixDbContext.cs` com filtro global por `CompanyId` e sem `UseSqlite` em `OnConfiguring`
- [ ] T013 Mapear `Company` e `UserAccount` em `src/Ordemix.Infrastructure/Persistence/Configurations/CompanyConfiguration.cs` e `src/Ordemix.Infrastructure/Persistence/Configurations/UserAccountConfiguration.cs`, com chave gerada na aplicação e unicidade de `UserAccount.Email` de `data-model.md` pela forma em minúsculas invariantes
- [ ] T014 Registrar o provider em `src/Ordemix.Infrastructure/DependencyInjection/InfrastructureServiceCollectionExtensions.cs`: `AddOrdemixInfrastructure` lê `Database:Provider` e registra SQLite quando o valor é `Sqlite`. `src/Ordemix.Web/Program.cs` é o único ponto que chama esse registro
- [ ] T015 Gerar a migration inicial SQLite em `src/Ordemix.Infrastructure/Persistence/Migrations/Sqlite/`
- [ ] T016 Implementar cookie authentication, `PasswordHasher` e `ICurrentUser` a partir do cookie em `src/Ordemix.Infrastructure/Identity/`, e o seed de Development com duas empresas e um usuário em cada em `src/Ordemix.Infrastructure/Persistence/DevelopmentSeed.cs`
- [ ] T017 Implementar `OrdemixController` em `src/Ordemix.Web/Controllers/OrdemixController.cs`: envelope `success`, `message` e `data` no sucesso (201 com `Location` na criação), ProblemDetails 400 para validação e regra, ProblemDetails 404 com "Registro não encontrado.", ProblemDetails 409 para conflito, e HTTP 401 sem esse envelope quando não há sessão
- [ ] T018 Implementar `AuthLinkService` em `src/Ordemix.Application/Identity/AuthLinkService.cs` e `AuthController` em `src/Ordemix.Web/Controllers/AuthController.cs` conforme `contracts/auth.md`. O hash de `UserAccount.PasswordHash` de `data-model.md` não entra na resposta
- [ ] T019 Criar `WebApplicationFactory` com um arquivo SQLite por teste em `tests/Ordemix.Integration.Tests/OrdemixWebApplicationFactory.cs`
- [ ] T020 [P] Cobrir o caminho feliz de `POST /api/auth/sign-in`, `GET /api/auth/me` e `POST /api/auth/sign-out` em `tests/Ordemix.Integration.Tests/AuthEndpointTests.cs`, conferindo status e envelope em cada rota
- [ ] T021 [P] Escrever o teste de integração da page `/sign-in` em `tests/Ordemix.Integration.Tests/SignInPageTests.cs`: sem sessão a rota devolve o HTML do formulário, e a page não referencia `DbContext` nem repositório
- [ ] T022 Criar a page `/sign-in` em `src/Ordemix.Web/Pages/SignIn.cshtml` e `src/Ordemix.Web/Pages/SignIn.cshtml.cs`, chamando somente `AuthLinkService`, com texto visível em pt-BR

**Checkpoint**: Sessão, isolamento de empresa e envelope HTTP prontos. As histórias podem começar.

---

## Phase 3: User Story 1 - Cadastrar o que a fábrica produz e consome (Priority: P1) 🎯 MVP

**Goal**: O planejador cadastra, consulta, corrige e inativa produto fabricado, componente e matéria-prima da própria empresa.

**Independent Test**: Cadastrar um produto fabricado, um componente e uma matéria-prima, localizá-los pelo código, corrigir o nome e inativar um item. O cadastro fica consultável sem estrutura e sem ordem.

### Tests for User Story 1

> Escrever estes testes primeiro e vê-los falhar antes da implementação.

- [ ] T023 [P] [US1] Escrever testes de domínio do item em `tests/Ordemix.Domain.Tests/ItemTests.cs`, sem host e sem banco, para código imutável, campos obrigatórios e item inativo que permanece consultável
- [ ] T024 [P] [US1] Escrever testes de `ItemLinkService` em `tests/Ordemix.Application.Tests/ItemLinkServiceTests.cs` com repositório falso: cadastro, código repetido com "Já existe um item com este código.", alteração de nome e unidade mantendo o código, recusa "O código não pode ser alterado." quando o pedido traz outro código, inativação, ausência de código, nome, tipo ou unidade, exclusão recusada com "O registro está em uso e não pode ser excluído." quando estrutura vigente ou ordem fora de `Completed` e `Cancelled` referencia o item, e item de outra empresa como inexistente
- [ ] T025 [P] [US1] Escrever testes de integração de cada rota de `ItemsController` em `tests/Ordemix.Integration.Tests/ItemsEndpointTests.cs`, conferindo status e envelope no caminho feliz de `POST /api/items`, `GET /api/items`, `GET /api/items/{id}`, `PUT /api/items/{id}`, `POST /api/items/{id}/deactivate` e `DELETE /api/items/{id}`, e 404 no id da outra empresa
- [ ] T026 [P] [US1] Escrever o teste de integração da page `/items` em `tests/Ordemix.Integration.Tests/ItemsPageTests.cs`: sessão autenticada recebe HTML, e a page não referencia `DbContext` nem repositório

### Implementation for User Story 1

- [ ] T027 [US1] Criar `Item` em `src/Ordemix.Domain/Basics/Item.cs` com os campos de `data-model.md`: `Item.Id`, `Item.CompanyId`, `Item.Code`, `Item.Name`, `Item.Type`, `Item.UnitOfMeasure`, `Item.IsActive`, `Item.CodeKey`, `Item.NameSearch`
- [ ] T028 [P] [US1] Mapear `Item`, o índice único `(CompanyId, CodeKey)` e o repositório filtrado pela empresa em `src/Ordemix.Infrastructure/Persistence/Configurations/ItemConfiguration.cs` e `src/Ordemix.Infrastructure/Persistence/ItemRepository.cs`, e gerar a migration SQLite correspondente em `src/Ordemix.Infrastructure/Persistence/Migrations/Sqlite/`
- [ ] T029 [P] [US1] Implementar `IItemRepository` e `ItemLinkService` em `src/Ordemix.Application/Basics/IItemRepository.cs` e `src/Ordemix.Application/Basics/ItemLinkService.cs`: cadastrar, consultar por `term`, alterar nome, tipo e unidade, inativar e excluir. Código diferente do atual é recusado. A exclusão consulta uma porta de uso por estrutura vigente e por ordem fora de `Completed` e `Cancelled`. A troca de tipo para fora de `ManufacturedProduct` chama uma porta que remove a estrutura vigente daquele pai; a porta fica vazia até a US3
- [ ] T030 [US1] Implementar `ItemsController` em `src/Ordemix.Web/Controllers/ItemsController.cs` conforme `contracts/items.md`, herdando `OrdemixController` e delegando a `ItemLinkService`
- [ ] T031 [US1] Criar a page `/items` em `src/Ordemix.Web/Pages/Items/Index.cshtml` e `src/Ordemix.Web/Pages/Items/Index.cshtml.cs` para lista, cadastro, correção e inativação, chamando somente `ItemLinkService` e exibindo a mesma mensagem de recusa do `detail`

**Checkpoint**: A história 1 funciona sozinha. O cenário 6 da spec (tipo novo, estrutura retirada e ordem já gerada intacta) fecha na T062, quando estrutura e ordem existem.

---

## Phase 4: User Story 2 - Abrir e acompanhar a ordem de fabricação (Priority: P1)

**Goal**: Criar a ordem em rascunho, liberá-la numa linha ativa, informar o total produzido, concluir ou cancelar, e ver planejado, produzido, diferença e status. Os indicadores da empresa entram neste acompanhamento, conforme o módulo 05 de `plan.md` e `ProductionOverview` em `data-model.md`.

**Independent Test**: Com um produto fabricado ativo e uma linha ativa, criar a ordem em rascunho, liberar, informar a quantidade produzida, concluir e consultar planejado, produzido e status. A estrutura do produto pode estar vazia.

### Tests for User Story 2

> Escrever estes testes primeiro e vê-los falhar antes da implementação.

- [ ] T032 [P] [US2] Escrever testes da máquina de status em `tests/Ordemix.Domain.Tests/ProductionOrderTests.cs`, sem host e sem banco: transições permitidas de `data-model.md`, pulo de status recusado, produzido zero na criação e redução que permaneceria maior que zero só em `InProduction`
- [ ] T033 [P] [US2] Escrever testes de `ProductionOrderLinkService` em `tests/Ordemix.Application.Tests/ProductionOrderLinkServiceTests.cs`: rascunho com código `OP-`, cópia vazia, liberação com linha ativa, recusa de liberação com linha inativa, recusa de criação para item inativo e para item que não é `ManufacturedProduct`, rascunho editável e ordem de outra empresa como inexistente
- [ ] T034 [P] [US2] Escrever testes de `ProductionExecutionLinkService` em `tests/Ordemix.Application.Tests/ProductionExecutionLinkServiceTests.cs`: primeiro total maior que zero leva a `InProduction`, redução acima de zero permanece em `InProduction`, redução a zero é recusada e o status permanece, conclusão, cancelamento, e recusa quando `expectedProducedQuantity` não é o total armazenado
- [ ] T035 [P] [US2] Escrever testes de `ProductionOverviewLinkService` em `tests/Ordemix.Application.Tests/ProductionOverviewLinkServiceTests.cs` para contagens, `openCount` e somas que ignoram ordens `Cancelled`
- [ ] T036 [P] [US2] Escrever testes de integração em `tests/Ordemix.Integration.Tests/ProductionOrdersEndpointTests.cs` e `tests/Ordemix.Integration.Tests/ProductionLinesEndpointTests.cs`. Conferir status e envelope no caminho feliz de `POST /api/production-orders`, `GET /api/production-orders`, `GET /api/production-orders/{id}`, `PUT /api/production-orders/{id}`, `POST /api/production-orders/{id}/release`, `POST /api/production-orders/{id}/produced-quantity`, `POST /api/production-orders/{id}/complete`, `POST /api/production-orders/{id}/cancel`, `GET /api/production-overview`, `POST /api/production-lines`, `GET /api/production-lines`, `GET /api/production-lines/{id}` e `PUT /api/production-lines/{id}`. Incluir um 400 de regra e o 409 de quantidade produzida
- [ ] T037 [P] [US2] Escrever testes de integração das pages `/production-orders`, `/production-orders/{id}` e `/overview` em `tests/Ordemix.Integration.Tests/ProductionOrdersPageTests.cs`: sessão autenticada recebe HTML, e as pages não referenciam `DbContext` nem repositório

### Implementation for User Story 2

- [ ] T038 [P] [US2] Criar `ProductionLine` em `src/Ordemix.Domain/Basics/ProductionLine.cs` com os campos de `data-model.md`: `ProductionLine.Id`, `ProductionLine.CompanyId`, `ProductionLine.Code`, `ProductionLine.Name`, `ProductionLine.IsActive`, `ProductionLine.CodeKey`, `ProductionLine.NameSearch`
- [ ] T039 [P] [US2] Criar `CompanyCounter` em `src/Ordemix.Domain/ProductionOrders/CompanyCounter.cs` com os campos de `data-model.md`: `CompanyCounter.CompanyId`, `CompanyCounter.Series`, `CompanyCounter.NextNumber`
- [ ] T040 [P] [US2] Criar `OrderStatus`, `ProductionOrder` e `FrozenComponent` em `src/Ordemix.Domain/ProductionOrders/OrderStatus.cs`, `src/Ordemix.Domain/ProductionOrders/ProductionOrder.cs` e `src/Ordemix.Domain/ProductionOrders/FrozenComponent.cs` com os campos de `data-model.md`: `ProductionOrder.Id`, `ProductionOrder.CompanyId`, `ProductionOrder.Code`, `ProductionOrder.ItemId`, `ProductionOrder.ProductCode`, `ProductionOrder.ProductName`, `ProductionOrder.ProductType`, `ProductionOrder.ProductUnit`, `ProductionOrder.ProductionLineId`, `ProductionOrder.LineCode`, `ProductionOrder.LineName`, `ProductionOrder.PlannedQuantity`, `ProductionOrder.ProducedQuantity`, `ProductionOrder.Status`, `ProductionOrder.CreatedAtUtc`, `FrozenComponent.Id`, `FrozenComponent.ProductionOrderId`, `FrozenComponent.ParentFrozenComponentId`, `FrozenComponent.Code`, `FrozenComponent.Name`, `FrozenComponent.Type`, `FrozenComponent.UnitOfMeasure`, `FrozenComponent.Quantity`
- [ ] T041 [US2] Mapear linha, contador, ordem e cópia em `src/Ordemix.Infrastructure/Persistence/Configurations/` e nos repositórios `src/Ordemix.Infrastructure/Persistence/ProductionLineRepository.cs` e `src/Ordemix.Infrastructure/Persistence/ProductionOrderRepository.cs`. Configurar `ProductionOrder.ProducedQuantity` e `CompanyCounter.NextNumber` de `data-model.md` como concurrency token do EF com `IsConcurrencyToken`. O incremento do contador e a inserção da ordem ocorrem na mesma transação. Gerar a migration SQLite em `src/Ordemix.Infrastructure/Persistence/Migrations/Sqlite/`
- [ ] T042 [P] [US2] Implementar `IProductionLineRepository` e o cadastro mínimo da linha (criar, listar por `term`, obter e renomear) em `src/Ordemix.Application/Basics/IProductionLineRepository.cs` e `src/Ordemix.Application/Basics/ProductionLineLinkService.cs`
- [ ] T043 [US2] Implementar `ProductionOrderLinkService` em `src/Ordemix.Application/ProductionOrders/ProductionOrderLinkService.cs`: criar rascunho, alterar produto, quantidade planejada e linha só em `Draft`, liberar e consultar. A criação exige item ativo e `ManufacturedProduct`. A liberação exige quantidade planejada positiva, linha ativa e cópia de produto fabricado, sem reavaliar o tipo atual do cadastro. A cópia nasce vazia até a T061 percorrer a estrutura. Trocar o produto em rascunho substitui a cópia. `difference` é calculada na leitura
- [ ] T044 [US2] Implementar `ProductionExecutionLinkService` em `src/Ordemix.Application/ProductionExecution/ProductionExecutionLinkService.cs`: informar `producedQuantity` com `expectedProducedQuantity`, concluir e cancelar. Total zero ou negativo é recusado. Traduzir `DbUpdateConcurrencyException` para a mesma recusa de total desatualizado, mantendo o valor armazenado
- [ ] T045 [US2] Implementar `ProductionOverviewLinkService` em `src/Ordemix.Application/Indicators/ProductionOverviewLinkService.cs` com os campos de `data-model.md`: `ProductionOverview.DraftCount`, `ProductionOverview.ReleasedCount`, `ProductionOverview.InProductionCount`, `ProductionOverview.CompletedCount`, `ProductionOverview.CancelledCount`, `ProductionOverview.OpenCount`, `ProductionOverview.PlannedQuantity`, `ProductionOverview.ProducedQuantity`, `ProductionOverview.Difference`
- [ ] T046 [US2] Implementar `ProductionLinesController` em `src/Ordemix.Web/Controllers/ProductionLinesController.cs` com `POST`, `GET` da coleção, `GET` por id e `PUT` de `contracts/production-lines.md`, delegando a `ProductionLineLinkService`
- [ ] T047 [US2] Implementar `ProductionOrdersController` em `src/Ordemix.Web/Controllers/ProductionOrdersController.cs` conforme `contracts/production-orders.md`, usando `ProductionOrderLinkService` na criação, no rascunho, na liberação e na consulta, e `ProductionExecutionLinkService` na quantidade produzida, na conclusão e no cancelamento
- [ ] T048 [US2] Implementar `ProductionOverviewController` em `src/Ordemix.Web/Controllers/ProductionOverviewController.cs` conforme `contracts/production-overview.md`
- [ ] T049 [US2] Criar as pages `/production-orders` e `/production-orders/{id}` em `src/Ordemix.Web/Pages/ProductionOrders/Index.cshtml`, `src/Ordemix.Web/Pages/ProductionOrders/Index.cshtml.cs`, `src/Ordemix.Web/Pages/ProductionOrders/Detail.cshtml` e `src/Ordemix.Web/Pages/ProductionOrders/Detail.cshtml.cs`. A page da ordem mostra juntos quantidade planejada, quantidade produzida, diferença, status e a cópia da estrutura
- [ ] T050 [US2] Criar a page `/overview` em `src/Ordemix.Web/Pages/Overview/Index.cshtml` e `src/Ordemix.Web/Pages/Overview/Index.cshtml.cs`, chamando somente `ProductionOverviewLinkService`

**Checkpoint**: A história 2 acompanha a fabricação com cópia vazia. A cópia preenchida pela estrutura vigente entra na T061.

---

## Phase 5: User Story 3 - Definir a estrutura do produto (Priority: P2)

**Goal**: Montar e consultar a estrutura vigente multinível de um produto fabricado, recusando ciclo, repetição no mesmo pai e quantidade inválida.

**Independent Test**: Com itens já cadastrados, montar a estrutura de um produto fabricado com componente e matéria-prima, incluir um subproduto fabricado e consultar todos os níveis, sem abrir ordem.

### Tests for User Story 3

> Escrever estes testes primeiro e vê-los falhar antes da implementação.

- [ ] T051 [P] [US3] Escrever testes de `StructureGraph` em `tests/Ordemix.Domain.Tests/StructureGraphTests.cs`, sem host e sem banco: ciclo direto, ciclo com um nível intermediário, componente repetido no mesmo pai e o mesmo componente sob outro pai
- [ ] T052 [P] [US3] Escrever testes de `ProductStructureLinkService` em `tests/Ordemix.Application.Tests/ProductStructureLinkServiceTests.cs`: inclusão, alteração de quantidade, remoção da aresta direta, consulta da árvore, pai que não é produto fabricado, item inativo e quantidade com 4 ou mais casas decimais
- [ ] T053 [P] [US3] Escrever testes de integração de cada rota de `ProductStructuresController` em `tests/Ordemix.Integration.Tests/ProductStructuresEndpointTests.cs`, conferindo status e envelope no caminho feliz de `GET /api/items/{itemId}/structure`, `POST /api/items/{itemId}/structure/lines`, `PATCH /api/items/{itemId}/structure/lines/{componentItemId}` e `DELETE /api/items/{itemId}/structure/lines/{componentItemId}`, incluindo árvore com dois níveis
- [ ] T054 [P] [US3] Escrever o teste de integração da page `/items/{id}/structure` em `tests/Ordemix.Integration.Tests/ProductStructurePageTests.cs`: sessão autenticada recebe HTML, e a page não referencia `DbContext` nem repositório

### Implementation for User Story 3

- [ ] T055 [P] [US3] Criar `StructureLine` em `src/Ordemix.Domain/ProductEngineering/StructureLine.cs` com os campos de `data-model.md`: `StructureLine.Id`, `StructureLine.CompanyId`, `StructureLine.ParentItemId`, `StructureLine.ComponentItemId`, `StructureLine.Quantity`
- [ ] T056 [P] [US3] Implementar `StructureGraph` em `src/Ordemix.Domain/ProductEngineering/StructureGraph.cs` para recusar aresta que feche ciclo direto ou indireto e componente repetido no mesmo pai
- [ ] T057 [US3] Mapear `StructureLine` com índice único `(ParentItemId, ComponentItemId)` em `src/Ordemix.Infrastructure/Persistence/Configurations/StructureLineConfiguration.cs` e `src/Ordemix.Infrastructure/Persistence/StructureLineRepository.cs`, e gerar a migration SQLite em `src/Ordemix.Infrastructure/Persistence/Migrations/Sqlite/`
- [ ] T058 [US3] Implementar `ProductStructureLinkService` em `src/Ordemix.Application/ProductEngineering/ProductStructureLinkService.cs`: incluir linha, alterar quantidade, remover aresta direta e devolver a árvore inteira. As mensagens canônicas vêm de `contracts/http.md`
- [ ] T059 [US3] Implementar `ProductStructuresController` em `src/Ordemix.Web/Controllers/ProductStructuresController.cs` conforme `contracts/product-structures.md`
- [ ] T060 [US3] Criar a page `/items/{id}/structure` em `src/Ordemix.Web/Pages/Items/Structure.cshtml` e `src/Ordemix.Web/Pages/Items/Structure.cshtml.cs` para a árvore vigente, inclusão, quantidade e remoção, chamando somente `ProductStructureLinkService`
- [ ] T061 [US3] Em `src/Ordemix.Application/ProductionOrders/ProductionOrderLinkService.cs`, na criação da ordem e na troca de produto em rascunho, percorrer a estrutura vigente e gravar `FrozenComponent` com código, nome, tipo, unidade e quantidade. Ordem sem estrutura grava cópia vazia. A cópia não tem endpoint de edição nem chave estrangeira de conteúdo para `Item`
- [ ] T062 [US3] Em `src/Ordemix.Application/Basics/ItemLinkService.cs`, ao sair de `ManufacturedProduct`, remover as `StructureLine` daquele pai. Nova estrutura e nova ordem para esse item ficam recusadas até o tipo voltar. As cópias já gravadas permanecem

**Checkpoint**: A composição oficial é consultável sem ordem. Ordens já geradas conservam a cópia da criação, e a ordem nova recebe a estrutura vigente.

---

## Phase 6: User Story 4 - Cadastrar linhas de produção e recursos (Priority: P2)

**Goal**: Completar a capacidade da fábrica: recursos da linha, inativação e exclusão da linha quando não há ordem em aberto, e a tela que reúne linha e recurso.

**Independent Test**: Cadastrar uma linha, vincular dois recursos, inativar um recurso e confirmar que uma ordem só pode ser liberada com linha ativa.

### Tests for User Story 4

> Escrever estes testes primeiro e vê-los falhar antes da implementação.

- [ ] T063 [P] [US4] Escrever testes de domínio do recurso em `tests/Ordemix.Domain.Tests/ProductionResourceTests.cs`, sem host e sem banco, para código imutável e vínculo com exatamente uma linha
- [ ] T064 [P] [US4] Escrever testes de `ProductionLineLinkService` em `tests/Ordemix.Application.Tests/ProductionLineLinkServiceTests.cs`: inativar e excluir linha com ordem em `Draft`, `Released` ou `InProduction` é recusado; depois de concluída ou cancelada, a inativação segue
- [ ] T065 [P] [US4] Escrever testes de `ProductionResourceLinkService` em `tests/Ordemix.Application.Tests/ProductionResourceLinkServiceTests.cs`: recurso em linha ativa, recusa de linha inativa, código único na empresa e inativação sem consultar ordem
- [ ] T066 [P] [US4] Escrever testes de integração em `tests/Ordemix.Integration.Tests/ProductionCapacityEndpointTests.cs`. Conferir status e envelope no caminho feliz de `POST /api/production-lines/{id}/deactivate`, `DELETE /api/production-lines/{id}`, `POST /api/production-resources`, `GET /api/production-resources`, `GET /api/production-resources/{id}`, `PUT /api/production-resources/{id}`, `POST /api/production-resources/{id}/deactivate` e `DELETE /api/production-resources/{id}`. Incluir a recusa de liberar ordem em linha inativa
- [ ] T067 [P] [US4] Escrever o teste de integração da page `/production-lines` em `tests/Ordemix.Integration.Tests/ProductionLinesPageTests.cs`: sessão autenticada recebe HTML, e a page não referencia `DbContext` nem repositório

### Implementation for User Story 4

- [ ] T068 [US4] Criar `ProductionResource` em `src/Ordemix.Domain/Basics/ProductionResource.cs` com os campos de `data-model.md`: `ProductionResource.Id`, `ProductionResource.CompanyId`, `ProductionResource.ProductionLineId`, `ProductionResource.Code`, `ProductionResource.Name`, `ProductionResource.IsActive`, `ProductionResource.CodeKey`, `ProductionResource.NameSearch`
- [ ] T069 [US4] Mapear `ProductionResource` com índice único `(CompanyId, CodeKey)` em `src/Ordemix.Infrastructure/Persistence/Configurations/ProductionResourceConfiguration.cs` e `src/Ordemix.Infrastructure/Persistence/ProductionResourceRepository.cs`, e gerar a migration SQLite em `src/Ordemix.Infrastructure/Persistence/Migrations/Sqlite/`
- [ ] T070 [P] [US4] Implementar `ProductionResourceLinkService` em `src/Ordemix.Application/Basics/ProductionResourceLinkService.cs`: cadastrar, consultar por `term`, alterar nome e linha, inativar e excluir. Novo vínculo só com linha ativa da mesma empresa. Inativação e exclusão não consultam ordem
- [ ] T071 [P] [US4] Estender `ProductionLineLinkService` em `src/Ordemix.Application/Basics/ProductionLineLinkService.cs` com inativação e exclusão: ordem em `Draft`, `Released` ou `InProduction` bloqueia as duas operações
- [ ] T072 [US4] Implementar `ProductionResourcesController` em `src/Ordemix.Web/Controllers/ProductionResourcesController.cs` conforme `contracts/production-resources.md`
- [ ] T073 [US4] Acrescentar `POST /{id}/deactivate` e `DELETE /{id}` em `src/Ordemix.Web/Controllers/ProductionLinesController.cs` conforme `contracts/production-lines.md`
- [ ] T074 [US4] Criar a page `/production-lines` em `src/Ordemix.Web/Pages/ProductionLines/Index.cshtml` e `src/Ordemix.Web/Pages/ProductionLines/Index.cshtml.cs` para linhas e recursos, chamando somente `ProductionLineLinkService` e `ProductionResourceLinkService`

**Checkpoint**: A linha ativa libera a ordem. O recurso identifica a capacidade e não recebe quantidade da ordem.

---

## Phase 7: Polish & Cross-Cutting Concerns

**Purpose**: Critérios de sucesso que atravessam as histórias e a validação do quickstart

- [ ] T075 [P] Estender o isolamento do pipeline a estrutura, linha, recurso e ordem em `tests/Ordemix.Integration.Tests/TenantIsolationTests.cs`, com duas empresas e 404 para id alheio
- [ ] T076 [P] Cobrir SC-004 em `tests/Ordemix.Integration.Tests/FirstAttemptVolumeTests.cs`: 20 cadastros de item e 20 criações de ordem com dados obrigatórios válidos, no mínimo 19 de cada 20 concluídos na primeira tentativa
- [ ] T077 [P] Cobrir SC-007 em `tests/Ordemix.Integration.Tests/LookupPerformanceTests.cs`: semear 1.000 itens, 500 produtos estruturados e 2.000 ordens e localizar um código conhecido em até 3 segundos. O critério de falha é o da SC-007. A meta de menos de 300 ms em `plan.md` permanece alvo de desenvolvimento local e não reprova este teste
- [ ] T078 [P] Registrar em `docs/controle-producao.md` os módulos, os projetos e o ponteiro para `specs/001-controle-producao/quickstart.md`
- [ ] T079 [P] Acrescentar em `tests/Ordemix.Integration.Tests/AuthEndpointTests.cs` a verificação de que a resposta autenticada não contém `passwordHash`
- [ ] T080 Executar as três suítes e os cenários 1 a 5 de `specs/001-controle-producao/quickstart.md`

---

## Dependencies & Execution Order

### Phase Dependencies

- **Setup (Phase 1)**: sem dependências.
- **Foundational (Phase 2)**: depende do Setup. Bloqueia todas as histórias.
- **User Story 1 (Phase 3)**: depende da Foundational.
- **User Story 2 (Phase 4)**: depende da US1, porque a ordem exige produto fabricado ativo. O cadastro mínimo da linha nasce nesta fase para a liberação P1 não esperar a US4.
- **User Story 3 (Phase 5)**: depende da US1. A T061 e a T062 dependem também da US2, porque gravam `FrozenComponent` e preservam a cópia da ordem.
- **User Story 4 (Phase 6)**: depende da linha criada na US2. A recusa de inativar linha com ordem em aberto depende das ordens da US2. O recurso em si não depende da estrutura.
- **Polish (Phase 7)**: depende das histórias desejadas. SC-007 usa item, estrutura e ordem.

### User Story Dependencies

- **User Story 1 (P1)**: começa após a Phase 2. Não depende de outra história para o teste independente.
- **User Story 2 (P1)**: começa após a US1. Não depende da estrutura: a cópia pode nascer vazia.
- **User Story 3 (P2)**: começa após a US1. O teste independente não abre ordem. A preservação da cópia (T061, T062) espera a US2.
- **User Story 4 (P2)**: começa após a US2. O teste independente usa a liberação da US2 para provar que linha inativa não libera ordem.

### Within Each User Story

- Testes escritos primeiro, falhando antes da implementação.
- Entidade antes do repositório e do `LinkService`.
- `LinkService` antes do controller e da Razor Page.
- Controller e page vêm depois do `LinkService` da mesma fase e não levam `[P]`.
- A migration da história fica no projeto de infraestrutura e não corre em paralelo com outra migration.

### Parallel Opportunities

- T003 e T004 em paralelo depois de T001 e T002.
- T005 e T006 em paralelo. Depois de T007, T008 e T009 em paralelo. T020 e T021 em paralelo depois de T019. A page T022 vem em seguida.
- Depois da Phase 2, a US1 é o primeiro incremento. Com a US1 pronta, a US2 e o miolo da US3 (T051 a T060) podem avançar em paralelo. T061 e T062 esperam o `ProductionOrderLinkService` da US2.
- A US4 espera a US2.
- Dentro de cada história, os testes marcados [P] usam arquivos diferentes e podem ser escritos juntos. As entidades marcadas [P] também.

---

## Parallel Example: User Story 1

```bash
Task: "Escrever testes de domínio do item em tests/Ordemix.Domain.Tests/ItemTests.cs"
Task: "Escrever testes de ItemLinkService em tests/Ordemix.Application.Tests/ItemLinkServiceTests.cs"
Task: "Escrever o teste de integração de ItemsController em tests/Ordemix.Integration.Tests/ItemsEndpointTests.cs"

# Depois de T027:
Task: "Mapear Item em src/Ordemix.Infrastructure/Persistence/"
Task: "Implementar ItemLinkService em src/Ordemix.Application/Basics/ItemLinkService.cs"
```

## Parallel Example: User Story 2

```bash
Task: "Escrever testes da máquina de status em tests/Ordemix.Domain.Tests/ProductionOrderTests.cs"
Task: "Escrever testes de ProductionOrderLinkService em tests/Ordemix.Application.Tests/ProductionOrderLinkServiceTests.cs"
Task: "Escrever testes de ProductionExecutionLinkService em tests/Ordemix.Application.Tests/ProductionExecutionLinkServiceTests.cs"
Task: "Escrever testes de ProductionOverviewLinkService em tests/Ordemix.Application.Tests/ProductionOverviewLinkServiceTests.cs"

# Depois dos testes, as três entidades:
Task: "Criar ProductionLine em src/Ordemix.Domain/Basics/ProductionLine.cs"
Task: "Criar CompanyCounter em src/Ordemix.Domain/ProductionOrders/CompanyCounter.cs"
Task: "Criar ProductionOrder e FrozenComponent em src/Ordemix.Domain/ProductionOrders/"
```

## Parallel Example: User Story 3

```bash
Task: "Escrever testes de StructureGraph em tests/Ordemix.Domain.Tests/StructureGraphTests.cs"
Task: "Escrever testes de ProductStructureLinkService em tests/Ordemix.Application.Tests/ProductStructureLinkServiceTests.cs"
Task: "Escrever o teste de integração em tests/Ordemix.Integration.Tests/ProductStructuresEndpointTests.cs"

# Depois dos testes:
Task: "Criar StructureLine em src/Ordemix.Domain/ProductEngineering/StructureLine.cs"
Task: "Implementar StructureGraph em src/Ordemix.Domain/ProductEngineering/StructureGraph.cs"
```

## Parallel Example: User Story 4

```bash
Task: "Escrever testes de domínio do recurso em tests/Ordemix.Domain.Tests/ProductionResourceTests.cs"
Task: "Escrever testes de ProductionLineLinkService em tests/Ordemix.Application.Tests/ProductionLineLinkServiceTests.cs"
Task: "Escrever testes de ProductionResourceLinkService em tests/Ordemix.Application.Tests/ProductionResourceLinkServiceTests.cs"
Task: "Escrever o teste de integração em tests/Ordemix.Integration.Tests/ProductionCapacityEndpointTests.cs"

# Depois de T069:
Task: "Implementar ProductionResourceLinkService em src/Ordemix.Application/Basics/ProductionResourceLinkService.cs"
Task: "Estender ProductionLineLinkService em src/Ordemix.Application/Basics/ProductionLineLinkService.cs"
```

---

## Implementation Strategy

### MVP First (User Story 1 Only)

1. Completar a Phase 1: Setup.
2. Completar a Phase 2: Foundational.
3. Completar a Phase 3: User Story 1.
4. Parar e validar o cadastro de itens isolado por empresa.
5. Demonstrar a lista consultável antes de abrir ordem.

### Incremental Delivery

1. Setup + Foundational deixam a sessão e o envelope prontos.
2. User Story 1 entrega o cadastro. Este é o MVP.
3. User Story 2 entrega o acompanhamento da fabricação, com cópia vazia se ainda não houver estrutura.
4. User Story 3 entrega a composição oficial e passa a preencher a cópia das ordens.
5. User Story 4 entrega recurso e a regra de linha com ordem em aberto.
6. A Phase 7 prova isolamento, volume da SC-004, busca da SC-007 e o quickstart.

### Parallel Team Strategy

1. O time completa Setup e Foundational junto.
2. Em seguida, uma pessoa faz a US1.
3. Com a US1 pronta: uma pessoa segue a US2; outra escreve a estrutura da US3 até a T060.
4. Quem terminou a US2 assume a US4. Quem faz a US3 fecha T061 e T062 quando o serviço da ordem existir.
5. A Phase 7 espera item, estrutura e ordem.

---

## Notes

- Tarefas [P] usam arquivos diferentes e não dependem de tarefa incompleta.
- O rótulo [USn] liga a tarefa à história da spec.
- Cada história tem teste independente. A US2 não precisa da estrutura. A US3 não precisa da ordem para o teste independente.
- O cenário 6 da US1 e a cópia congelada da US2 ficam completos quando a T061 e a T062 existem.
- Inativação e exclusão da linha com ordem em aberto ficam na US4 porque essa regra precisa da ordem da US2. O cadastro da linha usado na liberação fica na US2.
- Mensagens de recusa canônicas estão em `contracts/http.md`. O `LinkService` traduz a recusa do domínio para pt-BR. Controller e Razor Page não decidem a regra.
- Commit no formato Conventional Commits: `tipo:descritivo`.
