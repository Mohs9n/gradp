using FluentValidation;

namespace Beam.Configurations.Extensions.FluentValidation;

public static class PhoneNumberValidator
{
    public static IRuleBuilderOptions<T, string> PhoneNumber<T>(
        this IRuleBuilder<T, string> ruleBuilder
    ) =>
        ruleBuilder
            .NotEmpty()
            .Matches(@"^\+?(\d{1,3})?[-.\s]?\(?\d{3}\)?[-.\s]?\d{3}[-.\s]?\d{4}$")
            .WithMessage("Invalid phone number format");
}
