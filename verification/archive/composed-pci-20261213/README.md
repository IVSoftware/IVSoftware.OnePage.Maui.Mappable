# Retired composed PCI prototype

Retired before the first MAUI Mappable publication at the maintainer's direction,
December 13, 2026. Only the old test fixtures used this separate composed-helper
path. The canonical opmaui scaffold uses Extensions.cs and the portable peer's
shared authority dictionary instead.

The five production prototype sources and all eleven bench sources were moved
here as text without modification; preservation.json records their SHA256 hashes.
The old project declaration and README are retained. These files are not compiled
or included in the NuGet package. The unchanged legacy assertions and snapshots
remain historical witnesses, not tests of the current canonical scaffold.

Before retirement the migrated legacy bench compiled cleanly but ran 5/12 cases
successfully. Its failure log and TRX remain under
../../results/standalone-pci-20261213/. The active Nemesis project now expands the
actual canonical snippets and links the real Extensions.cs.