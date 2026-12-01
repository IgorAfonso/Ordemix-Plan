# Contrato HTTP comum

Todos os controllers herdam `OrdemixController` e usam este contrato. Rotas em inglês, prefixo `/api`. Mensagens em pt-BR.

Autenticação: cookie emitido por `POST /api/auth/sign-in`. Pedido sem sessão autenticada recebe HTTP 401 sem o envelope de sucesso. A page Razor, nesse caso, redireciona para a entrada.

Isolamento: id de outra empresa é tratado como inexistente e recebe HTTP 404.

## Sucesso

HTTP 200 nas consultas e nas alterações. HTTP 201 na criação, com cabeçalho `Location` para o `GET` do recurso.

```json
{
  "success": true,
  "message": "Texto curto em português.",
  "data": {}
}
```

`data` pode ser `null` somente quando a operação não devolve recurso. Nesta feature, exclusão bem-sucedida devolve HTTP 200, `data` null e mensagem de confirmação.

## Erro de validação e de regra de negócio

HTTP 400. `ProblemDetails`, emitido só pela base controller. O `LinkService` não escreve o JSON.

```json
{
  "type": "https://ordemix.local/problems/business-rule",
  "title": "Não foi possível concluir a operação",
  "status": 400,
  "detail": "Mensagem específica em português."
}
```

Mensagens canônicas, usadas pelos testes:

| Situação | `detail` |
|----------|----------|
| Código ausente | Informe o código. |
| Nome ausente | Informe o nome. |
| Tipo ausente ou inválido | Informe o tipo. |
| Unidade ausente | Informe a unidade de medida. |
| Código de item já usado na empresa | Já existe um item com este código. |
| Código de linha já usado | Já existe uma linha com este código. |
| Código de recurso já usado | Já existe um recurso com este código. |
| Quantidade zero, negativa ou ausente | A quantidade deve ser maior que zero. |
| Mais de 3 casas decimais | A quantidade aceita no máximo 3 casas decimais. |
| Estrutura em item que não é produto fabricado | Só produto fabricado possui estrutura. |
| Ciclo | A composição ficaria circular. |
| Componente repetido no mesmo pai | Este item já compõe o produto. Altere a quantidade da linha existente. |
| Item, linha ou recurso inativo numa inclusão nova | O registro está inativo. |
| Exclusão ainda referenciada | O registro está em uso e não pode ser excluído. |
| Inativar linha com ordem aberta | A linha possui ordem em aberto e não pode ser inativada. |
| Cancelar com quantidade produzida | A ordem não pode ser cancelada porque já há quantidade produzida. Conclua a ordem. |
| Concluir sem produção ou fora de Em produção | A ordem só pode ser concluída em produção, com quantidade produzida maior que zero. |
| Transição de status proibida | A situação da ordem não permite esta operação. |
| Quantidade produzida fora de Liberada ou Em produção | A quantidade produzida só pode ser informada com a ordem liberada ou em produção. |
| Reduzir produzido a zero | A quantidade produzida deve continuar maior que zero. |

Campo fora do tamanho definido em `data-model.md` usa HTTP 400 e `detail` dizendo qual campo excedeu o limite, em português.

## Conflito de quantidade produzida

HTTP 409. Não é o contrato de validação.

```json
{
  "type": "https://ordemix.local/problems/conflict",
  "title": "Conflito de atualização",
  "status": 409,
  "detail": "A quantidade produzida foi alterada por outra gravação. Consulte a ordem novamente."
}
```

O total armazenado permanece o da primeira gravação.

## Não encontrado

HTTP 404 com ProblemDetails e `detail` "Registro não encontrado." Vale para id inexistente e para id de outra empresa.

## Consulta por texto

`GET` de coleção aceita `term` opcional. A comparação não diferencia maiúsculas de minúsculas e não atravessa empresa. Sem `term`, a lista devolve no máximo 50 registros, os mais recentes primeiro. Com `term`, devolve os registros da empresa cujo código ou nome contém o texto, até 50. A resposta de coleção usa o envelope; `data` é um array.
