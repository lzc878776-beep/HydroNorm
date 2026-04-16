# AI-Assisted Development Guidelines — HydroNorm

## 1. Project Overview

- **Project Name**: HydroNorm (Open-Source Hydraulic Calculation Library)
- **Tech Stack**: C# / .NET 8+
- **Domain**: Hydraulic Engineering Calculations
- **Standards**: Chinese (GB/SL), American (ASCE/AWWA), European (EN)

---

## 2. AI Usage Policy

### Recommended Scenarios

- ✅ **Code Generation** — Generate calculation method skeletons from hydraulic formulas
- ✅ **Unit Testing** — Auto-generate test cases from standard reference examples
- ✅ **Documentation** — Generate API docs, README, and changelogs
- ✅ **Code Review** — Assist in verifying formula correctness and boundary conditions

### Prohibited Scenarios

> The following scenarios must NOT rely solely on AI; manual verification by a qualified engineer is required.

- ❌ **Interpreting Standards** — Hydraulic standards (SL 482, GB 50288) must be confirmed by engineers
- ❌ **Loss Coefficient Selection** — Empirical parameters must be verified against published tables
- ❌ **Safety-Critical Calculations** — Structural safety, buoyancy resistance, etc. require manual review

---

## 3. Code Style Conventions

### 3.1 Naming

- **Classes**: PascalCase reflecting hydraulic engineering semantics (e.g., `InvertedSiphon`, `HeadLossResult`).
- **Methods**: Verb-prefixed PascalCase (e.g., `ComputeFrictionLoss`, `ComputeLocalLoss`).
- **Physical quantities**: Use full descriptive names with unit annotations in comments.

```csharp
double designFlow;         // Q, m³/s
double pipeDiameter;       // D, m
double manningCoefficient; // n
```

### 3.2 Comments

- All public APIs must include bilingual (Chinese + English) XML doc comments.
- Include the formula, reference standard, and parameter units in `<remarks>`.

```csharp
/// <summary>
/// 计算沿程摩阻水头损失（曼宁公式）。
/// Computes friction head loss using Manning's formula.
/// </summary>
/// <param name="flow">设计流量 / Design flow (m³/s)</param>
/// <param name="diameter">管径 / Pipe diameter (m)</param>
/// <param name="length">管段长度 / Pipe segment length (m)</param>
/// <param name="manningN">曼宁糙率系数 / Manning's roughness coefficient</param>
/// <returns>沿程水头损失 / Friction head loss (m)</returns>
/// <remarks>
/// Formula: h_f = (n² × Q² × L) / (R^(4/3) × A²)
/// Reference: SL 482-2011, GB 50288-2018
/// </remarks>
```

### 3.3 General Rules

- Use SI units for all inputs and outputs.
- Validate parameters early; use `ArgumentOutOfRangeException` for invalid physical quantities.
- Prefer `static` methods for pure formula computations.
- Use file-scoped namespaces and modern C# features where the TFM allows.

---

## 4. AI-Generated Code Review Checklist

- [ ] **Formula Verification** — Cross-check against the referenced standard or textbook
- [ ] **Unit Consistency** — Confirm all inputs and outputs use SI units
- [ ] **Boundary Conditions** — Zero flow, very small diameter, very large roughness
- [ ] **Numerical Stability** — No division by zero, overflow, or precision loss
- [ ] **Bilingual Comments** — All public APIs include Chinese and English XML comments
- [ ] **Test Coverage** — At least 2 standard reference examples verified

---

## 5. Prompt Engineering Tips

### Generating a Calculation Method

```text
You are a hydraulic engineer. Implement the following in C#:

- Type: [Inverted siphon friction head loss]
- Reference: [SL 482-2011, Section X]
- Input: [Q (m³/s), D (m), L (m), n]
- Output: [h_f (m)]
- Requirements: Bilingual XML comments, parameter validation, SI units
```

### Generating Unit Tests

```text
Generate xUnit tests for:

- Method: [ComputeFrictionLoss(Q, D, L, n)]
- Standard example: Q=2.5, D=1.2, L=80, n=0.014 → h_f ≈ 0.xxx m
- Edge cases: Zero flow, negative inputs
```

---
