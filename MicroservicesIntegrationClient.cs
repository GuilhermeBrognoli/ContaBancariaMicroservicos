using System.Net;
using System.Net.Http.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace ContaBancariaMicroservices.Integration;

public static class MicroservicesIntegrationSetup
{
    public static IServiceCollection AddContaBancariaMicroservicesIntegration(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddHttpClient(MicroserviceNames.Contas, client =>
            Configure(client, configuration, "Microservices:Contas:BaseUrl", "http://localhost:5089"));

        services.AddHttpClient(MicroserviceNames.Movimentacoes, client =>
            Configure(client, configuration, "Microservices:Movimentacoes:BaseUrl", "http://localhost:5090"));

        services.AddHttpClient(MicroserviceNames.Cartoes, client =>
            Configure(client, configuration, "Microservices:Cartoes:BaseUrl", "http://localhost:5091"));

        services.AddHttpClient(MicroserviceNames.Notificacoes, client =>
            Configure(client, configuration, "Microservices:Notificacoes:BaseUrl", "http://localhost:5005"));

        services.AddScoped<ContaBancariaMicroservicesClient>();
        return services;
    }

    private static void Configure(
        HttpClient client,
        IConfiguration configuration,
        string configurationKey,
        string fallbackUrl)
    {
        client.BaseAddress = new Uri(configuration[configurationKey] ?? fallbackUrl);
        client.Timeout = TimeSpan.FromSeconds(15);
    }
}

public static class MicroserviceNames
{
    public const string Contas = "contas";
    public const string Movimentacoes = "movimentacoes";
    public const string Cartoes = "cartoes";
    public const string Notificacoes = "notificacoes";
}

