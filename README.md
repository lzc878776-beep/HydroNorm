# HydroNorm

Hydraulic engineering standard formula library for .NET 8.

## License

Apache-2.0

## Project Structure

- `src/HydroNorm.Core`: shared abstractions (`StandardReference`, `FormulaResult`, validation)
- `src/HydroNorm.Formulas`: hydraulic formula implementations
- `tests/HydroNorm.Tests`: xUnit test project
- `examples/HydroNorm.Examples`: console demo app

## Quick Start (EN)

```bash
dotnet build HydroNorm.slnx
dotnet test HydroNorm.slnx
dotnet run --project examples/HydroNorm.Examples/HydroNorm.Examples.csproj
```

---

# HydroNorm（中文）

面向 .NET 8 的水力工程规范公式库。

## 许可证

Apache-2.0

## 项目结构

- `src/HydroNorm.Core`：共享抽象（`StandardReference`、`FormulaResult`、参数校验）
- `src/HydroNorm.Formulas`：水力公式实现
- `tests/HydroNorm.Tests`：xUnit 测试项目
- `examples/HydroNorm.Examples`：控制台示例程序

## 快速开始（中文）

```bash
dotnet build HydroNorm.slnx
dotnet test HydroNorm.slnx
dotnet run --project examples/HydroNorm.Examples/HydroNorm.Examples.csproj
```
