# Rhodo Essential development plan

## Purpose

Build a small, repeatable conversational program for the M68k-I-SBC after
hardware bring-up.  It is called **Rhodo Essential** because it preserves the
useful conversational behaviour of the Rhodo reference while deliberately
excluding the full AIML/XML personality and its host runtime.

The first release is a serial-terminal application that starts from the ROM
monitor, accepts a line of text, replies, remembers a small amount of context,
and returns cleanly to the monitor.  It must run comfortably within the
board's 1 MiB RAM; the working target is 64 KiB for code, rules, state, and
stack together.

The 256 MB CompactFlash card is storage, not RAM.  The current reference data
is roughly 15 MiB of XML/AIML and will not be loaded wholesale on the board.

## Constraints and decisions

| Area | First-release decision |
| --- | --- |
| CPU and RAM | Toshiba TMP68HC000N-16(U) at 16 MHz; 1 MiB installed RAM, with a 64 KiB Rhodo Essential budget. |
| Console | FTDI serial terminal at 38400 8N1, after replacing U8 with the validated SC16C550BIN40 or implementing a separate 8 MHz UART clock. |
| Program loading | Start by serial-loading a flat binary at `$E00100`; use `STARTUP.BIN` only after manual loading succeeds. |
| Rules | Small, reviewed, compiled rule table; no XML parser on the SBC. |
| Session state | Input, previous reply, topic, and one name/value kept in RAM only. Reset clears them. |
| Persistent state | Deferred. The present monitor reads CompactFlash but does not write it. |
| Reference behaviour | Capture fixed host transcripts and make the target reproduce them exactly. |

## Pre-Aeon work — do this before target development

Treat this as a computer bring-up project first and an Aeon project second.
The goal is a reliable monitor-controlled machine with a known recovery path;
do not make the CF card or a large Aeon binary the first hardware test.

### Hardware preparation

1. Inventory and label the socketed parts before fitting them. The two
   `AS6C4008` SRAMs are 512 KiB each and provide 1 MiB total; the `4 Mb`
   marking is megabits per SRAM, not 4 MB of installed RAM.
2. Install and inspect passive parts, connectors, switches, LEDs, and sockets
   first. Confirm diode, LED, electrolytic-capacitor, and RN1 pin-1
   orientation before inserting ICs.
3. Fit exactly one oscillator: X1 **or** X2, never both. The selected CPU is
   a Toshiba `TMP68HC000N-16(U)`, rated for the 16 MHz configuration. First
   replace the `TL16C550BN(U)` with the validated `SC16C550BIN40` (or
   implement a separate 8 MHz UART clock), then follow the component and
   board-level timing checks in
   [the timing decision](../timing-choice.md).
4. With no ICs fitted, use a current-limited 5 V supply and check for a short
   between VCC and ground. Then verify the supply voltage at each IC socket.
5. Fit and test the logic, ROMs, CPU, and RAM in stages. Power off before
   inserting or removing any IC or CompactFlash card.
6. Use the female 2×22, 2.00 mm socket at J4 for the adapter's male pins.
   Align the adapter's marked pin-1 corner to J4's square pad; verify its
   +5 V and ground contacts with a meter before applying power.

### Host and firmware preparation

1. On the development computer, run `make firmware`. Do not build/program a
   16 MHz serial ROM until the UART-clock solution in
   [the timing decision](../timing-choice.md) is complete. With the validated
   direct-16-MHz `SC16C550BIN40`, build it with
   `make -B rom F_CPU=16000000 BAUD=38400` and set `BAUD = 38400` in
   `code/serload.py` before using the serial loader.
   Archive the generated image hashes and verify both EEPROMs with programmer
   readback after programming.
2. Prepare a 5 V TTL FTDI serial adapter. Use the terminal rate matching the
   qualified ROM (38400 8N1 for the direct-16-MHz-UART configuration).
   Do not substitute a ±12 V RS-232 adapter directly.
3. Run the existing host-only Aeon console and native C tests now. This proves
   the reference behaviour and the development environment without involving
   the new hardware.
4. Keep the initial CF card blank except for the FAT16 test files. Make a full
   image backup before experimenting with partitions or boot files.
5. Do not start CP/M-68K, CF writing, a full XML parser, or a large
   `STARTUP.BIN` as part of first bring-up. Each is a separate later project.

### First evidence to collect

- A photograph of the fully assembled board before IC insertion.
- VCC-to-ground resistance with power off, and measured 5 V at each socket.
- EEPROM programmer readback results and ROM image hashes.
- A serial capture of the monitor's RAM-pass banner.
- A serial-loaded FizzBuzz or echo-program capture.
- A monitor capture showing CompactFlash detection and a FAT16 root listing.

## Phase 0 — hardware and monitor gate

Do not start target development until each check below passes.

1. Finish assembly, inspect soldering, and check for shorts before fitting
   socketed ICs.
2. Build the ROM images with `make rom`, program the two EEPROMs, and verify
   programmer readback. `rom-u.bin` is the even-address/D15–D8 image and
   `rom-l.bin` is the odd-address/D7–D0 image.
3. Once the UART clock is qualified, connect an FTDI serial adapter and confirm
   that reset shows the ROM monitor banner and a passing RAM test at the
   matching terminal rate. Qualify the 16 MHz clock,
   EEPROM reads, SRAM reads/writes, UART, and CompactFlash timing before
   accepting it as the working configuration.
