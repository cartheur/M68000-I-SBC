# Anticipatory bill of materials

**Purpose:** a staged purchasing plan for the current M68k-I-SBC, Rhodo
Essential, Vector-board experiments, a fully decoded Revision-2 host, and the
separate GA144/TTL MAGIC video work.  It is deliberately *not* a release BOM
for a PCB: no unverified substitution or planned circuit in this document is
authority to fabricate or populate a board.

**Prepared:** 2026-12-27

**Basis:** the frozen current SBC, the Rhodo development plan, the Vector and
PWM expansion proposals, the decoded-`/DTACK` proposal, and the M68k/GA144/TTL
MAGIC workplans.  Quantities include modest prototyping spares; they are for
one active build path unless a quantity says otherwise.

## Basket and inventory update — 2026-12-27

The [Mouser basket export](../basket/Basket_Dec27_1008AM.csv) is a proposed
order, not evidence that an order was placed or delivered. Its merchandise
total is EUR 146.91 at the export time; stock, shipping and final price must
be checked at checkout. It includes these deliberate stock purchases:

| Basket qty. | Part | Intent and known stock |
| ---: | --- | --- |
| 4 | AS6C4008-55PCN | Two already on hand; six total would cover the current SBC pair, an experimental expansion pair and two spares. |
| 2 | AT28C256-15PU | Two already on hand; four total provide an installed ROM pair and a recovery/development pair. |
| 20 | SN74HCT245NE4 | Readback and future 5 V TTL-to-CMOS interfaces, with generous stock. |
| 10 | SN74LVC8T245DWR | Future mixed-voltage interfaces; GA144 compatibility is a design candidate, not an approved interface. |
| 2 | PA0009 | SOIC-24 adapter for LVC transceiver experiments. |
| 10 | TPS3808G18DBVRG4 | Candidate 1.8 V rail supervisors and reserve stock; the export marks this suffix end of life. Exact reset architecture is open. |
| 2 | PA0085C | SOT-23-6 adapter for supervisor experiments. |
| 2 each | ACH 12 MHz and 16 MHz, 5 V oscillators | Stock for the current SBC and possible separate boards for the other 68000 CPUs; qualify the CPU, UART clock and timing on each design. |
| 10 | onsemi 1N5817RLG | Backup diode candidates for reset/HALT. Neither they nor the on-hand 1N34 are qualified until the circuit and physical fit are checked. |
| 100 | 1 uF, 50 V electrolytic capacitors | Intended for the separate 8039 SBC, not this project's bulk or ceramic decoupling requirement. |

The user reports ample 0.1 uF ceramic and bulk capacitors, two SRAMs and two
EEPROMs on hand, substantial 74LS stock, and additional 68000 CPUs. The
[reset/HALT notes](RESET-HALT-DIODE-ASSEMBLY.md) record five SC16C550BIN40
UARTs ordered. Confirm actual wire-wrap board, wire and tools, socket sizes,
LEDs, resistors, specific LS functions and bench equipment before assuming
the prototype kit is complete.

The quantities below are the original planning estimates, **not additional
quantities to buy on top of the basket**. Prefer the existing LS stock for
local functions, and choose HCT only where a reviewed CMOS interface requires
it. In particular, the PWM HCT implementation is a proposal, not a mandatory
shopping list. The expansion RAM control circuit still needs a specific
logic-level and timing design. The `$8F0001` PWM register overlaps the
proposed full-window RAM decode unless the address map is revised.

The audio-helper concept in the [Vector expansion plan](VECTOR-BOARD-EXPANSION-CONCEPT.md)
also remains uncosted: its MCU/codec, microphone, amplifier and speaker are
not selected. TTL video, GA144 power and PCB assembly likewise require later
design decisions and may require another order.

## Procurement rules

1. Buy and validate the baseline before attaching an expansion board.  The
   current mainboard is on manufacturing hold, so this is for existing boards
   and bench work, not a new order of its frozen PCB.
2. The current SBC expansion bus is 5 V and zero-wait-state only.  Use short,
   strain-relieved wire-wrap wiring; do not buy a generic 3.3 V peripheral or
   an unbuffered ribbon-bus solution for it.
