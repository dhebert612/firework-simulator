# Fireworks Simulator (MonoGame)

- Tiny MonoGame DesktopGL app that draws shapes from a `ShapeLibrary` and shows a simple particle “fireworks” effect.
- Click to spawn moving, gravity-affected circles.
- Uses a virtual render target (`Screen`) for clean scaling.

## Prerequisites
- .NET SDK **8.0**

## Build & Run
- `dotnet restore`
- `dotnet build -c Release`
- `dotnet run --project FireworksSimulator -c Release`

## Controls
- **space bar click** -> spawn a firework

## Tests (optional)
- `dotnet test -c Release`
