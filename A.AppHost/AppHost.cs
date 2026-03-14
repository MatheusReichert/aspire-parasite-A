var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.A>("a");

builder.Build().Run();
