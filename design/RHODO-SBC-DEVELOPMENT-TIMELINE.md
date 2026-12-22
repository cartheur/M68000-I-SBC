# Rhodo SBC development timeline

## Purpose

This is a dependency-led development timeline for the assembled M68000-I-SBC,
Rhodo Essential, the Vector-board expansion, and the later revised SBC. It is
not a calendar commitment: a phase closes only when its acceptance gate has
passed. The approximate effort assumes evenings and weekends; a failed gate
returns work to the relevant earlier phase.

## Overview

```text
Assembly -> baseline monitor -> 16 MHz qualification -> bare-metal Rhodo
   -> Vector I/O -> 1 MiB expansion RAM -> optional CF -> revised SBC
```

The revised SBC can also become the M68k host for the separate GA144 MAGIC
video project. The relationship is deliberately a shared platform, not a
requirement that either application wait for the other:

```text
Current SBC bring-up -> fully decoded Revision-2 68k host
                                    |
                         +----------+----------+
                         |                     |
                 Rhodo + larger RAM     GA144/TTL MAGIC video
```

Rhodo remains a normal 68k application and does not require the GA144. MAGIC
uses the Revision-2 host's defined peripheral bus to reach a separately
powered, reset-safe 1.8 V GA144 bridge; it must not connect the current SBC
bus or a GA144 directly to the 5 V bus.

| Phase | Approx. effort | Outcome | Must be true before advancing |
|---|---:|---|---|
| 0. Assemble and inspect | 1–2 sessions | Safe, inspectable SBC | No shorts; correct part orientation and power rails |
| 1. Baseline bring-up | 1–3 sessions | Monitor, ROM, 1 MiB RAM, serial | Repeatable reset and RAM test at 12 MHz |
| 2. 16 MHz qualification | 1–2 sessions | Stable intended CPU speed | CPU, EEPROM, RAM, and serial pass repeated tests |
| 3. Rhodo Essential core | 2–6 weeks | Small, useful bare-metal conversational program | Fixed-memory rules and serial interface are dependable |
| 4. Vector I/O proof | 1–3 sessions | Expansion decode and output proven | LED latch works without disturbing the SBC |
| 5. Expansion RAM | 2–6 weeks | 1 MiB application-owned RAM at `$800000` | Exhaustive read/write test and Rhodo uses it safely |
| 6. CF experiment | 1–3 sessions | Optional read-only persistent library | Reliable repeated reads with the selected card |
| 7. Revision-2 design | 3–8 weeks | Fully decoded, wait-state-capable successor | Schematic, timing review, and test plan complete |
| 8. Revision-2 bring-up | 2–6 weeks | Larger RAM and reliable CF/peripheral bus | `/DTACK`, `/BERR`, RAM, UART, and CF acceptance tests pass |

## Phase 0 — assemble and inspect

Fit sockets and passive parts, use the X2 oscillator socket, and leave the CF
adapter disconnected. Before ICs are fitted, verify the 5 V rail, ground
continuity, and absence of obvious power-to-ground shorts. Then fit the ROM,
SRAM, CPU, and **SC16C550BIN40** UART in their keyed sockets.

**Gate:** power is correct and stable; component orientation is recorded; no
device becomes abnormally warm.

## Phase 1 — baseline monitor at 12 MHz

Start with the 12 MHz oscillator and a ROM image built for that clock and its
matching serial rate. Establish a reproducible serial-monitor connection,
record its banner, exercise reset, load a small program, and run repeated RAM
tests. Confirm the two 512K x 8 SRAMs provide 1 MiB of on-board 16-bit RAM.

**Gate:** ten or more cold-power/reset cycles work; serial loading and RAM
tests are repeatable. Do not attach an expansion board yet.

## Phase 2 — qualify the 16 MHz configuration

Swap only the oscillator, load the ROM built for `F_CPU=16000000` and 38,400
baud, and set the host loader to the same baud rate. Repeat the Phase 1 tests,
then run a long RAM test and EEPROM/ROM readback checks. The SC16C550BIN40 is
required here: the original TL16C550BN is not rated for the board's direct
12 MHz or 16 MHz clock input.

**Gate:** repeatable monitor operation, serial loading, and memory tests at
16 MHz. If this fails, return to the 12 MHz baseline while diagnosing it.

## Phase 3 — bare-metal Rhodo Essential

Build Rhodo as a small 68k C program with assembly start-up and monitor/ROM
service wrappers. Initially use only the present 1 MiB RAM and serial I/O.
Keep fixed-size buffers, compiled rules, and a small state model; do not port
the C# Aeon program or rely on CP/M at this point.

Sequence the work as: serial echo and command shell, tokenisation, a minimal
rule dispatcher, a small compiled knowledge set, then transcript regression
tests. This phase produces a useful system even if CF and external RAM are
deferred.

**Gate:** a known set of scripted conversations produces the expected replies
over repeated cold boots without memory corruption.

## Phase 4 — Vector-board I/O proof

