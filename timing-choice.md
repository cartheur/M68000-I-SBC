# Choosing a 12 MHz or 16 MHz oscillator

The chosen `TMP68HC000N-16(U)` supports the intended **16 MHz CPU clock**.
However, do **not** fit a 16 MHz oscillator and expect serial operation with
the installed `TL16C550BN(U)`: its data sheet limits its baud-generator clock
input to 8 MHz.  The board routes the oscillator directly to that UART input.
Resolve the UART-clock issue below before 16 MHz bring-up.

## What changes at 16 MHz?

| Parameter | 12 MHz | 16 MHz |
| --- | ---: | ---: |
| Clock period | 83.33 ns | 62.50 ns |
| Minimum four-clock bus cycle | 333.33 ns | 250.00 ns |
| Relative clock rate | 100% | 133.33% |
| Recommended serial setting | 57,600 baud | 38,400 baud |

The clock runs 33% faster while each bus cycle is 25% shorter. The actual
speedup for Essential Aeon will depend on the workload. Serial transfers
will take longer at the proposed lower baud rate.

The [board netlist](project-5/68000sbc.xml) connects the oscillator output
directly to the CPU clock (U3 pin 15) and UART input (U8 pin 16). It also
ties the CPU's active-low DTACK input (U3 pin 10) to ground. The processor
therefore receives an immediate acknowledgement even when a device needs
more time. No peripheral can extend a cycle through DTACK as wired.

## Parts to check

The current build uses an [SDIP-64 to DIP-64 adapter](SDIP-64/two-layer/)
at U3. The CPU entry below describes the original BOM. Check the marking
on the available SDIP CPU and measure the clock at the CPU on the adapter.

| Position | Documented part | Decision for 16 MHz |
| --- | --- | --- |
| X1 or X2 | 5 V oscillator, DIP-14 or DIP-8 | Fit only one of the overlapping footprints. Use a socket to swap frequencies with power off. Check output levels, duty cycle and loading. |
| U3 | Toshiba `TMP68HC000N-16(U)` | Selected 5 V CPU, rated for the 16 MHz configuration. |
| U4, U6 | [AS6C4008-55PCN](datasheets/AS6C4008.pdf), 55 ns SRAM | Promising for reads. Verify write pulse width, setup and hold as well. |
| U5, U7 | [AT28C256-15](datasheets/AT28C256.pdf), 150 ns EEPROM | Check address, chip-enable and output-enable paths separately. Use faster compatible parts if the margin is insufficient. |
| U1, U2 | 74HC139 and [74HC14](datasheets/sn74hc14.pdf) | Include the propagation delay of each gate on the relevant signal path. |
| U8 | Toshiba `TL16C550BN(U)` | **Blocker at a direct 16 MHz clock.** The downloaded `TL16C550BN` data sheet, “programmable baud generator,” specifies XIN from dc to **8 MHz**. Replace it with the validated `SC16C550BIN40`, or use a separate 8 MHz UART clock. |
| J4 | CompactFlash in True IDE mode | Verify read and write strobes and recovery time for the particular card. |

## How to check the timing margin

### UART clock resolution required

Choose one before programming a 16 MHz ROM:

1. Replace U8 with the validated `SC16C550BIN40` (NXP/Philips), or with a
   separately verified equivalent. The downloaded
   [SC16C550BIN40 data sheet](datasheets/SC16C550BIN40.PDF) specifies a
   40-pin, 600-mil DIP and states pin compatibility with the TL16C550. Its
   DIP40 assignments match the SBC U8 socket: data pins 1–8; RX/TX 10/11;
   CS0–CS2 12–14; XTAL1/XTAL2 16/17; write 18/19; read 21/22; address strobe
   25; A2–A0 26–28; interrupt 30; reset 35; ground 20; and +5 V 40.
   It accepts an **external** clock up to 48 MHz at 5 V, so the board's
   direct 16 MHz oscillator at pin 16 is within specification. The data
   sheet's separate 24 MHz limit applies to a crystal oscillator, not this
   driven-clock arrangement. Fit the replacement with pin 1 correctly
   oriented.
