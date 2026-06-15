# ContaBancariaMicroservices - Projeto corrigido

Abra o arquivo `ContaBancariaMicroservices.fixed.slnx` no Visual Studio.

## Portas dos microservicos

- Conta bancaria: `http://localhost:5089/swagger`
- Movimentacoes bancarias: `http://localhost:5090/swagger`
- Solicitar cartao: `http://localhost:5091/swagger`
- Pagamentos: `http://localhost:5092/swagger`
- Notificacao: `http://localhost:5005/swagger`

Se o Visual Studio iniciar o perfil `https`, use:

- Conta bancaria: `https://localhost:7204/swagger`
- Movimentacoes bancarias: `https://localhost:7205/swagger`
- Solicitar cartao: `https://localhost:7206/swagger`
- Pagamentos: `https://localhost:7207/swagger`
- Notificacao: `https://localhost:7208/swagger`

## Como executar

1. No Visual Studio, clique com o botao direito na solucao.
2. Selecione `Configurar Projetos de Inicializacao...`.
3. Escolha `Varios projetos de inicializacao`.
4. Marque os cinco microservicos como `Iniciar`.
5. Clique em `Aplicar`, depois `OK`.
6. Pressione `F5`.

## Entrega conforme o enunciado

O arquivo `README.md` na raiz contem:

- Proposito do sistema;
- Usuarios;
- Requisitos funcionais;
- Descritivo tecnico dos microsservicos;
- Descricao das integracoes solicitadas.

## Validacao feita

Todos os cinco projetos foram compilados com `dotnet build` e terminaram com `0` erros e `0` avisos.
