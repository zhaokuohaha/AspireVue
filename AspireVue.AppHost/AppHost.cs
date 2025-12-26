var builder = DistributedApplication.CreateBuilder(args);

var api = builder.AddProject<Projects.AspireVue_Api>("api");

builder.AddNpmApp("web", "../AspireVue.Web", "dev")
    .WithReference(api)
    .WithHttpEndpoint(env: "PORT")
    .WithExternalHttpEndpoints();

builder.Build().Run();
