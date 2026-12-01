# Interface

Pages Razor em `src/Ordemix.Web/Pages`. Não são controllers, não devolvem o envelope e não referenciam repositório nem `DbContext`. Cada page chama o `LinkService` do caso e mostra o resultado.

Rotas da tela, em inglês:

| Rota | Uso |
|------|-----|
| `/sign-in` | E-mail e senha de um usuário já provisionado |
| `/items` | Lista, cadastro, correção e inativação |
| `/items/{id}/structure` | Árvore vigente, inclusão, quantidade e remoção de linha |
| `/production-lines` | Linhas e recursos da linha |
| `/production-orders` | Lista e criação |
| `/production-orders/{id}` | Status, planejado, produzido, diferença, cópia da estrutura, liberar, informar total, concluir, cancelar |
| `/overview` | Contagens e planejado versus realizado |

A page de ordem mostra juntos quantidade planejada, quantidade produzida, diferença e status. A estrutura exibida nessa page é a cópia congelada. A page `/items/{id}/structure` mostra a estrutura vigente.

Texto visível em pt-BR. Recusa vinda do `LinkService` aparece na página com a mesma mensagem do `detail` em [http.md](./http.md).
