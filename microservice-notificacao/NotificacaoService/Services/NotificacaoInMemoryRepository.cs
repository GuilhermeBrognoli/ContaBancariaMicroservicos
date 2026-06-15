using NotificacaoService.Interfaces;
using NotificacaoService.Models;
using System.Collections.Concurrent;

namespace NotificacaoService.Services;

/// <summary>
/// Repositório em memória — substitua por EF Core / MongoDB conforme necessidade.
/// </summary>
public class NotificacaoInMemoryRepository : INotificacaoRepository
{
    private readonly ConcurrentDictionary<Guid, Notificacao> _store = new();

    public Task<Notificacao> SalvarAsync(Notificacao notificacao)
    {
        _store[notificacao.Id] = notificacao;
        return Task.FromResult(notificacao);
    }

    public Task<IEnumerable<Notificacao>> ListarPorUsuarioAsync(string usuarioId)
    {
        var resultado = _store.Values
            .Where(n => n.DestinatarioId == usuarioId)
            .OrderByDescending(n => n.CriadoEm)
            .AsEnumerable();

        return Task.FromResult(resultado);
    }

    public Task AtualizarAsync(Notificacao notificacao)
    {
        _store[notificacao.Id] = notificacao;
        return Task.CompletedTask;
    }
}
