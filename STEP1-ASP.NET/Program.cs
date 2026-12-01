using EmployeeManagementAPI.Services;
using STEP1_ASP.NET.Interface;
using STEP1_ASP.NET.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddHttpClient();

//builder.Services.AddSingleton<EmployeeService>();

// Dependency Injection Registration
builder.Services.AddScoped<IEmployeeService, EmployeeService>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
     
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Employee API v1");
    });
}
//app.UseMiddleware<ExepectionMiddleware>();

//app.UseMiddleware<LoggingMiddleware>();

//  Logging Middleware
app.Use(async (context, next) =>
{
    Console.WriteLine("Logging Middleware Started");

    Console.WriteLine("HTTP Method: " +
        context.Request.Method);

    Console.WriteLine("Request URL: " +
        context.Request.Path);

    await next();

    Console.WriteLine("Logging Middleware Completed");
});

//Authentication Middleware
app.Use(async (context, next) =>
{
    Console.WriteLine("Authentication Middleware");

    await next();
});

//Authorization Middleware(Demo only)
app.Use(async (context, next) =>
{
    Console.WriteLine("Authorization Middleware");

    await next();
});

app.UseHttpsRedirection();

app.MapControllers();

app.Run();