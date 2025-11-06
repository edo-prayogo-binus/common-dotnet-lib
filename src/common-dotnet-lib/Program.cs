using System.Text.Json;
using common_dotnet_lib.Models;
using common_dotnet_lib.Validators;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// builder.Services.AddValidatorsFromAssemblyContaining<BookValidator>();
// Add services to the container.
builder.Services.AddControllers()
            .AddFluentValidation(fv =>
              fv.RegisterValidatorsFromAssemblyContaining<StartCount>());

// Add FluentValidation validator
builder.Services.AddTransient<IValidator<StartCount>, StartCountValidator>();


builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var errors = context.ModelState
            .Where(e => e.Value.Errors.Count > 0)
            .ToDictionary(
                kvp => kvp.Key,
                kvp => kvp.Value.Errors.Select(e => e.ErrorMessage).ToArray()
            );

        var objResponse = new
        {
            Status = new
            {
                Code = StatusCodes.Status400BadRequest, 
                Message = "Validation Failed"
            },
            Errors = JsonSerializer.Serialize(errors)
        };

        return new BadRequestObjectResult(objResponse);
    };
});


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();


// app.UseMiddleware<ValidationExceptionMiddleware>();

app.UseAuthorization();

app.MapControllers();

app.Run();
