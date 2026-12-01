# Controle básico da produção

O Ordemix desta versão é um monólito em .NET 10. A interface Razor e a API JSON rodam no mesmo processo.

| Módulo | O que entrega | Onde mora a regra |
|--------|----------------|-------------------|
| 01 Cadastros | Empresa e usuário provisionados, item, linha e recurso | `ItemLinkService`, `ProductionLineLinkService`, `ProductionResourceLinkService` |
| 02 Engenharia | Estrutura vigente do produto fabricado | `ProductStructureLinkService` e `StructureGraph` |
| 03 Ordens | Rascunho, liberação e cópia da estrutura | `ProductionOrderLinkService` |
| 04 Execução | Total produzido, conclusão e cancelamento | `ProductionExecutionLinkService` |
| 05 Indicadores | Contagens e planejado versus realizado | `ProductionOverviewLinkService` |

Projetos: `Ordemix.Domain`, `Ordemix.Application`, `Ordemix.Infrastructure` e `Ordemix.Web`.

Para restaurar, migrar o SQLite, executar e rodar as três suítes, siga `specs/001-controle-producao/quickstart.md`.
