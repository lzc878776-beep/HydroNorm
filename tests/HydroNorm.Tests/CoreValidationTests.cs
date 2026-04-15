using HydroNorm.Core;

namespace HydroNorm.Tests;

public class CoreValidationTests
{
    [Fact]
    public void StandardReference_ShouldThrow_WhenCodeIsEmpty()
    {
        Assert.Throws<ArgumentException>(() => new StandardReference(" ", "Some Title"));
    }

    [Fact]
    public void FormulaResult_ShouldThrow_WhenValueIsNotFinite()
    {
        var reference = new StandardReference("GB", "Hydraulic Standard");

        Assert.Throws<ArgumentOutOfRangeException>(() => new FormulaResult(double.NaN, "m", reference, "AnyFormula"));
    }
}
