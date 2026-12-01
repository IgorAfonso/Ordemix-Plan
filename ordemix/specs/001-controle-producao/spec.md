# Feature Specification: Controle básico da produção

**Feature Branch**: `001-controle-producao`

**Created**: 2026-11-30

**Status**: Draft

**Input**: User description: "Ordemix — Planeje. Produza. Controle. Sistema SaaS de planejamento e controle da produção. Na primeira versão, a empresa deve organizar a produção desde a definição do produto até a geração e o acompanhamento das ordens de fabricação: cadastro e gerenciamento de produtos; cadastro de estruturas de produtos (BOM); gerenciamento de componentes e matérias-primas; cadastro de linhas de produção e recursos; criação e gerenciamento de ordens de produção; acompanhamento dos status das ordens; controle básico das quantidades planejadas e produzidas."

## Clarifications

### Session 2026-11-30

- Q: Quantas casas decimais uma quantidade pode ter na estrutura do produto e na ordem de produção? → A: Até 3 casas decimais em todas as quantidades
- Q: O tipo de um item pode ser alterado depois do cadastro? → A: Pode mudar sempre; a ordem já gerada congela a estrutura da criação; só ordem nova herda o tipo novo
- Q: A quantidade produzida já informada pode ser reduzida enquanto a ordem está em produção? → A: Pode reduzir, desde que o novo total continue maior que zero
- Q: Se duas pessoas gravarem a mesma ordem ao mesmo tempo, qual quantidade produzida deve prevalecer? → A: Gravação sobre total desatualizado é recusada; é preciso consultar de novo
- Q: O mesmo item pode aparecer mais de uma vez no mesmo nível da estrutura de um produto? → A: Não pode repetir; a quantidade fica em uma única linha

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Cadastrar o que a fábrica produz e consome (Priority: P1)

O planejador da empresa registra os itens que entram na produção: o produto que será fabricado, os componentes e as matérias-primas. Ele consulta, corrige e retira de uso o que deixou de ser fabricado ou comprado, sem perder o histórico do que já foi usado.

**Why this priority**: Sem o cadastro de itens não existe produto para estruturar nem ordem para fabricar. Este cadastro já entrega valor sozinho, porque a empresa passa a ter uma lista única e confiável do que produz e do que consome.

**Independent Test**: Cadastrar um produto fabricado, um componente e uma matéria-prima, localizá-los pelo código, corrigir o nome e inativar um item. O resultado é um cadastro consultável da empresa, mesmo sem estrutura nem ordem.

**Acceptance Scenarios**:

1. **Given** que o planejador está na empresa e não existe item com o código informado, **When** ele cadastra um item com código, nome, tipo (produto fabricado, componente ou matéria-prima) e unidade de medida, **Then** o item fica disponível para consulta nessa empresa.
2. **Given** que um item ativo existe, **When** o planejador altera o nome ou a unidade de medida, **Then** a consulta seguinte mostra os dados novos e mantém o mesmo código.
3. **Given** que já existe um item com o mesmo código na empresa, **When** o planejador tenta cadastrar outro item com esse código, **Then** o sistema recusa o cadastro e explica o conflito em português.
4. **Given** que um item ativo não é exigido por estrutura vigente nem por ordem em aberto, **When** o planejador o inativa, **Then** o item deixa de ser oferecido para novas estruturas e novas ordens e continua visível no histórico.
5. **Given** que o usuário pertence a outra empresa, **When** ele consulta itens, **Then** não vê nem altera os itens da primeira empresa.
6. **Given** um produto fabricado com estrutura vigente e uma ordem já gerada, **When** o planejador muda o tipo desse produto, **Then** o cadastro passa a mostrar o tipo novo, a estrutura vigente deixa de existir se o tipo não for mais produto fabricado, e a ordem já gerada continua mostrando a estrutura copiada na criação.

---

### User Story 2 - Abrir e acompanhar a ordem de fabricação (Priority: P1)

O planejador cria uma ordem para fabricar uma quantidade de um produto, associa a ordem a uma linha de produção, libera a ordem, acompanha o status e registra quanto já foi produzido até concluir ou cancelar.

