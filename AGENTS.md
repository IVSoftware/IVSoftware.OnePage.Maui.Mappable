# MAUI Mappable agent guidance

The maintained `IVSoftware.OnePage.Maui.Mappable` library is read-only for
agents unless the maintainer explicitly approves the specific write. Show
the proposed edit and its purpose before making it. This applies to new
files, helpers, partial declarations, moves, deletions, project files,
packaged snippets and changes to the public API. Include proposed public
signatures in the request. A consumer ticket or tool approval does not
grant permission to change the library.

Check `[Agent(...)]` on the affected declarations, including enclosing types
and other parts of partial types. Follow the same rules as Portable.Mappable.

- `ExplicitlyNotApproved` means preserve the code and report the blocker.
- `AskForApproval` requires explicit maintainer approval of the exact edit.
- `ApprovedForNonCriticalChanges` permits routine decisions within an
  approved write. Critical safety or security changes require explicit approval.

The library rule includes unannotated code. Do not bypass it by placing
implementation in a new file or another project. Read-only investigation
and ordinary build and test outputs remain subject to the standing workflow.
Consult [the MAUI field guide](AGENT.README.md) for implementation conventions.
