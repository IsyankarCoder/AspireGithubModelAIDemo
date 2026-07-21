var builder = DistributedApplication.CreateBuilder(args);

var blogService = builder.AddExternalService("dotnet-blog", "https://www.milanjovanovic.tech");

builder.AddProject<Projects.AIModelDemoApi>("github-models-demo")
       .WithReference(blogService);
builder.Build().Run();
