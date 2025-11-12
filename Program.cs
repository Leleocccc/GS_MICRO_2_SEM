using GS_Micro.Services;
using GS_Micro.Models;
using System.Collections.Concurrent;

var builder = WebApplication.CreateBuilder(args);

// Armazenamento em memória
var prompts = new ConcurrentDictionary<int, Prompt>();
var promptId = 0;

var app = builder.Build();

app.UseHttpsRedirection();

// Endpoints CRUD em memória
// Dados de exemplo
prompts[1] = new Prompt { Id = 1, Texto = "Me conte uma curiosidade sobre batatas", Versao = "1.0", DataCriacao = DateTime.Now.AddDays(-2) };
prompts[2] = new Prompt { Id = 2, Texto = "Qual o nome do cachorro do vizinho?", Versao = "1.1", DataCriacao = DateTime.Now.AddDays(-1) };
prompts[3] = new Prompt { Id = 3, Texto = "Sugira um nome engraçado para um grupo de WhatsApp de família", Versao = "2.0", DataCriacao = DateTime.Now.AddHours(-5) };
prompts[4] = new Prompt { Id = 4, Texto = "Me explique física quântica como se eu tivesse 5 anos", Versao = "3.0", DataCriacao = DateTime.Now.AddMinutes(-30) };
prompts[5] = new Prompt { Id = 5, Texto = "Faça uma lista de compras para um churrasco de domingo", Versao = "1.2", DataCriacao = DateTime.Now.AddMinutes(-10) };
prompts[6] = new Prompt { Id = 6, Texto = "Crie uma piada sobre gatos que gostam de pizza", Versao = "1.3", DataCriacao = DateTime.Now };
prompts[7] = new Prompt { Id = 7, Texto = "Qual a melhor desculpa para faltar na academia?", Versao = "1.4", DataCriacao = DateTime.Now };
prompts[8] = new Prompt { Id = 8, Texto = "Me dê uma receita de bolo de caneca fácil", Versao = "1.5", DataCriacao = DateTime.Now };
prompts[9] = new Prompt { Id = 9, Texto = "Como convencer um gato a tomar banho?", Versao = "1.6", DataCriacao = DateTime.Now };
prompts[10] = new Prompt { Id = 10, Texto = "Escreva uma mensagem de aniversário para alguém que ama café", Versao = "1.7", DataCriacao = DateTime.Now };
promptId = 10;

app.MapGet("/api/prompts", () => {
    try {
        return Results.Ok(prompts.Values);
    } catch (Exception ex) {
        return Results.Problem($"Erro ao listar prompts: {ex.Message}");
    }
});

app.MapGet("/api/prompts/{id}", (int id) => {
    try {
        return prompts.TryGetValue(id, out var prompt) ? Results.Ok(prompt) : Results.NotFound();
    } catch (Exception ex) {
        return Results.Problem($"Erro ao buscar prompt: {ex.Message}");
    }
});

app.MapPost("/api/prompts", (Prompt prompt) => {
    try {
        prompt.Id = ++promptId;
        prompt.DataCriacao = DateTime.Now;
        prompts[prompt.Id] = prompt;
        return Results.Created($"/api/prompts/{prompt.Id}", prompt);
    } catch (Exception ex) {
        return Results.Problem($"Erro ao criar prompt: {ex.Message}");
    }
});

app.MapPut("/api/prompts/{id}", (int id, Prompt prompt) => {
    try {
        if (!prompts.ContainsKey(id)) return Results.NotFound();
        prompt.Id = id;
        prompts[id] = prompt;
        return Results.NoContent();
    } catch (Exception ex) {
        return Results.Problem($"Erro ao atualizar prompt: {ex.Message}");
    }
});

app.MapDelete("/api/prompts/{id}", (int id) => {
    try {
        return prompts.TryRemove(id, out _) ? Results.NoContent() : Results.NotFound();
    } catch (Exception ex) {
        return Results.Problem($"Erro ao excluir prompt: {ex.Message}");
    }
});

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
