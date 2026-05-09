using FluentValidation;
using Koinonia.Application.DTOs.Anotacao;

namespace Koinonia.Application.Validators;

public class CriarAnotacaoValidator : AbstractValidator<CriarAnotacaoRequest>
{
    public CriarAnotacaoValidator()
    {
        RuleFor(x => x.LivroId)
            .InclusiveBetween(1, 66).WithMessage("LivroId deve ser entre 1 e 66.");

        RuleFor(x => x.Capitulo)
            .GreaterThan(0).WithMessage("Capítulo deve ser maior que zero.");

        RuleFor(x => x.Versiculo)
            .GreaterThan(0).WithMessage("Versículo deve ser maior que zero.");

        RuleFor(x => x.Texto)
            .NotEmpty().WithMessage("O texto da anotação é obrigatório.")
            .MaximumLength(1000).WithMessage("O texto deve ter no máximo 1000 caracteres.");

        RuleFor(x => x.VersiculoTexto)
            .NotEmpty().WithMessage("O texto do versículo é obrigatório.")
            .MaximumLength(2000).WithMessage("O texto do versículo deve ter no máximo 2000 caracteres.");
    }
}
