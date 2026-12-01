# Data Model: Controle básico da produção

Modelo da feature `001-controle-producao`. Nomes de tipo e de campo são os identificadores do código. Mensagens citadas aqui são as que o `LinkService` devolve em pt-BR; o domínio sinaliza o motivo, não a frase.

Escopo de tenant: `Company.Id` delimita item, estrutura, linha, recurso, contador e ordem. Nenhuma associação atravessa empresas.

## Company

Empresa provisionada. Não há endpoint de cadastro nesta feature.

- `Company.Id`: `Guid`, obrigatório, gerado na aplicação.
- `Company.Name`: texto, obrigatório, aparado, de 1 a 200 caracteres.

## UserAccount

Pessoa que entra na empresa. Sem papéis. Sem endpoint de cadastro.

- `UserAccount.Id`: `Guid`, obrigatório, gerado na aplicação.
- `UserAccount.CompanyId`: `Guid`, obrigatório, referencia `Company.Id`.
- `UserAccount.Name`: texto, obrigatório, aparado, de 1 a 200 caracteres.
- `UserAccount.Email`: texto, obrigatório, aparado, de 1 a 200 caracteres, único no sistema pela forma em minúsculas invariantes.
- `UserAccount.PasswordHash`: texto, obrigatório, produzido por `PasswordHasher`. Nunca é devolvido na API.

## Item

Produto fabricado, componente ou matéria-prima.

- `Item.Id`: `Guid`, obrigatório, gerado na aplicação.
- `Item.CompanyId`: `Guid`, obrigatório.
- `Item.Code`: texto, obrigatório, aparado, de 1 a 40 caracteres, imutável após a criação. A comparação de unicidade usa a forma em maiúsculas invariantes. Dois itens da mesma empresa não podem coincidir nessa forma, estejam ativos ou inativos.
- `Item.Name`: texto, obrigatório, aparado, de 1 a 200 caracteres.
- `Item.Type`: obrigatório. Valores: `ManufacturedProduct`, `Component`, `RawMaterial`. Pode mudar depois do cadastro.
- `Item.UnitOfMeasure`: texto, obrigatório, aparado, de 1 a 20 caracteres. Não há conversão.
- `Item.IsActive`: booleano, obrigatório. Nasce `true`.
- `Item.CodeKey`: texto, obrigatório, derivado de `Item.Code`, não editável pelo cliente. Índice único `(CompanyId, CodeKey)`.
- `Item.NameSearch`: texto, obrigatório, derivado de `Item.Name`, não editável pelo cliente.

Regras:

- Código, nome, tipo ou unidade ausentes são recusados.
- Item inativo continua consultável e não entra em estrutura nova nem em ordem nova.
- Item referenciado por `StructureLine` vigente, ou por ordem que não está `Completed` nem `Cancelled`, não pode ser excluído.
- Se `Item.Type` deixar de ser `ManufacturedProduct`, todas as `StructureLine` com aquele `ParentItemId` são removidas. Nova estrutura e nova ordem para esse item são recusadas até o tipo voltar a ser `ManufacturedProduct`. Ordens já geradas não mudam.

## StructureLine

Aresta direta da estrutura vigente. A árvore é o conjunto dessas arestas. Não há entidade de versão.

- `StructureLine.Id`: `Guid`, obrigatório, gerado na aplicação.
- `StructureLine.CompanyId`: `Guid`, obrigatório, igual ao da empresa do pai e do componente.
- `StructureLine.ParentItemId`: `Guid`, obrigatório. O item pai existe, está ativo e é `ManufacturedProduct` no momento da inclusão.
- `StructureLine.ComponentItemId`: `Guid`, obrigatório. O componente existe, está ativo e pertence à mesma empresa. Não pode ser igual ao pai na mesma aresta.
- `StructureLine.Quantity`: `Quantity`, obrigatório, maior que zero, no máximo 3 casas decimais, precisão máxima 18. Quantidade zero, negativa ou com 4 ou mais casas é recusada, sem arredondar.

Índice único `(ParentItemId, ComponentItemId)`.

Regras:

- Incluir de novo o mesmo componente no mesmo pai é recusado. A quantidade não é somada. A orientação é alterar a linha existente.
- O mesmo componente pode aparecer sob outro pai.
- `StructureGraph` recusa a aresta se o componente já alcança o pai, direto ou por níveis intermediários.
- Componente ou matéria-prima não recebe linhas como pai.
- A consulta devolve a árvore inteira, da raiz até as folhas, com item e quantidade em cada nível.

## ProductionLine

