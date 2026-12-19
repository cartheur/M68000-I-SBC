# Operating systems for the Aeon

**CP/M-68K is the proposed first OS.** The first milestone is an `A>` prompt
over serial. The longer-term goal is to edit, compile, link and run a C
program entirely on the Aeon. No OS port has been tested on this board yet.

## What can CP/M offer the Aeon?

The [existing ROM](../README.md) already loads applications and provides
serial I/O. CP/M-68K would add a command processor, writable files and
standard services for native 68000 applications. A board-specific BIOS
would handle the UART and CompactFlash hardware. That would let programs
use the same file and console calls across different CP/M-68K machines.

The board has a 12 MHz 68HC000, 1 MiB of RAM, 64 KiB of ROM, a 16550 UART,
CompactFlash and an optional real-time clock. A serial console fits the
hardware as built. The main integration questions are how to dispatch
system calls and how to write files safely.

## Boot and recovery

Keep the ROM monitor available. The current firmware loads `STARTUP.BIN`
from the root of the first FAT16 partition unless ENTER is held at reset.
Use that file for the OS loader and keep the CP/M filesystem separate.
Holding ENTER should still reach the monitor if the OS fails to start.

See the [CP/M-68K bring-up plan](cpm68k/README.md) and
[programming language options](languages.md).

## Other directions

| Candidate | Reason to explore it | First question |
| --- | --- | --- |
| EmuTOS | Atari-style graphical desktop | What display, input and board support would we need? |
| FreeRTOS | Real-time control and concurrent tasks | Can we implement a 68000 context switch and timer tick on this board? |
| uClinux | Unix-like tools | Can a suitable no-MMU kernel and user programs fit in 1 MiB? |
| Aeon OS | Design our own system around the ROM API | Which services would our first applications need beyond the monitor? |

These are research options. Add a directory for each as experiments begin.

## How can we run cartheur/aeon on this SBC?

The [Essential Aeon proposal](../aeon/README.md) uses the existing console
as the reference for a native C application.

The [Aeon application](https://github.com/cartheur/aeon) is written in C#.
The [Essential .NET 9 console](../aeon/essential/Program.cs) uses the
[Animals library and Rhodo personality](../aeon/baseline/README.md) without speech.
Neither the monitor nor CP/M-68K provides the runtime for that executable.

Two experiments would answer different questions.

1. **Can the board interact with the existing Aeon?** Run Aeon with its
   personality files on a host. Connect a small 68000 client over serial
   to a host adapter that exchanges one line of text per request and reply.
   The host still performs the conversation processing.
2. **Can Aeon operate independently on the board?** Start with a text-only
   C prototype. Port one conversation rule and retain the previous reply
   in RAM. Compare a short two-turn exchange against the host version,
   disconnect the host application and repeat from a serial terminal.
   Measure code and RAM usage before expanding the personality data.

The second experiment needs the relevant behavior from the Animals library
or a specification of it. A small demonstration would establish feasibility
for that behavior alone. CP/M would help with storing personality and session
files, but the first in-memory experiment can use the ROM directly.

