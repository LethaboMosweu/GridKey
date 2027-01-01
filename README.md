# GridKey

Click anywhere on a Windows desktop using your number pad. Pick one of nine squares, zoom in if you need more precision, then press Enter to click its centre.

[Download GridKey v1.0.0 for Windows](https://github.com/LethaboMosweu/GridKey/releases/download/v1.0.0/GridKey-v1.0.0-windows.zip) · [Release notes and checksum](https://github.com/LethaboMosweu/GridKey/releases/tag/v1.0.0) · [Contribute](CONTRIBUTING.md)

![GridKey on a simulated desktop with square 7 selected in the upper left](docs/grid.png)

## Get started

1. On 64-bit Windows 10 or 11 with .NET Framework 4.8, extract the release ZIP and open **GridKey.exe**. The executable is unsigned. You can also build it from source below.
2. Turn on Num Lock. Click **Show grid** or press **Ctrl + Alt + G** while GridKey is running. The grid opens on the monitor containing the pointer.
3. Try **7**, **+**, **5**, **Enter**. This zooms into the upper-left square and clicks its centre. Practice on a blank desktop area first.

| Action | Keyboard | Mouse |
| --- | --- | --- |
| Select a square | 1–9 on the keypad or number row | Click the square |
| Zoom into the selection | Numpad + | Zoom |
| Left-click the selected centre | Enter | Click |
| Clear selection, then step back | − or Backspace | Back or right-click |
| Cancel without clicking | Esc | Cancel |

Each zoom divides the selection into nine new squares. Four zooms give up to 81× magnification. At maximum zoom, choose a square and press Enter. Restore the minimized launcher from the taskbar to use **Show grid** again or close the app.

## Limits and privacy

- If another app owns **Ctrl + Alt + G**, use **Show grid**. The shortcut is fixed in v1.
- The overlay shows a snapshot. If the underlying window moves, cancel and reopen the grid before clicking. Elevated or protected windows may block capture or input.
- GridKey holds the snapshot in memory during selection. The app does not save or transmit screenshots. It moves the system pointer and sends a real left-click when you confirm.

## Build and test

Clone this repository or extract its source ZIP. From PowerShell in the project directory, run

```powershell
.\build.cmd test
.\bin\GridKey.exe
```

The script uses the 64-bit .NET Framework C# compiler under the Windows directory. No NuGet packages are needed. Run `build.cmd` without arguments to skip tests. The tests render a synthetic desktop and check keypad mapping, mouse selection, backtracking, zoom limits and negative monitor coordinates. They do not send desktop clicks.

## Community

[Report a bug](https://github.com/LethaboMosweu/GridKey/issues/new/choose) or suggest an improvement. See [contribution guidelines](CONTRIBUTING.md) and [security reporting](SECURITY.md).

Released under the [MIT License](LICENSE).