**Why this priority**: A ordem é o resultado que o PCP precisa entregar. Com produto e linha existentes, a empresa passa a planejar a quantidade, ver o que já foi produzido e saber em que ponto cada ordem está.

**Independent Test**: Com um produto fabricado ativo e uma linha ativa já cadastrados, criar a ordem em rascunho, liberar, informar a quantidade produzida, concluir e consultar planejado, produzido e status. O valor entregue é o acompanhamento da fabricação, mesmo sem estrutura de produto.

**Acceptance Scenarios**:

1. **Given** um produto fabricado ativo, **When** o planejador cria a ordem com quantidade planejada positiva, **Then** a ordem nasce em Rascunho, recebe um código legível único na empresa e mostra a quantidade planejada e a quantidade produzida igual a zero.
2. **Given** uma ordem em Rascunho com produto fabricado ativo, quantidade planejada positiva e linha ativa, **When** o planejador libera a ordem, **Then** o status passa a Liberada e produto, quantidade planejada e linha deixam de ser editáveis.
3. **Given** uma ordem Liberada, **When** o responsável informa uma quantidade produzida maior que zero, **Then** o status passa a Em produção e a consulta mostra o planejado, o produzido e a diferença entre eles.
4. **Given** uma ordem Em produção com quantidade produzida maior que zero, **When** o responsável conclui a ordem, **Then** o status passa a Concluída, mesmo que o produzido seja menor ou maior que o planejado, e a ordem não aceita mais alteração.
5. **Given** uma ordem em Rascunho, Liberada ou Em produção com quantidade produzida igual a zero, **When** o responsável cancela a ordem, **Then** o status passa a Cancelada e a ordem não volta a outro status.
6. **Given** uma ordem Em produção com quantidade já produzida, **When** o responsável tenta cancelá-la, **Then** o sistema recusa o cancelamento e orienta a concluir a ordem.
7. **Given** uma ordem criada com a estrutura vigente daquele momento, **When** o planejador muda essa estrutura ou o tipo de um item dela e depois cria outra ordem do mesmo produto, **Then** a primeira ordem segue com a cópia congelada e a ordem nova recebe a estrutura e os tipos vigentes na criação dela.
8. **Given** uma ordem Em produção com quantidade produzida maior que zero, **When** o responsável informa um total menor e ainda maior que zero, **Then** a ordem permanece Em produção e passa a mostrar o novo total.
9. **Given** duas pessoas consultaram a mesma ordem com quantidade produzida 10 e a primeira gravou 12, **When** a segunda grava outro total ainda com base em 10, **Then** o sistema recusa a segunda gravação, mantém 12 e pede que ela consulte de novo.

---

### User Story 3 - Definir a estrutura do produto (Priority: P2)

O planejador descreve do que um produto fabricado é feito, em um ou mais níveis: produtos fabricados, componentes e matérias-primas, cada um com a quantidade necessária para uma unidade do pai. Ele consulta a estrutura inteira e corrige a composição enquanto o produto continua em uso.

**Why this priority**: A estrutura explica como o produto é composto e prepara decisões de fabricação. A ordem da primeira versão não depende dela para ser aberta, por isso a estrutura vem depois do cadastro e da ordem.

**Independent Test**: Com itens já cadastrados, montar a estrutura de um produto fabricado com componente e matéria-prima, incluir um subproduto fabricado e consultar todos os níveis. O valor entregue é a composição oficial do produto, mesmo sem ordem.

**Acceptance Scenarios**:

1. **Given** um produto fabricado ativo e um componente ativo, **When** o planejador inclui o componente com quantidade positiva, **Then** a estrutura do produto passa a listar esse componente e a quantidade.
2. **Given** um produto fabricado que também é usado como componente de outro, **When** o planejador consulta a estrutura do produto de nível superior, **Then** vê os níveis inferiores, e não só a lista direta.
3. **Given** um produto fabricado, **When** o planejador tenta incluí-lo na própria estrutura, direta ou indiretamente, **Then** o sistema recusa a alteração e explica que a composição ficaria circular.
4. **Given** um componente ou uma matéria-prima, **When** o planejador tenta cadastrar estrutura de fabricação para esse item, **Then** o sistema recusa, porque só produto fabricado possui estrutura.
5. **Given** um produto cuja estrutura já inclui um componente, **When** o planejador tenta incluir esse mesmo componente de novo nesse produto, **Then** o sistema recusa a nova linha e indica que a quantidade deve ser ajustada na linha existente.

