var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.MapGet("/", () =>
    "Hello! Application is running on AWS  Fargate. updated 1 3");

app.MapGet("/health", () =>
    Results.Ok(new { status = "Healthy Status for ECS" }));

app.MapGet("/api/products", () =>
    new[]
    {
        new { Id = 1, Name = "Apple" },
        new { Id = 2, Name = "Samsumg" }
    });

app.Run();