- `ProductionLine.Id`: `Guid`, obrigatório, gerado na aplicação.
- `ProductionLine.CompanyId`: `Guid`, obrigatório.
- `ProductionLine.Code`: texto, obrigatório, aparado, de 1 a 40 caracteres, imutável. Único na empresa pela forma em maiúsculas.
- `ProductionLine.Name`: texto, obrigatório, aparado, de 1 a 200 caracteres.
- `ProductionLine.IsActive`: booleano, obrigatório. Nasce `true`.
- `ProductionLine.CodeKey`: texto, obrigatório, derivado, não editável pelo cliente. Índice único `(CompanyId, CodeKey)`.
- `ProductionLine.NameSearch`: texto, obrigatório, derivado, não editável pelo cliente.

Regras:

- Linha inativa não libera ordem.
- Linha com ordem em `Draft`, `Released` ou `InProduction` não pode ser inativada nem excluída.
- Linha sem essas referências pode ser excluída.

## ProductionResource

- `ProductionResource.Id`: `Guid`, obrigatório, gerado na aplicação.
- `ProductionResource.CompanyId`: `Guid`, obrigatório.
- `ProductionResource.ProductionLineId`: `Guid`, obrigatório. Exatamente uma linha, da mesma empresa. Inclusão só com a linha ativa.
- `ProductionResource.Code`: texto, obrigatório, aparado, de 1 a 40 caracteres, imutável. Único na empresa pela forma em maiúsculas, não apenas na linha.
- `ProductionResource.Name`: texto, obrigatório, aparado, de 1 a 200 caracteres.
- `ProductionResource.IsActive`: booleano, obrigatório. Nasce `true`.
- `ProductionResource.CodeKey`: texto, obrigatório, derivado. Índice único `(CompanyId, CodeKey)`.
- `ProductionResource.NameSearch`: texto, obrigatório, derivado.

Regras:

- A ordem não referencia recurso nesta feature. Inativar ou excluir recurso não consulta ordem.
- Recurso inativo permanece consultável e não é oferecido como capacidade nova. Não há vínculo novo a inventar além do cadastro.

## CompanyCounter

- `CompanyCounter.CompanyId`: `Guid`, obrigatório, parte da chave.
- `CompanyCounter.Series`: texto, obrigatório, parte da chave. Nesta feature o valor é `ProductionOrder`.
- `CompanyCounter.NextNumber`: inteiro, obrigatório, começa em 1. É concurrency token.

A ordem recebe `OP-` mais `NextNumber` com largura mínima de 6 dígitos. O contador avança na mesma transação.

## ProductionOrder

- `ProductionOrder.Id`: `Guid`, obrigatório, gerado na aplicação.
- `ProductionOrder.CompanyId`: `Guid`, obrigatório.
- `ProductionOrder.Code`: texto, obrigatório, gerado pelo sistema, único na empresa, padrão `OP-` e número. Não é editável. Máximo de 20 caracteres.
- `ProductionOrder.ItemId`: `Guid`, obrigatório. Na criação, e na troca de produto em rascunho, o item está ativo e é `ManufacturedProduct`.
- `ProductionOrder.ProductCode`: texto, obrigatório, cópia do código do produto no momento da criação ou da troca em rascunho. Máximo de 40 caracteres.
- `ProductionOrder.ProductName`: texto, obrigatório, cópia do nome. Máximo de 200 caracteres.
- `ProductionOrder.ProductType`: obrigatório, cópia do tipo. Permanece `ManufacturedProduct` na cópia mesmo se o cadastro mudar depois.
- `ProductionOrder.ProductUnit`: texto, obrigatório, cópia da unidade. Máximo de 20 caracteres.
- `ProductionOrder.ProductionLineId`: `Guid`, opcional enquanto `Draft`. Obrigatório a partir de `Released`.
- `ProductionOrder.LineCode`: texto, opcional no rascunho sem linha; obrigatório quando há linha. Cópia do código da linha no momento em que a linha é associada. Máximo de 40 caracteres.
- `ProductionOrder.LineName`: texto, mesma regra de presença de `LineCode`. Cópia do nome. Máximo de 200 caracteres.
- `ProductionOrder.PlannedQuantity`: `Quantity`, obrigatório, maior que zero, no máximo 3 casas decimais.
- `ProductionOrder.ProducedQuantity`: `Quantity`, obrigatório, nasce zero. É concurrency token do EF. No máximo 3 casas decimais. Nunca negativo.
- `ProductionOrder.Status`: obrigatório. Valores: `Draft`, `Released`, `InProduction`, `Completed`, `Cancelled`. Nasce `Draft`.
- `ProductionOrder.CreatedAtUtc`: `DateTime`, obrigatório, UTC, definido na criação. Não é data de produção.

`difference` não é coluna. Na leitura, `producedQuantity - plannedQuantity`.

### Transições de `ProductionOrder.Status`

