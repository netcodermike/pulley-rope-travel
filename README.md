# Pulley Rope Travel

Estimate ideal mechanical advantage, pull force, and rope travel for a simple pulley arrangement.

![Sample run from Pulley Rope Travel](docs/demo.webp)

## Interactive explorer

[Open the browser version](https://surfingcoder.com/apps/pulley-rope-travel/) or open `index.html` directly from a local checkout. The page runs offline without a server. Compare one to ten supporting rope segments and find which arrangements fit your rope budget.

Use **Download input** to save the current example as JSON for the CLI. Open **Inspect results** for the numerical breakdown. The browser controls cover a bounded example. The command-line interface below supports the full input format.

![Pull force versus rope travel](docs/explorer.webp)

## Run

Install .NET 8 SDK and runtime. Run these commands from the repository root.

```sh
dotnet build --nologo
dotnet bin/Debug/net8.0/App.dll sample.json
```

Replace `sample.json` with a JSON file following the same structure. The app prints a JSON report to standard output.

supportingSegments is the number of rope segments supporting the moving load. Efficiency is a fraction greater than zero and at most one. The model assumes quasi-static motion and consistent rope geometry.

Supply optional `ropeBudgetMeters` to see the maximum lift supported by a nonnegative rope budget and whether it covers the requested lift.

## Verify

Run `python check.py` with Python 3.11 or newer after the build step when applicable. The check verifies the bundled scenario and covers valid and invalid inputs and the optional report fields.

After building the CLI as described above, run `node --test explorer.test.cjs` with Node.js 22 or newer to check the interactive model, edge case and exported inputs against the original program.
