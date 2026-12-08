namespace TaxPayers.Core.Taxpayers;

public enum TaxpayerIdType
{
    /// <summary>Registro Nacional de Contribuyentes, 9 digits, used by companies.</summary>
    Rnc,

    /// <summary>National identity card number, 11 digits, used by individuals.</summary>
    Cedula,
}