| De | Para | Condição |
|----|------|----------|
| `Draft` | `Released` | `PlannedQuantity` maior que zero, linha ativa gravada na ordem, cópia de produto fabricado já existente. O tipo atual do cadastro não é reavaliado. |
| `Draft` | `Cancelled` | `ProducedQuantity` igual a zero. |
| `Released` | `InProduction` | Primeiro total produzido maior que zero. A transição ocorre dentro do informe de quantidade, não como comando separado. |
| `Released` | `Cancelled` | `ProducedQuantity` igual a zero. |
| `InProduction` | `Completed` | Ação explícita e `ProducedQuantity` maior que zero. O total pode estar abaixo ou acima do planejado. |
| `InProduction` | `Cancelled` | Somente se `ProducedQuantity` for zero. Na prática o informe que abriu `InProduction` já é maior que zero, então o cancelamento nesse estado é recusado enquanto o total não for zero. Como reduzir a zero também é recusado, ordem `InProduction` não cancela. |
| `Completed` | — | Sem saída. |
| `Cancelled` | — | Sem saída. |

Pular status é recusado. Exemplos recusados: `Draft` para `Completed`, `Released` para `Completed` sem quantidade produzida.

Em `Draft` é permitido alterar produto, quantidade planejada e linha. Trocar o produto substitui `FrozenComponent` pela estrutura vigente do novo produto e atualiza a cópia do cabeçalho. `ProducedQuantity` permanece zero. A cópia não tem endpoint de edição.

A partir de `Released`, produto, quantidade planejada e linha não mudam.

`Completed` e `Cancelled` não aceitam mudança de produto, quantidades, linha ou status.

Informe de `ProducedQuantity`:

- Permitido só em `Released` e `InProduction`.
- O total novo é maior que zero e tem no máximo 3 casas.
- Em `InProduction`, o total pode diminuir se continuar maior que zero. O status permanece `InProduction`.
- Zero ou negativo é recusado.
- O comando só grava se o armazenado ainda for `expectedProducedQuantity`.

## FrozenComponent

Nó da cópia. Sem chave estrangeira para `Item` nem para `StructureLine`.

- `FrozenComponent.Id`: `Guid`, obrigatório, gerado na aplicação.
- `FrozenComponent.ProductionOrderId`: `Guid`, obrigatório.
- `FrozenComponent.ParentFrozenComponentId`: `Guid`, opcional. Vazio significa componente direto do produto da ordem.
- `FrozenComponent.Code`: texto, obrigatório, de 1 a 40 caracteres.
- `FrozenComponent.Name`: texto, obrigatório, de 1 a 200 caracteres.
- `FrozenComponent.Type`: obrigatório. Os mesmos valores de `Item.Type`.
- `FrozenComponent.UnitOfMeasure`: texto, obrigatório, de 1 a 20 caracteres.
- `FrozenComponent.Quantity`: `Quantity`, obrigatório, maior que zero, no máximo 3 casas decimais.

A cópia permanece em todos os status, inclusive `Completed` e `Cancelled`. Ordem criada sem estrutura não tem nós.

## ProductionOverview

Leitura, sem tabela.

- `ProductionOverview.DraftCount`: inteiro, ordens `Draft` da empresa.
- `ProductionOverview.ReleasedCount`: inteiro, ordens `Released`.
- `ProductionOverview.InProductionCount`: inteiro, ordens `InProduction`.
- `ProductionOverview.CompletedCount`: inteiro, ordens `Completed`.
- `ProductionOverview.CancelledCount`: inteiro, ordens `Cancelled`.
- `ProductionOverview.OpenCount`: `DraftCount + ReleasedCount`. Aberto aqui é o que ainda não entrou em produção e não foi encerrado.
- `ProductionOverview.PlannedQuantity`: soma de `PlannedQuantity` das ordens que não estão `Cancelled`.
- `ProductionOverview.ProducedQuantity`: soma de `ProducedQuantity` dessas mesmas ordens.
- `ProductionOverview.Difference`: `ProducedQuantity - PlannedQuantity` dessa soma.

Não há contagem de atrasadas.

## Quantity

Tipo de valor usado por `StructureLine.Quantity`, `ProductionOrder.PlannedQuantity`, `ProductionOrder.ProducedQuantity` e `FrozenComponent.Quantity`.

- Precisão máxima 18 e escala máxima 3.
- Escala maior que 3 é recusada, sem arredondar.
- O sinal permitido depende do campo, conforme as entidades acima.

## Relacionamentos

```text
Company 1──* UserAccount
Company 1──* Item
Company 1──* ProductionLine 1──* ProductionResource
Company 1──* StructureLine
Company 1──* ProductionOrder 1──* FrozenComponent
Company 1──* CompanyCounter

Item 1──* StructureLine (como pai)
Item 1──* StructureLine (como componente)
Item 1──* ProductionOrder
ProductionLine 1──* ProductionOrder
FrozenComponent 1──* FrozenComponent (pai da cópia)
```

Não há relacionamento de `ProductionOrder` para `ProductionResource`.
