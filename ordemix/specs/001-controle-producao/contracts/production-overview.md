# Production overview

Arquivo: `src/Ordemix.Web/Controllers/ProductionOverviewController.cs`

Serviço: `ProductionOverviewLinkService`

Leitura dos campos de `ProductionOverview` em [data-model.md](../data-model.md). Não há ordem atrasada neste contrato.

## GET /api/production-overview

HTTP 200.

```json
{
  "success": true,
  "message": "Indicadores consultados.",
  "data": {
    "draftCount": 1,
    "releasedCount": 2,
    "inProductionCount": 1,
    "completedCount": 3,
    "cancelledCount": 0,
    "openCount": 3,
    "plannedQuantity": 40,
    "producedQuantity": 12,
    "difference": -28
  }
}
```

`openCount` é `draftCount + releasedCount`. As somas de quantidade ignoram ordens `Cancelled`. `difference` é produzido menos planejado.
