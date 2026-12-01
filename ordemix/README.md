# Ordemix

Controle básico da produção. A solução usa .NET 10, SQLite e cookie de sessão.

## Executar

Na pasta `ordemix`:

```powershell
dotnet restore Ordemix.sln
dotnet tool restore
dotnet ef database update --project src/Ordemix.Infrastructure --startup-project src/Ordemix.Web
dotnet run --project src/Ordemix.Web
```

A configuração local fica em `src/Ordemix.Web/appsettings.json` e `src/Ordemix.Web/appsettings.Development.json`:

```json
"Database": {
  "Provider": "Sqlite",
  "ConnectionString": "Data Source=ordemix.db"
}
```

O ambiente Development aplica a migration e semeia duas empresas, cada uma com um usuário. Não há tela de cadastro de empresa. As senhas existem só para desenvolvimento e para o host de teste.

| Empresa | Usuário | E-mail | Senha |
|---------|---------|--------|-------|
| Empresa A | Ana | ana@empresa-a.example | senha-a |
| Empresa B | Bruno | bruno@empresa-b.example | senha-b |

A entrada da tela é `/sign-in`. O cadastro de itens é `/items`.

## Testes

```powershell
dotnet test tests/Ordemix.Domain.Tests
dotnet test tests/Ordemix.Application.Tests
dotnet test tests/Ordemix.Integration.Tests
```

As duas primeiras suítes não abrem socket HTTP e não criam arquivo de banco. A terceira sobe o pipeline HTTP com um arquivo SQLite por teste.

O cenário de validação da história 1 está em `specs/001-controle-producao/quickstart.md`.
