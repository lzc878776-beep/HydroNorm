namespace HydroNorm.Core;

public sealed record FormulaResult
{
    public FormulaResult(double value, string unit, StandardReference standardReference, string formulaName)
    {
        Value = Validation.Finite(value, nameof(value));
        Unit = Validation.Required(unit, nameof(unit));
        StandardReference = standardReference ?? throw new ArgumentNullException(nameof(standardReference));
        FormulaName = Validation.Required(formulaName, nameof(formulaName));
    }

    public double Value { get; }

    public string Unit { get; }

    public StandardReference StandardReference { get; }

    public string FormulaName { get; }
}
