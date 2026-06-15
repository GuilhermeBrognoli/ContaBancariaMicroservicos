# Conta Bancaria Microservices

Projeto de back-end em arquitetura de microsservicos para uma aplicacao bancaria simples, desenvolvido em .NET 8, REST e SQLite. Neste repositorio se encontram os projetos separados de cada microsservico, tendo que ser rodado cada um separadamente.

## Proposito do sistema

O sistema tem como objetivo permitir o cadastro e a operacao basica de contas bancarias, incluindo movimentacoes, pagamentos, solicitacao de cartoes e notificacoes de eventos relevantes.

## Usuarios

* Cliente bancario: usuario que possui conta, solicita cartao, realiza pagamentos e movimentacoes.
* Operador/administrador: usuario responsavel por consultar dados, cadastrar contas e acompanhar operacoes.
* Sistemas internos: microsservicos que consultam e alteram informacoes entre si por APIs REST.

## Requisitos funcionais

1. Permitir cadastrar, listar, consultar, alterar e inativar contas bancarias.
2. Permitir registrar entradas e saidas de uma conta bancaria.
3. Validar se a conta existe e esta ativa antes de registrar movimentacoes.
4. Alterar o saldo da conta bancaria ao registrar entrada ou saida.
5. Permitir registrar pagamentos vinculados a uma conta bancaria.
6. Validar saldo, existencia e situacao da conta antes de concluir um pagamento.
7. Alterar o saldo da conta bancaria ao confirmar um pagamento.
8. Permitir solicitar, listar, consultar, bloquear e desbloquear cartoes.
9. Permitir registrar notificacoes relacionadas a conta, movimentacoes, pagamentos e cartoes.
10. Permitir consultar notificacoes por usuario.

## Microsservicos

### microservice-conta-bancaria

Responsavel pelo cadastro e manutencao das contas bancarias. Tambem centraliza o saldo da conta e disponibiliza o endpoint usado por outros microsservicos para alterar saldo.

Endpoints principais:

* GET /api/Contas
* GET /api/Contas/{id}
* POST /api/Contas
* PUT /api/Contas/{id}
* PUT /api/Contas/{id}/inativar
* PUT /api/Contas/{id}/saldo

### microservice-movimentacoes-bancarias

Responsavel por registrar entradas e saidas de valores em uma conta. Antes de registrar a movimentacao, consulta o microsservico de contas para validar se a conta existe e esta ativa. Depois altera o saldo no microsservico de contas.

Endpoints principais:

* POST /api/Movimentos/entrada
* POST /api/Movimentos/saida
* GET /api/Movimentos/movimentacoes

### microservice-pagamentos

Responsavel por registrar pagamentos. Consulta o microsservico de contas para validar existencia, status e saldo suficiente. Ao confirmar o pagamento, solicita alteracao de saldo no microsservico de contas.

Endpoints principais:

* POST /api/Pagamentos/registrar
* GET /api/Pagamentos/listar

### microservice-solicitar-cartao

Responsavel por solicitacao, consulta, bloqueio e desbloqueio de cartoes.

Endpoints principais:

* POST /api/cartoes/solicitar
* GET /api/cartoes
* GET /api/cartoes/{id}
* PUT /api/cartoes/{id}/bloquear
* PUT /api/cartoes/{id}/desbloquear

### microservice-notificacao

Responsavel por receber eventos dos demais servicos e registrar notificacoes.

Endpoints principais:

* POST /api/Notificacoes/movimentacao
* POST /api/Notificacoes/cartao
* POST /api/Notificacoes/pagamento
* POST /api/Notificacoes/conta
* GET /api/Notificacoes/usuario/{usuarioId}

## Integracoes entre microsservicos

O enunciado solicita tres integracoes entre microsservicos: duas buscas simples e uma alteracao de dados. Este projeto contempla:

1. Busca simples: microservice-movimentacoes-bancarias consulta microservice-conta-bancaria por GET /api/Contas/{id} para validar a conta antes de registrar entrada ou saida.
2. Busca simples: microservice-pagamentos consulta microservice-conta-bancaria por GET /api/Contas/{id} para validar conta ativa e saldo antes de registrar pagamento.
3. Alteracao de dados: microservice-movimentacoes-bancarias e microservice-pagamentos alteram o saldo no microservice-conta-bancaria por PUT /api/Contas/{id}/saldo.

## Como executar no Visual Studio

1. Abra a solucao:

ContaBancariaMicroservices.fixed.slnx

2. Configure a solucao para iniciar varios projetos:

* microservice-conta-bancaria
* microservice-movimentacoes-bancarias
* microservice-notificacao
* microservice-pagamentos
* microservice-solicitar-cartao

3. Pressione F5.

## Como executar via linha de comando

### Restaurar dependencias

Na raiz do repositorio execute:

```bash
dotnet restore
```

### Executar os microsservicos

Cada microsservico deve ser executado em um terminal separado.

#### Conta Bancaria

```bash
cd microservice-conta-bancaria
dotnet run
```

#### Movimentacoes Bancarias

```bash
cd microservice-movimentacoes-bancarias
dotnet run
```

#### Pagamentos

```bash
cd microservice-pagamentos
dotnet run
```

#### Solicitar Cartao

```bash
cd microservice-solicitar-cartao
dotnet run
```

#### Notificacao

```bash
cd microservice-notificacao
dotnet run
```

### Ordem recomendada de inicializacao

Como alguns servicos dependem do microsservico de contas para validacao de dados, recomenda-se iniciar os servicos na seguinte ordem:

1. microservice-conta-bancaria
2. microservice-notificacao
3. microservice-movimentacoes-bancarias
4. microservice-pagamentos
5. microservice-solicitar-cartao

## Swagger

### HTTP

* Conta bancaria: http://localhost:5089/swagger
* Movimentacoes bancarias: http://localhost:5090/swagger
* Solicitar cartao: http://localhost:5091/swagger
* Pagamentos: http://localhost:5092/swagger
* Notificacao: http://localhost:5005/swagger

### HTTPS

* Conta bancaria: https://localhost:7204/swagger
* Movimentacoes bancarias: https://localhost:7205/swagger
* Solicitar cartao: https://localhost:7206/swagger
* Pagamentos: https://localhost:7207/swagger
* Notificacao: https://localhost:7208/swagger

## Fluxo de teste sugerido

1. Criar uma conta em POST /api/Contas com saldo inicial.
2. Consultar a conta em GET /api/Contas/{id}.
3. Registrar uma entrada em POST /api/Movimentos/entrada.
4. Consultar novamente a conta e confirmar o saldo atualizado.
5. Registrar um pagamento em POST /api/Pagamentos/registrar.
6. Consultar novamente a conta e confirmar o desconto do saldo.

### Exemplo de criacao de conta

```json
{
  "titular": "Maria Silva",
  "numeroConta": "0001",
  "tipoConta": 1,
  "saldoInicial": 1000
}
```

### Exemplo de movimentacao

```json
{
  "valor": 150,
  "codigoContaBancaria": 1,
  "descricao": "Deposito inicial"
}
```

### Exemplo de pagamento

```json
{
  "contaId": 1,
  "valor": 50,
  "metodoPagamento": "Pix"
}
```
