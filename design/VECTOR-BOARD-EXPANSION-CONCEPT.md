# Vector-board expansion concept

## Objective

Use a wire-wrap Vector board as a low-risk, 5 V expansion prototype for the
M68k-I-SBC.  Begin with a write-only LED register, then add safe readback and
only afterwards connect an audio helper board.

This is a prototype bus, not a general-purpose GPIO header.  The signals are
live 68000 address, data, and control lines.  A fault or a second device
driving the data bus can stop the SBC or damage a device.  Build and validate
one function at a time.

## SBC connection points

J5 and J6 are 25-pad, 2.54 mm-pitch **surface-mount** rows. J5 is on the
front copper and J6 is on the back copper; they are not through-holes or a
standard edge connector.

For the Vector-board prototype:

1. Use short 30 AWG insulated wire-wrap/Kynar wires from the required pads.
2. Add strain relief to the insulated wire ends with hot glue after continuity
   testing. Do not let the wire bundle carry load through the PCB pads.
3. Connect ground first, then power, then control/address lines, and data
   lines last.
4. Keep the bus wires short and tidy. Do not run an unbuffered ribbon cable
   across the board or connect a large breadboard to all 50 signals.
5. Power off before adding/removing wires, ICs, the Vector board, or the CF
   card.

### Expansion-pad pinout

| J5 pin | Signal | J6 pin | Signal |
| --- | --- | --- | --- |
| 1 | CPUCLK | 1 | ~RESET |
| 2 | D0 | 2 | D1 |
| 3 | D2 | 3 | D3 |
| 4 | D4 | 4 | D5 |
| 5 | D6 | 5 | D7 |
| 6 | A22 | 6 | A20 |
| 7 | D8 | 7 | D9 |
| 8 | A23 | 8 | A19 |
| 9 | A16 | 9 | A17 |
| 10 | A18 | 10 | A21 |
| 11 | A6 | 11 | A7 |
| 12 | A8 | 12 | A10 |
| 13 | D15 | 13 | +5 V |
| 14 | D14 | 14 | A5 |
| 15 | D13 | 15 | D12 |
| 16 | ~RDL | 16 | A4 |
| 17 | A11 | 17 | ~WRL |
| 18 | A13 | 18 | A14 |
| 19 | A9 | 19 | A15 |
| 20 | D10 | 20 | A12 |
| 21 | A2 | 21 | A1 |
| 22 | ~WRU | 22 | ~RDU |
| 23 | D11 | 23 | A3 |
| 24 | RESET | 24 | EXTIRQ |
| 25 | GND | 25 | GND |

`~WRL` and `~RDL` are the controls for the lower byte path, D0–D7.
`~WRU` and `~RDU` apply to the upper byte path, D8–D15. A first peripheral
should use only the lower byte path.

## Electrical rules

- The SBC bus is 5 V. Do not connect a 3.3 V module directly to it.
- An expansion device may drive D0–D7 or D8–D15 **only** during its selected
  read cycle. At all other times it must be high impedance.
- Start with writes only. A write-only latch never drives the SBC data bus and
  is therefore the safest first test.
- The header does not expose every conventional 68000 bus control. In
  particular, it does not provide dedicated `/AS` or `/DTACK` lines. Keep
  timing simple and use the exposed address lines plus byte read/write strobes
  for the prototype.
- The documented open area is `$800000–$8FFFFF`, but the board has minimal
  address decoding. Before adding a read-capable peripheral, verify with a
  scope or logic analyser that the proposed address does not select ROM, RAM,
  UART, or CF at the same time.
- Fit a 100 nF ceramic decoupling capacitor at every TTL IC and a 10–47 µF
  bulk capacitor near the Vector-board power entry.

## Logic-family rule

The SBC's 68000 is CMOS-level logic. A 74LS output has a guaranteed high level
that is too low to rely on as a direct input to the 68000.

- **74LS is suitable** for local decode, local gating, and a write-only LED
  latch: the 68000 drives the LS inputs, and the LS outputs remain local.
- **74HCT is required or preferred** wherever the expansion board drives a
  data/status signal back toward the SBC. HCT accepts TTL/LS-level inputs and
  produces a full 5 V CMOS output.
- Do not use a 74LS245 or an LS latch directly as a read-data driver to the
  68000 data bus.

Plain 74HC inputs are not a safe substitute when their inputs are driven by
74LS outputs; use **74HCT** at that boundary.

## First circuit: write-only LED register

This is the bring-up circuit. It proves that an address decode, lower-byte
write strobe, D0–D7, and local TTL logic work before any component tries to
return data to the CPU.

### Minimum parts from existing 74LS stock

| Qty. | Part | Job |
| --- | --- | --- |
| 1 | 74LS138 | Decode a chosen portion of the expansion address range. |
| 1 | 74LS373 **or** 74LS374 | Capture D0–D7 on an addressed lower-byte write. |
| 1 | 74LS02, or an equivalent combination of 74LS00/74LS04 | Combine the active-low decode and `~WRL` into the latch-enable signal. |
| 8 | LEDs and series resistors | Display the latched byte. |
| 3 | 100 nF ceramic capacitors | One at each TTL IC. |
| 1 | 10–47 µF electrolytic capacitor | Local bulk decoupling. |

Wire D0–D7 to the latch inputs. Decode the selected expansion address with
the LS138, combine its active-low select with `~WRL`, and use the resulting
active-high signal to enable/capture the latch. Route only the latch outputs
to the LEDs. Do not attach any expansion output to D0–D7 in this phase.

Use a deliberately distinctive test sequence such as `00`, `55`, `AA`, and
`FF`. The firmware must write only the chosen address and confirm that the
LED register changes without disturbing the monitor or UART.

