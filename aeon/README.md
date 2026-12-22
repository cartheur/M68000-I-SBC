# Essential Aeon for the M68k-I-SBC

## Run the two host prototypes

From the repository root, start the text-only Rhodo console with the .NET 9 SDK.

```sh
dotnet run --project aeon/essential
```

This loads the [baseline](baseline/README.md) data and engine without speech.
The Windows test reported 118,575 categories. Responses can vary by design.
Set `AEON_TRACE=1` to print
redirects to standard error, including conversation text.

For the small C version on Linux, use a C99 compiler.

```sh
cc -std=c99 -Os -Wall -Wextra aeon/native/aeon.c aeon/native/console.c -o /tmp/essential-aeon
cc -std=c99 -Wall -Wextra aeon/native/aeon.c aeon/native/test.c -o /tmp/essential-tests
/tmp/essential-tests
/tmp/essential-aeon
```

Try these lines in either console.

```text
Hello
My name is Alex
What did I just say?
What is my name?
/quit
```

Both should recall the introduction and then Alex. The C engine implements
a small fixed set of greetings, identity questions, name changes and recall.
It stores the last input and name in RAM, accepts printable ASCII and uses
a fallback for other inputs. It does not load XML. Only the host adapter
uses standard I/O. The 68000 adapter and board tests are still pending.

### Redirect regression

The original `_ JUST *` reduction transformed the recall question into
`sayWhat did I`. The random fallback could then select
[`INQUIRY GENDER`](baseline/data/personality/rhodo/inquiry.aeon#L34).
The default `*` disappeared during normalization, sending the same query
back into the matcher until stack overflow. The new console routes that
question to `WHAT DID I SAY`, uses the existing `UNKNOWN` gender branch,
and bounds nested redirects at 16 in [Srai.cs](essential/Srai.cs).
Test `INQUIRY GENDER` directly to verify it reaches the question in the
personality. Other wildcard reductions remain unmodified.

## Original design

**Proposal** · Run a small, conversational Aeon entirely on the 12 MHz
68HC000. Use the [Essential console](essential/Program.cs) and [personality](baseline/README.md)
as the behavioural reference. A terminal supplies text and displays replies.
The board selects the reply, remembers the conversation and holds the
personality data in its own memory.

## What makes this an Aeon?

The first demonstration should show that the same words have different
meanings depending on what Aeon just said. For example, this proposed test
personality asks a question and remembers the answer.

```text
You> Yes
Aeon> What are you saying yes to?
You> Hello
Aeon> Hello. Would you like to talk about the stars?
You> Yes
Aeon> Which star would you like to talk about?
You> Sirius
Aeon> Let's talk about Sirius.
You> What were we talking about?
Aeon> Sirius.
```

These are illustrative lines. Before implementing rules, run a small,
deterministic personality through the console and save its actual exchanges
as test cases. Keep the inputs, expected replies and initial state together.
Include a fresh session where the same follow-up has no prior context.

## Start from the console

The [C# console](essential/Program.cs) creates a request for each turn,
calls [Chat](baseline/animals/Core/Aeon.cs) and prints the result.
The engine uses the input, last output and topic when matching rules.

| Console responsibility | First native C version |
| --- | --- |
| Load settings and personality | Embed a small reviewed table of rules and reply strings. |
| Create a request | Accept one ASCII sentence per line. Preserve original text and normalize a copy for matching. |
| Find a response | Match input, previous reply and topic. Prefer the most specific applicable rule. Resolve ties by table order. |
| Render a result | Support literal replies and one bounded substitution for a remembered value. Use a defined fallback for unknown input. |
| Update the user | Retain the last reply, current topic and one named value for the session. Commit changes only after the reply fits. |

Start with hand-checked rules from the reference test personality. Later,
convert a subset of Rhodo on the host and report unsupported tags and
ambiguous matches. Keep XML processing off the board. Speech, idle timers,
multiple users, learning and persistent memory are outside the first release.

## Application structure

Keep the conversation engine independent of the console and operating system.
The proposed interface allows one test runner to exercise several sessions.

```c
void aeon_init(struct aeon_session *session);
enum aeon_status aeon_turn(struct aeon_session *session,
                           const char *input, char *reply, size_t capacity);
```

- `src/` holds normalization, rule selection, rendering and session state.
- `personality/` holds the test rules and expected vocabulary.
- `platform/` supplies host, ROM and eventually CP/M console adapters.
- `tests/` replays the reference conversations and checks state after each turn.

Use fixed buffers and a linear rule scan initially. Allow 127 input bytes
and 255 output bytes plus terminators. Drain an overlong line, report it
and leave the session unchanged. Ignore empty lines. Recognize `aeon quit`
in the console adapter. Restarting clears all session memory.

## Build and acceptance plan

1. **Capture the reference.** Record the console revision, library version
   and personality with each transcript. Disable speech and variable replies
   for these tests. Include greetings, ambiguous follow-ups, topic changes,
   missing context and unknown words.
2. **Prove the C engine on a host.** Replay each transcript and compare
   replies line by line. Test two independent sessions, a reset, input at
   and beyond the limit, and insufficient output space.
3. **Run on the board.** Follow the [C startup plan](../os/languages.md).
   Load the flat binary at `$E00100` and use the [ROM API](../API.md)
   for serial input and output at 57600 8N1. Launch manually for the first
   test. Use only a serial terminal during the conversation.
4. **Measure and decide.** Replay the same cases on the board. Record image
   size, static RAM, peak stack use and time from end of input to first
   output byte. Aim for 64 KiB total RAM for the initial demonstration,
   including loaded code, rules and stack. This is a design target to
   measure against the available 1 MiB.

The first release is complete when both builds reproduce the agreed test
conversations, rejected input leaves memory intact and quitting returns
to the monitor. A [CP/M-68K port](../os/cpm68k/README.md) can later add
personality files and saved sessions without changing the engine.

For the hardware-gated implementation sequence, CompactFlash packaging, and
the later CF-backed personality approach, see the
[Rhodo Essential development plan](RHODO-ESSENTIAL-DEVELOPMENT-PLAN.md).
