# Packaging extensions for the Extension Manager

Cairo's Extension Manager installs and updates extensions from GitHub releases. This guide covers how to name, build and release an extension so that it can be found and installed.

It applies to versions of Cairo that include the Extension Manager. In older versions, users copy your files to `%localappdata%\Cairo Desktop\Extensions` themselves.

## Checklist

- [ ] The repository is public.
- [ ] The extension's assembly has a unique name, such as `Contoso.Widget`.
- [ ] There is a .zip for each target framework, named `<assembly name>-<target framework>.zip`, with no version number.
- [ ] Each .zip contains your .dll and any dependencies that Cairo doesn't include, with no folders.
- [ ] The files are attached to a published release that is marked as the latest, and is not a draft or pre-release.
- [ ] Every release contains all of the repository's extensions.
- [ ] Your README tells users what to enter, such as `contoso/cairo-widget`.

## How extensions are found

There is no central list of extensions. The user enters your repository as `owner/name`, or pastes a link to any page in it. Cairo then:

1. Gets the repository's **latest release**. Drafts, pre-releases and older releases are never used.
2. Looks for extensions in the files attached to the release, using **only the file names**. Files that don't fit the rules below are ignored, as is the source code that GitHub adds.
3. Chooses the best build of each extension for the version of .NET that Cairo is running on.
4. If there is more than one extension, asks the user which to install.

## File names

```
Contoso.Widget-net6.0-windows.zip
└─ name ─────┘ └─ target ───┘
```

**Name** must match the file name of your extension's main .dll. It is also how Cairo identifies the extension:

- Make it unique. Installing an extension replaces any other with the same name, even one from a different repository.
- Don't change it. Users who have the old name won't be offered updates.
- Don't use the name of an assembly that Cairo includes, such as `CairoDesktop.MenuBar`.

**Target** is the target framework that the .zip was built for. A .zip in a release is ignored if this is missing or isn't at the end of the name.

| File in release | Result |
|---|---|
| `Contoso.Widget-net6.0-windows.zip` | Found |
| `Contoso.Widget-net6.0-windows10.0.19041.0.zip` | Found |
| `Contoso.Widget-net480.zip` or `Contoso.Widget-net48.zip` | Found |
| `Contoso.Widget.dll` | Found, but only used if no build with a compatible target is available. Cairo can't tell whether it will load, so include the target. |
| `Contoso.Widget.zip` | Ignored: no target |
| `Contoso.Widget-net6.0-windows-x64.zip` | Ignored: the target isn't at the end |
| `Contoso.Widget-netstandard2.0.zip` | Ignored: .NET Standard isn't a supported target |
| `Contoso.Widget-1.2.0-net6.0-windows.zip` | **Wrong name.** This is an extension called `Contoso.Widget-1.2.0`, so it will never be updated. The version belongs in the release's tag. |

## Target frameworks

| Cairo installer | Runs on | Builds it can use, best first |
|---|---|---|
| 64-bit, 32-bit | .NET 6 | `net6.0-windows` |
| ARM64 | .NET 10 | `net10.0-windows`, then older ones such as `net6.0-windows` |
| 64-bit and 32-bit for .NET Framework 4.8 | .NET Framework 4.8 | `net480`, then older ones such as `net471` |

Build for **`net6.0-windows` and `net480`** to support every version of Cairo. Add `net10.0-windows` if you need something from it. If you only build for `net10.0-windows`, most users can't install your extension.

Use the `AnyCPU` platform. File names can't specify a processor architecture, so each build has to work on all of them.

## Contents of the .zip

- **Your main .dll**, with the same name as the .zip.
- **Dependencies that Cairo doesn't include**, if you have any. Every .dll in the Extensions folder is loaded into the same process, so the fewer the better.
- `.md`, `.txt` and extensionless files such as `LICENSE` are allowed, but aren't installed.

Things to watch out for:

- **Folders are removed.** All files are installed directly to the Extensions folder, and installation fails if two have the same name. Satellite assemblies (`fr\Contoso.Widget.resources.dll`) and `runtimes` folders therefore don't work.
- **Two extensions can't install the same file.** If you have several extensions that share code, compile it into each of them instead of including a shared .dll.
- **Files that Cairo already includes are skipped**, and Cairo's copy is used. Don't rely on a newer version of a library than the one in Cairo's folder.
- **Don't leave out a dependency.** If Cairo can't find one, it doesn't load any of the extensions in the user's Extensions folder, not just yours.

## Project setup

Cairo's assemblies are not available from NuGet. To build on GitHub, and for more than one target framework, add Cairo's source as a submodule:

```
git submodule add https://github.com/cairoshell/cairoshell external/cairoshell
```

Then put each extension in its own folder, such as `src/Contoso.Widget/Contoso.Widget.csproj`:

