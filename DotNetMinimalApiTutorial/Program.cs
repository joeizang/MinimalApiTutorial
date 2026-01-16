using DotNetMinimalApiTutorial.DomainModels;
using Microsoft.OpenApi;

var posts = new List<Post>
{
    new Post
    {
        PostId = 1,
        Author = "Alice Johnson",
        Title = "Getting Started with Minimal APIs in .NET",
        Content =
            "Minimal APIs provide a simplified approach to building HTTP APIs with ASP.NET Core. They reduce the ceremony and boilerplate code needed to create APIs, making it easier to get started quickly.",
        DatePosted = new DateOnly(2024, 3, 15)
    },
    new Post
    {
        PostId = 2,
        Author = "Bob Martinez",
        Title = "Advanced Routing Techniques",
        Content =
            "In this post, we explore advanced routing patterns and how to leverage route constraints, parameter transformers, and custom route handlers to build more sophisticated API endpoints.",
        DatePosted = new DateOnly(2024, 6, 22)
    }
};

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "CodeProdigee API",
        Version = "v1",
        Description = "Api for the CodeProdigee Application"
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseSwagger();
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    // app.UseSwaggerUI();
    app.UseReDoc(options =>
    {
        options.SpecUrl = "/swagger/v1/swagger.json";
        options.RoutePrefix = "redoc";
        options.HideDownloadButton();
    });
}

app.UseHttpsRedirection();

app.MapGet("/", () => new { message= "Hello World" });

app.MapGet("/posts", () => posts);



app.Run();

