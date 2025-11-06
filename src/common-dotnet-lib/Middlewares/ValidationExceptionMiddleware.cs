// using System;
// using System.Text.Json;
// using FluentValidation;

// namespace common_dotnet_lib.Middlewares;

// public class ValidationExceptionMiddleware
// {


//     private readonly RequestDelegate _next;

//     public ValidationExceptionMiddleware(RequestDelegate next)
//     {
//         _next = next;
//     }

//     public async Task InvokeAsync(HttpContext context)
//     {
//         // try
//         // {
//         //     await _next(context);
//         // }
//         // catch (ValidationException ex)
//         // {
//         //     context.Response.StatusCode = StatusCodes.Status400BadRequest;
//         //     context.Response.ContentType = "application/json";

//         //     var errors = ex.Errors
//         //         .GroupBy(e => e.PropertyName)
//         //         .ToDictionary(
//         //             g => g.Key,
//         //             g => g.Select(e => e.ErrorMessage).ToArray()
//         //         );
//         //     var objResponse = new
//         //     {
//         //         Status = new
//         //         {
//         //             Code = StatusCodes.Status400BadRequest,
//         //             Message = "Validation Failed"
//         //         },
//         //         Errors = errors

//         //     };
//         //     var response = new { objResponse };

//         //     await context.Response.WriteAsync(JsonSerializer.Serialize(response));
//         // }

//         context.Response.StatusCode = StatusCodes.Status400BadRequest;
//             context.Response.ContentType = "application/json";

//             var errors = ex.Errors
//                 .GroupBy(e => e.PropertyName)
//                 .ToDictionary(
//                     g => g.Key,
//                     g => g.Select(e => e.ErrorMessage).ToArray()
//                 );
//             var objResponse = new
//             {
//                 Status = new
//                 {
//                     Code = StatusCodes.Status400BadRequest,
//                     Message = "Validation Failed"
//                 },
//                 Errors = errors

//             };
//             var response = new { objResponse };

//             await context.Response.WriteAsync(JsonSerializer.Serialize(response));
//     }

// }
