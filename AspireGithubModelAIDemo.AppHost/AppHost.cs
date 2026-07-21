using Aspire.Hosting.GitHub;

var builder = DistributedApplication.CreateBuilder(args);

var blogService = builder.AddExternalService("dotnet-blog", "https://www.milanjovanovic.tech");

var aiModel = builder.AddGitHubModel("ai-model", GitHubModel.DeepSeek.DeepSeekV30324);


builder.AddProject<Projects.AIModelDemoApi>("github-models-demo")
       .WithReference(blogService)
       .WithReference(aiModel);


builder.Build().Run();
