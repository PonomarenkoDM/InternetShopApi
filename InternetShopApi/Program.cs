using CorrelationId;
using CorrelationId.DependencyInjection;
using InternetShopApi.Api.Middleware;
using InternetShopApi.Api.Modules;
using Microsoft.AspNetCore.HttpLogging;
using Microsoft.AspNetCore.Mvc.Versioning;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddApiVersioning(t =>
{
    t.ApiVersionReader = new UrlSegmentApiVersionReader();
    t.ReportApiVersions = true;
});
builder.Services.AddSwaggerGen();
builder.Services.AddCore(builder.Configuration);
builder.Services.AddLogging();
builder.Services.AddDefaultCorrelationId();
builder.Services.AddHttpLogging(opt =>
{
    opt.LoggingFields =
        HttpLoggingFields.RequestPropertiesAndHeaders |
        HttpLoggingFields.ResponsePropertiesAndHeaders;
    // opt.LoggingFields |= HttpLoggingFields.RequestBody | HttpLoggingFields.ResponseBody;
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("v1/swagger.json", "Movie Manager API V1");
        c.OAuthAppName("Movie Manager API");
    });
}

app.UseCorrelationId();

app.UseHttpLogging();


app.UseMiddleware<GlobalExceptionMiddleware>();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
