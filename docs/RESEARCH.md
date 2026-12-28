# Confirmed observations and limitations

## Lab case — December 2026

First-generation SoundLink Mini, CSR 03.01.06, PIC 03.01.05. The original battery board was unavailable. A third-party replacement pack communicated over SMBus but the speaker initially failed to start normally. The project investigated both microcontrollers and the inter-controller communication.

Analysis of the CSR application and saved configuration identified a persistent PSKEY_USR28 record of 0x4801. The associated BatteryError state 7 prevented normal power-up. A manual TAP repair operation after battery checks removed the stored code from the service response. The speaker subsequently played through Bluetooth, responded to the buttons and showed charging activity. Independent proof of deletion requires reading persistent memory; a blank TAP reply is insufficient in isolation.

No firmware was flashed and no BMS protection logic was modified. The cause of the historical fault was not determined. There is no claim that every all-LED or flashing-red symptom is caused by 4801.

## Expected diagnostic profile

The public beta uses the observed firmware pair and an intentionally narrow lockout signature. It checks the exact stored code and BatteryError state, standby controller states, a narrow set of telemetry values, including negative current, status 0x00C0 and private register 0x36 of zero. It refuses unsupported firmware, incomplete telemetry and other error codes. These checks are based on one laboratory profile. They are not a general compatibility or safety test; original batteries may return different data. Do not widen the profile merely to enable the recovery button.

Only a single confirmed request is attempted per application process. If communication fails, treat the result as unknown. The actual cause of the fault must be resolved first.

## Verification status

- Real device: manual recovery and diagnostic readings confirmed on one unit. The repaired speaker was reassembled and used for playback.
- GUI: original Russian diagnostic utility exercised on that same unit.
- Version 1.3 Beta: both languages, simulated readings and simulated recovery exercised under Mono. Input parser and recovery gate tests include missing readings, unsupported firmware, charging current and temperature outside test bounds.
- Not yet verified: 1.3 on actual Windows hardware; automated recovery on a locked speaker; genuine battery recovery; other versions; persistence and long-term charging across battery replacement.

No raw proprietary firmware, private serial numbers, account details or original device dumps are distributed here.

## Further testing

Report the observed behavior before and after repair, firmware versions, genuine/third-party battery, diagnostic report and normal power restart outcome. Report failure as well as success. Do not deliberately create a battery error on a working unit.
