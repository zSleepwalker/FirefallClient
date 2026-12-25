# Supplied client: inventory key lookup

These observations apply only to the supplied 40,197,848-byte
`FirefallClient.exe`, SHA-256
`e0e8448393ac1ce05be73e06f62dd70e3eff3404cc2e7aaf3f04c79dec0de235`.
It matches the previously recorded `.original` identity, not the paused
audit's pinned executable. Analysis is static and the sample was not run.

## Lookup and cursor behavior

The function at PE VA `0x7852A0` (REA/Ghidra Evidence
`ev_29a9f8b7694e533ce5bc57b7752e2d7d25ceecb0fd1ec8217c17027ec79f924a`)
saves the parser's pointer at `+4`, obtains a candidate token, requires a
colon, and compares the candidate with the requested key byte by byte,
case-sensitively through the terminating NUL. A match returns true in the low
return byte with the cursor after the colon. For a nonmatch it invokes the
value-skip helper and tries the next candidate. When token extraction returns
null, the normal false-return path restores the saved cursor; an exception
does not pass through that restoration. This describes this lookup's static
flow, not every caller or the validity of arbitrary input.

The colon helper at `0x16E6FC0` skips spaces, tabs, CR, LF and commas before
requiring `:`. With the lookup's second argument of zero, an unexpected
character or reaching the end takes an exception path (Evidence
`ev_cf8ebf8d37c6430c50c17646492e0c79e9a1a2c620ca7201a2c33627e37c2098`).
Thus comma skipping also applies between a candidate key and its colon.

## Token storage and unmatched values

With the lookup's arguments, token extraction at `0x16E7240` accepts either
single or double quotes and decodes quoted token bytes in place when no
destination buffer is supplied. For a closing quote, it writes a terminating
NUL at the decoded end and advances the parser cursor past that quote. It also
recognizes raw tokens through a separate branch. The initial separator scan accepts the
same five bytes listed above. Restoring the cursor on a normal lookup miss
does not undo those earlier in-place writes. REA Evidence
`ev_f7d9cd7396b16a410c777ab66e7925865e1745581eb060ef700c0f61ba1b697f`.
Exact malformed-input, escape and buffer-boundary behavior needs further
bounded analysis; these observations do not establish JSON compliance.

The unmatched-value helper at `0x16E6F50` branches on the next value:
arrays are traversed recursively, object handling is delegated to other
helpers, and the remaining branch invokes token extraction (Evidence
`ev_a5b4f6c308cec3a22d660785827435d12138e0fd24f63034520d22ceccde4f4c`).
Object semantics, malformed structures and runtime effects remain unknown.

Session Evidence files are `files/client-inventory-token-lookup.json`,
`files/client-token-helper.json`, `files/client-token-delimiter.json`, and
`files/client-token-skip.json`.
