# Choosing a 12 MHz or 16 MHz oscillator

**Use 12 MHz for initial bring-up.** Treat 16 MHz as an experimental
configuration until the CPU, memory and peripheral timings have been checked
on the assembled board. The 16 MHz monitor builds successfully. Hardware
operation at that frequency remains unverified.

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
| U3 | Toshiba TMP68HC000P-12 | Replace with a pin-compatible 5 V CPU rated for at least 16 MHz. The [specified CPU](https://www.jameco.com/z/TMP68HC000P-12-Toshiba-CMOS-CPU-Microprocessor-32-Bit-12-5-MHz-DIP-64_2288039.html) is rated for 12.5 MHz. |
| U4, U6 | [AS6C4008-55PCN](datasheets/AS6C4008.pdf), 55 ns SRAM | Promising for reads. Verify write pulse width, setup and hold as well. |
| U5, U7 | [AT28C256-15](datasheets/AT28C256.pdf), 150 ns EEPROM | Check address, chip-enable and output-enable paths separately. Use faster compatible parts if the margin is insufficient. |
| U1, U2 | 74HC139 and [74HC14](datasheets/sn74hc14.pdf) | Include the propagation delay of each gate on the relevant signal path. |
| U8 | TL16C550 in the [parts list](project-5/bom.txt) | Check the exact suffix. The [TI TL16C550C datasheet, section 5.7](https://www.ti.com/lit/ds/symlink/tl16c550c.pdf) specifies 16 MHz maximum at 5 V and at least 25 ns each for clock high and low. Check oscillator tolerance at that limit. |
| J4 | CompactFlash in True IDE mode | Verify read and write strobes and recovery time for the particular card. |

## How to check the timing margin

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
# Experimental 16 MHz configuration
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

Set the terminal to **38,400 8N1** for the experimental ROM. The
[serial loader](code/serload.py) hardcodes `BAUD = 57600`. Change it to
`38400` before using `make load` with that ROM and restore it for the
12 MHz setup. The Makefile override alone does not configure the loader.

## Bench acceptance checklist

1. Establish a working 12 MHz baseline with the matching ROM. Record CPU,
   UART, oscillator and memory markings and the CompactFlash model.
2. With power off, fit the qualified CPU, one 16 MHz oscillator and the
   matching EEPROM pair. Measure clock high and low times at U3 and U8.
3. Check repeated cold starts and resets. Measure ROM reads at the CPU
   pins, then exercise SRAM reads and writes across both byte lanes.
4. Test sustained serial transfers, BREAK recovery and the serial loader.
   Compare repeated CompactFlash reads against a known image. Use disposable
   media for write tests when a write driver is available.
5. Record the measured margins and test results. Keep 12 MHz as the default
   until all required devices pass at 16 MHz.