3. Use **74HCT**, rather than 74LS, for any logic that returns a signal to the
   CMOS 68000 bus.  LS parts remain useful for the first local write-only LED
   latch.
4. Do not select RAM, a bus connector, PLD/CPLD, GA144 translator, render
   memory, or composite encoder merely from this list.  Those choices require
   the applicable timing/interface gate and a datasheet review.
5. Purchase ESD-sensitive, obsolete, and speed-grade-sensitive ICs only from
   traceable suppliers.  Record manufacturer, date/lot code, speed grade and
   bench result in the bring-up log.

## Horizon A — baseline, Rhodo, and bench capability

Buy these first.  They support every near-term path and resolve known risks
without committing to a new board.

| Qty. | Item / minimum specification | Why it is needed | Status / constraint |
| ---: | --- | --- | --- |
| 1 | `SC16C550BIN40` UART, DIP-40 | Enables the direct 16 MHz oscillator option | Required before direct 16 MHz operation; pin-compatible replacement for U8. |
| 1 | 12 MHz, 5 V, half-size DIP-8 oscillator | Known-safe initial clock | Fit only one of X1/X2; socketed X2 is preferred. Existing order has one. |
| 1 | 16 MHz, 5 V, half-size DIP-8 oscillator | Qualification option | Do not fit until UART and timing gate pass. Existing order has one. |
| 2 | AT28C256-15PU (or verified 150 ns-or-faster, pin-compatible EEPROM), DIP-28 | Odd/even monitor ROM pair plus recovery reprogramming | Verify programmer readback; do not accept an unspecified speed grade. |
| 2 | AS6C4008-55PCN or verified 512K x 8, 5 V, <=55 ns asynchronous SRAM, DIP-32 | Current board's 1 MiB RAM | Only if the current board is being populated; existing BOM names this part. |
| 1 | SDIP-64-to-DIP-64 adapter PCB and compatible SDIP socket | Available SDIP CPU to U3 conversion | Dry-fit and continuity-test before use. The adapter has its own fabrication package. |
| 1 | 5 V TTL-level FTDI serial adapter and USB cable | Monitor, loader, and Rhodo console | Never substitute a +/-12 V RS-232 adapter. |
| 1 | CompactFlash-to-44-pin 2 mm True-IDE adapter | Optional read-only CF experiment | Fit only after baseline monitor/RAM/serial passes. |
| 2 | Disposable Type-I CompactFlash cards, modest capacity | One test card plus a recovery/control card | Treat current-board CF writes as out of scope. Image cards before partition experiments. |
| 1 | DS3234 DeadOn RTC breakout (optional) | Existing-board RTC feature | Nice-to-have; not on the critical path. |
| 1 | EEPROM programmer with supported AT28C256 verification | Reliable ROM build/recovery | A TL866II+-class programmer is the documented workflow. |
| 1 | Current-limited regulated 5 V bench supply, >=2 A | Safe staged power-up and prototype supply | Use separate current limiting for first Vector tests. |
| 1 | Logic analyser, >=16 channels, adequate sampling for 16 MHz bus work | Verify selects, byte strobes, bus contention and timing | Required before read-capable expansion; 24+ channels is more comfortable. |
| 1 | 2-channel or better oscilloscope with 10x probes | Clock, rail, reset, `/DTACK`, CF and video measurements | Needed for every acceptance gate. |
| 1 | DMM, continuity probes, IC puller, ESD mat/strap | Assembly and fault isolation | Basic bench kit. |

Current inventory to reconcile before ordering: the historical Mouser cart
already contains the two oscillators, two `AS6C4008-55PCN` SRAMs, two
`AT28C256-15PU` EEPROMs, and common 74HC parts.  It does **not** eliminate the
need to verify actual on-hand parts, socket/adapter fit, or the UART change.

## Horizon B — Vector-board expansion lab

This kit supports the ordered learning sequence: write-only LED latch, safe
readback, then 1 MiB expansion RAM.  It is intentionally wire-wrap-first;
promote only a repeatably working circuit to a PCB.