2. Keep the TL16C550BN and provide it an 8 MHz clock while the CPU receives
   16 MHz. This requires isolating U8 pin 16 from the present oscillator net
   (trace cut or lifted pin) and adding a clean divide-by-two clock circuit.
   It is a rework, not a setting change.

The ROM currently derives the UART divisor from `F_CPU`. With the direct
16 MHz `SC16C550BIN40` replacement, this remains correct: 38,400 baud uses
divisor 26 and no firmware change is needed. A divided UART clock instead
requires a small firmware build change to use a separate `UART_CLK` value.
Until one of these options is completed, the 16 MHz serial monitor is not a
valid test configuration.

The 250 ns cycle includes address generation and data sampling. The EEPROM
has less than 250 ns to deliver data. For example, A23 drives chip enable
on both EEPROMs, while U1 generates the read enable for each byte lane.
Those signals become valid at different times.

Using one clock edge as the time origin, calculate the latest data arrival
from the three paths below. Use worst-case values at the intended supply,
temperature and load from the selected CPU and memory data sheets.

```text
data valid = max(address valid + tACC,
                 chip enable asserted + tCE,
                 output enable asserted + tOE)
read margin = CPU sample time - CPU setup time - data valid - board skew
```

Include decode delay in the enable times. Check both byte lanes and
verify hold time and bus turnaround separately. A positive read margin
is only one part of qualification. If a device needs extra cycles, stay at
12 MHz, select a faster device or redesign DTACK to insert wait states.

## Build the matching monitor

From the repository root, force a rebuild when switching clocks. Make
does not track changes to the frequency and baud variables as source edits.
These commands override the [defaults](code/Makefile) for one build.
Each build writes the same output names, so keep the two sets labelled.

```sh
# After fitting the validated SC16C550BIN40 (or equivalent)
make -B rom F_CPU=16000000 BAUD=38400

# Restore the 12 MHz configuration
make -B rom F_CPU=12000000 BAUD=57600
```

The 16 MHz command was tested in an isolated Debian build. It produced
`code/rom.bin` (65,536 bytes), `code/rom-u.bin` (32,768 even-address bytes)
and `code/rom-l.bin` (32,768 odd-address bytes).

The [monitor](code/rom.asm) rounds the divisor to the nearest integer.
Reproduce the following table with `python3 code/baudrate.py 16000000`.

| Requested baud | Divisor | Actual baud | Absolute error |
| ---: | ---: | ---: | ---: |
| 115,200 | 9 | 111,111.11 | 3.55% |
| 57,600 | 17 | 58,823.53 | 2.12% |
| **38,400** | **26** | **38,461.54** | **0.16%** |
| 19,200 | 52 | 19,230.77 | 0.16% |

With the direct-16-MHz `SC16C550BIN40` replacement and that ROM, set the
terminal to **38,400 8N1**. The
[serial loader](code/serload.py) hardcodes `BAUD = 57600`. Change it to
`38400` before using `make load` with that ROM and restore it for the
12 MHz setup. The Makefile override alone does not configure the loader. Do
not use this 16 MHz command with the TL16C550BN connected directly to XIN.

## Bench acceptance checklist

1. Record CPU, UART, oscillator and memory markings and the CompactFlash
   model. Resolve the U8 clock arrangement before installing a 16 MHz
   oscillator.
2. With power off, fit the qualified CPU, one 16 MHz oscillator, a qualified
   UART-clock solution, and the matching EEPROM pair. Measure clock high and
   low times at U3 and U8.
3. Check repeated cold starts and resets. Measure ROM reads at the CPU
   pins, then exercise SRAM reads and writes across both byte lanes.
4. Test sustained serial transfers, BREAK recovery and the serial loader.
   Compare repeated CompactFlash reads against a known image. Use disposable
   media for write tests when a write driver is available.
5. Record the measured margins and test results. Do not accept the 16 MHz
   configuration until all required devices, including the UART, pass.
