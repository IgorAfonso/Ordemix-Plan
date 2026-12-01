# Research: Controle básico da produção

Decisões que fecham o contexto técnico. Não resta `NEEDS CLARIFICATION`.

## 1. Monólito modular em quatro projetos

- **Decision**: Uma solução, quatro projetos de produção (`Web`, `Application`, `Domain`, `Infrastructure`) e três de teste. Módulos de negócio são pastas, não processos.
- **Rationale**: Um time, um deploy e um banco. A regra do PCP fica testável sem HTTP e sem SQL. Microsserviço agora multiplicaria transação, autenticação e operação sem necessidade da spec.
- **Alternatives considered**: Microsserviços por módulo; um único projeto web com pastas. O primeiro antecipa distribuição que a spec não pede. O segundo junta EF, regra e tela no mesmo assembly e facilita o atalho que a constituição proíbe.

## 2. LinkService e domínio

- **Decision**: Cada caso de uso público passa por um `{Recurso}LinkService` na aplicação. O serviço carrega o agregado, aplica a política do caso (empresa atual, item ativo, concorrência, cópia congelada) e chama métodos do domínio. O domínio devolve recusa tipada, sem texto de tela. O `LinkService` traduz a recusa para pt-BR. Controller e Razor Page não decidem regra.
- **Rationale**: A constituição permite a regra no serviço de aplicação ou no domínio, e exige que ela não esteja no HTTP. O invariante dentro da entidade impede um segundo serviço de gravar estado inválido. O texto pt-BR num único mapeador evita string espalhada e mantém o domínio independente de MVC.
- **Alternatives considered**: Regra só no `LinkService`, com entidade anêmica. Foi recusado porque a máquina de status e a escala da quantidade precisam falhar mesmo se chamadas por outro caso de uso. MediatR como barramento interno foi recusado na justificativa de dependências do plano.

Serviços:

| LinkService | Casos de uso |
|-------------|--------------|
| `ItemLinkService` | Cadastrar, consultar, alterar, inativar e excluir item |
| `ProductStructureLinkService` | Incluir, alterar quantidade, remover linha e consultar a árvore |
| `ProductionLineLinkService` | CRUD e inativação da linha |
| `ProductionResourceLinkService` | CRUD e inativação do recurso |
| `ProductionOrderLinkService` | Criar, alterar rascunho, liberar e consultar ordem |
| `ProductionExecutionLinkService` | Informar total produzido, concluir e cancelar |
| `ProductionOverviewLinkService` | Contagens e planejado versus realizado |
| `AuthLinkService` | Entrar e sair com usuário já provisionado |

## 3. SQLite agora, PostgreSQL depois

- **Decision**: `OrdemixDbContext` não chama `UseSqlite` dentro do `OnConfiguring`. `AddOrdemixInfrastructure` lê `Database:Provider`. O valor `Sqlite` registra o provider SQLite. O valor futuro `PostgreSQL` registrará Npgsql no mesmo método. Migrations desta feature ficam em `Persistence/Migrations/Sqlite`. Na adoção do PostgreSQL, gera-se outra pasta de migrations a partir do mesmo modelo. Não se reaplica a pasta SQLite no PostgreSQL.
- **Rationale**: O EF Core documenta que migrations não são portáteis entre providers. Boolean, `Guid`, data e decimal mudam de tipo físico. O modelo em Fluent API, sem SQL de provider e sem sequence, é o que viaja. A constituição pede provider trocável por configuração, sem mudar regra.
- **Alternatives considered**: Manter os dois providers e as duas pastas de migration já nesta feature. Foi recusado porque o Npgsql entraria sem banco ativo, contra o princípio VIII. `EnsureCreated` sem migration foi recusado porque o schema deixa de ser reproduzível.

Limitações do provider SQLite que o desenho absorve, conforme a documentação do EF Core 10:

- Não há schema nem sequence. O modelo usa o schema padrão. O código da ordem sai de uma tabela de contador.
- Não há token de concorrência gerado pelo banco. `IsRowVersion()` no SQLite não é preenchido e a segunda gravação não falha. O token é a própria quantidade produzida, conferida no `WHERE` pelo EF.
- `decimal` é armazenado como texto. `HasPrecision(18, 3)` é ignorado pelo SQLite e, no PostgreSQL, faria o banco arredondar. A escala é recusada na aplicação antes do `SaveChanges`. A precisão continua declarada para o PostgreSQL receber `numeric(18,3)` só com valores que já cabem.
- Comparação de texto difere entre SQLite e PostgreSQL. A unicidade e a busca usam colunas normalizadas pela aplicação, não `LIKE` dependente de collation.