public sealed class ContaBancariaMicroservicesClient(
    IHttpClientFactory httpClientFactory,
    ILogger<ContaBancariaMicroservicesClient> logger)
{
    public async Task<ApiResult<ContaResponse>> BuscarContaAsync(int id, CancellationToken cancellationToken = default)
    {
        var http = httpClientFactory.CreateClient(MicroserviceNames.Contas);
        return await GetAsync<ContaResponse>(http, $"api/Contas/{id}", cancellationToken);
    }

    public async Task<ApiResult<IReadOnlyList<ContaResponse>>> BuscarContasAsync(CancellationToken cancellationToken = default)
    {
        var http = httpClientFactory.CreateClient(MicroserviceNames.Contas);
        return await GetAsync<IReadOnlyList<ContaResponse>>(http, "api/Contas", cancellationToken);
    }

    public async Task<ApiResult<string>> InserirContaAsync(InserirContaRequest request, CancellationToken cancellationToken = default)
    {
        var http = httpClientFactory.CreateClient(MicroserviceNames.Contas);
        return await SendAsync<string>(http, HttpMethod.Post, "api/Contas", request, cancellationToken);
    }

    public async Task<ApiResult<string>> AlterarContaAsync(int id, EditarContaRequest request, CancellationToken cancellationToken = default)
    {
        var http = httpClientFactory.CreateClient(MicroserviceNames.Contas);
        return await SendAsync<string>(http, HttpMethod.Put, $"api/Contas/{id}", request, cancellationToken);
    }

    public async Task<ApiResult<string>> InativarContaAsync(int id, CancellationToken cancellationToken = default)
    {
        var http = httpClientFactory.CreateClient(MicroserviceNames.Contas);
        return await SendAsync<string>(http, HttpMethod.Put, $"api/Contas/Inativar{id}", null, cancellationToken);
    }

    public async Task<ApiResult<MovimentoResponse>> RegistrarEntradaAsync(
        RegistrarMovimentoRequest request,
        CancellationToken cancellationToken = default)
    {
        var http = httpClientFactory.CreateClient(MicroserviceNames.Movimentacoes);
        return await SendAsync<MovimentoResponse>(http, HttpMethod.Post, "api/Movimentos/entrada", request, cancellationToken);
    }

    public async Task<ApiResult<MovimentoResponse>> RegistrarSaidaAsync(
        RegistrarMovimentoRequest request,
        CancellationToken cancellationToken = default)
    {
        var http = httpClientFactory.CreateClient(MicroserviceNames.Movimentacoes);
        return await SendAsync<MovimentoResponse>(http, HttpMethod.Post, "api/Movimentos/saida", request, cancellationToken);
    }

    public async Task<ApiResult<IReadOnlyList<MovimentoResponse>>> BuscarMovimentacoesAsync(
        CancellationToken cancellationToken = default)
    {
        var http = httpClientFactory.CreateClient(MicroserviceNames.Movimentacoes);
        return await GetAsync<IReadOnlyList<MovimentoResponse>>(http, "api/Movimentos/movimentacoes", cancellationToken);
    }

    public async Task<ApiResult<string>> RegistrarPagamentoAsync(
        RegistrarPagamentoRequest request,
        CancellationToken cancellationToken = default)
    {
        var http = httpClientFactory.CreateClient(MicroserviceNames.Movimentacoes);
        return await SendAsync<string>(http, HttpMethod.Post, "api/Pagamentos/registrar", request, cancellationToken);
    }

    public async Task<ApiResult<IReadOnlyList<PagamentoResponse>>> BuscarPagamentosAsync(
        CancellationToken cancellationToken = default)
    {
        var http = httpClientFactory.CreateClient(MicroserviceNames.Movimentacoes);
        return await GetAsync<IReadOnlyList<PagamentoResponse>>(http, "api/Pagamentos/listar", cancellationToken);
    }

    public async Task<ApiResult<CartaoResponse>> SolicitarCartaoAsync(
        SolicitarCartaoRequest request,
        CancellationToken cancellationToken = default)
    {
        var http = httpClientFactory.CreateClient(MicroserviceNames.Cartoes);
        return await SendAsync<CartaoResponse>(http, HttpMethod.Post, "api/cartoes/solicitar", request, cancellationToken);
    }

    public async Task<ApiResult<IReadOnlyList<CartaoResponse>>> BuscarCartoesAsync(CancellationToken cancellationToken = default)
    {
        var http = httpClientFactory.CreateClient(MicroserviceNames.Cartoes);
        return await GetAsync<IReadOnlyList<CartaoResponse>>(http, "api/cartoes", cancellationToken);
    }

    public async Task<ApiResult<CartaoResponse>> BuscarCartaoAsync(int id, CancellationToken cancellationToken = default)
    {
        var http = httpClientFactory.CreateClient(MicroserviceNames.Cartoes);
        return await GetAsync<CartaoResponse>(http, $"api/cartoes/{id}", cancellationToken);
    }

    public async Task<ApiResult<string>> BloquearCartaoAsync(int id, CancellationToken cancellationToken = default)
    {
        var http = httpClientFactory.CreateClient(MicroserviceNames.Cartoes);
        return await SendAsync<string>(http, HttpMethod.Put, $"api/cartoes/{id}/bloquear", null, cancellationToken);
    }

    public async Task<ApiResult<string>> DesbloquearCartaoAsync(int id, CancellationToken cancellationToken = default)
    {
        var http = httpClientFactory.CreateClient(MicroserviceNames.Cartoes);
        return await SendAsync<string>(http, HttpMethod.Put, $"api/cartoes/{id}/desbloquear", null, cancellationToken);
    }

    public async Task<ApiResult<NotificacaoResponse>> NotificarMovimentacaoAsync(
        NotificacaoMovimentacaoRequest request,
        CancellationToken cancellationToken = default)
    {
        var http = httpClientFactory.CreateClient(MicroserviceNames.Notificacoes);
        return await SendAsync<NotificacaoResponse>(http, HttpMethod.Post, "api/Notificacoes/movimentacao", request, cancellationToken);
    }

    public async Task<ApiResult<NotificacaoResponse>> NotificarCartaoAsync(
        NotificacaoCartaoRequest request,
        CancellationToken cancellationToken = default)
    {
        var http = httpClientFactory.CreateClient(MicroserviceNames.Notificacoes);
        return await SendAsync<NotificacaoResponse>(http, HttpMethod.Post, "api/Notificacoes/cartao", request, cancellationToken);
    }

    public async Task<ApiResult<NotificacaoResponse>> NotificarPagamentoAsync(
        NotificacaoPagamentoRequest request,
        CancellationToken cancellationToken = default)
    {
        var http = httpClientFactory.CreateClient(MicroserviceNames.Notificacoes);
        return await SendAsync<NotificacaoResponse>(http, HttpMethod.Post, "api/Notificacoes/pagamento", request, cancellationToken);
    }

    public async Task<ApiResult<NotificacaoResponse>> NotificarContaAsync(
        NotificacaoContaRequest request,
        CancellationToken cancellationToken = default)
    {
        var http = httpClientFactory.CreateClient(MicroserviceNames.Notificacoes);
        return await SendAsync<NotificacaoResponse>(http, HttpMethod.Post, "api/Notificacoes/conta", request, cancellationToken);
    }

    public async Task<ApiResult<IReadOnlyList<NotificacaoResponse>>> BuscarNotificacoesDoUsuarioAsync(
        string usuarioId,
        CancellationToken cancellationToken = default)
    {
        var http = httpClientFactory.CreateClient(MicroserviceNames.Notificacoes);
        return await GetAsync<IReadOnlyList<NotificacaoResponse>>(http, $"api/Notificacoes/usuario/{usuarioId}", cancellationToken);
    }

    private async Task<ApiResult<T>> GetAsync<T>(
        HttpClient http,
        string endpoint,
        CancellationToken cancellationToken)
    {
        try
        {
            using var response = await http.GetAsync(endpoint, cancellationToken);
            return await ToApiResult<T>(response, cancellationToken);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            logger.LogError(ex, "Erro ao chamar endpoint GET {Endpoint}", endpoint);
            return ApiResult<T>.Failure(HttpStatusCode.ServiceUnavailable, ex.Message);
        }
    }

    private async Task<ApiResult<T>> SendAsync<T>(
        HttpClient http,
        HttpMethod method,
        string endpoint,
        object? payload,
        CancellationToken cancellationToken)
    {
        try
        {
            using var request = new HttpRequestMessage(method, endpoint);
            if (payload is not null)
            {
                request.Content = JsonContent.Create(payload);
            }

            using var response = await http.SendAsync(request, cancellationToken);
            return await ToApiResult<T>(response, cancellationToken);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            logger.LogError(ex, "Erro ao chamar endpoint {Method} {Endpoint}", method, endpoint);
            return ApiResult<T>.Failure(HttpStatusCode.ServiceUnavailable, ex.Message);
        }
    }

    private static async Task<ApiResult<T>> ToApiResult<T>(
        HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        var body = await response.Content.ReadAsStringAsync(cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            return ApiResult<T>.Failure(response.StatusCode, body);
        }

        if (typeof(T) == typeof(string))
        {
            return ApiResult<T>.Success(response.StatusCode, (T)(object)body);
        }

        var data = await response.Content.ReadFromJsonAsync<T>(cancellationToken: cancellationToken);
        return data is null
            ? ApiResult<T>.Failure(response.StatusCode, "Resposta vazia do microservice.")
            : ApiResult<T>.Success(response.StatusCode, data);
    }
}

