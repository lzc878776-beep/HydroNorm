namespace Hydraulics.Open.Core.Models;

/// <summary>
/// 水头损失计算结果。
/// Represents the head loss calculation result.
/// </summary>
public class HeadLossResult
{
    /// <summary>
    /// 总水头损失（m）。
    /// Gets or sets the total head loss in meters.
    /// </summary>
    public double TotalHeadLoss { get; set; }

    /// <summary>
    /// 沿程损失（m）。
    /// Gets or sets the friction loss in meters.
    /// </summary>
    public double FrictionLoss { get; set; }

    /// <summary>
    /// 局部损失（m）。
    /// Gets or sets the local loss in meters.
    /// </summary>
    public double LocalLoss { get; set; }

    /// <summary>
    /// 管内流速（m/s）。
    /// Gets or sets the internal velocity in m/s.
    /// </summary>
    public double Velocity { get; set; }

    /// <summary>
    /// 流速校核结果。
    /// Gets or sets the velocity check result.
    /// </summary>
    public VelocityCheckResult VelocityCheck { get; set; } = new();
}
