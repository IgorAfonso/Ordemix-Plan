# Product structures

Arquivo: `src/Ordemix.Web/Controllers/ProductStructuresController.cs`

Serviço: `ProductStructureLinkService`

A estrutura vigente é o conjunto de `StructureLine` em [data-model.md](../data-model.md). A resposta é a árvore expandida, não a lista só do primeiro nível.

Nó:

```json
{
  "code": "CMP-01",
  "name": "Tampo",
  "type": "ManufacturedProduct",
  "unitOfMeasure": "un",
  "quantity": 1.5,
  "components": []
}
```

`quantity` é a quantidade necessária para uma unidade do pai imediato.

## GET /api/items/{itemId}/structure

HTTP 200. `data` é o produto pai mais `components`. Pai que não é `ManufacturedProduct`: HTTP 400, "Só produto fabricado possui estrutura." Produto fabricado sem linhas devolve `components` vazio.

## POST /api/items/{itemId}/structure/lines

HTTP 201. `Location` aponta para o `GET` da estrutura.

```json
{
  "componentItemId": "guid",
  "quantity": 1.25
}
```

Recusas HTTP 400:

- pai ou componente inativo, ou componente de outra empresa;
- pai que não é produto fabricado;
- quantidade inválida, conforme [http.md](./http.md);
- componente já filho direto desse pai;
- ciclo direto ou indireto.

## PATCH /api/items/{itemId}/structure/lines/{componentItemId}

Altera só a quantidade da linha já existente.

```json
{
  "quantity": 2
}
```

Linha inexistente: HTTP 404.

## DELETE /api/items/{itemId}/structure/lines/{componentItemId}

Remove a aresta direta. Não remove a estrutura dos níveis inferiores daquele componente, que pertencem ao próprio componente. HTTP 200, `data` null.
