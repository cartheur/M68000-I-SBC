# SDIP-64 to DIP-64 CPU adapter

Only SDIP-64 68000 processors were available for this build. The
[two-layer converter](two-layer/README.md) lets us use them at U3
without changing the [KiCad 5 mainboard](../project-5/68000sbc.pro).
It routes each SDIP pin to the same numbered DIP pin. Verify the actual
CPU pinout and speed grade against the [Toshiba data sheet](../datasheets/TMP68HC000X.pdf).

The CPU socket uses 1.778 mm pitch and 19.05 mm row spacing. The host
headers use 2.54 mm pitch and 22.86 mm row spacing. Check pin 1 on both
sides and follow the [physical checks](two-layer/README.md#preproduction-status)
before powering the assembly.

- [Routed converter PCB](two-layer/SDIP64-to-DIP64-two-layer.kicad_pcb)
- [Preproduction DRC report](two-layer/final-preproduction-drc.rpt)
- [Fabrication archive](two-layer/SDIP64-to-DIP64.zip)
- [Mainboard clock options](../timing-choice.md)

### Specifications

| Specification | TMP68HC000N-16 |
|---|---|
| Processor | 16-bit microprocessor |
| Maximum clock frequency | 16.67 MHz |
| Address bus | 23-bit |
| External data bus | 16-bit |
| Package | 64-pin plastic SDIP, through-hole |
| Package width | 19.05 mm |
| Package length | 57.5 mm |
| Terminal pitch | 1.778 mm |
| Maximum seated height | 5 mm |
| Supply voltage | 4.75–5.25 V; nominal 5 V |
| Maximum supply current | 50 mA |
| Status | Discontinued / obsolete |
