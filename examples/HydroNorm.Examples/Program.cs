using HydroNorm.Formulas;

var result = ManningFormula.ComputeDischarge(
    area: 2.0,
    hydraulicRadius: 0.5,
    slope: 0.001,
    roughness: 0.013);

Console.WriteLine("HydroNorm Example");
Console.WriteLine($"Formula: {result.FormulaName}");
Console.WriteLine($"Discharge: {result.Value:F3} {result.Unit}");
Console.WriteLine($"Reference: {result.StandardReference.Code} - {result.StandardReference.Title}");
