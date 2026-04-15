using HydroNorm.Formulas;

namespace HydroNorm.Tests;

public class ManningFormulaTests
{
    [Fact]
    public void ComputeDischarge_ShouldReturnExpectedValue()
    {
        var result = ManningFormula.ComputeDischarge(area: 2.0, hydraulicRadius: 0.5, slope: 0.001, roughness: 0.013);

        Assert.Equal(3.065, result.Value, precision: 3);
        Assert.Equal("m^3/s", result.Unit);
        Assert.Equal("ManningFormula", result.FormulaName);
    }

    [Fact]
    public void ComputeDischarge_ShouldThrow_WhenRoughnessIsInvalid()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => ManningFormula.ComputeDischarge(2.0, 0.5, 0.001, 0));
    }
}