---

### User Story 4 - Cadastrar linhas de produção e recursos (Priority: P2)

O planejador registra as linhas onde a fábrica executa as ordens e os recursos de cada linha, como posto ou máquina. Ele mantém essa capacidade atualizada e usa a linha ao liberar uma ordem.

**Why this priority**: A linha é obrigatória para liberar a ordem, mas o cadastro de capacidade pode ser preparado em paralelo ao cadastro de itens. O recurso identifica o que existe na linha; a primeira versão não distribui a ordem entre recursos.

**Independent Test**: Cadastrar uma linha, vincular dois recursos, inativar um recurso e confirmar que uma ordem só pode ser liberada com linha ativa. O valor entregue é a capacidade nomeada da fábrica, mesmo sem estrutura de produto.

**Acceptance Scenarios**:

1. **Given** que não existe linha com o código informado, **When** o planejador cadastra a linha com código e nome, **Then** a linha fica ativa e disponível para ordens.
2. **Given** uma linha ativa, **When** o planejador cadastra um recurso com código e nome nessa linha, **Then** o recurso aparece vinculado somente a essa linha.
3. **Given** uma linha inativa, **When** o planejador tenta liberar uma ordem nessa linha, **Then** o sistema recusa a liberação.
4. **Given** uma linha com ordem em Rascunho, Liberada ou Em produção, **When** o planejador tenta inativar a linha, **Then** o sistema recusa a inativação até que essas ordens sejam concluídas ou canceladas.

---

### Edge Cases

