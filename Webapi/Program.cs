using Microsoft.Extensions.DependencyModel;
using Serilog;
using WebApi.Configurations;
using WebApi.Middleware;

var builder = WebApplication.CreateBuilder(args);
Console.WriteLine(builder.Environment.EnvironmentName);
builder.Host.UseSerilog((context, services, loggerConfiguration) =>
    loggerConfiguration.ReadFrom.Configuration(context.Configuration));

builder.Services.AddControllers();
builder.Services.AddSwaggerDocumentation();
builder.Services.AddDatabase(builder.Configuration);
builder.Services.AddRepositories();
builder.Services.AddApplicationServices();
builder.Services.AddValidation();
builder.Services.AddJwtAuthentication(builder.Configuration);
builder.Services.AddAppAuthorization();


var app = builder.Build();

app.UseGlobalExceptionHandling();
app.UseSerilogRequestLogging();

if (app.Environment.IsDevelopment())
{
    app.UseSwaggerDocumentation();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();


//Program.cs is the entry point of my ASP.NET Core Web API application.
//    First, I create the application builder and configure Serilog for logging. 
//    Then I register the required services, such as controllers, database context, repositories, 
//    application services, validation, JWT authentication and authorization using Dependency Injection. 
//    After registering the services, I build the application using builder.Build().
//    Then I configure middleware for global exception handling, request logging, Swagger, HTTPS redirection, authentication and authorization.
//    Finally, I map the controller endpoints using MapControllers() and start the application using app.Run().
