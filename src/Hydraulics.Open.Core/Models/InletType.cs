namespace Hydraulics.Open.Core.Models;

/// <summary>
/// 倒虹吸进口形式。
/// Defines inlet types for an inverted siphon.
/// </summary>
public enum InletType
{
    /// <summary>
    /// 方口进口。
    /// Square inlet.
    /// </summary>
    Square,

    /// <summary>
    /// 喇叭口进口。
    /// Bellmouth inlet.
    /// </summary>
    Bellmouth,

    /// <summary>
    /// 圆角进口。
    /// Rounded inlet.
    /// </summary>
    Rounded,

    /// <summary>
    /// 突出进口。
    /// Projecting inlet.
    /// </summary>
    Projecting,
}
