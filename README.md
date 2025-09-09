# Kore

Core scripts and assets for Unity startup projects. Kore provides essential utilities, extensions, and foundational systems to accelerate your Unity development.

## Features

- **Vector3 Extensions**: Clamp, Snap, IsApproximately, WithMagnitude, and more
- **Core Utilities**: Common helper methods and systems
- **Startup Foundation**: Essential components for new Unity projects
- **Editor Tools**: Helpful editor scripts and inspectors

## Installation

### Via Git URL

1. Open Unity Package Manager (Window > Package Manager)
2. Click the + button in the top left
3. Select "Add package from git URL"
4. Enter: `https://github.com/neumont-gamedev/kore.git`

### Via Package Manager (with version)

Add this to your `manifest.json` in the `Packages` folder:
```json
{
  "dependencies": {
    "com.yourname.kore": "https://github.com/neumont-gamedev/kore.git#v1.0.0"
  }
}