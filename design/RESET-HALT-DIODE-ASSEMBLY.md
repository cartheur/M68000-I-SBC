# Reset and halt diode selection

## Current assembly strategy

All capacitors and IC sockets, including the SDIP CPU adapter card, have been
soldered. R1 is installed as 10 kohm, 1%. No ICs have been plugged into their
sockets. Five SC16C550BIN40 UARTs have been ordered for the socketed 12 MHz
starting configuration; the oscillator may later be changed with power off,
subject to the clock and timing checks in [timing-choice.md](../timing-choice.md).
Fit only one oscillator, using X2 and leaving X1 empty.

Continue soldering the other planned components, but leave **D1, D2, D6, and
R7 unpopulated**. D1 and D2 await known suitable low-drop diodes; a 1N5817 is
a candidate, not yet qualified. The unidentified glass diodes are set aside.
D6 is the red HALT LED. R7 was originally planned as 600 ohm for brightness;
6.8 kohm is a proposed starting value to reduce the HALT load, with actual
brightness and voltages still to be checked. Do not fit either until this
choice is resolved.

After completing the held positions, inspect solder joints and polarity,
check for supply shorts with power off, and verify supply voltage with a
current-limited supply before inserting ICs. Measure /RESET and /HALT and
check CPU-driven HALT during bring-up, as described below. The separate
[manufacturing hold](../fabrication/production-draft/MFG-READINESS.md) and
its DRC/parity findings remain to be reviewed for the physical board.

## Decision status

D1 and D2 need a documented low forward voltage at their actual currents,
adequate reverse-voltage and leakage specifications, and a suitable physical
fit. The schematic specifies 1N5817; it is a candidate, not yet a proven
worst-case solution. A 1N4148 has a higher forward drop and must not be
assumed suitable just because the older BOM listed it. The unconfirmed glass
diodes measured about 0.260 V forward and OL reversed on a multimeter; these
readings do not establish their identity, current-dependent voltage, or reverse
leakage at the operating voltage and temperature.

The original 600 ohm HALT LED resistor choice creates an unresolved load
issue; 6.8 kohm is now under consideration. Neither the diode nor the
complete reset/halt circuit is signed off by these estimates.

## Follow-up check: proposed R7 = 6.8 kohm

R1 is installed as 10 kohm, 1%. R7 = 6.8 kohm is a proposed value, not
confirmed installed. Assume R7 and R2 are 5%, VCC does not exceed 5.25 V,
and the diode, LED and U2 voltage drops are zero for an intentionally
conservative current estimate. Excluding input leakage and external loads:

    I_D1 <= 5.25 V / 9.5 kohm = 0.553 mA
    I_D2 <= 5.25 V / 9.9 kohm + 5.25 V / 6.46 kohm
         = 0.530 + 0.813 = 1.343 mA
    I_U2 <= 0.553 + 1.343 = 1.896 mA

This is below the 4 mA test condition for the TI SN74HC14 output-low bound,
before allowing for other loads and leakage. For that specific U2, the
datasheet gives VOL <= 0.33 V at 4.5 V supply and 4 mA over -40 to 85 C.
It is a conservative reference for this lower estimated current, provided
the actual supply and device meet the datasheet conditions. It is not a
measured board voltage.

The onsemi 1N5817 datasheet specifies VF <= 0.32 V at 100 mA and 25 C lead
temperature, not at these actual currents or over the full temperature range.
Using the normal monotonic forward characteristic, a current below 100 mA
at that temperature gives a conservative 25 C comparison:

    V_CPU_LOW <= 0.33 + 0.32 = 0.65 V
    Margin to CPU VIL(max) = 0.80 - 0.65 = 0.15 V

