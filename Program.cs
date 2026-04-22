using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Hosting;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

string filePath = "scores.json";

if (!File.Exists(filePath))
{
    File.WriteAllText(filePath, "[]");
}

app.MapGet("/scores", () =>
{
    var json = File.ReadAllText(filePath);
    return Results.Content(json, "application/json");
});

app.MapPost("/scores", async (HttpContext context) =>
{
    var newScore = await JsonSerializer.DeserializeAsync<int>(context.Request.Body);

    var scores = JsonSerializer.Deserialize<List<int>>(File.ReadAllText(filePath)) ?? new List<int>();

    scores.Add(newScore);
    scores = scores.OrderBy(x => x).Take(5).ToList();

    File.WriteAllText(filePath, JsonSerializer.Serialize(scores));

    return Results.Ok(scores);
});

app.UseDefaultFiles();
app.UseStaticFiles();

app.Run();
