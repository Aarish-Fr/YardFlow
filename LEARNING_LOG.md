# YardFlow Learning Log

## Session 2 (2026-12-28)

- Verified .NET 10 SDK (`10.0.405`) and runtimes via `dotnet --info`.
- **.NET SDK vs. Runtime:** SDK is needed to develop, build, and test; production/Docker runtime containers only need the Runtime to execute compiled code.
- **VS Code debugging:** Practised setting breakpoints, inspecting local variables, and stepping over lines (`F10`)—confirmed a breakpoint pauses _before_ the highlighted line runs.

## Session 3 (2026-12-29)

- **Value vs Reference types:** Value types are mutable (int, flooat) while reference types are immutable.
- **Nullable Type:** Allows the variable to be null. use "?" to declare nullable type.
- **int.TryParse:** Uses to type cast string into integer type.
