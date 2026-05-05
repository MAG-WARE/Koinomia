using FluentValidation;
using Koinonia.Application.DTOs.GrupoToken;

namespace Koinonia.Application.Validators;

public class EntrarComCodigoRequestValidator : AbstractValidator<EntrarComCodigoRequest>
{
    public EntrarComCodigoRequestValidator()
    {
        RuleFor(x => x.Codigo)
            .NotEmpty().WithMessage("Código é obrigatório.")
            .MaximumLength(10).WithMessage("Código deve ter no máximo 10 caracteres.");
    }
}
