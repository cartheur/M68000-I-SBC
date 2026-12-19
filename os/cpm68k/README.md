# CP/M-68K bring-up plan

Start with the [firmware files and build notes](reference/README.md).
The original CP/M-68K 1.3 distribution needs a board-specific port.

## 1. Prove the loader and console

Start with a manually loaded test application and no `STARTUP.BIN` on
the card. Follow the
[ROM application contract](../../API.md). Execution starts at `$E00100`
with the stack at `$F00000`. Reserve the first 256 bytes of RAM for the
monitor and plan space for the loader, OS, application and stack.
Print a banner, echo a character at 57600 baud, 8N1, and return to the
monitor. Then put the same binary on a test FAT16 card as `STARTUP.BIN`.
Expect it to relaunch on `TRAP #0` because `SYS_Exit` branches to `ready`.
Check that holding ENTER during reset bypasses the loader.

## 2. Resolve the trap conflict

The [ROM vector table](../../code/rom.asm) occupies address zero. Loading
an OS into RAM alone cannot change these entries.

| Instruction | Monitor | CP/M-68K |
| --- | --- | --- |
| `TRAP #2` | Output character | BDOS system call |
| `TRAP #3` | Output string | BIOS system call |

Prototype ROM stubs that dispatch through RAM pointers initialized to the
monitor handlers at reset. Install OS handlers only after loading the OS.
Audit monitor calls that can still run while CP/M is active. In particular,
the BIOS console must avoid calling back through the reassigned traps.
Check serial BREAK recovery and restore monitor handlers on exit.

## 3. Reach the command prompt

Implement console status, input and output. Use a small RAM disk with a
known directory and a test program to exercise disk services before writing
to CompactFlash. Load the command processor and BDOS, then verify that
`DIR` lists the expected files and the test program returns to `A>`.

## 4. Make files persistent

Use a dedicated partition on a disposable test card. Reject accesses outside
its bounds. The ROM exposes 512-byte sector reads. Add a write path and
map four 128-byte CP/M logical records to each physical sector. Preserve
the other records on partial writes. Test all four offsets, cross a sector
boundary, reboot and verify file contents and an unchanged FAT16 partition.

## 5. Develop on the Aeon

Bring up the [native C tools](../languages.md), compile a short program,
link it and run it from the prompt. Record the tool versions, free memory
and disk space needed to reproduce the build.

Keep loader sources under `boot/`, hardware routines under `bios/` and
memory maps and test logs under `docs/` as they are developed.

## Digital Research references

- [System Guide](https://bitsavers.computerhistory.org/pdf/digitalResearch/cpm-68k/CPM-68K_System_Guide_Jan83.pdf) covers the BIOS and disk layout.
- [Programmer's Guide](https://bitsavers.computerhistory.org/pdf/digitalResearch/cpm-68k/CPM-68K_Programmers_Guide_Jun83.pdf) describes the application interface.