```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <TargetFrameworks>net480;net6.0-windows</TargetFrameworks>
    <Platforms>AnyCPU</Platforms>
    <UseWPF>true</UseWPF>
    <CairoSource>$(MSBuildThisFileDirectory)..\..\external\cairoshell\Cairo Desktop\</CairoSource>
  </PropertyGroup>

  <ItemGroup>
    <!--
      Private="false" keeps Cairo's assemblies out of your package.
      The version properties let the extension load in versions of Cairo older than the submodule.
    -->
    <ProjectReference Include="$(CairoSource)CairoDesktop.Application\CairoDesktop.Application.csproj" Private="false"
                      AdditionalProperties="GenerateAssemblyVersionInfo=false;AssemblyVersion=0.0.0.0;FileVersion=0.0.0.0" />
  </ItemGroup>

  <ItemGroup Condition="'$(TargetFramework)' == 'net480'">
    <Reference Include="System.ComponentModel.Composition" />
  </ItemGroup>

  <ItemGroup Condition="'$(TargetFramework)' != 'net480'">
    <!-- Included with Cairo, so only needed to compile -->
    <PackageReference Include="System.ComponentModel.Composition" Version="6.0.0" ExcludeAssets="runtime" />
  </ItemGroup>

</Project>
```

Add `ExcludeAssets="runtime"` to any other package that Cairo includes.

## Releasing

Save this as `.github/workflows/release.yml`. When you push a tag such as `v1.2.0`, it builds every project in `src` and creates a release with correctly named files.

```yaml
name: Release

on:
  push:
    tags: ['v*']

permissions:
  contents: write

jobs:
  release:
    runs-on: windows-latest
    defaults:
      run:
        shell: pwsh
    steps:
      - uses: actions/checkout@v7
        with:
          submodules: recursive
          fetch-depth: 0 # Cairo's version is calculated from its history

      - uses: actions/setup-dotnet@v6
        with:
          dotnet-version: 10.0.x

      - name: Build and package
        run: |
          New-Item -ItemType Directory -Force dist | Out-Null
          foreach ($project in Get-ChildItem src/*/*.csproj) {
            dotnet build $project -c Release
            if ($LASTEXITCODE) { throw "Unable to build $($project.BaseName)" }

            foreach ($build in Get-ChildItem "$($project.DirectoryName)/bin/Release" -Directory) {
              Compress-Archive "$build/*.dll" "dist/$($project.BaseName)-$($build.Name).zip"
            }
          }

      - name: Publish release
        env:
          GH_TOKEN: ${{ github.token }}
        run: gh release create $env:GITHUB_REF_NAME (Get-ChildItem dist/*.zip) --title $env:GITHUB_REF_NAME --generate-notes --latest
```

This names each .zip after its project file, so don't set a different `AssemblyName`.

You can also create the release by hand: attach the .zip files on GitHub's **Draft a new release** page, select **Set as the latest release**, and publish it.

### Updates

Cairo compares the **tag** of the latest release to the one that was installed. Any difference is offered as an update, whether or not the number is higher. This means that:

- Replacing the files in an existing release doesn't update anyone. Create a new release with a new tag.
- To withdraw a bad release, delete it or mark another as the latest. Users who installed it are then offered the other one.

### Several extensions in one repository

Attach all of them to the same release:

```
Contoso.Clock-net480.zip
Contoso.Clock-net6.0-windows.zip
Contoso.Widget-net480.zip
Contoso.Widget-net6.0-windows.zip
```

Include every extension in every release, even those that haven't changed, because only the latest release is used. Don't create a separate release for each extension. They share a tag, so users are offered an update to all of the ones they have installed.

[josuave/cairo-extensions](https://github.com/josuave/cairo-extensions) is an example of a repository with several extensions.

## Testing

1. In the Extension Manager, browse for your .zip and install it, then restart Cairo. This checks its contents, but not its name: a .zip without a target can be installed from a file, though not from a release.
2. Publish a release and install it by entering `owner/name`. Pre-releases aren't found, so use a separate public repository if you want to try this before your users can.
3. If the extension is listed as **Not loaded**, look for `DependencyLoader` or `ExtensionService` in the latest file in `%localappdata%\Cairo Desktop\Logs`.

| Message | Likely cause |
|---|---|
| The repository doesn't exist or is private | The name is misspelled, or the repository isn't public. |
| Doesn't have any releases | There are only tags, drafts or pre-releases. |
| Doesn't include any extensions | No file in the release has a suitable name, or the .zip doesn't contain a .NET assembly. |
| Doesn't include an extension that works with this version of Cairo | There is no build for the .NET version shown in the message. |
| Already included with Cairo | The name is the same as one of Cairo's own assemblies. |
| More than one extension or folder contains a file | The .zip has files with the same name in different folders, or another installed extension has the same file. |
