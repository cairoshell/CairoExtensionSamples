# Packaging extensions for the Extension Manager

Cairo's Extension Manager installs extensions from the latest GitHub release of a public repository.

## Build

Build for `net480` and `net6.0-windows`, using the `AnyCPU` platform. This covers every version of Cairo.

Add Cairo's source to your repository as a submodule:

```
git submodule add https://github.com/cairoshell/cairoshell external/cairoshell
```

Put each extension in its own folder, such as `src/Contoso.MyExtension/Contoso.MyExtension.csproj`:

```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <TargetFrameworks>net480;net6.0-windows</TargetFrameworks>
    <Platforms>AnyCPU</Platforms>
    <UseWPF>true</UseWPF>
    <DisableTransitiveProjectReferences>true</DisableTransitiveProjectReferences>
    <CairoSource>$(MSBuildThisFileDirectory)..\..\external\cairoshell\Cairo Desktop\</CairoSource>
  </PropertyGroup>

  <ItemGroup>
    <!--
      Private and ExcludeAssets keep everything that Cairo includes out of your package.
      The version properties let the extension load in versions of Cairo older than the submodule.
    -->
    <ProjectReference Include="$(CairoSource)CairoDesktop.Application\CairoDesktop.Application.csproj;
                               $(CairoSource)CairoDesktop.Common\CairoDesktop.Common.csproj;
                               $(CairoSource)CairoDesktop.Infrastructure\CairoDesktop.Infrastructure.csproj"
                      Private="false" ExcludeAssets="runtime"
                      AdditionalProperties="GenerateAssemblyVersionInfo=false;AssemblyVersion=0.0.0.0;FileVersion=0.0.0.0" />
  </ItemGroup>

  <ItemGroup Condition="'$(TargetFramework)' == 'net480'">
    <Reference Include="System.ComponentModel.Composition" />
    <Reference Include="System.Net.Http" />
  </ItemGroup>

</Project>
```

## Package

Create one .zip for each target framework, named `<assembly name>-<target framework>.zip`:

```
Contoso.MyExtension-net480.zip
Contoso.MyExtension-net6.0-windows.zip
```

- Use an assembly name that is unique to your extension, and keep it the same in every release.
- Don't put a version number or anything else in the file name.
- Include your .dll and any dependencies that Cairo doesn't include.
- Put all files at the top level of the .zip, not in folders.
- If you have several extensions, don't include the same .dll in more than one of them.

## Publish

Attach the .zip files to a GitHub release:

- Use a new tag for every release, such as `v1.2.0`. This is how updates are detected.
- Publish it as the latest release, not as a draft or pre-release.
- If the repository has several extensions, include all of them in every release.

To do this automatically, save the following as `.github/workflows/release.yml` and push a tag. It builds and packages every project in `src`.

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

Users can then install your extension by entering your repository as `owner/name`.
