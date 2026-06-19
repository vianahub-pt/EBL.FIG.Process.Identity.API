using EBL.FIG.Process.Identity.Domain.Entities;
using EBL.FIG.Process.Identity.Domain.Interfaces.Base;
using FluentValidation;

namespace EBL.FIG.Process.Identity.Domain.Validators.User;

public class CreateUserValidator : AbstractValidator<UserEntity>
{
    public CreateUserValidator(ILocalizationService localization)
    {
        RuleFor(x => x.TenantId)
            .GreaterThan(0)
            .WithMessage(localization.GetMessage("Domain.User.TenantIdRequired"));

        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage(localization.GetMessage("Domain.User.NameRequired"))
            .MaximumLength(150)
            .WithMessage(localization.GetMessage("Domain.User.NameMaxLength", 150));

        RuleFor(x => x.Email)
            .MaximumLength(500).WithMessage(localization.GetMessage("Domain.User.MailMaxLength", 500))
            .When(x => !string.IsNullOrEmpty(x.Email));

        RuleFor(x => x.UrlImage)
            .MaximumLength(500).WithMessage(localization.GetMessage("Domain.User.UrlImageMaxLength", 500))
            .When(x => !string.IsNullOrEmpty(x.UrlImage));

        RuleFor(x => x.PasswordHash)
            .NotNull()
            .WithMessage(localization.GetMessage("Domain.User.SecretHashRequired"))
            .MinimumLength(60)
            .WithMessage(localization.GetMessage("Domain.User.SecretHashInvalid"))
            .MaximumLength(500)
            .WithMessage(localization.GetMessage("Domain.User.SecretHashInvalid"));
    }
}
