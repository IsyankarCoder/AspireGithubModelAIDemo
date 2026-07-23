using Microsoft.AspNetCore.Http.HttpResults;
using System.Text.Json.Serialization;
using AIModelDemoApi;
using Aspire.Azure.AI.Inference;

public class Program
{
    public static async Task Main(string[] args)
    {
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

        // Register BlogSummarizer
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

        /*
         var aiApi = app.MapGroup("/blog");
aiApi.MapGet("/", async ([FromQuery] string? slut, BlogService blogservice, BlogSummarize blogSummarize) =>
{
    // /blog?slut=deneme şeklinde çağrılabilir
});
         */


        var aiApi = app.MapGroup("/blog"); 
        // /blog/deneme veya /blog?slut=deneme ikisi de çalışır
        aiApi.MapGet("/{slut?}", async (string? slut, BlogService blogservice, BlogSummarize blogSummarize) =>
        {
            try
            {
                var content = await blogservice.GetBlogContentAsync(slut!);
                var category = await blogSummarize.SummarizeBlogAsync(content);

                return Results.Ok(new BlogSummaryResponse(
                    Slug: slut!,
                    Content: content.Substring(0, 50),
                    Category: category
                ));
            }
            catch (HttpRequestException hex)
            {
                var error = new ErrorResponse(
                    Error: $"Blog post not found :{slut}",
                    Details: hex.Message
                );

                return Results.NotFound(error);
            }
            catch (Exception ex)
            {
                return Results.Problem($"Error fetching blog content :{ex.Message}");
            }
        }).WithName("GetBlogContent");

        var todosApi = app.MapGroup("/todos");
        todosApi.MapGet("/", () => sampleTodos)
                .WithName("GetTodos");

        todosApi.MapGet("/{id}", Results<Ok<Todo>, NotFound> (int id) =>
            sampleTodos.FirstOrDefault(a => a.Id == id) is { } todo
                ? TypedResults.Ok(todo)
                : TypedResults.NotFound())
            .WithName("GetTodoById");

        await app.RunAsync();
    }
}

public record Todo(int Id, string? Title, DateOnly? DueBy = null, bool IsComplete = false);

public record BlogSummaryResponse(string Slug, string Content, string Category);

public record ErrorResponse(string Error, string Details);

[JsonSerializable(typeof(Todo[]))]
[JsonSerializable(typeof(BlogSummaryResponse))]
[JsonSerializable(typeof(ErrorResponse))]
internal partial class AppJsonSerializerContext : JsonSerializerContext
{
}
