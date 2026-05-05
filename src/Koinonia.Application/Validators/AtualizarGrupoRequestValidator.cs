using FluentValidation;
using Koinonia.Application.DTOs.Group;

namespace Koinonia.Application.Validators;

public class AtualizarGrupoRequestValidator : AbstractValidator<AtualizarGrupoRequest>
{
    public AtualizarGrupoRequestValidator()
    {
        RuleFor(x => x.Nome)
            .NotEmpty().WithMessage("Nome é obrigatório.")
            .MinimumLength(3).WithMessage("Nome deve ter no mínimo 3 caracteres.")
            .MaximumLength(200).WithMessage("Nome deve ter no máximo 200 caracteres.");

        RuleFor(x => x.Descricao)
            .MaximumLength(500).WithMessage("Descrição deve ter no máximo 500 caracteres.")
            .When(x => x.Descricao is not null);
    }
}
