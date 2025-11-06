using System;
using common_dotnet_lib.Models;
using FluentValidation;

namespace common_dotnet_lib.Validators;

public class StartCountValidator : AbstractValidator<StartCount>
{
    public StartCountValidator()
    {
        RuleFor(x => x.Start)
            .GreaterThanOrEqualTo(0).WithMessage("Start must be greater than or equal to 0.");

        RuleFor(x => x.Count)
            .GreaterThan(0).WithMessage("Count must be greater than 0.")
            .LessThanOrEqualTo(100).WithMessage("Count must be less than or equal to 100.");
    }
}