4. Build and serial-run the included FizzBuzz test. This proves the CPU, RAM,
   UART, monitor loader, and return path before C or Aeon work begins.
5. Install the CompactFlash adapter with pin 1 verified, use a disposable
   card initially, and create a first primary FAT16 partition with 512-byte
   sectors. Confirm that the monitor detects the card and can list its root
   directory.
6. Put a tiny known-good binary in the root as `STARTUP.BIN`, prove automatic
   startup, and prove that holding ENTER during reset bypasses it and reaches
   the monitor.

Record the ROM checksum, oscillator frequency, terminal settings, card model,
and the monitor output in a bring-up log. Keep the ENTER recovery path usable
throughout development.

## Phase 1 — reference and host implementation

1. Select a small deterministic conversation set: greeting, name recall,
   previous-input recall, topic follow-up, unknown input, and reset.
2. Run those conversations against the existing host console and store the
   exact input/reply transcripts as tests. Do not use random replies in the
   reference set.
3. Define the first rule format and limits:
   - ASCII input: 127 bytes plus terminator.
   - Reply: 255 bytes plus terminator.
   - One named value, prior input, prior reply, and topic.
   - Fixed buffers only; no dynamic allocation, recursion, or XML parsing.
4. Extend the native C engine from its present minimal behaviour only as far
   as the captured transcripts require. Run the same tests on the host after
   every change.
5. Add size reporting for executable image, static data, and maximum stack
   observed in tests.

**Exit gate:** the host program reproduces every committed transcript and
rejects an overlong or invalid line without corrupting session state.

## Phase 2 — bare-metal 68000 port

1. Add a 68000 entry stub and linker script that place the flat image at
   `$E00100`, initialize `.data` and `.bss`, establish a bounded stack, call
   the application, and return with `TRAP #0`.
2. Add small assembly wrappers for the ROM monitor API:
   - `TRAP #2` for character output;
   - `TRAP #5` or `TRAP #6` for terminal input;
   - `TRAP #0` for orderly return to the monitor.
3. First run a banner and character echo. Then run the same Rhodo Essential
   transcript tests manually through the serial terminal.
4. Use serial loading for this stage. This keeps the CF boot path out of the
   debugging loop until the application itself is known good.
5. Measure image size, static RAM, stack headroom, and response time after
   each acceptance transcript.

**Exit gate:** the target reproduces the host transcript, stays below the
64 KiB target, handles malformed/long input safely, and a serial BREAK or
normal exit returns control to the monitor.

## Phase 3 — CompactFlash boot packaging

1. Copy the proven flat binary to the FAT16 root directory as `STARTUP.BIN`.
2. Boot it repeatedly from cold power-on. Test ENTER bypass on every build
   that changes startup, the linker script, or the memory layout.
3. Keep the boot image bounded. The current ROM startup path passes an
   unlimited length to its file read, so do not place a large payload there
   until that monitor behaviour is fixed and tested.
4. Version the boot image and retain the last known-good `STARTUP.BIN` on the
   development host for recovery.

**Exit gate:** Rhodo Essential starts from CF reliably and ENTER always
bypasses it to the monitor.

## Phase 4 — larger CF-backed personality

This phase begins only after the embedded rule set is reliable.

1. Write a host-side converter that selects supported Rhodo rules and emits a
   compact binary index plus small rule-chunk files. It must report unsupported
   AIML tags, ambiguous matches, conversion counts, and source revision.
2. Keep a small index in RAM and load only the needed chunk. Initially use
   several root-directory 8.3 files small enough to load as a whole through
   the monitor's `ReadFile` service; for example, `R000.BIN`, `R001.BIN`, and
   so on.
3. Use keyword/topic buckets to select a chunk. Cache one recently used chunk
   in RAM and fall back to the Essential rule set if loading or matching fails.
4. Add a raw-sector/FAT-chain reader only if chunk files and `ReadFile` prove
   insufficient. It must be separately tested against a disposable CF card.
5. Continue to treat the card as read-only. Add saved sessions or learning
   only after bounded, tested CF writes exist.

**Exit gate:** each compiled personality release has a conversion report,
fixed transcript suite, RAM budget, and a safe fallback when a data chunk is
missing or corrupt.

## Deliverables and evidence

| Deliverable | Evidence of completion |
| --- | --- |
| Hardware bring-up log | Monitor banner, RAM pass, ROM readback hashes, serial settings, and CF detection output. |
| Reference transcript suite | Exact host inputs, expected replies, initial state, and source revision. |
| Host engine tests | Automated passing test output including input-limit cases. |
| 68000 port | Reproducible cross-build, linker map, flat binary, and serial capture. |
| CF boot image | FAT16 root listing showing `STARTUP.BIN`, cold-boot capture, and ENTER-bypass capture. |
| Later personality compiler | Versioned source subset, conversion report, chunk manifest, and target acceptance results. |

## Immediate first work item after hardware gate

Build the smallest bare-metal C application: print `Rhodo Essential ready`,
echo one line, and exit through the ROM. Once that is repeatable, replace the
echo with the existing fixed-rule native engine and replay the first captured
conversation.

## Out of scope for the first release

- Loading the full Rhodo XML/AIML corpus.
- Speech, idle timers, multiple users, or online services.
- Learning or session persistence.
- CompactFlash writes.
- CP/M-68K integration. CP/M can later provide ordinary file I/O without
  changing the core conversation engine.
