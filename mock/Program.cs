using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using System.Text.Json;

var app = WebApplication.CreateBuilder(args).Build();

app.MapGet("/CardService/ReadConsumerCard", () =>
    Results.Json(new { MeterNo="1003061", CustomerNo="1034", MainCredit=25.50 }));

app.MapPost("/CardService/WriteCard", async ctx => {
    var body = await JsonSerializer.DeserializeAsync<dynamic>(ctx.Request.Body);
    return Results.Json(new { ok=true, received=body });
});

app.MapPost("/CardService/ClearCard", () => Results.Json(new { ok=true }));

app.MapPost("/CardService/CreditOperation", async ctx => {
    var body = await JsonSerializer.DeserializeAsync<dynamic>(ctx.Request.Body);
    return Results.Json(new { ok=true, operation=body?.OperationType ?? 0 });
});

app.Run();
