using System.Text;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

var fileContent = File.ReadAllText("wwwroot/data.txt");

app.MapPost("/ask", async (Request request) =>
{
    var httpClient = new HttpClient();
    var body = new
    {
        model = "gemma3:1b",
        prompt = $"Based on this document: {fileContent}\n\nAnswer this question: {request.Message}",
        stream = false,
        options = new { temperature = 0.0 }
    };

    var response = await httpClient.PostAsync(
        "http://localhost:11434/api/generate",
        new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json")
    );

    var responseString = await response.Content.ReadAsStringAsync();
    using var jsonDoc = JsonDocument.Parse(responseString);
    var result = jsonDoc.RootElement.GetProperty("response").GetString();

    return Results.Text(result);
});

app.Run();

record Request(string Message);
