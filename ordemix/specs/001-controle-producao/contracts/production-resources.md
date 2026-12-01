# Production resources

Arquivo: `src/Ordemix.Web/Controllers/ProductionResourcesController.cs`

Serviço: `ProductionResourceLinkService`

Representação, conforme `ProductionResource` em [data-model.md](../data-model.md):

```json
{
  "id": "guid",
  "productionLineId": "guid",
  "code": "MQ-01",
  "name": "Serra",
  "isActive": true
}
```

A ordem não aponta para o recurso. Estes endpoints só mantêm o cadastro da capacidade.

## POST /api/production-resources

HTTP 201. A linha precisa existir, ser da empresa e estar ativa.

```json
{
  "productionLineId": "guid",
  "code": "MQ-01",
  "name": "Serra"
}
```

Linha inativa ou inexistente: HTTP 400, "O recurso só pode ser vinculado a uma linha ativa." Inexistente de outra empresa segue como linha inexistente, sem revelar o registro.

## GET /api/production-resources?term=

Lista da empresa, com `productionLineId` em cada item. Ver [http.md](./http.md).

## GET /api/production-resources/{id}

HTTP 200 ou 404.

## PUT /api/production-resources/{id}

Altera nome e linha. Código imutável, mesma recusa dos outros cadastros. A nova linha precisa estar ativa.

```json
{
  "productionLineId": "guid",
  "name": "Serra de bancada"
}
```

## POST /api/production-resources/{id}/deactivate

HTTP 200. Não consulta ordens.

## DELETE /api/production-resources/{id}

HTTP 200 e `data` null. Não consulta ordens, porque a ordem não referencia recurso.
