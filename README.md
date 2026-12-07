# NewAddin-Revit

An early Revit 2020 WPF add-in exercise (`WpfControlAddin`). It adds a `qmtran` ribbon tab with two simple commands: a hello message, and a placeholder "Get Element Id" command.

Bài tập add-in WPF sớm cho Revit 2020.

This is a cleaned copy of the original private `NewAddin` repository: source files only, without build output, Visual Studio user files, or the NuGet `packages` folder (which included Autodesk API DLLs).

## Requirements

- Autodesk Revit 2020
- .NET Framework 4.7.2
- The `Revit_All_Main_Versions_API_x64` 2020.0.1 NuGet package (see `packages.config`)

## Build

Restore the NuGet package into the `packages` folder (for example with NuGet Package Restore or Visual Studio), then build `WpfControlAddin.sln`.

The project references the Revit 2020 API from that package (`Copy Local` is typically false). Do not commit Autodesk DLLs.

## Install

1. Copy `WpfControlAddin.dll` to a folder of your choice.
2. Put `WpfControlAddin.addin` in `%ProgramData%\Autodesk\Revit\Addins\2020\` (or the matching Revit 2020 add-ins folder) and set `<Assembly>` to the full path of the DLL.
3. Start Revit 2020 and look for the `qmtran` tab.

## License

MIT
