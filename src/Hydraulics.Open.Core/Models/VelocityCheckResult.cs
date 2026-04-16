namespace Hydraulics.Open.Core.Models;

/// <summary>
/// 流速校核结果。
/// Represents the velocity check result.
/// </summary>
public class VelocityCheckResult
{
    /// <summary>
    /// 是否满足流速限值。
    /// Gets or sets a value indicating whether the velocity is within limits.
    /// </summary>
    public bool IsValid { get; set; }

    /// <summary>
    /// 最小允许流速（m/s）。
    /// Gets or sets the minimum allowed velocity in m/s.
    /// </summary>
    public double MinVelocity { get; set; }

    /// <summary>
    /// 最大允许流速（m/s）。
    /// Gets or sets the maximum allowed velocity in m/s.
    /// </summary>
    public double MaxVelocity { get; set; }

    /// <summary>
    /// 校核说明。
    /// Gets or sets the velocity check message.
    /// </summary>
    public string Message { get; set; } = string.Empty;
}
