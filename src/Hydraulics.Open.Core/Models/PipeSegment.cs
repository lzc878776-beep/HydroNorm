namespace Hydraulics.Open.Core.Models;

/// <summary>
/// 倒虹吸管段信息。
/// Represents a pipe segment in an inverted siphon.
/// </summary>
public class PipeSegment
{
    /// <summary>
    /// 初始化管段。
    /// Initializes a pipe segment.
    /// </summary>
    /// <param name="length">管段长度（m）/ Pipe segment length in meters.</param>
    /// <param name="angle">管段倾角（度）/ Pipe segment angle in degrees.</param>
    /// <param name="bendRadius">弯道半径（m）/ Bend radius in meters.</param>
    public PipeSegment(double length, double angle, double bendRadius = 0)
    {
        Length = length;
        Angle = angle;
        BendRadius = bendRadius;
    }

    /// <summary>
    /// 管段长度（m）。
    /// Gets or sets the pipe segment length in meters.
    /// </summary>
    public double Length { get; set; }

    /// <summary>
    /// 管段倾角（度）。
    /// Gets or sets the pipe segment angle in degrees.
    /// </summary>
    public double Angle { get; set; }

    /// <summary>
    /// 弯道半径（m），0 表示无弯道。
    /// Gets or sets the bend radius in meters, where 0 means no bend.
    /// </summary>
    public double BendRadius { get; set; }
}
