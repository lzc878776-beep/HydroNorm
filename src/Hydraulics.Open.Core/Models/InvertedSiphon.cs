namespace Hydraulics.Open.Core.Models;

using System;
using Hydraulics.Open.Core.Constants.Standards;
using Hydraulics.Open.Core.Interfaces;

/// <summary>
/// 倒虹吸输入模型。
/// Represents inverted siphon calculation input.
/// </summary>
public class InvertedSiphon
{
    /// <summary>
    /// 设计流量 Q（m³/s）。
    /// Gets or sets the design flow in m³/s.
    /// </summary>
    public double DesignFlow { get; set; }

    /// <summary>
    /// 管径 D（m）。
    /// Gets or sets the pipe diameter in meters.
    /// </summary>
    public double PipeDiameter { get; set; }

    /// <summary>
    /// 曼宁糙率系数 n。
    /// Gets or sets Manning's roughness coefficient.
    /// </summary>
    public double ManningN { get; set; }

    /// <summary>
    /// 管段集合。
    /// Gets or sets the pipe segments.
    /// </summary>
    public PipeSegment[] Segments { get; set; } = Array.Empty<PipeSegment>();

    /// <summary>
    /// 进口形式。
    /// Gets or sets the inlet type.
    /// </summary>
    public InletType InletType { get; set; }

    /// <summary>
    /// 出口形式。
    /// Gets or sets the outlet type.
    /// </summary>
    public OutletType OutletType { get; set; }

    /// <summary>
    /// 规范体系，默认使用中国规范。
    /// Gets or sets the standard profile, defaulting to the China standard.
    /// </summary>
    public IStandardProfile Standard { get; set; } = ChinaStandard.Default;
}
