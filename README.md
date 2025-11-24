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

### Fireworks
- **space bar click** -> Launch a default firework
- **C click** -> Spawn a circle-pattern firework
- **R click** -> Spawn a rectangle-pattern firework
- **H click** -> Spawn a parallelogram-pattern firework
- **L click** -> Launch a full multi-firework “big show” sequence

### Cannon Mode
- **Shift + C** -> Toggle Cannon Mode ON/OFF
- **Mouse Movement** -> Aim the cannon (rotates towards cursor)
- All firework spawn keys (Space, C, R, H) now launch from the cannon in the aimed direction, except for L (big show)

## Tests (optional)
- `dotnet test -c Release`
