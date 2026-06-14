var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.webapipoc>("webapipoc");

builder.Build().Run();
