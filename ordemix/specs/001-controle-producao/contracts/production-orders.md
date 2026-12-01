# Production orders

Arquivo: `src/Ordemix.Web/Controllers/ProductionOrdersController.cs`

Serviços: `ProductionOrderLinkService` para criação, rascunho, liberação e consulta. `ProductionExecutionLinkService` para quantidade produzida, conclusão e cancelamento.

Estados e campos conforme `ProductionOrder` e `FrozenComponent` em [data-model.md](../data-model.md).

`status` no JSON: `Draft`, `Released`, `InProduction`, `Completed`, `Cancelled`.

Representação:

```json
{
  "id": "guid",
  "code": "OP-000001",
  "status": "Draft",
  "product": {
    "itemId": "guid",
    "code": "PA-01",
    "name": "Mesa",
    "type": "ManufacturedProduct",
    "unitOfMeasure": "un"
  },
  "line": null,
  "plannedQuantity": 10,
  "producedQuantity": 0,
  "difference": -10,
  "structure": []
}
```

`line`, quando existe:

```json
{
  "productionLineId": "guid",
  "code": "LN-01",
  "name": "Montagem"
}
```

`structure` é a árvore congelada, no mesmo formato de nó de [product-structures.md](./product-structures.md), sem ids de cadastro. `difference` é `producedQuantity - plannedQuantity`.

O cabeçalho do produto e a árvore mostrados aqui são as cópias. Mudança posterior no cadastro não altera este JSON. Em `Draft`, trocar `itemId` substitui as cópias.

## POST /api/production-orders

HTTP 201. Nasce `Draft`, `producedQuantity` 0, código gerado. Copia a estrutura vigente, ou grava estrutura vazia.

```json
{
  "itemId": "guid",
  "plannedQuantity": 10,
  "productionLineId": null
}
```

`productionLineId` é opcional no rascunho. Se vier, a linha precisa estar ativa. O item precisa estar ativo e ser `ManufacturedProduct`.

## GET /api/production-orders?term=

Busca por código da ordem ou nome do produto copiado. Ver [http.md](./http.md). Cada elemento traz o cabeçalho, sem repetir a árvore. A árvore vem no `GET` por id.

## GET /api/production-orders/{id}

HTTP 200 com cabeçalho, quantidades, diferença, status e estrutura congelada.

## PUT /api/production-orders/{id}

Somente `Draft`. Altera produto, quantidade planejada e linha. Quantidade produzida não é aceita neste corpo.

```json
{
  "itemId": "guid",
  "plannedQuantity": 12,
  "productionLineId": "guid"
}
```

Fora de `Draft`: HTTP 400, "A situação da ordem não permite esta operação." Troca de produto em rascunho substitui a cópia.

## POST /api/production-orders/{id}/release

Sem corpo. Exige quantidade planejada positiva, linha ativa já associada e cópia de produto fabricado. Não consulta o tipo atual do item. HTTP 200, status `Released`.

## POST /api/production-orders/{id}/produced-quantity

Serviço de execução.

```json
{
  "producedQuantity": 4,
  "expectedProducedQuantity": 0
}
```

De `Released` para `InProduction` no primeiro total maior que zero. Em `InProduction`, aceita total maior que zero, inclusive menor que o anterior. A resposta devolve a ordem com o novo total e a nova diferença.

Total desatualizado: HTTP 409, contrato em [http.md](./http.md). O armazenado não muda.

## POST /api/production-orders/{id}/complete

Sem corpo. Só de `InProduction` com produzido maior que zero. HTTP 200, status `Completed`.

## POST /api/production-orders/{id}/cancel

Sem corpo. De `Draft` ou `Released` enquanto o produzido é zero. De `InProduction` é recusado, porque o produzido é maior que zero e não pode voltar a zero. `detail`: "A ordem não pode ser cancelada porque já há quantidade produzida. Conclua a ordem."

HTTP 200, status `Cancelled`, quando permitido.