- Código, nome, tipo ou unidade ausentes no item são recusados, com mensagem em português indicando o que falta.
- Quantidade zero ou negativa na estrutura, na quantidade planejada ou na quantidade produzida é recusada. A quantidade produzida pode ser zero apenas enquanto nada foi fabricado.
- Quantidade com mais de 3 casas decimais é recusada na estrutura, na quantidade planejada e na quantidade produzida. O sistema não arredonda esse valor para fazê-lo caber.
- A quantidade produzida informa o total fabricado até o momento e pode ficar abaixo ou acima do planejado. As duas quantidades e a diferença permanecem visíveis.
- Em produção, o total produzido pode ser reduzido se o novo valor continuar maior que zero. O status permanece Em produção. Reduzir para zero ou abaixo de zero é recusado.
- A quantidade produzida só pode ser informada com a ordem Liberada ou Em produção. Em Rascunho, Concluída ou Cancelada a alteração é recusada.
- Pular status, por exemplo de Rascunho para Concluída ou de Liberada para Concluída sem quantidade produzida, é recusado.
- Concluir com quantidade produzida igual a zero é recusado.
- Ordem Concluída ou Cancelada não volta para status anterior e não aceita mudança de produto, quantidades, linha ou status.
- Item, linha ou recurso inativo permanece no histórico e não entra em estrutura nova nem em ordem nova. A cópia da ordem continua mostrando código, nome, tipo e unidade capturados na geração.
- Item usado em estrutura vigente, ou em ordem que não está Concluída nem Cancelada, não pode ser excluído. Linha ou recurso usado por ordem em Rascunho, Liberada ou Em produção não pode ser excluído. A retirada de uso é a inativação, quando as regras de ordem em aberto permitirem.
- Na criação, a ordem guarda uma cópia da estrutura vigente completa. Mudança posterior de estrutura ou de tipo não altera essa cópia, em nenhum status. Trocar o produto enquanto a ordem está em Rascunho substitui a cópia pela estrutura vigente do novo produto. A cópia não é editada diretamente.
- Mudar o tipo de um produto fabricado para componente ou matéria-prima retira a estrutura vigente e impede ordem nova para esse item. As ordens já geradas continuam com a cópia e com o tipo que ela registrou.
- O mesmo item não pode ter duas linhas no mesmo produto pai. A tentativa é recusada, e a quantidade continua só na linha já existente. O mesmo item pode aparecer de novo sob outro produto pai da árvore.
- Dois usuários da mesma empresa veem o mesmo cadastro e as mesmas ordens. Usuário de outra empresa não vê esses dados.
- A quantidade produzida só muda se o total armazenado ainda for o que a pessoa consultou. Se outra gravação ocorreu nesse intervalo, a tentativa é recusada, o total armazenado permanece e a mensagem pede nova consulta.
- A consulta por código ou nome não diferencia maiúsculas de minúsculas e não retorna registro de outra empresa.

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: O sistema DEVE permitir cadastrar, consultar, alterar e inativar itens dos tipos produto fabricado, componente e matéria-prima, sempre no âmbito de uma única empresa.
- **FR-002**: Cada item DEVE possuir código único na empresa, nome, tipo e unidade de medida. O código DEVE ser definido pelo usuário e DEVE permanecer o mesmo após o cadastro. O tipo DEVE poder ser alterado a qualquer momento.
- **FR-003**: O sistema DEVE recusar item sem código, sem nome, sem tipo válido ou sem unidade de medida, e DEVE informar a falha em português.
- **FR-004**: O sistema DEVE recusar dois itens ativos ou inativos com o mesmo código na mesma empresa.
- **FR-005**: Item inativo DEVE continuar consultável e DEVE deixar de ser aceito em estrutura nova ou ordem nova.
- **FR-006**: O sistema NÃO DEVE excluir item referenciado por estrutura vigente ou por ordem que não esteja Concluída nem Cancelada.
- **FR-007**: O sistema DEVE permitir montar a estrutura somente de produto fabricado, como lista de itens com quantidade necessária para uma unidade do produto pai.
- **FR-008**: A estrutura DEVE aceitar mais de um nível, permitindo que um produto fabricado entre na composição de outro produto fabricado.
- **FR-009**: O sistema DEVE recusar composição circular, inclusive quando o produto aparece como componente de si mesmo por meio de níveis intermediários.
- **FR-010**: O sistema DEVE recusar estrutura para componente ou matéria-prima, quantidade ausente, quantidade zero ou quantidade negativa, e item inativo como novo componente.
- **FR-011**: O usuário DEVE conseguir consultar a estrutura completa do produto, do primeiro nível até o último, com item e quantidade em cada nível.
- **FR-012**: O sistema DEVE permitir cadastrar, consultar, alterar e inativar linhas de produção, com código único na empresa e nome.
- **FR-013**: O sistema DEVE permitir cadastrar, consultar, alterar e inativar recursos de produção vinculados a uma linha, com código único na empresa e nome.
- **FR-014**: Cada recurso DEVE pertencer a exatamente uma linha. Novo recurso só DEVE ser vinculado a linha ativa.
- **FR-015**: O sistema NÃO DEVE inativar linha que possua ordem em Rascunho, Liberada ou Em produção, e NÃO DEVE excluir linha ou recurso ainda referenciados por essas ordens.
- **FR-016**: O sistema DEVE permitir criar ordem de produção em Rascunho para um produto fabricado ativo, com quantidade planejada positiva e código legível único na empresa, atribuído pelo sistema.
- **FR-017**: Em Rascunho, o usuário DEVE poder alterar o produto fabricado, a quantidade planejada e a linha. A quantidade produzida DEVE permanecer zero.
- **FR-018**: Liberar a ordem DEVE exigir quantidade planejada positiva, linha ativa e cópia gerada para um produto fabricado. O tipo atual do cadastro NÃO DEVE ser reavaliado na liberação. A liberação DEVE mudar o status de Rascunho para Liberada.
- **FR-019**: O status da ordem DEVE ser apenas um destes: Rascunho, Liberada, Em produção, Concluída ou Cancelada. Fora das transições permitidas, a mudança DEVE ser recusada.
- **FR-020**: As únicas saídas de Rascunho DEVEM ser Liberada ou Cancelada. As únicas saídas de Liberada DEVEM ser Em produção ou Cancelada. As únicas saídas de Em produção DEVEM ser Concluída ou Cancelada. Concluída e Cancelada NÃO DEVEM ter saída.
- **FR-021**: O usuário DEVE informar a quantidade produzida como o total fabricado até o momento, somente com a ordem Liberada ou Em produção. A primeira quantidade produzida maior que zero DEVE mudar o status para Em produção. Em produção, um total menor DEVE ser aceito se continuar maior que zero, e o status DEVE permanecer Em produção. Total zero ou negativo DEVE ser recusado.
- **FR-022**: A quantidade produzida DEVE poder ser menor, igual ou maior que a quantidade planejada. A consulta da ordem DEVE mostrar as duas quantidades e a diferença.
- **FR-023**: Concluir a ordem DEVE ser uma ação explícita do usuário, permitida somente em Em produção e somente quando a quantidade produzida for maior que zero, esteja ela abaixo ou acima do planejado.
- **FR-024**: Cancelar a ordem DEVE ser permitido somente a partir de Rascunho, Liberada ou Em produção quando a quantidade produzida for zero.
- **FR-025**: Ordem Concluída ou Cancelada NÃO DEVE aceitar alteração de produto, quantidades, linha ou status.
- **FR-026**: A consulta de itens, linhas, recursos e ordens DEVE permitir localizar um registro pelo código ou pelo nome, sem diferenciar maiúsculas de minúsculas, restrita à empresa do usuário.
- **FR-027**: Usuário de uma empresa NÃO DEVE consultar nem alterar itens, estruturas, linhas, recursos ou ordens de outra empresa.
- **FR-028**: Alterar a estrutura vigente ou o tipo de um item NÃO DEVE modificar a cópia da estrutura, a quantidade planejada nem a quantidade produzida das ordens já geradas.
- **FR-029**: Quantidade da estrutura, da cópia gravada na ordem, da quantidade planejada e da quantidade produzida DEVE aceitar no máximo 3 casas decimais. Valor com 4 ou mais casas decimais DEVE ser recusado, sem arredondamento.
- **FR-030**: Quando o item deixar de ser produto fabricado, a estrutura vigente DEVE ser retirada. Nova estrutura e nova ordem para esse item DEVEM ser recusadas enquanto o tipo não voltar a ser produto fabricado. As cópias já gravadas nas ordens DEVEM permanecer.
- **FR-031**: Na criação da ordem, o sistema DEVE gravar uma cópia da estrutura vigente completa, com código, nome, tipo, unidade e quantidade de cada item em cada nível. Ordem criada sem estrutura DEVE gravar cópia vazia. Essa cópia DEVE permanecer em todos os status, inclusive Concluída e Cancelada.
- **FR-032**: Somente uma ordem criada depois da mudança de tipo ou de estrutura DEVE receber os dados vigentes na criação dela. Em Rascunho, trocar o produto DEVE substituir a cópia pela estrutura vigente do novo produto naquele momento. A cópia NÃO DEVE ser editável.
- **FR-033**: A alteração da quantidade produzida SÓ DEVE valer se o total armazenado ainda for o que a pessoa consultou. Se o total mudou nesse intervalo, o sistema DEVE recusar a gravação, manter o total armazenado e informar, em português, que é preciso consultar de novo.
- **FR-034**: Em cada produto pai, um item DEVE aparecer no máximo uma vez. Inclusão repetida DEVE ser recusada, sem somar quantidades, e a mensagem DEVE orientar a alterar a quantidade da linha existente. O mesmo item PODE aparecer sob outro produto pai.

