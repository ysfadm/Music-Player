# Music Player

A modern `WinForms` music player built with `C#` and `.NET 10`.

## Features

- Playlist management (`Add`, `Remove`, `Clear`)
- Save/Load playlist (`.json`, `.m3u`)
- Playback controls (`Play`, `Pause`, `Stop`, `Previous`, `Next`)
- Seek bar and live time display
- Volume control
- `Shuffle` and `Repeat` modes (`Off`, `One`, `All`)
- Drag & drop file/folder import
- Search/filter in playlist
- Keyboard shortcuts:
  - `Space`: Play/Pause
  - `Delete`: Remove selected item
  - `Ctrl+O`: Add files
  - `Ctrl+F`: Focus search
- Mini mode
- System tray support
- Theme support (`Light` / `Dark`)
- Player state persistence (`player-state.json`)

## Tech Stack

- `C#`
- `WinForms`
- `.NET 10` (`net10.0-windows`)

## Requirements

- Windows
- `.NET 10 SDK`
- Visual Studio 2022/2026 or compatible `dotnet` CLI

## Run

```bash
dotnet build
dotnet run
```

## Project Structure

- `Form1.cs`: Player logic
- `Form1.Designer.cs`: UI components and layout
- `Program.cs`: Application entry point

## License

This project is licensed under the `MIT License`. See `LICENSE` for details.
