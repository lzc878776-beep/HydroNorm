using HydroNorm.Core;

namespace HydroNorm.Formulas;

public static class ManningFormula
{
    private static readonly StandardReference Reference = new(
        code: "Manning",
        title: "Open-channel flow equation",
        description: "Q = (1/n) * A * R^(2/3) * S^(1/2)");

    public static FormulaResult ComputeDischarge(double area, double hydraulicRadius, double slope, double roughness)
    {
        Validation.Positive(area, nameof(area));
        Validation.Positive(hydraulicRadius, nameof(hydraulicRadius));
        Validation.Positive(slope, nameof(slope));
        Validation.Positive(roughness, nameof(roughness));

        var discharge = (1d / roughness) * area * Math.Pow(hydraulicRadius, 2d / 3d) * Math.Sqrt(slope);
        return new FormulaResult(discharge, "m^3/s", Reference, nameof(ManningFormula));
    }
}
