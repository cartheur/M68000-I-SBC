# LED PWM expansion board — design proposal

## Purpose and status

This is a proposed 5 V, single-channel LED dimmer for the existing M68000-I-SBC expansion pads. A program writes an 8-bit brightness value; local hardware then generates PWM continuously, without a timer interrupt or a companion microcontroller. The program can change that value slowly to create a breathing effect.

This is a design for a first wire-wrap prototype, **not a verified schematic or fabrication-ready PCB**. The address, reset, electrical loading and write timing must be checked on the actual SBC before building a PCB or relying on it. It has no readback and does not drive the CPU data bus.

## Interface and register

| Item | Proposed behavior |
| --- | --- |
| Connection | Short wires to the existing J5/J6 pads; see [expansion concept](VECTOR-BOARD-EXPANSION-CONCEPT.md) |
| Supply | SBC +5 V and ground; shared ground is required |
| Register | Byte write to **$8F0001** on D0–D7 |
| Reset | SBC `~RESET` clears brightness to zero asynchronously |
| Read | Unsupported; never enable a device onto the CPU data bus |
| PWM | Approximately 3.9 kHz with a 1.000 MHz oscillator and an 8-bit counter |
| Brightness | 0 = off; 1–255 = 1/256 through 255/256 duty cycle |

The register occupies one byte in the documented open `$800000–$8FFFFF` window. It conflicts with any expansion RAM or other device that decodes the same address: reserve this byte or change the address assignment before combining boards. Confirm that the SBC's onboard devices are not selected at this address with a logic analyser before connecting the data inputs.

## Block design

```text
SBC A23–A1 ──> exact address comparators ──┐
SBC ~WRL ──────────────────────────────────┴─> write clock
SBC D0–D7 ───────────────────────────────────> 8-bit brightness register
SBC ~RESET ──────────────────────────────────> register clear
                                                   │ brightness
1 MHz oscillator ──> 8-bit free-running counter ──> magnitude comparator
                                                   │ count < brightness
                                                   v
                                       MOSFET ──> current-limited LED
```

The comparator holds its output high whenever the counter is less than the stored brightness. Thus zero is completely off. The highest value is on for 255 of 256 counts, not mathematically 100%; that difference will generally not be visible. The PWM output is asynchronous to writes, so a change can produce one shortened or extended pulse. This is acceptable for an indicator; add a double buffer if glitch-free updates become necessary.

## Proposed implementation

Use 74HCT devices at 5 V for TTL-compatible inputs and full CMOS-level local outputs. Check the actual manufacturer's data sheets for pin numbers, input loading, propagation delays, supply limits and reset timing before wiring.

1. **Address:** Use three 74HCT688 eight-bit equality comparators. Compare A23–A16 against `$8F`, A15–A8 against `$00`, and A7–A1 against zero. Tie the unused eighth input pair of the last comparator to the same fixed level. Each equality output is active low. This fully decodes the word address containing `$8F0001`; `~WRL` selects the lower byte. Tie every unused comparator input to a defined logic level.
2. **Write clock:** OR the three active-low equality outputs and `~WRL` with three gates of a 74HCT32. The result is low only during a selected lower-byte write and rises at the end of the write. Feed it to the rising-edge clock of a 74HCT273. Tie the unused OR gate's inputs to a defined level. The register samples D0–D7 on that rising edge; connect `~RESET` to its active-low clear. Verify the SBC reset polarity and release timing on the real hardware.
3. **Counter:** Use two cascaded 74HCT161 four-bit synchronous binary counters. Clock both from a 5 V 1.000 MHz oscillator. Hold their active-low load and clear inputs high; set the low counter's count enables high. Enable the high counter using the low counter's terminal-count output, with its other count enable high. Connect the counter outputs as a binary count, low nibble followed by high nibble. The counter need not reset to a defined phase for this application.
4. **Comparison:** Cascade two 74HCT85 four-bit magnitude comparators, comparing counter = A with brightness register = B. On the low-nibble comparator set cascade inputs `A=B` high and `A<B`, `A>B` low. Connect its three comparison outputs to the corresponding cascade inputs of the high-nibble comparator. Use the high-nibble `A<B` output as PWM.
5. **LED driver:** Drive the gate of a 2N7000 through 100 Ω. Add 10 kΩ from gate to ground. Connect source to ground, drain to the LED cathode, and LED anode through 330 Ω to +5 V. For a red LED with approximately 2 V forward drop this gives roughly 9 mA while on; choose the resistor using the actual LED and supply specifications. Check the MOSFET's pinout and ratings for the selected package.