| Qty. | Item / minimum specification | Applies to | Notes |
| ---: | --- | --- | --- |
| 1 | Vector/perf wire-wrap board, 0.1 in grid | All Vector experiments | Choose enough space for two DIP-32 SRAMs and decoupling if RAM is planned. |
| 1 | 30 AWG insulated Kynar wire-wrap wire, ~100 m | All Vector experiments | Keep runs short; add strain relief only after continuity tests. |
| 1 | Wire-wrap tool, stripper, continuity labels, heat-shrink/hot glue | All Vector experiments | The mainboard pads must not carry mechanical load. |
| 2 | 74LS138, DIP-16 | LED latch / local decode | One active plus one spare; outputs stay local in this stage. |
| 2 | 74LS373 or 74LS374, DIP-20 | LED latch | One active plus one spare. |
| 2 | 74LS02 **or** 74LS00/74LS04, DIP-14 | LED write-strobe gating | Select one gate implementation and document it; do not buy all alternatives by default. |
| 10 | 3 mm or 5 mm LEDs | LED latch / indicators | Eight active outputs plus spares. |
| 20 | LED resistors, 330 ohm to 1 kohm, 1/4 W | LED latch / indicators | Choose final values from the actual LED forward voltage. |
| 2 | 74HCT245, DIP-20 | Safe lower-byte readback | One active plus spare; enable only on selected lower-byte reads. |
| 1 | 74HCT573 **or** 74HCT574, DIP-20 | Cleaner future output port | Optional, but useful shared stock. |
| 1 | 74HCT125, DIP-14 | Controlled one-bit isolation | Optional shared stock. |
| 1 | 74HCT244, DIP-20 | Fixed-direction read buffer | Alternative to—not additional requirement for—the HCT245. |
| 2 | 74HCT138, DIP-16 | RAM-grade address decode | One active plus spare. |
| 2 | 74HCT00 **or** 74HCT32, DIP-14 | SRAM-control gating | Pick after the SRAM control equations are fixed. |
| 2 | 512K x 8, 5 V async SRAM, <=55 ns, DIP-32 | 1 MiB, 16-bit expansion RAM | Buy only after LED latch and readback pass at intended clock; matched pair. |
| 30 | 100 nF, >=25 V X7R/C0G ceramic capacitors, through-hole | All prototypes | One at every fitted logic/SRAM/oscillator IC, with useful spares. |
| 6 | 10–47 uF, >=10 V low-ESR electrolytic capacitors | Local prototype bulk decoupling | One per experiment plus spares. |
| 20 | DIP sockets: 14/16/20 pin machined or turned-pin | Logic experiments | Open-frame/quality sockets ease iterative work. |
| 2 | DIP-32 sockets | Expansion SRAMs | Prefer high-quality sockets; do not use a socket as a timing fix. |

### Optional B1 — autonomous PWM indicator

Buy only after the simple LED latch passes.  This is a separate addressable
peripheral, currently proposed at `$8F0001`; it must not overlap a RAM decode.

| Qty. | Item | Notes |
| ---: | --- | --- |
| 3 | 74HCT688, DIP-20 | Full address comparisons. |
| 1 | 74HCT32, DIP-14 | Write-clock gating. |
| 1 | 74HCT273, DIP-20 | Resettable brightness register. |
| 2 | 74HCT161, DIP-16 | Eight-bit PWM counter. |
| 2 | 74HCT85, DIP-16 | Eight-bit magnitude comparator. |
| 1 | 1.000 MHz, 5 V oscillator module | Select an HCT-compatible output. |
| 1 each | 2N7000, LED, 100 ohm, 10 kohm, 330 ohm | Small indicator output only; recalculate LED resistor for actual LED/current. |
| 10 | 100 nF ceramic + 1 bulk capacitor | One local decoupler per logic IC/oscillator. |

## Horizon C — Revision-2 fully decoded M68k host

This is a **design-reserve list**, not a buy-now board BOM.  Begin it only
when tested current-board limits make reliable CF, larger RAM, or a controlled
peripheral bus necessary.  Complete the address map, timing budget, bus-error
behaviour, connector pinout and schematic before committing to exact parts.