public sealed record ApiResult<T>(
    bool Ok,
    HttpStatusCode StatusCode,
    T? Data,
    string? Error)
{
    public static ApiResult<T> Success(HttpStatusCode statusCode, T data) =>
        new(true, statusCode, data, null);

    public static ApiResult<T> Failure(HttpStatusCode statusCode, string error) =>
        new(false, statusCode, default, error);
}

public sealed record InserirContaRequest(
    string Titular,
    string NumeroConta,
    int TipoConta);

public sealed record EditarContaRequest(
    string Titular,
    int TipoConta);

public sealed record ContaResponse(
    int Id,
    string Titular,
    string? NumeroConta,
    int? TipoConta,
    bool? Ativo);

public sealed record RegistrarMovimentoRequest(
    decimal Valor,
    int CodigoContaBancaria,
    string Descricao);

public sealed record MovimentoResponse(
    int Id,
    decimal Valor,
    int CodigoContaBancaria,
    string? Descricao,
    DateTime? DataMovimentacao);

public sealed record RegistrarPagamentoRequest(
    int CodigoContaBancaria,
    decimal Valor,
    string Descricao,
    string FormaPagamento);

public sealed record PagamentoResponse(
    int Id,
    int CodigoContaBancaria,
    decimal Valor,
    string? Descricao,
    string? FormaPagamento);

public sealed record SolicitarCartaoRequest(
    int CodigoContaBancaria,
    string Titular,
    decimal Limite);

public sealed record CartaoResponse(
    int Id,
    int CodigoContaBancaria,
    string? Numero,
    string Titular,
    decimal Limite,
    decimal LimiteDisponivel,
    bool Ativo);

public sealed record NotificacaoMovimentacaoRequest(
    string UsuarioId,
    string Email,
    string TipoMovimentacao,
    decimal Valor,
    decimal SaldoAtual,
    string NumeroConta,
    DateTime RealizadoEm);

public sealed record NotificacaoCartaoRequest(
    string UsuarioId,
    string Email,
    string TipoCartao,
    string Status,
    string? Motivo,
    DateTime SolicitadoEm);

public sealed record NotificacaoPagamentoRequest(
    string UsuarioId,
    string Email,
    string Descricao,
    decimal Valor,
    string Status,
    string? CodigoTransacao,
    DateTime RealizadoEm);

public sealed record NotificacaoContaRequest(
    string UsuarioId,
    string Email,
    string TipoEvento,
    string NumeroConta,
    string? Detalhe,
    DateTime OcorridoEm);

public sealed record NotificacaoResponse(
    Guid Id,
    string Titulo,
    string Mensagem,
    int Tipo,
    int Status,
    DateTime CriadoEm,
    DateTime? EnviadoEm);
