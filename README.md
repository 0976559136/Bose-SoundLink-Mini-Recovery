# MiniService — Bose SoundLink Mini I Recovery Tool

![Windows](https://img.shields.io/badge/Windows-10%20%2F%2011-0078d4)
![Status](https://img.shields.io/badge/status-1.3%20beta-orange)
![Free](https://img.shields.io/badge/price-free-198754)

A free, independent Windows diagnostic utility for the **first-generation Bose SoundLink Mini** (with Mute button). Read battery telemetry and investigate a stored battery fault over the bottom TAP service UART.

[Download MiniService 1.3 Beta for Windows](downloads/MiniService_1.3_Beta_Windows.zip) · [Русская инструкция](README_RU.md) · [Support the project](SUPPORT.md)

> **Beta / experimental recovery.** One speaker was restored in the lab using the TAP service command manually. Diagnostics were tested with the original tool on that speaker. The automated recovery path has been tested in simulation only. A second locked speaker and a genuine replacement battery have not yet been tested.

![MiniService English demonstration with model battery data](docs/demo-en.png)

*Demo mode with simulated data, captured in the Mono test environment.*

## Why this project exists

Does your SoundLink Mini I show all LEDs after a new battery is installed, or flash its red battery indicator on the charger? Some of these symptoms may be caused by a persistent fault in the speaker controller. Other causes include a failed battery, power supply or main board. Symptoms alone cannot identify the fault.

In December 2026, the maintainer investigated a first-generation speaker whose original battery was missing. Analysis of its PIC and CSR firmware revealed a stored CSR record (PSKEY_USR28) with value 0x4801 and a BatteryError state of 7. After battery checks, the stored error was cleared through the service UART. Audio, Bluetooth, controls and charging indication returned with the replacement pack. No firmware image was flashed or battery protection disabled. The initial cause of the stored fault was not established. See [research notes](docs/RESEARCH.md).

## Features

- UART at 2400 baud, 8 data bits, no parity, one stop bit.
- Firmware version, battery SOC, pack and cell-group voltage, temperature, signed current, raw status, capacity and cycle count (when supported).
- Diagnostic state codes, manual scan, automatic scans and UART log export.
- Experimental one-time recovery for the narrowly matched 4801 fault profile, with report export, confirmation and a fresh diagnostic check.
- Offline demonstration of a blocked speaker without any hardware connected.
- English / Russian. Windows installer and portable executable. No account or payment required.

## Supported hardware

| Item | Status |
|---|---|
| SoundLink Mini I, CSR 03.01.06 / PIC 03.01.05 | Lab profile |
| Other firmware versions | Unsupported; recovery is disabled |
| SoundLink Mini II, Mini II Special Edition, other models | Unsupported |
| Genuine replacement battery | Automated recovery not validated |
| Third-party battery | One successful manual restoration; no blanket compatibility guarantee |

## Download and try the demo

1. Download and extract the [Windows ZIP](downloads/MiniService_1.3_Beta_Windows.zip).
2. Run `MiniService.exe` directly or `MiniService_Setup_1.3.exe` to install for the current user. Requires Windows 10/11 and .NET Framework 4.7.2 or newer. The executables are unsigned.
3. Without connecting a speaker, select **Demo 4801** and then **Simulate recovery**. This does not send commands to hardware.
4. To switch between EN and RU, disconnect first. Save any report before switching.

The [SHA-256 checksum](downloads/SHA256SUMS.txt) is provided for checking the download. The source is available in [src](src/).

## Connect and diagnose

![TAP UART Pinout](Bose_Mini_I_TAP_Pinout.png)

Use the [connection guide](docs/CONNECTION.md), which identifies the four service pads and the separate +12 V contact. Verify signal levels and pin orientation before wiring. Use a compatible TTL UART adapter; do not connect its power wire or a direct RS-232 interface. Micro-USB is a different port and is not supported by this tool.

Choose your COM port, connect, run Diagnostics, and save a report. If the firmware is unsupported, the code is unknown, or the responses fail the test profile, stop and investigate. A blank error response alone does not establish that the stored fault is absent.

### Battery safety and recovery

**Do not clear a stored battery fault until its cause has been corrected and the battery independently verified as sound.** Never use this tool to work around a defective, swollen, overheated, overdischarged or incompatible pack. The program's telemetry checks are intentionally narrow and do not certify battery safety. Do not deliberately fault a working unit just to test the tool.

For a repaired battery system, disconnect charging power, disable auto scan, run diagnostics and save the report. The recovery control is enabled only for the defined profile. Read the confirmation carefully. After the one-time command, check the new report and the result of a normal power restart. If the fault recurs or the connection is lost, do not repeatedly clear the record. See [research notes](docs/RESEARCH.md). If unsure, use read-only diagnostics and seek qualified help.

## Help improve MiniService

We are seeking independent reports from owners and technicians with an already-faulted Mini I. Please open an [issue](https://github.com/0976559136/Bose-SoundLink-Mini-Recovery/issues/new) with the model, firmware, battery type, observed LED pattern, and a diagnostic log. Remove serial numbers and personal information. A successful or unsuccessful result is equally valuable.

The utility is free. [Support the project](SUPPORT.md) if you would like to help. Contributions are voluntary and have no effect on access to features.

## Build from source

On Windows with .NET Framework and NSIS 3, open Command Prompt in `src` and run:

```bat
"%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe" /target:winexe /r:System.Windows.Forms.dll /r:System.Drawing.dll /codepage:65001 /win32icon:mini.ico /out:MiniService.exe Mini.cs
makensis setup.nsi
```

The public beta was compiled and its parser and two-language demo were tested under Mono. An end-to-end recovery using the GUI on a physically locked speaker remains unverified.

MiniService is an independent community repair project, unaffiliated with Bose. Product names are used for identification. No proprietary firmware dumps are included. See [LICENSE](LICENSE).
