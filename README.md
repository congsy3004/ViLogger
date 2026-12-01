<img src="docs/icon.png" alt="ARVSerialTool icon" width="96" align="right"/>

# ARVSerialTool

[![Build](https://github.com/congsy3004/ViLogger/actions/workflows/build.yml/badge.svg)](https://github.com/congsy3004/ViLogger/actions/workflows/build.yml)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)

**ARVSerialTool** *(formerly ViLogger)* is a fast, portable serial port (UART / COM) monitor, file transmitter, and data logger for Windows.
Watch up to 4 ports side by side, send commands or files, and record received data to files — no installation required.

---

## Features

- **Multi-port** — monitor up to **4 COM ports** at once (1×1, 1×2, 1×3 or 2×2 layout).
- **Full UART settings** — any baud rate (pick a common one or type your own), data bits, parity, stop bits and handshake (flow control).
- **Custom port names** — label each port ("GPS", "Debug UART", …) next to the detected device name.
- **Live display** in **ASCII**, **Hex** or **Binary**, switchable at any time.
- **Lossless file logging** per port in ASCII, Hex or raw Binary. Supports configurable **Max Size (MB)** limits with automatic **Rotate** (`_part2`, `_part3`, ...) or **Stop** actions.
- **Line timestamps** are optional per port. Enable **Timestamps** to prefix received lines in the monitor and in ASCII and Hex logs with local time (`HH:mm:ss.fff`).
- **Non-blocking event notification popups** — bottom-right toast cards report log file size limits (rotated or stopped), log start/write errors (such as disk full), and File Transmit completion or errors without interrupting monitoring.
- **Transmit bar** with ASCII / HEX mode, Up/Down command history, visible `<CR>` / `<LF>` tokens and selectable line endings.
- **File transmit (`Send File`)** — stream files in **Raw** binary, **Text** (with line-ending conversion and per-line pacing), or parsed **Hex** bytes, with live progress and cancellation while RX monitoring and logging continue.
- **Hardware removed indicator** — a red badge appears when a USB-serial device is unplugged; the COM list refreshes automatically.
- **High performance** — dedicated receive thread per port, background log writer, terminal refreshed every 50 ms regardless of traffic.
- **Single portable `.exe`** — the .NET runtime is bundled, nothing to install.

## Getting the executable

This repository stores **source code only** — build the portable single-file executable locally on any Windows 10/11 (64-bit) PC with [Git for Windows](https://git-scm.com/download/win) and the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0):

1. Clone once: `git clone https://github.com/congsy3004/ViLogger.git ARVSerialTool`
2. Double-click **`update_and_build.bat`** in the repo folder.
   - Pulls the latest commits from `main`, skips building if already up to date, or publishes a fresh portable **`dist\ARVSerialTool.exe`** and shows its path.

> [!TIP]
> By default, logs are saved to a `Logs` folder next to `ARVSerialTool.exe` (or `Documents\ARVSerialTool\Logs` if the
> app folder is read-only, such as `C:\Program Files` or a shared network drive). You can change the log
> directory at any time in the toolbar.

## Quick start

1. Click **+ Add Port** (up to 4 panels).
2. In the port panel, choose the **COM port**, pick or type the **baud rate**, set the other UART settings, optionally enter a name, then click **Apply Configuration**.
3. Click **Disconnected** to connect (the button turns green: **Connected**).
4. Received data appears in the monitor. Use **View** to switch between ASCII / Hex / Binary.
5. Pick a **Log format**, optionally enable **Timestamps**, and click **Log** to start recording. Click it again to stop.
6. Click the folder icon next to **Log** to open the most recent log file (available when logging is stopped).

Click **? Help** in the app for a full description of every button.

### Sending data

| Key / control | Action |
|---|---|
| **Enter** | Send the text in the TX box |
| **Ctrl+Enter** | Insert `<CR>`; press again right after it to insert `<LF>` (HEX mode: `0D`, then `0A`) |
| **Up / Down** | Recall recently sent strings into the TX box (fills the box without sending) |
| **ASCII / HEX** | ASCII mode sends 7-bit ASCII only (other characters are sent as `?`). In HEX mode, type bytes such as `48 65 6C 6C 6F` |
| **Line ending** | Appends None / CR / LF / CRLF — **ASCII mode only**; in HEX mode add `0D 0A` yourself |

Sent data is echoed in the monitor as `TX>> ...` (it is not written to the log file).

### Sending a file

Click **File** on the TX bar to open the File Transmit Panel for that port:

1. Click **Browse...** and pick any file (`.bin`, `.txt`, `.log`, `.hex`, `.csv`, etc.).
2. Choose **Mode**:
   - **Raw** — streams the file's exact bytes unmodified in chunks (`1–4096 B`, default `256 B`).
   - **Text** — streams line-by-line preserving all bytes verbatim (including `0x80–0xFF`), with **EOL** conversion (`AsIs`, `CRLF`, `LF`, `CR`) and optional per-line delay.
   - **Hex** — parses text hex files (`48 65 6C`, `0x48, 0x65`, or Hex `.log` captures with `#` / `//` comments), validates the entire file before sending any byte, and transmits the decoded bytes in chunks.
3. Optionally set **Delay (ms)** (`0–60000`) to pause between chunks (Raw/Hex) or between lines (Text).
4. Click **➤ Send File**. Live progress is shown next to the file name and can be aborted anytime with **■ Stop** (or automatically if the port disconnects).

Start, completion, cancellation, and error notices are shown in the terminal monitor while RX reception and logging continue uninterrupted.

### Log files

- **Directory:** shared by all ports, set in the main toolbar (📁 opens it in Explorer).
- **File name template:** default `{port}_{datetime}`, using your PC's local time. Available tokens:

  | Token | Example |
  |---|---|
  | `{port}` | `COM3` |
  | `{date}` | `2026-10-05` |
  | `{time}` | `14-30-00` |
  | `{datetime}` | `2026-10-05_14-30-00` |
  | `{timestamp}` | `20261005143000` |

- **Formats:**
  - **ASCII** (`.log`) — the received bytes, with optional timestamps at CR, LF or CRLF line boundaries.
  - **Hex** (`.log`) — every byte as two hex digits, 16 bytes per full line. Send File in Hex mode reads captures with or without timestamps.
  - **Binary** (`.bin`) — the exact received bytes.
- **Timestamps** is off by default and can be changed while logging is stopped. For example, a received `Ready` line appears as `14:23:08.417 Ready` in the ASCII monitor and log. Timestamp prefixes count toward the file-size limit.
- **Max Size (MB) & On Limit:** set `Max Size` in the toolbar (`0` = unlimited, or `1–102400` MB) and choose **On Limit**:
  - **Rotate** *(default)* — closes the full file and continues seamlessly in a new numbered part file (`_part2`, `_part3`, ...), showing a non-blocking popup notification.
  - **Stop** — flushes and closes the file at the limit, stops logging for that port, and shows a popup notification.
- A log file is locked while it is being written; stop logging before opening it.

## Known limitations

- Maximum 4 ports at the same time.
- Line timestamps use the serial read time. Lines that start in the same read share a timestamp.
- The terminal is a live preview that keeps only the latest 500 lines (up to 25,000 characters); the **log file is the record**.
- Wrong baud/parity settings are not detected (parity/framing errors are not reported).
- After a device is unplugged, reconnect manually (press **Connect**, then **Log** again).
- Transmitted (TX) data is not written to log files.
- ASCII view shows non-printable / non-ASCII bytes as `.` (no UTF-8 decoding).
- No protocol decoders yet.

See [docs/LIMITS.md](docs/LIMITS.md) for buffer sizes, timing and other limits in detail, and
[RELEASE_NOTES.md](RELEASE_NOTES.md) for the full change history.

## Building from source

Requires the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) on Windows.

```powershell
git clone https://github.com/congsy3004/ViLogger.git
cd ViLogger

# Build, test, and run
dotnet build EverLogger.sln -c Release
dotnet test EverLogger.sln -c Release
dotnet run --project src/EverLogger.App -c Release

# Create the portable single-file exe -> publish\ARVSerialTool.exe
dotnet publish src\EverLogger.App\EverLogger.App.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -o publish
```

### Project layout

| Path | Description |
|---|---|
| `src/EverLogger.App` | WPF user interface (MVVM) |
| `src/EverLogger.Core` | Serial port handling, file transmitter, data queues and log writers |
| `tests/EverLogger.Tests` | Cross-platform Core + Windows WPF xUnit test suite |
| `src/EverLogger.App/Resources/app.ico` | Application icon |
| `tools/make_icon.ps1` | Script that regenerates the icon (`pwsh tools/make_icon.ps1 -OutIco src/EverLogger.App/Resources/app.ico -PreviewPng docs/icon.png`) |
| `update_and_build.bat` | Double-click on Windows to pull latest `main` commits and publish `dist\ARVSerialTool.exe` |
| `docs/` | README images, [LIMITS.md](docs/LIMITS.md), and [REMOTE_AGENT_WORKFLOW.md](docs/REMOTE_AGENT_WORKFLOW.md) |

### Updating & Remote Agent workflow

To develop from anywhere using Antigravity Remote Agents and rebuild `dist\ARVSerialTool.exe` locally in one click via `update_and_build.bat`, see [docs/REMOTE_AGENT_WORKFLOW.md](docs/REMOTE_AGENT_WORKFLOW.md).

## Contributing

Bug reports and pull requests are welcome. Please open an [issue](https://github.com/congsy3004/ViLogger/issues)
and include your Windows version, the USB-serial adapter you use and steps to reproduce.

## License

ARVSerialTool is released under the [MIT License](LICENSE).
It uses [RJCP.SerialPortStream](https://github.com/jcurl/SerialPortLib2) (MS-PL) and the .NET runtime (MIT) —
see [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md).
