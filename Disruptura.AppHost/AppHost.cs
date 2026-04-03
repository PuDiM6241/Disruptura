var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.Disruptura>("disruptura");

builder.Build().Run();
