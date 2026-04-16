# Hydraulics.Open

`Hydraulics.Open` is an open-source hydraulic calculation library for hydraulic and water conservancy engineering, built with C# and .NET.

## Overview

The repository is structured around reusable domain models, standard profiles, and calculation services for hydraulic engineering scenarios such as inverted siphons, head loss checks, and standard-based validation.

## Solution Structure

- `src/Hydraulics.Open.Core` — core contracts, models, standards, and validation primitives targeting `netstandard2.0`
- `src/Hydraulics.Open.Calculations` — calculation implementations targeting `net8.0`
- `tests/Hydraulics.Open.Core.Tests` — xUnit test project targeting `net8.0`

## Quick Start

1. Restore packages:
   - `dotnet restore Hydraulics.Open.sln`
2. Build the solution:
   - `dotnet build Hydraulics.Open.sln`
3. Run tests:
   - `dotnet test Hydraulics.Open.sln`

## Example

```csharp
using Hydraulics.Open.Calculations;
using Hydraulics.Open.Core.Models;

var input = new InvertedSiphon
{
    DesignFlow = 2.5,
    PipeDiameter = 1.2,
    ManningN = 0.014,
    Segments =
    [
        new PipeSegment(80, 0),
    ],
    InletType = InletType.Bellmouth,
    OutletType = OutletType.Diffuser,
};

var calculator = new InvertedSiphonCalc();
var validation = calculator.Validate(input);
```

## Standards Roadmap

- China Standards (`SL 482`, `GB 50288`)
- American Standards (`USBR`)
- European Standards (`EN`)
- Japanese Standards

## Notes

- Public APIs use bilingual XML documentation comments.
- All engineering values should be verified manually against the applicable standard before production use.
- Placeholder coefficients marked with `TODO` require engineer review.

## License

This project is licensed under the Apache-2.0 License. See `LICENSE` for details.
