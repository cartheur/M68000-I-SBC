# Future SBC proposal: decoded `/DTACK` and peripheral wait states

## Decision

For the next revision of the M68k-I-SBC, replace the direct connection from
the 68000's active-low `/DTACK` input to ground with a decoded, registered
bus-response controller. The new board must let each selected device complete
a transfer only when its timing requirement is met.

This is a future-board change. It is not a recommended trace cut or bodge for
the frozen KiCad 5 board.

## What this means for the current board

The current board remains the right board for the present bring-up: serial
monitor, ROM/RAM qualification, bare-metal Rhodo Essential work, and the
Vector-board experiments that meet its zero-wait-state timing. A replacement
board is **not** required before that work starts.

CompactFlash on the current board is an empirical optional feature, not an
automatic failure. Test the Dogfish card after the monitor/RAM/serial baseline
is stable. If it reads reliably, it may be used within the tested conditions.
Build a new board only when reliable CF support across cards, CF writes,
slower peripherals, or a generally extensible bus becomes a required outcome.

## Problem being solved

The current board ties U3 pin 10 (`/DTACK`) to ground. Every 68000 bus access
therefore completes at the processor's minimum cycle length. This is a valid
low-chip-count choice for the fast SRAM and the selected ROM, but it prevents
ROM, CompactFlash, or an expansion peripheral from extending a cycle.

CompactFlash is the decisive case. A True IDE card may use `IORDY` to request
extra time for a PIO access. The existing board neither connects `IORDY` nor
has a controllable `/DTACK` path, so the host cannot honour that request.

## Required bus behaviour

```text
68000 asserts /AS and byte strobes
             |
             v
        decode address
       /       |       \
     ROM/RAM  UART      CF
       |       |        |
  fixed,       fixed,   minimum PIO delay
  qualified    qualified + CF IORDY ready
  response     response       |
       \       |             /
        \------|------------/
               v
          assert /DTACK

unmapped or nonresponding cycle -> bounded timeout -> assert /BERR
```

The controller shall meet these requirements:

1. Qualify every response with `/AS` and a single, non-overlapping device
   select. Never acknowledge an unmapped address.
2. Give ROM and SRAM a programmable fixed response delay. Start with at least
   one conservative wait state, then reduce it only after measuring the
   selected parts at the intended clock rate.
3. Give the UART its own fixed response delay; do not assume a 16550-family
   part has SRAM-like timing.
4. For CF, assert the True IDE read/write strobes, wait for the selected
   minimum PIO pulse/cycle time, and extend the cycle while `IORDY` requests a
   wait. Initialisation must meet PIO mode 0 timing before firmware attempts
   to select a faster mode advertised by IDENTIFY DEVICE.
5. End a nonresponding access with `/BERR` after a bounded timeout. This
   avoids a permanently hung CPU and makes a bad decode visible to firmware.
6. Export `/AS`, `/DTACK`, `/BERR`, `/UDS`, `/LDS`, `R/W`, an expansion chip
   select, reset, and the clock to a future expansion connector.

## Recommended implementation

Use a 5 V programmable-logic device for the decode and response state
machine, rather than a permanently wired collection of TTL gates. An
`ATF22V10C`-class PLD is a reasonable small through-hole-friendly starting
point; add a synchronous counter if its macrocells are insufficient for the
chosen timeout. A larger 5 V CPLD is appropriate if multiple expansion selects
or a richer timeout/status interface are wanted.

The PLD must be clocked from the CPU clock or otherwise designed and timed as
a synchronous bus controller. Do not create `/DTACK` with an unreviewed
combinational delay chain: glitches or inadequate setup/hold at the 68000 can
cause intermittent execution.

A discrete alternative is possible with 74HCT logic: address decode,
registered cycle state, a counter for fixed delays/timeouts, and gated CF
`IORDY`. It is suitable for a teaching build but consumes more board area and
is less convenient to revise. Prefer HCT, not LS, where outputs drive CMOS
inputs or long board traces.

## Proposed memory and I/O map discipline

Keep the existing broad software-visible regions where practical, but decode
them fully enough that exactly one target responds. The controller should
provide separate selects for ROM, RAM, UART, CF, and expansion; no "forbidden"
regions should select two devices simultaneously. Unused regions must reach
the bus-error timeout, not silently acknowledge an open bus.

### RAM-capacity consequence

The 68000 has a 24-bit address bus and can therefore address **16 MiB**. The
present SBC cannot use most of that space for expansion because its partial
decode causes ROM, RAM, UART, and CF selects to overlap. Its only clean,
unclaimed window is `$800000-$8FFFFF`, so the practical add-on RAM limit is
1 MiB. Together with the 1 MiB fitted on the SBC, that gives 2 MiB of physical
RAM on the current design.

The new controller removes that artificial limit. Reserve explicit regions
for boot ROM and I/O, then assign the remaining non-overlapping address space
to RAM. For example, retaining ROM at `$000000-$00FFFF`, CF at `$900000`, and
the UART at `$A00000` leaves almost the whole 16 MiB space available for RAM
or expansion. The exact RAM ceiling must be chosen with the RAM devices and
decode granularity, but it is no longer constrained to a single 1 MiB window.
All address ranges must be fully decoded so that an access has exactly one
target or produces the bounded `/BERR` response.

## Firmware consequences

- The monitor's existing memory-mapped ROM, RAM, UART, and CF addresses can
  remain unchanged if the decode map is preserved.
- Add CF IDENTIFY DEVICE parsing before any optional faster PIO selection.
- Keep a conservative PIO mode-0 path for first contact with an unknown card.
- Add a bus-error handler early in monitor start-up so an invalid address is
  reported rather than treated as an unexplained crash.

## Acceptance tests

1. Scope `/AS`, `/UDS`, `/LDS`, `R/W`, device select, `/DTACK`, and `/BERR`
   for ROM, SRAM, UART, CF, and unmapped accesses at the intended clock rate.
2. Verify no `/DTACK` assertion occurs before the selected part's address,
   enable, and data-valid requirements are satisfied.
3. Prove SRAM and ROM reads/writes with walking-bit, random, and cold-start
   tests; repeat at the slowest and fastest supported oscillator options.
4. Prove UART sustain, BREAK recovery, and monitor loading while CF is absent
   and present.
5. Use a disposable CF card to test IDENTIFY, PIO mode 0, repeated sector
   reads, and only then optional faster PIO modes. Confirm that `IORDY` can
   actually extend a transfer.
6. Access an unmapped address and confirm a bounded `/BERR`, a monitor report,
   and recovery without a power cycle.

## Outcome

This change does not make the current 256 MB CF card automatically faster.
It makes the next SBC electrically able to communicate with standards-compliant
CF cards and slower future peripherals without relying on accidental timing
margin. It also turns external expansion from a zero-wait-state-only interface
into a controlled, diagnosable bus.
