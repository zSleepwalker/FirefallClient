# Console command parsing and diagnostics

The parser at raw `0xE89C50` first checks global VA `0x1E49A59`. When clear,
it looks up variables through console slot `+0x50`; a match invokes callback
field `+0x1C`. Otherwise command lookup uses slot `+0x4C`. Single-token
dispatch invokes slot `+0x38` at `0xE89DE1`; multi-token dispatch invokes
slot `+0x98` at `0xE89E1A` with parsed arguments. Neither dispatch call is
guarded by console byte `+5`.

On failed command lookup, a leading `':'` suppresses the diagnostic call at
`0xE89E53..0xE89E6A`; otherwise its helper applies the emission gates. The
format at VA `0x1BE26D4` (raw `0x17E12D4`) is `Unknown command "%s"`. The
alternate branch selected when global VA `0x1E49A59` is set bypasses lookup
and formats token 0, later tokens with `" %s"` at VA `0x1BE26EC` (raw
`0x17E12EC`), then a CR-only string. The exact first-token format/argument
forwarding and `PrintConfig` mode lifetime remain unresolved; do not assume
literal-string escaping.

The parser returns consumed input length; caller raw `0xE89EC0` separately
updates `_` through console slot `+0x98` when the statement value changes.
`ExecSkip` remains a distinct dispatch-bypass mechanism. These are static
control-flow and PE-string observations, not runtime behavior.