## 4. Quantidade

- **Decision**: Value object `Quantity` com precisão 18 e escala no máximo 3. Valor com resíduo abaixo de milésimo é recusado, sem arredondar. A quantidade da estrutura e a planejada são sempre maiores que zero. A produzida é zero na criação e, depois da primeira informação, só aceita total maior que zero. JSON numérico não preserva zero à direita: `1.2300` chega como `1.23` e é aceito; `1.2345` é recusado.
- **Rationale**: A spec exige no máximo 3 casas e proíbe arredondar para caber. Confiar no `numeric(18,3)` do PostgreSQL arredondaria. Confiar no TEXT do SQLite guardaria 4 casas.
- **Alternatives considered**: `double` foi recusado porque a spec trata quantidade exata. Escala só no banco foi recusada pelo motivo acima.

## 5. Concorrência da quantidade produzida

- **Decision**: O comando envia `producedQuantity` e `expectedProducedQuantity`. O `ProductionExecutionLinkService` recusa se o valor armazenado for diferente do esperado. `ProductionOrder.ProducedQuantity` é concurrency token do EF (`IsConcurrencyToken`, não `IsRowVersion`). O `UPDATE` inclui a quantidade original no `WHERE`. `DbUpdateConcurrencyException` vira a mesma recusa: HTTP 409 e a mensagem para consultar de novo. O valor armazenado não é substituído.
- **Rationale**: A spec exige que a gravação baseada em total desatualizado seja recusada. Um token `rowversion` não funciona no SQLite. Um `Guid` de versão funcionaria nos dois bancos, mas a regra de negócio compara o total consultado, não um carimbo opaco. Usar a própria coluna atende a regra e os dois providers.
- **Alternatives considered**: Última gravação vence. Foi recusado pela spec. Lock pessimista foi recusado porque SQLite já serializa escritor e o PostgreSQL futuro não precisa de lock para este conflito raro.

## 6. Código único e busca

- **Decision**: O código exibido permanece como o usuário digitou, imutável depois do cadastro. A aplicação grava `CodeKey`, que é o código aparado e convertido para maiúsculas invariantes. Índice único em `(CompanyId, CodeKey)`. A busca por código ou nome usa `CodeKey` e `NameSearch` (nome aparado em minúsculas invariantes) com `Contains`, sempre filtrados por `CompanyId`. A mesma chave vale para item, linha, recurso e para o código da ordem.
- **Rationale**: "ABC" e "abc" não podem coexistir, senão a busca sem diferenciar maiúsculas devolveria dois registros para um código. Coluna normalizada produz o mesmo SQL no SQLite e no PostgreSQL. O volume da SC-007 cabe em índice por empresa.
- **Alternatives considered**: `citext` do PostgreSQL. Não existe no SQLite. `ToLower()` traduzido pelo EF varia com a função `lower` do banco em acentos. A normalização na escrita evita essa diferença.

## 7. Código legível da ordem

- **Decision**: Tabela `CompanyCounter`, uma linha por empresa e por série `ProductionOrder`. Na criação, a infraestrutura incrementa o contador na mesma transação da ordem e devolve `OP-` seguido do número com pelo menos 6 dígitos (`OP-000001`). Índice único `(CompanyId, Code)` na ordem. A linha do contador também é concurrency token, com nova tentativa se duas criações colidirem.
- **Rationale**: SQLite não tem sequence. Uma sequence do PostgreSQL não poderia ser a implementação desta versão. O contador em tabela funciona nos dois.
- **Alternatives considered**: `MAX(code) + 1` sem linha de contador. Duas transações leem o mesmo máximo. Guid visível ao planejador. Foi recusado porque a spec pede código legível.

## 8. Estrutura vigente e cópia congelada

- **Decision**: Não há agregado de versão. Cada produto fabricado tem linhas diretas em `StructureLine`: um componente aparece no máximo uma vez naquele pai. A árvore consultada é o fecho dessas linhas. Ao gravar uma linha, `StructureGraph` recebe as arestas da empresa e recusa ciclo direto ou indireto. Na criação da ordem, e quando o rascunho troca de produto, o serviço percorre a árvore e grava `FrozenComponent` com código, nome, tipo, unidade e quantidade copiados. A cópia não tem chave estrangeira de conteúdo para `Item`. Ordem sem estrutura grava cópia vazia. Mudança posterior de estrutura ou de tipo não altera `FrozenComponent`. Deixar de ser produto fabricado apaga as `StructureLine` daquele pai e impede ordem nova; as cópias antigas ficam.
- **Rationale**: A spec descreve uma estrutura vigente e uma cópia por ordem, não um histórico de revisões. Cópia desnormalizada impede que um `UPDATE` do cadastro vaze para a ordem. Percorrer o grafo em memória cabe em 500 produtos e não usa CTE específica de provider.
- **Alternatives considered**: Tabela `BomRevision` com vigência. É o controle de versões que a arquitetura reserva à evolução, e a spec não tem cenário para escolher revisão. CTE recursiva no repositório foi recusada para não espalhar SQL de árvore antes de o volume exigir.

