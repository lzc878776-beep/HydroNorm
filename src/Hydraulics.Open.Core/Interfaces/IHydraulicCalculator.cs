namespace Hydraulics.Open.Core.Interfaces;

using Hydraulics.Open.Core.Validation;

/// <summary>
/// 水力计算器接口。
/// Defines a hydraulic calculator contract.
/// </summary>
/// <typeparam name="TInput">输入模型类型 / Input model type.</typeparam>
/// <typeparam name="TResult">结果模型类型 / Result model type.</typeparam>
public interface IHydraulicCalculator<TInput, TResult>
{
    /// <summary>
    /// 执行水力计算。
    /// Computes the hydraulic result.
    /// </summary>
    /// <param name="input">输入模型 / Input model.</param>
    /// <returns>计算结果 / Computation result.</returns>
    TResult Compute(TInput input);

    /// <summary>
    /// 校验输入参数。
    /// Validates the input model.
    /// </summary>
    /// <param name="input">输入模型 / Input model.</param>
    /// <returns>校验结果 / Validation result.</returns>
    ValidationResult Validate(TInput input);
}
