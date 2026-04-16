namespace Hydraulics.Open.Core.Interfaces;

using System.Collections.Generic;
using Hydraulics.Open.Core.Models;

/// <summary>
/// 规范体系接口，不同国家或地区的规范通过实现此接口提供系数表与限值。
/// Defines a standard profile contract for country or region specific coefficients and limits.
/// </summary>
public interface IStandardProfile
{
    /// <summary>
    /// 规范名称。
    /// Gets the standard name.
    /// </summary>
    string StandardName { get; }

    /// <summary>
    /// 规范编号。
    /// Gets the standard code.
    /// </summary>
    string StandardCode { get; }

    /// <summary>
    /// 获取进口局部损失系数表。
    /// Gets inlet local loss coefficients.
    /// </summary>
    /// <returns>进口系数字典 / Inlet coefficient dictionary.</returns>
    Dictionary<InletType, double> GetInletCoefficients();

    /// <summary>
    /// 获取出口局部损失系数表。
    /// Gets outlet local loss coefficients.
    /// </summary>
    /// <returns>出口系数字典 / Outlet coefficient dictionary.</returns>
    Dictionary<OutletType, double> GetOutletCoefficients();

    /// <summary>
    /// 获取弯道局部损失系数表。
    /// Gets bend local loss coefficients.
    /// </summary>
    /// <returns>弯道系数字典，键为角度（度）/ Bend coefficient dictionary keyed by bend angle in degrees.</returns>
    Dictionary<double, double> GetBendCoefficients();

    /// <summary>
    /// 获取渐扩局部损失系数。
    /// Gets the gradual expansion coefficient.
    /// </summary>
    /// <returns>渐扩系数 / Gradual expansion coefficient.</returns>
    double GetGradualExpansionCoefficient();

    /// <summary>
    /// 获取渐缩局部损失系数。
    /// Gets the gradual contraction coefficient.
    /// </summary>
    /// <returns>渐缩系数 / Gradual contraction coefficient.</returns>
    double GetGradualContractionCoefficient();

    /// <summary>
    /// 最小流速限值。
    /// Gets the minimum allowed velocity in m/s.
    /// </summary>
    double MinVelocity { get; }

    /// <summary>
    /// 最大流速限值。
    /// Gets the maximum allowed velocity in m/s.
    /// </summary>
    double MaxVelocity { get; }
}
