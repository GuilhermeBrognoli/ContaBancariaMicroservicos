# NotificacaoService

Microservice de notificações bancárias em **.NET 8 com Controllers MVC**.  
Recebe eventos dos demais microservices via **HTTP** e registra/envia notificações aos usuários.

---

## Estrutura do projeto

```
NotificacaoService/
├── Controllers/
│   └── NotificacoesController.cs    # Endpoints REST
├── DTOs/
│   └── NotificacaoDTOs.cs           # Contratos de entrada e saída
├── Integrations/
│   ├── NotificacaoHttpClient.cs     # Cliente HTTP — copie para outros microservices
│   └── INTEGRACAO_GUIA.cs           # Exemplos de uso em cada microservice
├── Interfaces/
│   └── INotificacaoService.cs       # Contratos de serviço e repositório
├── Models/
│   └── Notificacao.cs               # Entidade + enums
├── Services/
│   ├── NotificacaoAppService.cs     # Lógica de negócio
│   └── NotificacaoInMemoryRepository.cs  # Repositório em memória (troque por EF/Mongo)
├── Program.cs
└── appsettings.json
```

---

## Endpoints

| Método | Rota | Microservice de origem |
|--------|------|------------------------|
| `POST` | `/api/notificacoes/movimentacao` | MovimentacoesBancarias |
| `POST` | `/api/notificacoes/cartao` | SolicitarCartao |
| `POST` | `/api/notificacoes/pagamento` | Pagamentos |
| `POST` | `/api/notificacoes/conta` | Conta |
| `GET`  | `/api/notificacoes/usuario/{usuarioId}` | Qualquer / Frontend |

---

## Payloads de entrada

### POST /api/notificacoes/movimentacao
```json
{
  "usuarioId": "usr-001",
  "email": "joao@email.com",
  "tipoMovimentacao": "Débito",
  "valor": 150.00,
  "saldoAtual": 850.00,
  "numeroConta": "0001-2",
  "realizadoEm": "2025-01-15T10:30:00Z"
}
```

### POST /api/notificacoes/cartao
```json
{
  "usuarioId": "usr-001",
  "email": "joao@email.com",
  "tipoCartao": "Crédito",
  "status": "Aprovado",
  "motivo": null,
  "solicitadoEm": "2025-01-15T10:30:00Z"
}
```

### POST /api/notificacoes/pagamento
```json
{
  "usuarioId": "usr-001",
  "email": "joao@email.com",
  "descricao": "Fatura do cartão",
  "valor": 320.00,
  "status": "Confirmado",
  "codigoTransacao": "TXN-9182",
  "realizadoEm": "2025-01-15T10:30:00Z"
}
```

### POST /api/notificacoes/conta
```json
{
  "usuarioId": "usr-001",
  "email": "joao@email.com",
  "tipoEvento": "ContaCriada",
  "numeroConta": "0001-2",
  "detalhe": null,
  "ocorridoEm": "2025-01-15T10:30:00Z"
}
```
Tipos de evento aceitos: `ContaCriada` | `ContaBloqueada` | `ContaEncerrada` | `LimiteAlterado`

---

## Como integrar nos outros microservices

1. **Copie** o arquivo `Integrations/NotificacaoHttpClient.cs` para o microservice desejado.
2. **Registre** o client no `Program.cs`:
```csharp
builder.Services.AddHttpClient<NotificacaoHttpClient>(client =>
{
    client.BaseAddress = new Uri(
        builder.Configuration["Microservices:Notificacao:BaseUrl"]!);
    client.Timeout = TimeSpan.FromSeconds(10);
});
```
3. **Adicione** no `appsettings.json`:
```json
"Microservices": {
  "Notificacao": {
    "BaseUrl": "http://localhost:5005"
  }
}
```
4. **Injete e chame** no seu Service (veja exemplos completos em `INTEGRACAO_GUIA.cs`):
```csharp
public class MovimentacoesService(NotificacaoHttpClient notificacaoClient) { ... }
```

---

## Executar localmente

```bash
dotnet restore
dotnet run
# Swagger disponível em: http://localhost:5005/swagger
```

---

## Próximos passos sugeridos

- [ ] Substituir `NotificacaoInMemoryRepository` por **EF Core + SQL Server** ou **MongoDB**
- [ ] Adicionar envio real de **e-mail via SMTP / SendGrid**
- [ ] Adicionar **autenticação JWT** nos endpoints
- [ ] Migrar para **RabbitMQ** se o volume de eventos crescer
