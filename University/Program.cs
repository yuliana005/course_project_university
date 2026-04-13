using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "University API",
        Version = "v1",
        Description = "API для системы деканата (курсовая работа)"
    });
});

builder.Services.AddSingleton<University.Data.PgConnection>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "University API v1");
    c.RoutePrefix = "swagger";  
});

app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();

app.Run();