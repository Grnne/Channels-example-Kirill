using Channels.Application;
using Channels.Domain.Interfaces;
using Channels.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddSingleton<IBaseGateway, Gateway1>();
builder.Services.AddSingleton<IBaseGateway, Gateway2>();
builder.Services.AddSingleton<IBaseGateway, Gateway3>();
builder.Services.AddSingleton<IBaseGateway, Gateway4>();
builder.Services.AddScoped<BasicService, BasicService>();

// Add Swagger services
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "My API V1");
    });
}

app.UseHttpsRedirection();

app.MapGet("/", context =>
{
    context.Response.Redirect("/swagger");
    return Task.CompletedTask;
});

app.UseAuthorization();

app.MapControllers();

app.Run();