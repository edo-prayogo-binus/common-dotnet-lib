
📦 common-dotnet-lib
common-dotnet-lib is a .NET library containing a collection of reusable components such as middleware, helpers, and configurations that can be shared across ASP.NET Core-based projects.


🧰 Key Features

✅ Custom Validation Response using FluentValidation
✅ Middleware for handling ValidationException
✅ Modular structure, easy to integrate into various .NET projects
✅ Support for .NET 9


🚀 Installation
Add a reference to this project from your main project:
dotnet add reference ../common-dotnet-lib/src/common-dotnet-lib/common-dotnet-lib.csproj




🛠️ Configuration
1. Register Validators
builder.Services.AddValidatorsFromAssemblyContaining<StartCountValidator>();


2. Custom Response for Automatic Validation
Add this to Program.cs:
```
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
            Errors = errors
        };

        return new BadRequestObjectResult(objResponse);
    };
});
```


📁 Folder Structure
```
common-dotnet-lib/
├── src/
│   └── common-dotnet-lib/
│       ├── Middlewares/
│       │   └── ValidationExceptionMiddleware.cs
│       ├── Validators/
│       │   └── StartCountValidator.cs
│       └── common-dotnet-lib.csproj
```




📄 License
License: MIT
Feel free to use and modify as needed for your projects.
