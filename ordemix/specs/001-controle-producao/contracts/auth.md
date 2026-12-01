# Auth

Arquivo: `src/Ordemix.Web/Controllers/AuthController.cs`

Usuário e empresa já existem. Este contrato não cria empresa nem usuário.

## POST /api/auth/sign-in

Pedido:

```json
{
  "email": "ana@empresa-a.example",
  "password": "senha"
}
```

Sucesso HTTP 200. Define o cookie de sessão. `data`:

```json
{
  "userId": "guid",
  "name": "Ana",
  "companyId": "guid"
}
```

E-mail ou senha inválidos: HTTP 400, `detail` "E-mail ou senha inválidos." A mensagem não revela qual dos dois falhou.

## POST /api/auth/sign-out

Sessão autenticada. HTTP 200, `data` null, mensagem "Sessão encerrada."

## GET /api/auth/me

Sessão autenticada. HTTP 200 com o mesmo `data` de `sign-in`.
