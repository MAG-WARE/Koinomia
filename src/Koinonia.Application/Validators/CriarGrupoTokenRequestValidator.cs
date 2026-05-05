using FluentValidation;
using Koinonia.Application.DTOs.GrupoToken;

namespace Koinonia.Application.Validators;

public class CriarGrupoTokenRequestValidator : AbstractValidator<CriarGrupoTokenRequest>
{
    public CriarGrupoTokenRequestValidator()
    {
        RuleFor(x => x.ExpiracaoHoras)
            .InclusiveBetween(1, 720).WithMessage("Expiração deve ser entre 1 e 720 horas (30 dias).")
            .When(x => x.ExpiracaoHoras.HasValue);

        RuleFor(x => x.LimiteUsos)
            .InclusiveBetween(1, 1000).WithMessage("Limite de usos deve ser entre 1 e 1000.")
            .When(x => x.LimiteUsos.HasValue);
    }
}
