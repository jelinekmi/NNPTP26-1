# Newton fractal generator

A .NET Framework 4.8 console application for rendering Newton fractals of
`z^3 + 1`. This patch reorganizes the original implementation into small,
named components while preserving its calculations and observable behavior.

## Build and test

Use Developer PowerShell for Visual Studio with the .NET Framework 4.8
targeting pack and VSTest installed:

```powershell
msbuild NNPTPZ1.sln /t:Restore /p:RestorePackagesConfig=true
msbuild NNPTPZ1.sln /t:Rebuild /p:Configuration=Release
vstest.console NNPTPZ1Tests/bin/Release/NNPTPZ1Tests.dll
```

The existing MSTest 2.1.1 dependencies are restored to `packages/`.
The tests characterize the original arithmetic, polynomial operations,
iteration, colors, parsing, formatting and exception behavior.

## Run

```powershell
./NNPTPZ1/bin/Release/NNPTPZ1.exe 800 800 -2 2 -2 2 ./out.png
```

Arguments remain `width height xmin xmax ymin ymax output`. Number parsing
and formatting use the current system culture, as in the original program.
For example, fractional bounds use a decimal comma under `cs-CZ` and a dot
under `en-US`.

## Structure

- `Program`: default polynomial, console output and image lifetime/saving.
- `CommandLineOptions`: the original positional argument parsing.
- `ComplexPlaneBounds` and `FractalSettings`: grouped bounds, dimensions and coordinates.
- `NewtonFractalRenderer`: image traversal, root grouping and pixel colors.
- `Mathematics/ComplexNumber`: the original complex arithmetic.
- `Mathematics/Polynomial`: coefficient storage, evaluation and differentiation.
- `Mathematics/NewtonSolver`: the original iteration and axis offsets.

| Original name | Refactored name |
| --- | --- |
| `Cplx`, `Poly` | `ComplexNumber`, `Polynomial` |
| `Re`, `Imaginari` | `Real`, `Imaginary` |
| `Coe` | `Coefficients` |
| `Eval`, `Derive` | `Evaluate`, `Differentiate` |
| `GetAbS`, `GetAngleInDegrees` | `GetMagnitude`, `GetAngleInRadians` |

The angle method retains its original `atan(imaginary / real)` calculation;
its name now reflects the returned unit. Arithmetic retains `double` real
and `float` imaginary components, including intermediate rounding. Polynomial
terms are evaluated in the original order. The shared zero value and mutable
coefficient list retain their original semantics.

The original iteration stopping rule, root indices, colors and exception
propagation are preserved. This includes the original limitation for rectangular
images and the absence of a hard limit on total Newton steps. Those behaviors
are characterized by tests rather than corrected by this refactoring.
