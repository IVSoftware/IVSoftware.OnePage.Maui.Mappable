# IVSoftware.OnePage.Maui.Mappable 1.0.0-beta.1

- Pair `opmaui` with `opportable` from Portable.Mappable 1.0.0-rc.0 and
  Interface 1.0.0-rc.1. The generated native control forwards `Ready` to
  its retained portable peer. Reimport the snippets to refresh local copies.
- Use `opxbvp` to declare a two-way MAUI bindable property. Supply the CLR
  wrapper and any portable property exchange in the component partials.
- The package README walks through creating `OPStatusView` while keeping
  the application's binding context intact.

All 12 managed ContentView and Button checks passed with refreshed generated
fixtures and unchanged assertions. These checks cover peer retention, property
updates and attachment rejection. They run without platform handlers.