## 9. O que a arquitetura pediu e a spec não sustenta

- **Decision**: Unidade de medida continua texto obrigatório do item, sem cadastro e sem conversão. Ordem não tem data de início nem previsão de término. Indicador não calcula atraso. Execução não grava perda, turno, operador nem apontamento parcial: o produzido é o total informado. Recurso não recebe quantidade nem vínculo com a ordem. Como a ordem não referencia recurso, inativar ou excluir recurso não depende de ordem aberta. Excluir linha continua bloqueado enquanto alguma ordem em Rascunho, Liberada ou Em produção apontar para ela.
- **Rationale**: Incluir esses campos mudaria o comportamento fechado na spec. O módulo 05 desta feature só agrega dados que a ordem já possui.
- **Alternatives considered**: Antecipar datas para habilitar "ordens atrasadas". Foi recusado: não há regra de calendário, e um campo sem regra vira dado morto.

## 10. Isolamento e autenticação

- **Decision**: Cookie authentication do ASP.NET Core. Usuário e empresa são seed de desenvolvimento e de teste, não telas de cadastro comercial. `ICurrentUser` expõe `UserId` e `CompanyId`. Todo repositório de negócio filtra pela empresa atual. O `DbContext` aplica filtro global pelo `CompanyId` como segunda barreira. A busca do usuário no login usa `IgnoreQueryFilters`, porque ainda não há empresa na sessão. Não há papéis: quem entrou executa todos os casos desta feature. Registro de outra empresa responde 404, o mesmo resultado de um id inexistente.
- **Rationale**: A spec exige isolamento e, ao mesmo tempo, deixa o cadastro comercial e a forma de entrada fora do comportamento de PCP. Sem uma sessão com empresa, o teste de isolamento e a tela não têm ator. O filtro global sozinho pode ser esquecido num `IgnoreQueryFilters`; o repositório explícito mantém a regra visível no teste de aplicação.
- **Alternatives considered**: ASP.NET Identity completo, com registro e papéis. Traz superfície que a spec marcou como fora. Header de empresa enviado pelo browser foi recusado porque o cliente escolheria a empresa e furaria o isolamento.

## 11. Contrato HTTP

- **Decision**: Um arquivo de controller por recurso, herdando `OrdemixController`. Sucesso usa o envelope `success`, `message`, `data`. Validação e regra de negócio usam ProblemDetails 400, emitido pela base. Concorrência da quantidade produzida usa ProblemDetails 409. A page Razor não é controller e não devolve esse envelope.
- **Rationale**: A constituição fixa o corpo JSON num único lugar. Separar a page do controller evita uma exceção dentro da hierarquia que a constituição manda unificar.
- **Alternatives considered**: Minimal APIs, um arquivo `MapXxxEndpoints` por recurso. A constituição fala em base controller e controller derivado; minimal API não herda essa base. Um controller único para todo o PCP foi recusado pelo pedido de um arquivo por recurso.

## 12. Testes

- **Decision**: `Ordemix.Domain.Tests` cobre quantidade, máquina de status, ciclo e unicidade de componente no grafo, sem EF. `Ordemix.Application.Tests` cobre cada `LinkService` com repositório em memória falso e um `ICurrentUser` fixo, inclusive a recusa de outra empresa e o conflito de quantidade. `Ordemix.Integration.Tests` sobe `WebApplicationFactory`, usa um arquivo SQLite por teste e, para cada endpoint, autentica, executa o caminho feliz e lê o envelope. Um teste de integração cobre o 400 e outro o 409. Dois usuários de empresas diferentes provam o isolamento no pipeline.
- **Rationale**: A constituição separa regra sem banco e endpoint com pipeline. SQLite no teste de integração é o mesmo provider da versão, então o filtro, a chave única e o token de concorrência são reais.
- **Alternatives considered**: Banco em memória do EF. Não representa restrição única nem SQL do SQLite. Testar regra só pelo HTTP deixaria a regra sem a suíte unitária obrigatória.
