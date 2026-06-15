namespace NotificacaoService.Models;

public enum TipoNotificacao
{
    MovimentacaoBancaria = 1,
    SolicitacaoCartao = 2,
    Pagamento = 3,
    Conta = 4
}

public enum StatusNotificacao
{
    Pendente = 0,
    Enviada = 1,
    Falhou = 2
}

public class Notificacao
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string DestinatarioId { get; set; } = string.Empty;
    public string DestinatarioEmail { get; set; } = string.Empty;
    public string Titulo { get; set; } = string.Empty;
    public string Mensagem { get; set; } = string.Empty;
    public TipoNotificacao Tipo { get; set; }
    public StatusNotificacao Status { get; set; } = StatusNotificacao.Pendente;
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
    public DateTime? EnviadoEm { get; set; }
    public string? Erro { get; set; }
    public Dictionary<string, string> Metadados { get; set; } = [];
}
