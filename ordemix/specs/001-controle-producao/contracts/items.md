# Items

Arquivo: `src/Ordemix.Web/Controllers/ItemsController.cs`

Serviço: `ItemLinkService`

Campos conforme `Item` em [data-model.md](../data-model.md). `CodeKey` e `NameSearch` não aparecem no JSON.

`type` no JSON: `ManufacturedProduct`, `Component` ou `RawMaterial`.

Representação:

```json
{
  "id": "guid",
  "code": "PA-01",
  "name": "Mesa",
  "type": "ManufacturedProduct",
  "unitOfMeasure": "un",
  "isActive": true
}
```

## POST /api/items

Cria item ativo. HTTP 201.

```json
{
  "code": "PA-01",
  "name": "Mesa",
  "type": "ManufacturedProduct",
  "unitOfMeasure": "un"
}
```

Código repetido na empresa, inclusive inativo: HTTP 400, "Já existe um item com este código."

## GET /api/items?term=

Lista da empresa. Ver consulta por texto em [http.md](./http.md).

## GET /api/items/{id}

HTTP 200 com um item. Outra empresa ou id inexistente: HTTP 404.

## PUT /api/items/{id}

Altera nome, tipo e unidade. O código do pedido é ignorado se vier igual ao atual; se vier diferente, HTTP 400, "O código não pode ser alterado."

```json
{
  "name": "Mesa retangular",
  "type": "Component",
  "unitOfMeasure": "un"
}
```

Se o tipo deixar de ser `ManufacturedProduct`, a estrutura vigente daquele pai deixa de existir. Ordens já geradas permanecem com a cópia.

## POST /api/items/{id}/deactivate

HTTP 200. O item deixa de ser aceito em estrutura nova e ordem nova e continua no `GET`.

## DELETE /api/items/{id}

HTTP 200 e `data` null quando nenhuma estrutura vigente e nenhuma ordem fora de `Completed` ou `Cancelled` o referenciam. Caso contrário HTTP 400, "O registro está em uso e não pode ser excluído."
