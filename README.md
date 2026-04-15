
```markdown
# HydroNorm

> Open-source .NET library for hydraulic engineering standard formula calculations

[![License](https://img.shields.io/badge/License-Apache_2.0-blue.svg)](LICENSE)
[![.NET](https://img.shields.io/badge/.NET-8.0-purple.svg)](https://dotnet.microsoft.com/)

---

## 📖 About

HydroNorm is an open-source .NET class library that encapsulates hydraulic engineering standard formulas into **reusable, verifiable, and traceable** APIs.

Every formula is linked to its standard reference (standard name, version, clause number) and includes parameter validation and example-based unit tests to ensure results are consistent with official engineering standards.

### Key Features

- **Pure computation** — no dependency on any CAD or GUI framework
- **Standard-traceable** — every formula maps to a specific standard clause
- **Input validation** — units, value ranges, and applicability conditions
- **Modular design** — reference only what you need
- **Verified by examples** — unit tests based on standard calculation examples

---

## 🚀 Getting Started

### Installation

```

dotnet add package HydroNorm.Formulas

```

### Quick Example

```

using HydroNorm.Formulas.OpenChannel;

// Uniform flow in open channel — Manning's equation

var input = new ManningInput

{

Roughness = 0.025,          // Manning's n

HydraulicRadius = 1.2,      // Hydraulic radius R (m)

Slope = 0.001,              // Channel bed slope i

CrossSectionArea = 3.6      // Flow cross-section area A (m²)

};

var result = Manning.Calculate(input);

Console.WriteLine($"Discharge Q = {result.Value} m³/s");

Console.WriteLine($"Standard: {result.Standard}");  // SL 252-2017, Clause X.X.X

```

---

## 📦 Packages

| Package | Description | Status |
|---------|-------------|--------|
| `HydroNorm.Core` | Shared abstractions: `StandardReference`, `FormulaResult`, validation | 🚧 In progress |
| `HydroNorm.Formulas` | Formula implementations (organized by topic namespace) | 🚧 In progress |
| `HydroNorm.Tests` | Unit tests aligned with standard calculation examples | 🚧 In progress |
| `HydroNorm.Examples` | Console demo applications | 🚧 In progress |

---

## 🗺️ Roadmap

| Version | Goal | Status |
|---------|------|--------|
| 0.1 | Project scaffold + 3–10 core formulas + example-based tests | 🚧 In progress |
| 0.2 | Expand formula coverage + CI pipeline + NuGet preview package | ⏳ Planned |
| 0.5 | Documentation site + additional standard adaptations | ⏳ Planned |
| 1.0 | Stable API + full documentation + performance benchmarks | ⏳ Planned |

---

## 🏗️ Project Structure

```

HydroNorm/

├── src/
│   ├── HydroNorm.Core/           # Core abstractions and utilities
│   └── HydroNorm.Formulas/       # Standard formula implementations
├── tests/
│   └── HydroNorm.Tests/          # Unit tests (verified against standards)
├── examples/
│   └── HydroNorm.Examples/       # Console demo apps
├── docs/                          # Documentation and references
├── .github/workflows/             # CI
├── LICENSE                        # Apache-2.0
├── [README.md](http://README.md)
└── HydroNorm.sln

```

---

## 🌐 Standards Support

HydroNorm currently focuses on **Chinese national hydraulic engineering standards** (SL, GB series). The architecture is designed to be **standard-agnostic** — formulas are parameterized by a `StandardReference`, making it straightforward to add support for international standards such as USBR, USACE, or Eurocode in the future.

| Standard System | Region | Status |
|----------------|--------|--------|
| SL / GB (China) | 🇨🇳 China | 🚧 In progress |
| USBR / USACE | 🇺🇸 USA | ⏳ Planned |
| Eurocode | 🇪🇺 EU | ⏳ Planned |

Contributions for additional standard systems are welcome!

---

## 🤝 Contributing

Contributions are welcome! Please follow these steps:

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/your-formula`)
3. Commit your changes (`git commit -m 'Add: formula from Standard XX, Clause X.X'`)
4. Push the branch (`git push origin feature/your-formula`)
5. Open a Pull Request

### Requirements for Formula Submissions

- **Standard reference required** — must specify standard name, version, and clause number
- **At least one test case** — based on an official calculation example from the standard
- **Parameter validation** — include unit checks, value range limits, and applicability conditions

---

## 📜 License

This project is licensed under the [Apache License 2.0](LICENSE).

Copyright 2026 HydroNorm Contributors

---

## 📬 Contact

- Issues: [GitHub Issues](https://github.com/lzc878776-beep/HydroNorm/issues)
- Discussions: [GitHub Discussions](https://github.com/lzc878776-beep/HydroNorm
```

