namespace Hydraulics.Open.Calculations;

using System;
using Hydraulics.Open.Core.Interfaces;
using Hydraulics.Open.Core.Models;
using Hydraulics.Open.Core.Validation;

/// <summary>
/// 倒虹吸水力计算器。
/// Provides an inverted siphon hydraulic calculator.
/// </summary>
public class InvertedSiphonCalc : IHydraulicCalculator<InvertedSiphon, HeadLossResult>
{
    /// <summary>
    /// 计算倒虹吸水头损失。
    /// Computes head loss for an inverted siphon.
    /// </summary>
    /// <param name="input">倒虹吸输入参数 / Inverted siphon input.</param>
    /// <returns>计算结果 / Head loss result.</returns>
    public HeadLossResult Compute(InvertedSiphon input)
    {
        throw new NotImplementedException();
    }

    /// <summary>
    /// 校验倒虹吸输入参数。
    /// Validates inverted siphon input.
    /// </summary>
    /// <param name="input">倒虹吸输入参数 / Inverted siphon input.</param>
    /// <returns>校验结果 / Validation result.</returns>
    public ValidationResult Validate(InvertedSiphon input)
    {
        throw new NotImplementedException();
    }
}
