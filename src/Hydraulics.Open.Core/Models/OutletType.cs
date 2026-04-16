namespace Hydraulics.Open.Core.Models;

/// <summary>
/// 倒虹吸出口形式。
/// Defines outlet types for an inverted siphon.
/// </summary>
public enum OutletType
{
    /// <summary>
    /// 突扩出口。
    /// Sudden expansion outlet.
    /// </summary>
    Sudden,

    /// <summary>
    /// 渐扩出口。
    /// Diffuser outlet.
    /// </summary>
    Diffuser,

    /// <summary>
    /// 淹没出口。
    /// Submerged outlet.
    /// </summary>
    Submerged,
}
