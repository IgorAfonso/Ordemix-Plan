# Quickstart: Controle básico da produção

Guia de validação da feature. Os corpos HTTP estão em [contracts](./contracts/http.md). Os campos e as transições estão em [data-model.md](./data-model.md). Este arquivo não implementa a solução.

## Pré-requisitos

- SDK .NET 10
- Ferramenta `dotnet-ef` 10, usada pelo projeto de infraestrutura para aplicar a migration SQLite
- Nenhuma instância de PostgreSQL

Na raiz do repositório:

```powershell
dotnet restore Ordemix.sln
dotnet ef database update --project src/Ordemix.Infrastructure --startup-project src/Ordemix.Web
dotnet run --project src/Ordemix.Web
```

Configuração local:

```json
"Database": {
  "Provider": "Sqlite",
  "ConnectionString": "Data Source=ordemix.db"
}
```

O seed de Development cria duas empresas e um usuário em cada uma. As senhas ficam só no ambiente de desenvolvimento e no host de teste, documentadas no `README.md` quando a solução for criada. Não há tela de cadastro de empresa.

Troca futura de provider: mudar `Database:Provider` e a connection string, e aplicar a pasta de migrations do PostgreSQL. Este quickstart não executa essa troca.

## Suítes

```powershell
dotnet test tests/Ordemix.Domain.Tests
dotnet test tests/Ordemix.Application.Tests
dotnet test tests/Ordemix.Integration.Tests
```

As duas primeiras não abrem socket HTTP e não criam arquivo de banco. A terceira usa um SQLite por teste, pelo pipeline real.

## Cenário 1 — Itens da empresa

Cobre a história 1.

1. Entrar com o usuário da empresa A.
2. Cadastrar um produto fabricado, um componente e uma matéria-prima, cada um com código, nome, tipo e unidade.
3. Localizar o produto pelo código em minúsculas e pelo nome em maiúsculas.
4. Corrigir o nome. O código permanece.
5. Repetir o código e confirmar a recusa "Já existe um item com este código."
6. Inativar a matéria-prima. Ela continua na consulta e não é aceita numa estrutura nova.
7. Entrar com o usuário da empresa B e confirmar que a consulta não devolve os itens da empresa A. O `GET` pelo id da empresa A responde 404.

Resultado esperado: cadastro consultável e isolado, sem ordem.

Prova automatizada: testes de `ItemLinkService` e o caminho feliz de `ItemsController`, mais um teste de integração com os dois usuários.

## Cenário 2 — Ordem, do rascunho à conclusão

Cobre a história 2. A estrutura pode estar vazia.

1. Com produto fabricado ativo e linha ativa, criar a ordem com quantidade planejada positiva.
2. Confirmar status `Draft`, código `OP-` com número, produzido zero e diferença igual ao planejado com sinal negativo.
3. Liberar. Produto, planejado e linha deixam de ser editáveis.
4. Informar produzido maior que zero, enviando `expectedProducedQuantity` igual ao zero consultado. O status passa a `InProduction`. A consulta mostra planejado, produzido e diferença juntos.
5. Concluir. O status fica `Completed` e uma nova alteração é recusada.

Repetições obrigatórias, podem ser testes em vez de clique:

- Cancelar em rascunho.
- Recusar cancelamento depois de produzido maior que zero, com a mensagem para concluir.
- Reduzir o total em produção, mantendo valor maior que zero, e continuar `InProduction`.
- Duas gravações a partir do mesmo total: a segunda responde 409 e o total fica o da primeira.
- Mudar a estrutura depois da criação e abrir outra ordem: a primeira conserva a cópia; a segunda recebe a estrutura nova.

Resultado esperado: acompanhamento da fabricação em menos de 5 minutos quando produto e linha já existem (SC-002).

## Cenário 3 — Estrutura multinível

Cobre a história 3.

1. Incluir componente e matéria-prima na estrutura do produto, com quantidade positiva de até 3 casas.
2. Incluir outro produto fabricado como componente e dar a esse segundo produto a sua própria linha.
3. Consultar o produto de cima e ver os dois níveis.
4. Tentar fechar um ciclo com um nível intermediário e receber "A composição ficaria circular."
5. Tentar incluir o mesmo componente de novo no mesmo pai e receber a orientação para alterar a linha existente.
6. Tentar criar estrutura numa matéria-prima e receber "Só produto fabricado possui estrutura."
7. Enviar quantidade `1.2345` e receber a recusa de casas decimais, sem o valor ter sido gravado arredondado.

Resultado esperado: composição oficial consultável, sem ordem.

## Cenário 4 — Linha e recurso

Cobre a história 4.

1. Cadastrar uma linha e dois recursos nela.
2. Inativar um recurso. A linha continua apta a liberar ordem.
3. Tentar liberar uma ordem numa linha inativa e confirmar a recusa.
4. Com uma ordem em rascunho, liberada ou em produção na linha, tentar inativar a linha e confirmar a recusa.
5. Concluir ou cancelar essas ordens e só então inativar a linha.

Resultado esperado: a ordem só é liberada com linha ativa. O recurso identifica a linha e não recebe quantidade.

## Cenário 5 — Indicadores

1. Com ordens em status diferentes, abrir `/overview` ou `GET /api/production-overview`.
2. Conferir as contagens por status e a soma de planejado versus realizado, ignorando canceladas.
3. Confirmar que não existe indicador de atraso.

## Critérios de sucesso que estes cenários exercem

| Critério | Onde |
|----------|------|
| SC-001 | Cenário 1 seguido do primeiro nível do cenário 3, em até 10 minutos na tela |
| SC-002 | Cenário 2 |
| SC-003 | `GET /api/production-orders/{id}` e a page da ordem |
| SC-004 | 20 cadastros de item e 20 criações de ordem no teste de integração, com dados obrigatórios válidos; pelo menos 19 de cada 20 concluem na primeira tentativa |
| SC-005 | Passo 7 do cenário 1, estendido a estrutura, linha, recurso e ordem |
| SC-006 | Cenário 3, ciclo direto e ciclo com um intermediário, nos testes de `StructureGraph` |
| SC-007 | Teste de integração que semeia 1.000 itens, 500 estruturas e 2.000 ordens e localiza um código conhecido em até 3 segundos |
| SC-008 | Última repetição do cenário 2 |
