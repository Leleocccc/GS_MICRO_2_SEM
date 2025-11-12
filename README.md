# GS_Micro - API de Versionamento e Gerenciamento de Prompts

## Descrição
API para versionar, rastrear e gerenciar diferentes versões de prompts usados no treinamento de modelos de IA. O sistema utiliza armazenamento em memória para facilitar testes e validação sem necessidade de banco de dados.

## Funcionalidades
- Dados de exemplo já disponíveis ao iniciar a API
- Tratamento de exceções em todos os endpoints

## Endpoints

### Listar todos os prompts
`GET /api/prompts`

### Buscar prompt por ID
`GET /api/prompts/{id}`

### Criar novo prompt
`POST /api/prompts`
Exemplo de body:
```json
{
  "texto": "Novo prompt de teste",
  "versao": "1.0"
}
```

### Atualizar prompt existente
`PUT /api/prompts/{id}`
Exemplo de body:
```json
{
  "texto": "Prompt atualizado",
  "versao": "2.0"
}
```

### Excluir prompt
`DELETE /api/prompts/{id}`

## Dados de exemplo
Ao iniciar, a API já possui 10 prompts cadastrados, como:
- Me conte uma curiosidade sobre batatas
- Qual o nome do cachorro do vizinho?
- Sugira um nome engraçado para um grupo de WhatsApp de família
- Me explique física quântica como se eu tivesse 5 anos
- Faça uma lista de compras para um churrasco de domingo
- Crie uma piada sobre gatos que gostam de pizza
- Qual a melhor desculpa para faltar na academia?
- Me dê uma receita de bolo de caneca fácil
- Como convencer um gato a tomar banho?
- Escreva uma mensagem de aniversário para alguém que ama café

## Tratamento de exceções
Todos os endpoints possuem tratamento de exceções, retornando mensagens amigáveis em caso de erro.

## Como rodar
1. Execute o comando:
   ```cmd
   dotnet run
   ```
2. Teste os endpoints usando Postman, Insomnia, curl ou outro cliente HTTP.

## Estrutura do projeto
- `Program.cs`: lógica principal da API, endpoints e dados de exemplo
- `Models/Prompt.cs`: modelagem da entidade Prompt
- `Services/PromptService.cs`: camada de serviço (não utilizada no modo memória, mas pronta para expansão)