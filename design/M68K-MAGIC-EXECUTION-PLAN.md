# M68k MAGIC — execution plan

**Status** · Board design frozen at KiCad 5. Manufacturing remains on hold.

## Decision and order of work

Use the [KiCad 5.1.5 project](../project-5/68000sbc.pro) for the SBC.
Keep it in its original format. Preserve the existing fabrication draft,
reports and archives for comparison. Prove the 12 MHz command host before
ordering MAGIC-specific hardware.

```text
E0 SBC electrical release -> E1 assembled-host proof -> A0 interface freeze
    -> V1 independent TTL fixture -> G1 GA144/bridge bring-up
    -> I1 safe line writer -> R1 bounded renderer -> O1 composite output
```

## E0 — review the frozen SBC

1. Review the [native ERC](../project-5/68000sbc.erc) with its X1/X2
   output conflict and six warnings. Verify that only one oscillator will
   be fitted. Check U3, C11, C12 and mounting hardware against the assembly
   plan and the schematic.
2. Inspect the 13 courtyard overlaps in the [native DRC](../project-5/68000sbc.rpt).
   It lists zero unconnected pads. Check socket clearance and component fit.
   Investigate the earlier C11/R3/U2 findings against the native source
   before proposing any board changes.
3. Keep the existing fabrication files intact. For a future release, export
   the BOM, placement data, socket CPL, Gerbers, drills and drill report to
   a separate directory from KiCad 5. Check every footprint, drill and layer
   against the frozen board and independently review the assembly options.

Release requires resolution of electrical and mechanical blockers and
review of the fabrication package. Keep the design frozen during review.

## E1 — prove the frozen SBC as a host

1. Assemble one board with the chosen oscillator option.
2. Capture power-on reset, 12 MHz clock, ROM chip select, RAM chip select, and
   UART traffic.
3. Run the existing ROM RAM test and serial monitor; record the banner,
   memory-test result, and a serial upload/run cycle.
4. Exercise the documented open expansion window at `0x800000–0x8FFFFF` with
   a passive or fully decoded test peripheral.  Do not attach GA144 or live
   video SRAM.

**Exit gate:** repeatable cold boot, RAM test, serial upload/run, and a
contention-free peripheral read/write capture.

## A0 — freeze the new-machine interfaces

This stage creates documents, not a combined PCB.  It reconciles the host
workplan with the GA144/TTL proposal.

1. Publish `MAGIC-HOST-SPEC.md`, `VIDEO-REGISTER-ABI.md`,
   `HOST-VIDEO-CONNECTOR.md`, and `MEMORY-MAP.md` as called for by the host
   workplan.
2. Define one narrow M68k-to-GA144 command/completion transport: sequence
   number, payload limit, FIFO depth, reset behavior, overflow behavior, and
   interrupt semantics.
3. Define the GA144-to-TTL line protocol exactly: `FREE -> GRANTED ->
   WRITING -> READY -> DISPLAYING -> FREE`, synchronizers, timeout behavior,
   and the safe repeat/blank result.
4. Make a crossing table listing every signal's owner, voltage domain,
   direction, pull/reset state, clock domain, translator, and test point.
5. Select the initial physical target: 320 x 240, 4 bpp, 14.31818 MHz source,
   three line buffers, and a local asynchronous-SRAM render store for the
   first revision.  SDRAM is deferred until separately demonstrated.

**Exit gate:** reviewed interface pack; no unnamed crossing, raw 1.8 V/5 V
connection, or shared live-scan-out store remains.

## V1 — independent TTL video fixture

1. Create a separate video-board schematic and build crystal timing, counters,
   sync/blanking, raster/frame events, and hardwired patterns.
2. Add three paired-SRAM line buffers, word latch, pixel selector, and fixed
   TTL ownership arbiter.
3. Probe pixel clock, sync, blanking, buffer select, SRAM OE/WE, and ownership
   signals together during normal operation and injected missing-ready cases.

**Exit gate:** long-soak stable timing and legal swaps, with repeat/blank on
underflow and no sync disturbance.

## G1 — GA144 and bridge bring-up

1. Build or obtain a dedicated GA144 bring-up board with correct 1.8 V power,
   reset, boot/diagnostic access, decoupling, and no enabled 5 V outputs at
   reset.
2. Validate cold boot, diagnostic exchange, thermal behavior, and all selected
   translators before connecting line-SRAM data pins.
3. Implement host-command echo and completion/status FIFO; deliberately test
   overflow, reset during transfer, and fault recovery.

**Exit gate:** repeatable boot and fault-safe bidirectional command/status
exchange, with no unsafe external drive state.

## I1 — controlled line writer

1. Connect only the synchronized `grant`/`ready` controls and a translated
   line-write path to an off-screen line buffer.
2. Write known patterns; inject late and absent `ready`; capture ownership and
   SRAM enables.

**Exit gate:** no simultaneous SRAM drivers and no timing-chain disturbance
during normal, late, absent-ready, reset, and recovery cases.

## R1 — bounded renderer

1. Add tile-row rendering, then object-row composition, transparency, priority,
   and palette-index output one feature at a time.
2. Record worst-case per-line execution and transfer budget at the installed
   voltage and temperature.

**Exit gate:** a measured worst-case scene meets the line deadline with margin.
Misses are visibly counted and safely repeat or blank only the affected line.

## O1 — analogue output and later features

1. Validate DAC/composite encoder into 75 ohms with captured waveforms and a
   named display/scaler.
2. Integrate the host command API and diagnostic UI only after the renderer
   passes I1.
3. Consider alpha, high-resolution card modes, external-video work, PAL, and
   SECAM as separate gated projects.

**Completion gate:** stable demonstrated system with published captures for
timing, ownership, GA144 link, host link, rendering deadline, and video output.

## Related documents

- [Historical manufacturing review](../fabrication/production-draft/MFG-READINESS.md)
- [Historical export DRC report](../fabrication/production-draft/DRC.md)
- [M68k MAGIC host work plan](M68K-MAGIC-HOST-WORKPLAN.md)
- [M68k-GA144-TTL workplan](M68K-GA144-TTL-WORKPLAN.md)
- [GA144-assisted TTL MAGIC-II proposal](GA144-TTL-MAGIC-II-PROPOSAL.md)
