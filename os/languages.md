# Programming languages on the Aeon

**Yes, the Aeon can run C programs.** We can compile on a host and load
68000 machine code through the ROM. Once CP/M-68K is running, we can also
try compiling directly on the board. Both C paths still need board testing.

## What can we try?

| Language | Where the tools run | Evidence and next experiment |
| --- | --- | --- |
| 68000 assembly | Host, then ROM loader | The repository includes vasm and [FizzBuzz](../code/fizzbuzz.asm). Build with `make firmware` from the repository root. |
| C | Host, then ROM loader | Build a freestanding 68000 binary and call the ROM through assembly wrappers. |
| Tiny BASIC | Interpreter on the Aeon | Adapt [Gordon Brandly's MC68000 Tiny BASIC](https://www.tuhs.org/Usenet/comp.sources.unix/1985-February/004963.html) to the assembler, memory map and serial console. Try entering a program at the terminal. |
| C and assembly | CP/M-68K | Test Digital Research's compiler, AS68 assembler and LO68 linker on the board. |
| Forth | CP/M-68K | The [software archive](https://www.cpm.z80.de/binary.html) lists a Forth-83 system. Test interactive definitions and saving source to disk. |
| Pascal | CP/M-68K | The same archive lists Pascal/MT+ 3.3 from a demo distribution. Check its limitations before relying on it. |

Look for **CP/M-68K** releases specifically. Ordinary CP/M-80 programs
contain 8080 or Z80 instructions. They require emulation or a source port.

## First C experiment with the ROM

Use a bare-metal m68k cross-compiler targeting the original 68000
(`-m68000 -ffreestanding` with GCC). Start with this test.

```c
extern void rom_putchar(int ch);

int main(void)
{
    const char *s = "Hello, Aeon!\r\n";
    while (*s)
        rom_putchar(*s++);
    return 0;
}
```

1. Link the entry stub first at `$E00100`. Include initialized data in the
   image, clear uninitialized storage, call `main` and use `TRAP #0` on return.
2. Implement `rom_putchar` in assembly using the compiler's calling convention.
   Pass the character in D0 to [OutChar](../API.md) via `TRAP #2`.
3. Export a flat binary and launch it manually from the monitor. Verify the
   greeting and return to the shell before trying automatic startup.

The snippet needs the stub, wrapper and linker script described above.
Standard library functions such as `printf` would also need runtime support.

## Compiling C under CP/M-68K

Use the [Digital Research C Language Programming Guide](https://www.bitsavers.org/pdf/digitalResearch/cpm-68k/CPM-68K_C_Programming_Guide_Jun83.pdf),
especially Appendix B. The historical toolchain preprocesses C, compiles
through C068 and C168, assembles with AS68 and links with LO68. Start with
a small program in the compiler's historical C dialect. Check the address
model carefully because Aeon RAM is high in the address space.

For this build use the CP/M runtime for console and file I/O. Under CP/M
`TRAP #2` calls BDOS, so the monitor wrapper above would call the wrong service.