| Reserve qty. | Item / requirement | Reason to reserve the category | Purchase gate |
| ---: | --- | --- | --- |
| 1–2 | Socketed 68HC000/68000-class CPU, 16–20 MHz qualified | Faster host option and a spare | CPU timing, availability, package/adapter decision. |
| 2–4 | Matched 8-bit, 5 V asynchronous SRAMs | Private 16-bit CPU RAM; capacity set by final map | SRAM density, timing and routing selected. |
| 2 | Fast, pin-compatible boot ROM/EEPROM parts | Boot monitor plus spare/recovery | Decoded ROM timing budget approved. |
| 2 | `ATF22V10C`-class 5 V PLD, DIP | Preferred registered decode/wait/timeout starting point | One active plus one spare, only if PLD controller is chosen. Program/verify path required. |
| 1 set | **Alternative:** 74HCT registered decode, counter and gating logic | Teaching/discrete bus controller option | Mutually exclusive with the PLD controller until architecture decision. |
| 2–4 | 5 V bus buffers/transceivers with explicit direction/OE | Controlled off-board peripheral bus | Connector loading and signal-direction design complete. |
| 1 | Documented shrouded board-to-board/backplane connector pair | Replace informal pads with defined 5 V bus | Signal count, ground returns, current, and cable-rate budget frozen. |
| 1 | CF connector/adapter supporting `IORDY` | Correct PIO-mode-0 and wait extension | Controller and physical CF interface design complete. |
| 1 | Reset supervisor/watchdog candidate | Controlled reset and recoverability | Power/reset sequence defined. |
| 1 | Power-entry protection set: fuse/PTC, reverse protection, bulk caps | Safer new-board power entry | Final rail current and connector selection. |
| 1 | UART known to accept the selected external clock | Serial diagnostic path | Select after clock topology is final. |
| 1 set | Test points, jumpers, status LEDs, probe loops | `/AS`, byte strobes, selects, `/DTACK`, `/BERR`, clock, reset | Add during schematic capture, never as an afterthought. |

The MAGIC-II proposal reserves its timing/arbitration path for fixed logic
(no FPGA, CPLD, or GAL replacement), while the general Revision-2 proposal
prefers a 5 V PLD.  Treat these as two different architecture options.  Do
not stock both on the assumption that they will be combined; record the
controller decision before layout.

## Horizon D — independent TTL video fixture

The video fixture can advance before the GA144 or host integration.  Buy only
enough to prove stable timing, safe line-buffer ownership, and a hardwired
test pattern; the exact counter/palette/encoder family still needs a schematic.

| Qty. | Item / minimum specification | Purpose | Gate / caution |
| ---: | --- | --- | --- |
| 2 | 14.31818 MHz crystal oscillators or crystal-plus-qualified oscillator circuit | NTSC-like master timing and spare | Confirm logic family, duty cycle and jitter with chosen timing circuit. |
| 3 pairs | 5 V asynchronous SRAM, 8-bit, fast enough for selected pixel path | Two line buffers plus one optional third, 16-bit words | Exact depth/access time follows line width and timing budget. |
| 1 set | 5 V TTL/CMOS timing counters, registers, muxes, buffers and arbitration gates | Crystal timing, ownership, pixel selection | Exact families/counts are schematic-dependent; HCT/AC choices require timing review. |
| 1 set | Socketed test-pattern ROM/registers and line/buffer control parts | Standalone visible test patterns | Start without host or GA144. |
| 1 | 16-entry palette/DAC prototype set | Digital palette experiment | Do not choose DAC/encoder until output architecture and measurements are defined. |
| 2 | 75 ohm BNC/RCA output connectors and 75 ohm loads/terminators | Composite bench measurements | Keep analogue return local to video circuitry. |
| 1 | Composite encoder candidate/evaluation module | Later baseband validation | Hold until palette encoding and waveform target are selected. |
| 1 | Video-capable oscilloscope probe/accessory or known-good display/scaler | Confirm lock and waveform | A named display/scaler is part of the acceptance evidence. |

## Horizon E — GA144 bridge and renderer

The basket anticipates this work with ten SN74LVC8T245 transceivers, ten
TPS3808G18 supervisors and two adapters for each package. These are prototype
candidates and general stock; the interface has not yet been qualified. The
independent TTL fixture and P0 interface/power/reset contract remain gates for
integration. GA144 is a 1.8 V QFN-88 part, requiring a properly laid-out board
and an assembly plan; do not wire-wrap the GA144 itself.