Use the wire-wrap Vector board and short, strain-relieved wiring from J5/J6.
First build only a write-only LED latch. This proves address selection, byte
strobes, wiring discipline, and a non-invasive peripheral without putting a
second driver on the CPU data bus. Add a readback register only after the
write-only test is proven.

**Gate:** the LED register responds only at its selected address and normal
monitor/Rhodo operation remains stable with the board connected.

## Phase 5 — 1 MiB expansion RAM

Add two fast 512K x 8 SRAMs to the Vector board for a 16-bit, 1 MiB RAM bank
at `$800000-$8FFFFF`. This is the only clean unused window on the present
SBC. Treat it as application-owned memory first: Rhodo explicitly allocates
its cache, working set, or transcript store there rather than changing the
monitor's built-in `RAMSIZE` immediately.

Use SRAM no slower than the present 55 ns parts, very short wiring, local
decoupling, and a dedicated test program (walking bits, address uniqueness,
random patterns, and long soak tests).

**Gate:** all tests pass at 16 MHz and Rhodo can safely use the memory. The
present design then has 2 MiB physical RAM: 1 MiB on-board plus 1 MiB external.

## Phase 6 — optional CompactFlash

Only after the serial/RAM baseline is stable, prepare the Dogfish 256 MB CF
card as a single FAT16 volume and test read-only operation. First prove card
detect, IDENTIFY if firmware supports it, repeated sector reads, resets, and
cold starts. Use CF as a library and persistence medium, not as executable
RAM. Do not attempt writes until read reliability is established and a
disposable card is available.

The current SBC cannot wait for CF `IORDY`; therefore failure here is a timing
limitation to record, not a failure of the rest of the project.

**Gate:** the selected card provides reproducible reads over a reset/power
cycle test. If it does not, defer CF to Revision 2.

## Phase 7 — design Revision 2

Begin this only when larger RAM, reliable CF, or slower peripherals are a real
need. Implement the decoded `/DTACK` controller in the future-board proposal:
fully decode each target, provide fixed waits for ROM/RAM/UART, honour CF
`IORDY`, and generate a bounded `/BERR` for an unmapped or failed cycle.

Allocate the 68000's 16 MiB address space deliberately. Preserve convenient
ROM/UART/CF regions where helpful, then map the remaining non-overlapping
space to RAM and expansion. Select the RAM capacity from available devices and
board routing rather than accepting the current board's 1 MiB open-window
limit.

**Gate:** reviewed schematic, address map, timing budget, parts list, and
scope-based acceptance plan exist before PCB layout is released.

## Phase 8 — Revision-2 bring-up

Bring up the revised board in the same order: power, reset/clock, ROM/serial,
base RAM, then the bus controller. Scope `/AS`, byte strobes, selects,
`/DTACK`, and `/BERR` before relying on CF or expansion. Validate CF in PIO
mode 0 first and increase performance only after IDENTIFY data and measured
timing support it.

**Gate:** all acceptance tests in the future-board proposal pass, including
bounded bus errors and CF timing extension. At that point Rhodo can use the
larger deliberately mapped RAM pool and CF can become dependable persistent
storage.

## Optional branch — GA144 MAGIC host

The GA144 MAGIC work can begin after the Phase 1 baseline monitor is proven:
its independent TTL video fixture and separate GA144 power/reset bring-up do
not depend on Rhodo, CF, or expansion RAM. The common hardware convergence
point is Revision 2, which supplies the fully decoded M68k host, explicit
`/DTACK` and `/BERR` behaviour, serial diagnostics, private CPU RAM, and a
documented expansion connector.

For the shared board, reserve a non-overlapping, explicitly decoded register
range for the GA144 bridge. The bridge exposes only bounded command,
completion, and status FIFO/register accesses; it is not general-purpose RAM
and is not a direct GA144 connection to the M68k bus. Keep CPU RAM,
GA144/render memory, and live video line SRAM as separate memory domains.

Before the Revision-2 schematic is drawn, reconcile one design choice between
the plans: the MAGIC host workplan currently calls for 74xx decode with no
PLD/CPLD, while the `/DTACK` proposal recommends a small 5 V PLD for registered
decode, wait-state generation, and bus-error timeouts. Select one controller
architecture and document its timing budget before layout. A 5 V PLD is the
preferred shared-platform choice because it makes the per-device waits and
bounded failure path reviewable and revisable.

**MAGIC integration gate:** the host/video interface pack defines every signal
owner, voltage domain, direction, reset state, clock-domain-crossing method,
address/register range, and timing limit before either board is connected.

## Working rules throughout

- Keep a bring-up log: oscillator, ROM build, baud rate, fitted IC markings,
  test program, result, and scope captures where relevant.
- Change one variable at a time: clock rate, firmware image, peripheral, or
  wiring—not several together.
- Keep the known-good 12 MHz configuration and ROM image available as the
  recovery baseline.
- Do not let an optional CF result delay bare-metal Rhodo or Vector-board
  learning work.
