using Ordemix.Domain.Common;

namespace Ordemix.Application.Common;

public static class RefusalMessages
{
    public static string For(DomainRefusal refusal) => refusal switch
    {
        DomainRefusal.MissingCode => "Informe o código.",
        DomainRefusal.MissingName => "Informe o nome.",
        DomainRefusal.MissingType => "Informe o tipo.",
        DomainRefusal.MissingUnit => "Informe a unidade de medida.",
        DomainRefusal.CodeTooLong => "O código deve ter no máximo 40 caracteres.",
        DomainRefusal.NameTooLong => "O nome deve ter no máximo 200 caracteres.",
        DomainRefusal.UnitTooLong => "A unidade de medida deve ter no máximo 20 caracteres.",
        DomainRefusal.EmailTooLong => "O e-mail deve ter no máximo 200 caracteres.",
        DomainRefusal.DuplicateItemCode => "Já existe um item com este código.",
        DomainRefusal.ImmutableCode => "O código não pode ser alterado.",
        DomainRefusal.InvalidCredentials => "E-mail ou senha inválidos.",
        DomainRefusal.QuantityScaleExceeded => "A quantidade aceita no máximo 3 casas decimais.",
        DomainRefusal.QuantityPrecisionExceeded => "A quantidade excedeu a precisão permitida.",
        DomainRefusal.QuantityNotPositive => "A quantidade deve ser maior que zero.",
        DomainRefusal.InUse => "O registro está em uso e não pode ser excluído.",
        DomainRefusal.NotFound => "Registro não encontrado.",
        DomainRefusal.StatusNotAllowed => "A situação da ordem não permite esta operação.",
        DomainRefusal.InactiveRecord => "O registro está inativo.",
        DomainRefusal.DuplicateLineCode => "Já existe uma linha com este código.",
        DomainRefusal.DuplicateResourceCode => "Já existe um recurso com este código.",
        DomainRefusal.StructureNotManufactured => "Só produto fabricado possui estrutura.",
        DomainRefusal.StructureCycle => "A composição ficaria circular.",
        DomainRefusal.StructureDuplicateComponent => "Este item já compõe o produto. Altere a quantidade da linha existente.",
        DomainRefusal.LineHasOpenOrder => "A linha possui ordem em aberto e não pode ser inativada.",
        DomainRefusal.CancelWithProduction => "A ordem não pode ser cancelada porque já há quantidade produzida. Conclua a ordem.",
        DomainRefusal.CompleteNotAllowed => "A ordem só pode ser concluída em produção, com quantidade produzida maior que zero.",
        DomainRefusal.ProducedQuantityWrongState => "A quantidade produzida só pode ser informada com a ordem liberada ou em produção.",
        DomainRefusal.ProducedCannotReachZero => "A quantidade produzida deve continuar maior que zero.",
        DomainRefusal.StaleProducedQuantity => "A quantidade produzida foi alterada por outra gravação. Consulte a ordem novamente.",
        DomainRefusal.MissingActiveLine => "Informe uma linha ativa.",
        DomainRefusal.NotManufacturedProduct => "Só produto fabricado pode receber ordem.",
        DomainRefusal.ResourceLineInactive => "O recurso só pode ser vinculado a uma linha ativa.",
        _ => "Não foi possível concluir a operação."
    };

    public static int StatusCode(DomainRefusal refusal) => refusal switch
    {
        DomainRefusal.NotFound => 404,
        DomainRefusal.StaleProducedQuantity => 409,
        _ => 400
    };
}
