# Cairo Extension Samples
Example extensions for [Cairo Desktop Environment](https://cairodesktop.com). Cairo extensions should be installed to the `%localappdata%\Cairo Desktop\Extensions` directory.

## Publishing your own extension
Cairo's Extension Manager can install extensions from GitHub releases. See [Packaging extensions for the Extension Manager](docs/packaging.md) for how to name, build and release yours.

## Building
The samples use Cairo's source, which is a submodule. Clone this repository with `git clone --recursive`, or run `git submodule update --init` if you already have it.

## Places.ShellFolders
Adds additional shell folder locations to the Places menu.

### Usage
1. Update `ShellFolderExtension.cs` with folders to add to the menu.
2. Build the project.
3. Add `CairoExtensionSamples.ShellFolders.dll` to your Cairo `Extensions` directory. If you build and run with Visual Studio, this is done automatically.
4. Start (or restart) Cairo.

## Copy path
Adds a command to copy the path of a file or folder to the menu that opens when you right-click it on the desktop or in a stack.

### Usage
1. Add `CairoExtensionSamples.CopyPath.dll` to your Cairo `Extensions` directory. If you build and run with Visual Studio, this is done automatically.
2. Start (or restart) Cairo.
3. Right-click a file and choose "Copy path".

## Weather
A sample menu extra extension that shows the current weather and a 5-day forecast. Uses the [Open-Meteo](https://open-meteo.com) API, which doesn't need an API key.

### Usage
1. Add `CairoExtensionSamples.Weather.dll` to your Cairo `Extensions` directory. If you build and run with Visual Studio, this is done automatically.
2. Start (or restart) Cairo.
3. The weather menu will say "Weather location needed". Click this and choose Settings.
4. Search for your city, and select it from the list.
5. Close weather settings, and now there will be weather in your menu bar, updated every 15 minutes. Click it for more details.

## Widget
A sample floating window that loads with Cairo.

### Usage
1. Add `CairoExtensionSamples.Widget.dll` to your Cairo `Extensions` directory. If you build and run with Visual Studio, this is done automatically.
2. Start (or restart) Cairo.
