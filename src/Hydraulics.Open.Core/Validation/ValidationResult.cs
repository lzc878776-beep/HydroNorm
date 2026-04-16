namespace Hydraulics.Open.Core.Validation;

using System;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// 输入校验结果。
/// Represents input validation results.
/// </summary>
public sealed class ValidationResult
{
    /// <summary>
    /// 成功校验结果。
    /// Gets a successful validation result.
    /// </summary>
    public static ValidationResult Success { get; } = new(Array.Empty<string>());

    /// <summary>
    /// 初始化校验结果。
    /// Initializes a validation result.
    /// </summary>
    /// <param name="errors">错误集合 / Validation errors.</param>
    public ValidationResult(IEnumerable<string> errors)
    {
        if (errors is null)
        {
            throw new ArgumentNullException(nameof(errors));
        }

        Errors = errors.ToArray();
    }

    /// <summary>
    /// 是否通过校验。
    /// Gets a value indicating whether the validation passed.
    /// </summary>
    public bool IsValid => Errors.Count == 0;

    /// <summary>
    /// 错误列表。
    /// Gets validation errors.
    /// </summary>
    public IReadOnlyList<string> Errors { get; }
}
