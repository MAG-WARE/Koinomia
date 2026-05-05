using FluentValidation;
using Koinonia.Application.DTOs.Convite;

namespace Koinonia.Application.Validators;

public class CriarConviteRequestValidator : AbstractValidator<CriarConviteRequest>
{
    public CriarConviteRequestValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email é obrigatório.")
            .EmailAddress().WithMessage("Email inválido.")
            .MaximumLength(255).WithMessage("Email deve ter no máximo 255 caracteres.");
    }
}