### Key Entities

- **Empresa**: Limite dos dados. Itens, estruturas, linhas, recursos e ordens pertencem a uma empresa e não são compartilhados com outra.
- **Usuário**: Pessoa autorizada de uma empresa. Nesta versão, todo usuário autorizado da empresa pode cadastrar itens, estruturas, linhas, recursos e ordens.
- **Item**: Produto fabricado, componente ou matéria-prima. Possui código, nome, tipo, unidade de medida e situação ativo ou inativo.
- **Estrutura do produto**: Composição vigente de um produto fabricado. Cada linha aponta um item e a quantidade necessária para uma unidade do produto pai, com no máximo 3 casas decimais. O mesmo item aparece uma vez em cada produto pai e pode reaparecer sob outro pai. Deixa de existir quando o item deixa de ser produto fabricado.
- **Linha de produção**: Local nomeado onde as ordens são executadas. Possui código, nome e situação ativo ou inativo.
- **Recurso**: Posto, máquina ou meio de produção vinculado a uma única linha. Possui código, nome e situação ativo ou inativo. Não recebe quantidade da ordem nesta versão.
- **Ordem de produção**: Pedido para fabricar um produto em uma linha. Possui código, produto, linha, quantidade planejada, quantidade produzida, diferença entre elas, status e uma cópia da estrutura completa gravada na criação. A cópia guarda código, nome, tipo, unidade e quantidade de cada item, com no máximo 3 casas decimais, e não acompanha mudanças posteriores do cadastro.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: Um planejador cadastra um produto fabricado, um componente, uma matéria-prima e a estrutura de um nível em até 10 minutos, sem auxílio externo.
- **SC-002**: Um planejador cria uma ordem, libera, registra a quantidade produzida e conclui em até 5 minutos quando produto e linha já existem.
- **SC-003**: Em 100% das ordens consultadas, quantidade planejada, quantidade produzida, diferença e status atual aparecem juntos, sem cálculo manual do usuário.
- **SC-004**: Pelo menos 95% das tentativas de cadastro com dados obrigatórios preenchidos corretamente são concluídas na primeira tentativa, em um teste com 20 cadastros de itens e 20 criações de ordem.
- **SC-005**: Em um teste de isolamento com duas empresas, 100% das consultas e alterações permanecem restritas à empresa do usuário.
- **SC-006**: 100% das tentativas de composição circular são recusadas, incluindo o ciclo direto e o ciclo com pelo menos um nível intermediário.
- **SC-007**: Com até 1.000 itens, 500 produtos estruturados e 2.000 ordens na mesma empresa, o usuário localiza um registro conhecido por código ou nome em até 3 segundos.
- **SC-008**: Depois de mudar o tipo ou a estrutura de um produto, 100% das ordens já geradas continuam exibindo a cópia da criação, e 100% das ordens criadas em seguida exibem a estrutura vigente nova.

