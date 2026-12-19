# Animals engine and personality data

[Essential](../essential/Essential.csproj) compiles the [engine](animals/Core/Aeon.cs)
and copies [data](data/) to its build output. The folder is lowercase
`animals`. The C# namespace remains `Cartheur.Animals`.

The upstream source was `aiventure-aeon/rhodo/sdk` at revision
`e6eb743ca7d4cfdb3e3eb8cd5e25446ec907ab8b`. The retained files include
five configuration files, 95 personality files, data, reductions, updates
and empty log templates. The [license](LICENSE) and [upstream notes](UPSTREAM.md)
come from the source repository root.

The old Windows speech console and its project files have been removed.
Essential supplies a [bounded Srai handler](../essential/Srai.cs) in place
of the original. See the [run instructions](../README.md).

From this directory, run `sha256sum -c SHA256SUMS` to verify the retained
files against the original hashes.
