namespace Hydraulics.Open.Core.Constants.Standards;

using System.Collections.Generic;
using Hydraulics.Open.Core.Interfaces;
using Hydraulics.Open.Core.Models;

/// <summary>
/// 中国规范配置文件，基于 SL 482 与 GB 50288 的占位系数。
/// Represents the China standard profile with placeholder coefficients based on SL 482 and GB 50288.
/// </summary>
public class ChinaStandard : IStandardProfile
{
    private static readonly Dictionary<InletType, double> InletCoefficients = new()
    {
        // TODO: Verify coefficient values against the latest approved standard tables.
        { InletType.Square, 0.5 },
        { InletType.Bellmouth, 0.2 },
        { InletType.Rounded, 0.25 },
        { InletType.Projecting, 0.9 },
    };

    private static readonly Dictionary<OutletType, double> OutletCoefficients = new()
    {
        // TODO: Verify coefficient values against the latest approved standard tables.
        { OutletType.Sudden, 1.0 },
        { OutletType.Diffuser, 0.5 },
        { OutletType.Submerged, 1.0 },
    };

    private static readonly Dictionary<double, double> BendCoefficients = new()
    {
        // TODO: Verify coefficient values against the latest approved standard tables.
        { 15d, 0.1 },
        { 30d, 0.2 },
        { 45d, 0.35 },
        { 60d, 0.5 },
        { 90d, 0.7 },
    };

    /// <summary>
    /// 默认中国规范实例。
    /// Gets the default China standard profile instance.
    /// </summary>
    public static ChinaStandard Default { get; } = new();

    /// <summary>
    /// 规范名称。
    /// Gets the standard name.
    /// </summary>
    public string StandardName => "China Hydraulic Standard";

    /// <summary>
    /// 规范编号。
    /// Gets the standard code.
    /// </summary>
    public string StandardCode => "SL 482 / GB 50288";

    /// <summary>
    /// 最小流速限值（m/s）。
    /// Gets the minimum allowed velocity in m/s.
    /// </summary>
    public double MinVelocity => 0.8;

    /// <summary>
    /// 最大流速限值（m/s）。
    /// Gets the maximum allowed velocity in m/s.
    /// </summary>
    public double MaxVelocity => 3.0;

    /// <summary>
    /// 获取进口局部损失系数表。
    /// Gets inlet local loss coefficients.
    /// </summary>
    /// <returns>进口系数字典 / Inlet coefficient dictionary.</returns>
    public Dictionary<InletType, double> GetInletCoefficients() => new(InletCoefficients);

    /// <summary>
    /// 获取出口局部损失系数表。
    /// Gets outlet local loss coefficients.
    /// </summary>
    /// <returns>出口系数字典 / Outlet coefficient dictionary.</returns>
    public Dictionary<OutletType, double> GetOutletCoefficients() => new(OutletCoefficients);

    /// <summary>
    /// 获取弯道局部损失系数表。
    /// Gets bend local loss coefficients.
    /// </summary>
    /// <returns>弯道系数字典 / Bend coefficient dictionary.</returns>
    public Dictionary<double, double> GetBendCoefficients() => new(BendCoefficients);

    /// <summary>
    /// 获取渐扩局部损失系数。
    /// Gets the gradual expansion coefficient.
    /// </summary>
    /// <returns>渐扩系数 / Gradual expansion coefficient.</returns>
    public double GetGradualExpansionCoefficient() => 0.5;

    /// <summary>
    /// 获取渐缩局部损失系数。
    /// Gets the gradual contraction coefficient.
    /// </summary>
    /// <returns>渐缩系数 / Gradual contraction coefficient.</returns>
    public double GetGradualContractionCoefficient() => 0.2;
    public double x = 1;
     
}
