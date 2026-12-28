# TAP UART connection — first-generation SoundLink Mini

Only connect if you can identify the exact model, verify the contacts and match the electrical levels. Do not force the connector, solder to a live circuit or short the exposed pads.

The four service pads on the bottom of the first-generation Mini are documented in Bose service manual 359037-SM (product description, TAP adapter and setup sections). With the bottom facing you and the front grille facing away, the pad sequence described in the manual is:

| Position in service-manual order | Speaker contact | Connect to adapter |
|---|---|---|
| 1 | TAP RX | TX (matching logic voltage) |
| 2 | TAP TX | RX (matching logic voltage) |
| 3 | GND | GND |
| 4 | +12 V | Leave unconnected |

Always check this order against the orientation of your actual speaker. It is easy to reverse the view. Identify ground and the 12 V power contact by measurement before connecting signal wires. If in doubt use a verified TAP adapter or ask a technician. Do not infer pin order from the USB connector or from an upside-down image.

Use a TTL-compatible UART adapter with its signal voltage verified against the speaker; 3.3 V logic was used in the lab. Never connect adapter VCC. Do not use PC RS-232 voltage levels. Use the speaker's own supported battery or power supply. Close any other app using the COM port. The ordinary charging cradle supplies power through two pads and does not provide TAP data. The adjacent micro-USB port is for firmware update functionality and is outside the scope of MiniService.

Serial parameters: 2400 baud, 8 data bits, no parity, one stop bit. MiniService uses carriage-return termination.

## Подключение на русском

Поддерживается первый SoundLink Mini с кнопкой Mute. В сервисном руководстве Bose 359037-SM порядок четырёх контактов на нижней панели указан при взгляде на дно, передняя решётка направлена от вас:

| Порядок по документации | Площадка колонки | USB–UART |
|---|---|---|
| 1 | TAP RX | TX |
| 2 | TAP TX | RX |
| 3 | GND | GND |
| 4 | +12 В | Оставить свободным |

Проверьте ориентацию и уровни измерениями на конкретной колонке. При перевороте порядок легко перепутать. До подключения найдите GND и контакт питания. Используйте согласованные логические уровни (в испытании 3,3 В). Не подключайте VCC адаптера и не используйте прямой RS-232. Колонка питается от своей батареи или штатного блока питания. Не допускайте замыкания контактных площадок. Micro-USB в MiniService не используется. Штатная подставка имеет лишь два контакта зарядки.

Параметры TAP: 2400 бод, 8 бит, без чётности, 1 стоп-бит; конец команды CR.

## Reference

- Bose SoundLink Mini service manual 359037-SM, sections TAP adapter connections and TAP command setup: [manual reference](https://www.scribd.com/document/1097475967/Bose-Soundlink-mini-service-manual-359037-sm).
- [Bose first-generation owner's guide](https://assets.bose.com/content/dam/Bose_DAM/Web/consumer_electronics/support/pdfs/soundlink_mini/owg_en_soundlink_mini.pdf).
