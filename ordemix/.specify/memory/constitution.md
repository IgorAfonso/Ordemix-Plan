<!--
Sync Impact Report
- Version change: unratified template → 1.0.0
- Modified principles:
  - [PRINCIPLE_1_NAME] → I. Application Service Boundary
  - [PRINCIPLE_2_NAME] → II. Business Rules Outside HTTP
  - [PRINCIPLE_3_NAME] → III. Persistence via EF Core
  - [PRINCIPLE_4_NAME] → IV. Unit Tests for Business Rules (NON-NEGOTIABLE)
  - [PRINCIPLE_5_NAME] → V. Endpoint Integration Tests
- Added sections:
  - VI. Validation Error Contract
  - VII. Base Controller and Response Envelope
  - VIII. Justified Dependencies
  - Language and Naming
  - Development Workflow
- Removed sections:
  - Placeholder [SECTION_2_NAME]
  - Placeholder [SECTION_3_NAME]
- Follow-up TODOs: none
-->

# Ordemix Constitution

## Core Principles

### I. Application Service Boundary

Um endpoint MUST NOT acessar o banco de dados diretamente. Todo acesso a dados
MUST passar por um serviço de aplicação. O endpoint apenas recebe a requisição,
delega ao serviço e devolve a resposta produzida pela base controller.

Rationale: o limite do serviço de aplicação mantém persistência e regra de
negócio fora da camada HTTP e torna cada regra testável sem o pipeline MVC.

### II. Business Rules Outside HTTP

Regra de negócio MUST NOT viver no endpoint nem no handler HTTP. O handler
MUST apenas orquestrar a chamada ao serviço de aplicação. Decisão de domínio,
cálculo e invariante MUST residir no serviço de aplicação ou no domínio.

Rationale: regra presa ao HTTP não pode ser reusada nem coberta por teste
unitário sem subir o host.

### III. Persistence via EF Core

A persistência MUST usar Entity Framework Core. O provider de banco MUST ser
trocável por configuração, sem alterar a regra de negócio. SQL MUST NOT ficar
espalhado pela aplicação: consulta e comando MUST ficar na camada de
persistência, atrás do serviço de aplicação.

Rationale: um único mecanismo de acesso, com provider substituível, evita SQL
ad hoc em controller, handler e domínio.

### IV. Unit Tests for Business Rules (NON-NEGOTIABLE)

Toda regra de negócio MUST ter teste unitário com xUnit. Uma regra sem teste
unitário correspondente MUST NOT ser considerada pronta. O teste MUST exercer
a regra sem host HTTP e sem banco real.

Rationale: a regra é o comportamento que não pode regressar em silêncio. xUnit
é o único framework de teste unitário aceito para essa cobertura.

### V. Endpoint Integration Tests

Todo endpoint MUST ter ao menos um teste de integração cobrindo o caminho
feliz. O teste MUST exercitar o endpoint pelo pipeline HTTP e MUST verificar o
status de sucesso e o envelope de resposta definido pela base controller.

Rationale: o teste unitário da regra não prova que o endpoint está ligado ao
serviço certo nem que o contrato HTTP foi respeitado.

### VI. Validation Error Contract

Erro de validação MUST retornar HTTP 400 com ProblemDetails, no padrão
definido pela custom controller. Endpoint, handler e serviço MUST NOT montar
outro formato para falha de validação.

Rationale: um único contrato de erro de validação permite cliente e teste de
integração tratarem 400 de forma previsível.

### VII. Base Controller and Response Envelope

Todo controller MUST herdar a base controller. A base controller é a única
responsável por definir o retorno HTTP. O corpo da resposta MUST seguir o
envelope abaixo, e `data` MAY ser null:

```json
{
  "success": true,
  "message": "string message",
  "data": null
}
```

Controller derivado MUST NOT construir um corpo de resposta diferente. Falha
de validação continua regida pelo princípio VI e MUST ser emitida pela mesma
base controller como ProblemDetails com status 400.

Rationale: o formato da API fica em um único lugar. Quem herda a base
controller não redefine status nem formato.

### VIII. Justified Dependencies

Nenhuma dependência nova MUST entrar no projeto sem justificativa escrita no
plano da feature. A justificativa MUST dizer qual problema a dependência
resolve e por que a biblioteca já presente no stack não basta.

Rationale: dependência sem registro no plano aumenta superfície de manutenção
sem decisão rastreável.

## Language and Naming

O projeto é ASP.NET MVC em .NET 10, com código em C#.

Nome de classe e nome de arquivo MUST estar em inglês. Mensagem de erro
exibida ao consumidor da API MUST estar em português do Brasil (pt-BR).
Identificador técnico, rota e nome de tipo MUST permanecer em inglês mesmo
quando a mensagem visível estiver em pt-BR.

## Development Workflow

Commit MUST seguir Conventional Commits. O assunto MUST usar o formato
`<tipo>:<descritivo>`, como em `feat:<descritivo da feat>`. O descritivo MUST
dizer o que a mudança entrega. Tipos usuais: `feat`, `fix`, `docs`, `test`,
`refactor` e `chore`.

Revisão de mudança MUST recusar código que viole os princípios I a VIII, a
regra de idioma ou o formato de commit.

## Governance

Esta constituição substitui prática local conflitante. Emenda MUST ser
documentada neste arquivo, com mudança de versão segundo semver:

- MAJOR: remoção ou redefinição incompatível de princípio.
- MINOR: princípio ou seção nova, ou expansão material de orientação.
- PATCH: esclarecimento, redação ou correção sem mudança de regra.

Toda emenda MUST atualizar a data de última alteração. A data de ratificação
permanece a da adoção original. Revisão de plano, tarefa e implementação MUST
verificar conformidade com esta constituição antes de considerar o trabalho
aceito. Exceção a um princípio MUST estar escrita no plano da feature e MUST
citar o princípio excetuado.

**Version**: 1.0.0 | **Ratified**: 2026-11-30 | **Last Amended**: 2026-11-30