```text
+5 V ── 330 Ω ── LED anode → cathode ── drain  2N7000
                                                source ── GND
PWM comparator output ── 100 Ω ── gate
                                  │
                                 10 kΩ
                                  │
                                 GND
```

For other LED colours or currents, choose `R ≥ (V_supply,max − V_LED,min − V_MOSFET,min) / I_LED,max`, and check resistor power and the MOSFET rating. This circuit is for a small indicator LED; a high-power LED needs an appropriately designed current driver.

## Prototype parts

| Qty | Part | Function |
| --- | --- | --- |
| 3 | 74HCT688 | Address equality |
| 1 | 74HCT32 | Write-clock gating |
| 1 | 74HCT273 | Brightness register with reset |
| 2 | 74HCT161 | Eight-bit counter |
| 2 | 74HCT85 | Eight-bit comparison |
| 1 | 5 V, 1.000 MHz oscillator module | PWM clock; select a logic output compatible with HCT |
| 1 each | 2N7000, LED, 100 Ω, 10 kΩ, 330 Ω | LED output |
| 10 | 100 nF ceramic capacitors | One at each logic IC and the oscillator, close to supply pins |
| 1 | 10–47 µF bulk capacitor | At board power entry |

The nine logic ICs plus oscillator form a substantial prototype. Verify the SBC supply has adequate spare current for the chosen parts and LED, including oscillator and switching current. Route power and ground with low impedance, keep clock and bus wiring short, and provide strain relief at the SBC surface-mount pads. The expansion concept contains the J5/J6 pin mapping and connection precautions.

## Example software

The 68000 is big-endian: an odd-address byte write uses the lower byte lane. Use byte writes only; a word write at `$8F0000` would also assert the upper lane and may affect another device.

```c
#include <stdint.h>

#define LED_BRIGHTNESS (*(volatile uint8_t *)0x8F0001UL)

/* Call every 10 ms from an existing timebase. */
void led_breathe_tick(void)
{
    static int brightness = 0;
    static int direction = 1;

    LED_BRIGHTNESS = (uint8_t)brightness;
    if (brightness == 255) direction = -1;
    else if (brightness == 0) direction = 1;
    brightness += direction;
}
```

At a 10 ms tick, the rise takes about 2.55 seconds and a complete rise and fall about 5.1 seconds. A linear duty cycle does not look perceptually linear; a lookup table can provide a smoother-looking fade. The actual program must supply its own reliable 10 ms timebase.

## Bring-up and acceptance

1. With the SBC disconnected and power off, check every supply, ground and IC pin; then power the prototype separately at 5 V with current limiting. Verify counter frequency and comparator behavior with controlled brightness inputs.
2. Confirm reset clears the register and turns the LED off. Exercise values 0, 1, 128 and 255; at 1 MHz expect a 256 µs PWM period and duty cycles of 0, 1/256, 1/2 and 255/256 respectively.
3. With the prototype disconnected, scope the SBC's address lines and `~WRL` at `$8F0001` and confirm no onboard device select is active. Check address and data setup/hold around the proposed gated clock edge against the selected IC data sheets. This SBC has fixed zero-wait-state cycles and the expansion cannot request more time. Combinational address transitions can produce spurious edges; verify no extra register clocks occur during real adjacent bus cycles. Redesign the strobe qualification if these checks fail.
4. Power off, attach ground and +5 V, reset and the required address/control lines, then D0–D7, following the expansion concept. Check for shorts and power up. Write 0, 1, 128 and 255 and verify PWM, reset, and normal monitor/UART operation. Check that writes to nearby addresses and upper-byte-only writes do not alter the register.
5. Run the fade example and monitor supply stability. Only after timing, loading, isolation and reset behavior pass at the intended CPU clock should this proposal be converted into a reviewed schematic and PCB.
