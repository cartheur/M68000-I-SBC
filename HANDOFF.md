# M68k-I-SBC development handoff

Reviewed 2026-12-19. Start with
the Linux checks below. The monitor builds. Two Aeon host prototypes run.
The CP/M port and 68000 Aeon adapter remain pending.

## Board and parts

**Board design frozen at KiCad 5.** Use [project-5](project-5/) as the
authoritative source. Do not migrate or resave it in a newer version.
Preserve the existing fabrication work. The legacy Makefile export targets
refer to a different project path. Before plotting in KiCad 5, select a
separate output directory because the PCB stores an old recovery path.

The available CPUs are SDIP-64. Keep the [two-layer converter and its
fabrication files](SDIP-64/two-layer/) separate from the KiCad 5 mainboard.
It connects the SDIP CPU to the standard DIP-64 U3 position, pin for pin.
Confirm the actual CPU marking and socket dimensions, dry-fit the assembly
and check continuity and adjacent-pin isolation before power-up. The
adapter's clean DRC report applies only to the adapter.

The [Mouser parts CSV](parts/282719450.csv) lists 11 lines and 81 units.
The calculated parts subtotal is EUR 94.55 after rounding each line to
cents. The order includes both Abracon ACH oscillators for X2. Fit one
and leave X1 empty. Start at 12 MHz and 57,600 baud. See the
[timing notes](timing-choice.md) before trying 16 MHz. That configuration
needs a suitable CPU, bus timing checks and matching serial settings.

## Reproduce the baseline on Linux

From the repository root with GNU Make, a host C compiler and Python 3:

```sh
(cd os/cpm68k/reference && sha256sum -c SHA256SUMS)
make firmware rom
python3 - <<'PY'
from pathlib import Path
rom = Path("code/rom.bin").read_bytes()
assert len(rom) == 65536
assert Path("code/rom-u.bin").read_bytes() == rom[::2]
assert Path("code/rom-l.bin").read_bytes() == rom[1::2]
print("ROM size and both byte lanes verified")
PY
```

In an isolated Debian WSL build, FizzBuzz was 112 bytes and both ROM halves
were 32 KiB. Monitor SHA-256 was
`74c1bd22d5bb47e9a5998a87bbeaede17c2bf69f70e79db4ff4a81b163670cb6`.
The top-level Makefile now creates the missing vasm object directory.
Use a fresh build for changes to assembly includes because the code
Makefile does not list every include dependency. The ROM contains the
monitor only. No EEPROM was programmed or hardware tested.

Keep all [CP/M reference files](os/cpm68k/reference/README.md) in Git for
offline Linux use. The manifest covers 140 files, including all 128 files
from disks 1–9. Archive integrity and extracted CRCs passed. Preserve
original byte order and line endings. Work on copies outside the reference
directory. Generated firmware remains reproducible with the commands above.

## First task for the Aeon port

Run the [Aeon host prototypes](aeon/README.md). The .NET 9 text console
ran on Windows. The native C console and tests passed under Debian WSL
with GCC, including address and undefined-behaviour sanitizers for tests.
Both demonstrated previous-input and name recall. The longer stars
conversation in the original proposal remains illustrative.

The only .NET console is `aeon/essential/Essential.csproj`. It compiles
the retained Animals sources and copies `aeon/baseline/data/`, including
five configuration files and 95 personality files. Verify the retained files with
`(cd aeon/baseline && sha256sum -c SHA256SUMS)`.

Verify the new speech-free .NET driver on native Linux. It compiles the
baseline engine with a bounded Srai handler. See the redirect regression
in the Aeon notes. Keep the upstream files unchanged.
The full personality exceeds the board's 1 MiB RAM. Compile a small subset
on the host as needed. Follow [the C experiment](os/languages.md) to add a
68000 entry stub, linker script and ROM I/O wrappers. CP/M can proceed
independently.

## First task for CP/M-68K

1. Build a small echo application using [the ROM contract](API.md).
   Load it manually at `$E00100` without `STARTUP.BIN`. Check serial I/O
   at 57600 8N1 and a clean return via TRAP 0. Then test FAT16 autostart
   and ENTER bypass. `SYS_Exit` re-enters `ready` and may run the file again.
   The current [startup read](code/rom.asm) passes an unlimited length.
   Bound that read before testing large OS payloads.
2. Produce a memory map and trace BDOS vector installation. The sample BIOS
   writes at `$08` and `$8C` and starts application memory at `$0B00`.
   All three addresses are ROM on this board. Resolve TRAP 2 and 3 dispatch,
   monitor recovery and the OS memory table in an emulator.
3. Follow the [bring-up plan](os/cpm68k/README.md) through a RAM disk,
   `A>`, `DIR`, test program and warm boot. Defer CompactFlash writes until
   partition bounds and 128-byte record updates are tested on disposable media.

Manufacturing remains on hold. The [KiCad 5 ERC](project-5/68000sbc.erc)
lists the X1/X2 output conflict and six warnings. The
[KiCad 5 DRC](project-5/68000sbc.rpt) lists 13 courtyard overlaps and
zero unconnected pads. Keep the [fabrication draft](fabrication/production-draft/)
for reference. Its checks do not qualify the frozen source.