## Small HCT inventory for later stages

Only one HCT part is needed to reach the first readback test.

| Qty. to obtain | Part | Use | Notes |
| --- | --- | --- | --- |
| 1 | 74HCT245 | Eight-bit read-data bus transceiver | Essential first HCT purchase. Enable it only for an addressed lower-byte read; otherwise it must be high-Z. |
| 1 | 74HCT573 **or** 74HCT574 | Future command/output latch | Optional for the LED register; useful for a cleaner peripheral interface. |
| 1 | 74HCT125 | Small tri-state buffer | Optional spare for controlled one-bit signals or isolation. |
| 1 | 74HCT244 | Alternative to HCT245 for a fixed-direction eight-bit read buffer | Buy this **instead of**, not in addition to, HCT245 unless a second port is wanted. |

The minimum purchase is therefore **one 74HCT245**. The practical small kit is
one each of 74HCT245, 74HCT573/574, and 74HCT125.

## External RAM option

An expansion RAM board is feasible, but it is a later experiment—not a
substitute for proving the LED register and a readback register first.

### What it can provide

The documented open window is `$800000–$8FFFFF`, so an expansion board can
provide up to **1 MiB** of separately mapped RAM without changing the SBC
PCB. A practical 16-bit implementation uses two 512K × 8 asynchronous SRAMs:

- lower SRAM: D0–D7, `~RDL`, and `~WRL`;
- upper SRAM: D8–D15, `~RDU`, and `~WRU`;
- both SRAMs: A1–A19, a board-generated active-low chip select, +5 V, and
  ground.

This RAM initially belongs at `$800000`, not in the monitor's existing
`$E00000` RAM area. Use it as an application-owned buffer, sample store, or
personality cache. That lets bare-metal Rhodo use explicit pointers to the
new window without claiming it is ordinary monitor-managed system RAM.

### Important limits

- The SBC holds the 68000's `DTACK` low permanently and does not expose it on
  J5/J6. The expansion board **cannot insert wait states**. Its SRAM, decode,
  wiring, and loading must meet the zero-wait-state timing at the selected
  16 MHz CPU clock (a 250 ns minimum four-clock bus cycle).
- Use short wiring and SRAM at least as fast as the on-board 55 ns parts;
  verify read/write timing with a logic analyser or scope before relying on it.
- Decode the expansion window explicitly and guarantee that the on-board ROM,
  RAM, UART, and CF are not selected on the same access.
- Use 74HCT decode/gating logic for SRAM control signals unless the selected
  SRAM data sheet explicitly accepts LS-level inputs. Do not assume an LS
  logic-high level is a valid CMOS high.
- SRAM data outputs are connected directly to the CPU data bus. Their output
  enable must be active only for selected read cycles; their outputs must be
  high-Z at all other times.
- The monitor's `RAMSIZE` and power-up RAM test describe only the present
  1 MiB. Calling the external window "system RAM" requires firmware changes,
  new memory tests, and a reviewed allocation/stack layout.

### Extra parts for an external-RAM experiment

| Qty. | Part | Job |
| --- | --- | --- |
| 2 | 512K × 8, 5 V asynchronous SRAM, 55 ns or faster | One byte lane each; match the on-board RAM organisation. |
| 1 | 74HCT138 | Full-CMOS-level decode of the expansion address range. |
| 1 | 74HCT00 or 74HCT32 | Gate decode with the byte read/write strobes as required by the selected SRAM wiring. |
| 3 | 100 nF ceramic capacitors | One at each SRAM and logic IC. |
| 1 | 10–47 µF electrolytic capacitor | Local bulk decoupling. |

This circuit does not require a 74HCT245 between the SRAM and CPU; the SRAMs
already provide tri-state data outputs. The HCT245 remains the right part for
a register/status peripheral, not for the SRAM data path.

## Second circuit: safe readback

After the LED register works, add a fixed status byte or loopback register:

1. Feed the status source into a 74HCT245 or 74HCT244.
2. Connect its outputs to D0–D7.
3. Decode a separate read address in the expansion window.
4. Enable the HCT buffer only when both the address select and `~RDL` are
   active. It must be disabled during every write and every unselected read.
5. Test reads with a known fixed byte first, then test an LED-latch loopback.

If the monitor crashes or serial output corrupts during a read test, power
down and inspect the output-enable/decode logic before trying again. That is
the expected symptom of data-bus contention.

## Audio-helper direction

Once a byte-wide command/status port is proven, an audio board should sit
behind that port rather than directly on the full CPU bus:

```text
68000 bus -> LS/HCT decode and registers -> audio helper MCU/codec
                                           -> DAC/amplifier/speaker
                                           <- mic preamp/ADC
```

The 68000 writes commands such as play, stop, volume, or sample-block-ready;
it reads status such as busy, buffer-ready, or input level. The helper owns
sample clocks, microphone capture, buffering, and codec timing. Use explicit
level shifting between the 5 V register interface and any 3.3 V helper board.

Do not connect a microphone or audio codec to the expansion bus as the first
hardware experiment.

## Bring-up order

1. Finish SBC monitor/RAM/serial bring-up with no expansion board connected.
2. Connect only Vector-board ground and verify continuity.
3. Add +5 V and verify the Vector board supply, with no TTL ICs fitted.
4. Fit the LS LED-register circuit; test writes only.
5. Add and test the HCT read buffer with a fixed status byte.
6. Add an interrupt only after polling readback is stable.
7. Attach the audio helper last.

Record the chosen address, decode equations, IC pinout, wiring changes, and
serial captures for every stage. Promote a working wire-wrap circuit to a
small PCB only after it has survived repeated cold boots and long test runs.