| Qty. | Item / minimum specification | Why | Purchase gate |
| ---: | --- | --- | --- |
| 1–2 | GA144A12, QFN-88, traceable source | Renderer/control fabric plus spare policy | Confirm availability, package handling and bring-up route. |
| 1 | GA144 evaluation/breakout board **or** professionally assembled bring-up PCB | Power, reset, boot and diagnostics | No hand-wired direct bus connection. |
| 1 set | Dedicated 1.8 V regulator, sequencing/reset, filtering and measurement points | GA144 power domain | Rail current, noise, thermal and reset plan reviewed. |
| 1 set | Direction-controlled 1.8 V ↔ 5 V level translators | Every GA144/TTL and GA144/bridge crossing | Ten SN74LVC8T245DWR in the proposed basket; qualify voltage levels, direction, delay, reset and trace length for each use. |
| 1 set | Reset-default pull resistors and output-enable isolation | Safe inactive external drivers | Required before connecting any SRAM or host signals. |
| 1 | Narrow bridge connector pair / FIFO interface components | Bounded command/completion plane | Protocol, pinout and CDC method frozen. |
| 1 set | Render-memory prototype (qualified SRAM first, or separate SDRAM path) | Assets and render state, separate from line SRAM | Memory choice remains open; do not assume common live scan-out store. |
| 1 | Thermal probe or temperature sensor | Voltage/temperature margin measurement | Required for GA144 performance evidence. |

## Common consumables and contingency stock

Keep these in the lab rather than allocating them to a particular board:

| Qty. | Item |
| ---: | --- |
| 100 | 100 nF ceramic capacitors, mixed lead spacing as needed |
| 25 each | 1 kohm, 4.7 kohm, 10 kohm resistors, 1/4 W |
| 10 each | 10 uF and 47 uF electrolytic capacitors, >=10 V |
| 10 each | Small-signal diodes, 2N7000-class MOSFETs, indicator LEDs |
| 1 kit | 0.1 in breakaway headers, jumpers, sockets, test hooks and labelled heat-shrink |
| 1 pack | Spare machined-pin DIP sockets: 14, 16, 20, 28, 32, 40 and 64 pin |
| 1 | ESD-safe storage boxes and anti-static bags for scarce ICs |

## Recommended order of purchases

1. **Now:** Horizon A bench/bring-up gaps and the Horizon B passive/wire-wrap
   kit.  These directly support the current SBC and Rhodo work.
2. **After baseline passes:** LED-latch parts; then the HCT readback parts.
   Purchase the external SRAM pair only when those stages have proven the
   wiring and decode at the chosen clock.
3. **After a demonstrated need:** release the exact Revision-2 BOM from a
   reviewed schematic—especially controller, memory and connector choices.
4. **In parallel but independently:** the Horizon D timing-fixture core,
   once a first video schematic and line-buffer timing worksheet exist.
5. **GA144 path:** the proposed basket already reserves translators and reset
   supervisors. Choose the GA144 board, power and render-memory components
   when their specifications are known; complete the video P0/P1 gates before
   integration.

## Sources and exclusions

This consolidates [the current BOM](../project-5/bom.txt),
[timing decision](../timing-choice.md), [Rhodo plan](../aeon/RHODO-ESSENTIAL-DEVELOPMENT-PLAN.md),
[Vector expansion concept](VECTOR-BOARD-EXPANSION-CONCEPT.md),
[PWM proposal](LED-PWM-EXPANSION-BOARD.md), [development timeline](RHODO-SBC-DEVELOPMENT-TIMELINE.md),
[Revision-2 proposal](FUTURE-SBC-DTACK-PROPOSAL.md), and the
[M68k/GA144/TTL workplan](M68K-GA144-TTL-WORKPLAN.md).

It excludes PCB fabrication quantities, a final Magic-host BOM, exact video
logic counts, exact GA144 translators, render SDRAM, and a composite encoder:
those are consciously unresolved design choices.  Add manufacturer part
numbers, distributor SKUs, availability, price, lifecycle status and approved
substitutes only after the relevant architecture gate; that preserves this
document as a useful procurement forecast rather than a misleading release
BOM.