## Assumptions

- A primeira versão atende uma empresa de cada vez por usuário: o usuário já está autorizado em uma empresa e só enxerga os dados dela. O cadastro comercial da empresa e a forma de entrada do usuário ficam fora desta especificação.
- Não há papéis diferentes nesta versão. Quem está autorizado na empresa executa todas as operações descritas.
- A unidade de medida é um texto informado no item, como unidade, quilograma ou metro. Não há conversão entre unidades. Toda quantidade numérica da estrutura e da ordem usa no máximo 3 casas decimais, qualquer que seja a unidade.
- A estrutura vigente descreve a composição de uma unidade do produto pai. Cada item entra uma vez nesse pai; repetir a linha é recusado. A cópia gravada na ordem serve para consulta e não reserva, baixa ou devolve estoque, nem calcula necessidade de compra.
- A cópia é tirada na criação da ordem. Mudança posterior de tipo ou de estrutura vale para o cadastro e para ordens criadas depois, não para ordens já geradas. Em Rascunho, só a troca do produto substitui essa cópia.
- A quantidade produzida é o total informado até o momento, não uma soma de apontamentos parciais. Em produção, esse total pode ser corrigido para baixo se continuar maior que zero. Não há registro separado de turno, operador, refugo ou retrabalho.
- O recurso identifica capacidade da linha. A ordem aponta a linha inteira e não é dividida nem sequenciada entre recursos. Não há calendário, turno, tempo padrão nem balanceamento de carga.
- Códigos de item, linha e recurso são definidos pelo usuário e únicos na empresa. O código da ordem é gerado pelo sistema, legível e único na empresa.
- Inativar substitui excluir quando o registro já foi usado. Registros sem uso podem ser removidos apenas se nenhuma estrutura vigente e nenhuma ordem os referenciarem.
- Ficam fora desta versão: planejamento de necessidades, compras, estoque, custo, qualidade, manutenção, roteiro de operações, apontamento de horas, integração com outro sistema e uso em aplicativo móvel.
- A plataforma técnica e as regras de arquitetura já estão definidas pela governança do projeto. Elas não alteram o comportamento de negócio descrito aqui.
