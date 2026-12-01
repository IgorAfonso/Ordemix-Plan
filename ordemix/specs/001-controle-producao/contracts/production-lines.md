# Production lines

Arquivo: `src/Ordemix.Web/Controllers/ProductionLinesController.cs`

Serviço: `ProductionLineLinkService`

Representação, conforme `ProductionLine` em [data-model.md](../data-model.md). `CodeKey` e `NameSearch` não saem no JSON.

```json
{
  "id": "guid",
  "code": "LN-01",
  "name": "Montagem",
  "isActive": true
}
```

## POST /api/production-lines

HTTP 201.

```json
{
  "code": "LN-01",
  "name": "Montagem"
}
```

## GET /api/production-lines?term=

Lista da empresa. Ver [http.md](./http.md).

## GET /api/production-lines/{id}

HTTP 200 ou 404.

## PUT /api/production-lines/{id}

Altera o nome. Código diferente do atual: HTTP 400, "O código não pode ser alterado."

```json
{
  "name": "Montagem final"
}
```

## POST /api/production-lines/{id}/deactivate

HTTP 200 quando não há ordem em `Draft`, `Released` ou `InProduction` nessa linha. Se houver: HTTP 400, "A linha possui ordem em aberto e não pode ser inativada."

## DELETE /api/production-lines/{id}

HTTP 200 e `data` null quando nenhuma ordem em `Draft`, `Released` ou `InProduction` aponta para a linha. Caso contrário HTTP 400, "O registro está em uso e não pode ser excluído."