This is a conditional, room-temperature bound for a known onsemi 1N5817 and
the cited TI output specification, not a full-temperature sign-off. Confirm
the actual U2 manufacturer, supply range, all loads, and the diode's
temperature-dependent maximum VF. Check the diode's reverse leakage for
the two bidirectional CPU signals as well. A graph of typical leakage, or the
1 mA maximum specified at 20 V and 25 C, does not establish a useful maximum
at the actual reverse voltage. A low-leakage Schottky with suitable guaranteed
forward and reverse data may be preferable. See the [onsemi 1N5817
datasheet](https://www.onsemi.com/pdf/datasheet/1n5817-d.pdf).

The /RESET node also feeds U2 pin 1, whose negative-going switching threshold
must be crossed to assert the inverted UART RESET. For the TI SN74HC14 the
minimum negative threshold at 4.5 V is 0.9 V, so 0.65 V is below that limit
under the same conditional assumptions. The UART sees U2 pin 2, not the
diode node directly; verify the installed UART's RESET input limit and the
U2 output-high voltage under its load. J4 and J6 can add external loads.

For an unknown glass diode, 0.260 V on a multimeter does not supply a
guaranteed VF at either circuit current or across temperature. For the
1N4148, the cited Vishay datasheet gives VF <= 1 V at 10 mA and 25 C; that
alone does not demonstrate VF <= 0.47 V, the remaining budget after the
0.33 V U2 reference. Neither is qualified by these calculations. Complete
the independent CPU-driven HALT and bench checks below as well.

## Circuit and limits

In [68000sbc.sch](../project-5/68000sbc.sch), U2 pin 4 pulls both active-low signals down through separate
diodes: D1 to /RESET and D2 to /HALT. R2 and R1 respectively pull those signals
up through 10 kohm. D6 and R7 form another branch from VCC to /HALT. The CPU
can itself pull /HALT low, independently of the reset output. /RESET also
drives other devices and a 74HC14 input; those loads must be checked too.

For the Toshiba TMP68HC000, the specified maximum input-low voltage is 0.8 V;
its HALT output-low specification is at 1.6 mA sink current, with 0.5 V maximum.
See [Toshiba datasheet](../datasheets/TMP68HC000X.pdf), DC characteristics.
The actual CPU, supply range, and operating conditions must match that data.

For TI's SN74HC14, at VCC = 4.5 V and IOL = 4 mA, VOL is typically 0.17 V
and at most 0.33 V over -40 to 85 C. These are specifications at the stated
test conditions, not bounds at all currents. The 4 mA is a logic-level test
condition, not an absolute current limit. Other manufacturers' 74HC14 parts
may differ. See [TI SN74HC14 datasheet](../datasheets/sn74hc14.pdf) and the
[current TI datasheet](https://www.ti.com/lit/ds/symlink/sn74hc14.pdf).

For either CPU input, the core condition while reset is asserted is:

    V_CPU_LOW = V_U2_OUTPUT_LOW + V_DIODE_FORWARD <= 0.8 V

It must hold at the actual diode current, supply and temperature extremes,
with allowance for tolerances and noise. The 74HC14 input on /RESET has its
own Schmitt-trigger thresholds; all other reset loads also need their own
input limits checked.

## Illustrative reset-current calculation

The following is an operating example, not a worst-case guarantee. Assume
5.0 V supply, R1 = R2 = 10 kohm, R7 = 600 ohm, a 2.0 V red LED drop,
U2 output at 0.17 V and each diode at 0.26 V. The diode and output voltages
are assumed for illustration; they are not established at these currents.
Ignore leakage and other loads in this first estimate.

    V_RESET = V_HALT = 0.17 + 0.26 = 0.43 V
    I_R2 = (5.00 - 0.43) / 10000 = 0.457 mA
    I_R1 = (5.00 - 0.43) / 10000 = 0.457 mA
    I_LED = (5.00 - 2.00 - 0.43) / 600 = 4.283 mA
    I_D1 = I_R2 = 0.457 mA
    I_D2 = I_R1 + I_LED = 4.740 mA
    I_U2 = I_D1 + I_D2 = 5.197 mA

Thus the HALT LED branch is material, and the total exceeds the 4 mA test
point cited above. The assumed 0.17 V output at about 5.2 mA is not guaranteed
by that test point, so the 0.43 V result is not a guaranteed result. The red
LED's actual forward voltage, resistor tolerance, supply, diode drops, CPU
input currents, and other reset loads can change these currents.

For comparison only, retaining the same assumptions but using a 0.67 V drop
for each diode gives 0.84 V on both signals, about 3.60 mA through the LED,
0.416 mA through each pull-up and 4.43 mA total into U2. This would exceed
the CPU's 0.8 V input-low limit. The user's meter reading of 0.67 V for a
1N4148 is not a guaranteed forward voltage at these two different circuit
currents, so this illustration neither proves failure nor qualifies the part.

## CPU-driven HALT

When U2 is high and the CPU asserts HALT, the CPU must sink R1 and the LED
branch. At 5.0 V, assuming a 2.0 V LED drop and 0.5 V at /HALT:

    I_R1 = (5.00 - 0.50) / 10000 = 0.45 mA
    I_LED = (5.00 - 2.00 - 0.50) / 600 = 4.17 mA
    I_CPU = 4.62 mA, excluding leakage and other loads

This exceeds the 1.6 mA condition at which the CPU's 0.5 V maximum output
low is specified; it does not by itself establish an absolute current-limit
violation. It does mean that voltage cannot be guaranteed from that output
specification at this load. D2's low forward drop does not remove this direct
CPU load. A higher R7 or a separate LED driver may be needed, subject to a
brightness and circuit review.

## Selection and verification

1. Record the exact CPU, U2, diode, red LED and resistor part numbers,
   tolerances, operating temperature, and measured supply range. Check all
   /RESET and /HALT loads, including CPU output limits and reverse leakage.
2. Calculate worst-case currents and voltages together: use diode forward
   bounds at D1 and D2's separate currents and the U2 output-low bound at the
   combined current. Check each receiver's low and high input thresholds,
   noise margin, and the CPU's own HALT output at the LED load. A graph of
   typical values or a multimeter diode-test reading is not a guaranteed bound.
3. Check diode reverse leakage at the real reverse voltage and temperature:
   when one line is asserted while U2's output is high, leakage must not keep
   that line above a valid low level. Check the diode's body and lead spacing
   against the actual DO-35 PCB footprint.
4. On the assembled board, use a scope or suitable meter referenced to board
   ground to record VCC, U2 pin 4, /RESET and /HALT while reset is asserted;
   verify startup and reset pulse timing. Separately exercise CPU-driven HALT
   and record /HALT and LED behaviour. Test relevant supply and temperature
   conditions. Measured success on one unit does not replace worst-case limits.

Do not treat the illustrative 0.8 V threshold as a desired test reading: a
practical design needs margin below every applicable receiver limit.
