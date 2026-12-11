using TicketManagement.Exceptions;
using TicketManagement.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddSingleton<ITicketService, TicketService>();

var app = builder.Build();

static async Task WriteError(HttpContext context, int statusCode, string message)
{
    context.Response.StatusCode = statusCode;
    await context.Response.WriteAsJsonAsync(new { error = message });
}

app.Use(async (context, next) =>
{
    try
    {
        await next();
    }
    catch (ValidationException exp)
    {
        await WriteError(context, StatusCodes.Status400BadRequest, exp.Message);
    }
    catch (TicketNotFoundException exp)
    {
        await WriteError(context, StatusCodes.Status404NotFound, exp.Message);
    }
    catch (InvalidTransitionException exp)
    {
        await WriteError(context, StatusCodes.Status409Conflict, exp.Message);
    }
    catch (Exception)
    {
        await WriteError(context, StatusCodes.Status500InternalServerError, "خطای داخلی سرور.");
    }
});

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();