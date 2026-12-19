# From the monitor ROM to CP/M-68K 1.3

**Keep the monitor in EEPROM and load CP/M into RAM from CompactFlash.**
This lets us replace the operating system during development and keep
ENTER at reset as a recovery path. The monitor needs new vector handling
before the standard CP/M calls can work. None of the supplied CP/M images
is ready to flash on this board.

## Files to open first

| Local reference | What to look for |
| --- | --- |
| [System Guide PDF](system-guide.pdf) | BIOS entry points, memory regions, disk parameters and sample BIOS in Appendix B |
| [Version 1.3 release notes](DISK1/README.TXT) | Changes since the earlier manuals |
| [BIOSA.S](DISK7/BIOSA.S) and [BIOS.C](DISK7/BIOS.C) | Entry, trap installation, memory discovery and device routines to replace |
| [NORMBIOS.SUB](DISK7/NORMBIOS.SUB) | Original C BIOS build sequence |
| [LCPM.SUB](DISK8/LCPM.SUB) and [RELCPM.SUB](DISK8/RELCPM.SUB) | Link the system library with a BIOS and relocate the result |
| [CPM15000.MAP](DISK8/CPM15000.MAP) | Example symbol addresses for checking a replacement link map |
| [BOOTER.S](DISK7/BOOTER.S) and [MAKELDR.SUB](DISK8/MAKELDR.SUB) | Original disk bootstrap and loader dependencies |
| [Emulator BIOS](emubios.s) | Short alternative implementation. Replace its emulator-specific TRAP 15 calls and vector writes. |

The PostScript manuals cover the [system](SYS68K-M.PS),
[programming interface](PG68K-M.PS), [C language](C68K-M.PS)
and [user commands](UG68K-M.PS). Some original text files have CP/M
end-of-file markers and padding, so editors may identify them as binary.

## Three separate build products

1. **Monitor EEPROMs.** From the repository root, `make rom` builds
   [rom.asm](../../../code/rom.asm) using vasm and produces `code/rom.bin`
   (64 KiB). The [splitter](../../../tools/split_68k_rom.py) writes
   `code/rom-u.bin` for even addresses, D15–D8, and `code/rom-l.bin`
   for odd addresses, D7–D0. Each is 32 KiB. This builds the current
   monitor only. Verify each half against the programmer readback.
2. **Board loader.** Build a flat 68000 program for `$E00100` and place
   it in the first FAT16 partition as `STARTUP.BIN`. For the first test,
   bundle the relocated OS payload with the loader. Validate the payload
   bounds, copy the loadable segments to their linked addresses, initialize
   BSS and stacks, install the dispatch targets and enter the cold start.
   Inspect the executable header before choosing how to extract segments.
   Renaming a supplied `CPM.SYS` would skip these steps.
3. **CP/M system and board BIOS.** Reproduce the original link in a
   CP/M-68K environment first. [cpm68emu](https://github.com/kobolt/cpm68emu)
   is one candidate for running the historical tools. The distribution
   includes `DISK2/AS68.REL`, `DISK3/LO68.REL`, `DISK3/CLIB`,
   `DISK8/CPMLIB` and `DISK1/RELOC.REL`. The two original SUB files use
   the following commands, with `$1` supplied as the relocation base.

```text
lo68 -r -o cpm.rel -ucpm cpmlib biosa.o bios.o 0:clib
reloc -b$1 cpm.rel cpm.sys
```

Replace the sample BIOS objects with compatible board objects. Check
symbol names, calling conventions and object format before mixing tools.
The existing vasm flat-binary workflow alone does not perform this link.

## Porting checks before programming EEPROMs

- **Vectors.** The 68000 reads TRAP 2 and 3 vectors at `$88` and `$8C`.
  Both are in ROM. Add ROM dispatch stubs with writable targets, defaulting
  to the monitor. Change the BIOS installation in `BIOSA.S` and trace the
  BDOS startup in `CPMLIB` for direct vector writes. A ROM stub alone
  cannot redirect a write to address zero. Verify both calls and warm boot
  in an emulator with the board memory map before committing to a ROM.
- **Memory.** Remove the sample bus-error probe that writes to `$08`.
  The sample transient program area starts at `$0B00`, inside our ROM.
  Use the known RAM range `$E00000–$EFFFFF` from
  [memory.inc](../../../code/memory.inc). Reserve the first 256 bytes,
  map the loader, OS, stack and RAM disk, then publish only free contiguous
  RAM to CP/M. Check the link map for overlap and low-address assumptions.
- **Devices.** Implement status, input and output using the
  [UART definitions](../../../code/uart.inc). Start with a RAM disk
  and matching disk parameter block. Verify a directory listing, program
  execution and warm boot. Then implement bounded CompactFlash writes
  using the [card interface](../../../code/cfcard.inc) and follow the
  [disk tests](../README.md). Keep the FAT16 boot partition separate.

## Provenance and restoration

The repository includes the original archives, manuals and extracted disk
files for offline Linux development. Verify them with `sha256sum -c SHA256SUMS`
from this directory. Keep the originals unchanged and build in a separate
working directory. These sources document where the copies came from.

- [CP/M-68K 1.3 disk set](https://ftpmirror2.infania.net/sites/www.cpm.z80.de/download/68kv1_3.zip) contains nine directories.
- [S100 Computers System Guide](https://www.s100computers.com/Software%20Folder/CPM68K/CPM-68K_System_Guide.pdf) is saved as `system-guide.pdf`.
- The [manual archive](https://ftpmirror2.infania.net/sites/www.cpm.z80.de/manuals/) supplies `sys68k-m.zip`, `pg68k-m.zip`, `c68k-m.zip` and `ug68k-m.zip`.
- [Kjetil Erga's emulator BIOS](https://github.com/kobolt/cpm68emu/blob/master/emubios.s) is accompanied by its [MIT license](emubios-LICENSE.txt).

Use Info-ZIP UnZip for the older Shrink and Implode formats. Windows
`tar.exe` failed to decompress these entries during preparation.
Only if extracted files are missing, run these commands from this directory
in Git Bash or a Unix shell. The `-n` flag preserves existing files.

```sh
unzip -tq 68kv1_3.zip
unzip -n 68kv1_3.zip
for archive in *-m.zip; do unzip -n "$archive"; done
sha256sum -c SHA256SUMS
```

The [checksums](SHA256SUMS) record the downloaded copies for comparison
and are independent of the ZIP integrity tests. They are locally generated.
