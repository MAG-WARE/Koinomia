using FluentValidation;
using Koinonia.Application.DTOs.Anotacao;

namespace Koinonia.Application.Validators;

public class AtualizarAnotacaoValidator : AbstractValidator<AtualizarAnotacaoRequest>
{
    public AtualizarAnotacaoValidator()
    {
        RuleFor(x => x.Texto)
            .NotEmpty().WithMessage("O texto da anotação é obrigatório.")
            .MaximumLength(1000).WithMessage("O texto deve ter no máximo 1000 caracteres.");
    }
}
