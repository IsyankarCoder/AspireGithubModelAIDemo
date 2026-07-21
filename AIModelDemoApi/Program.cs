using Microsoft.AspNetCore.Http.HttpResults;
using System.Text.Json.Serialization;
using AIModelDemoApi;
using Aspire.Azure.AI.Inference;

var builder = WebApplication.CreateSlimBuilder(args);

builder.AddServiceDefaults();

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.TypeInfoResolverChain.Insert(0, AppJsonSerializerContext.Default);
});

// Register typed HttpClient for blog service
builder.Services.AddHttpClient<BlogService>(client =>
{
    client.BaseAddress = new Uri("https://dotnet-blog");
});

//Register BlogSummarizer
builder.Services.AddScoped<BlogSummarize>();

builder.AddAzureChatCompletionsClient(connectionName: "ai-model")
       .AddChatClient();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

app.MapDefaultEndpoints();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}





Todo[] sampleTodos =
[
    new(1, "Walk the dog"),
    new(2, "Do the dishes", DateOnly.FromDateTime(DateTime.Now)),
    new(3, "Do the laundry", DateOnly.FromDateTime(DateTime.Now.AddDays(1))),
    new(4, "Clean the bathroom"),
    new(5, "Clean the car", DateOnly.FromDateTime(DateTime.Now.AddDays(2)))
];

var aiApi = app.MapGroup("/blog");
aiApi.MapGet("/", async (string slut, BlogService blogservice, BlogSummarize blogSummarize) =>
{
    try
    {
        var content = "";
        var category = "";

        return Results.Ok(new
        {
            slut,
            blogservice,
            content = $"{content.Substring(0, 50)}"

        });


    }
    catch(HttpRequestException hex)
    {
       return Results.NotFound(new { error = $"Blog post not found :{slut}", details = hex.Message });
    }
    catch (Exception ex)
    {

        return Results.Problem($"Error fetching blog content :{ex.Message}");
        
    }
}).WithName("GetBlogContent");
//With open api 


var todosApi = app.MapGroup("/todos");
todosApi.MapGet("/", () => sampleTodos)
        .WithName("GetTodos");

todosApi.MapGet("/{id}", Results<Ok<Todo>, NotFound> (int id) =>
    sampleTodos.FirstOrDefault(a => a.Id == id) is { } todo
        ? TypedResults.Ok(todo)
        : TypedResults.NotFound())
    .WithName("GetTodoById");

app.Run();

public record Todo(int Id, string? Title, DateOnly? DueBy = null, bool IsComplete = false);

[JsonSerializable(typeof(Todo[]))]
internal partial class AppJsonSerializerContext : JsonSerializerContext
{

}
