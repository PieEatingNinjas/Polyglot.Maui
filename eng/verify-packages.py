import json
import subprocess
import sys
import tempfile
import xml.etree.ElementTree as ET
from pathlib import Path
from zipfile import ZipFile


def verify_package(directory, package_id, version, assembly):
    package = directory / f"{package_id}.{version}.nupkg"
    with ZipFile(package) as archive:
        assemblies = {name for name in archive.namelist() if name.startswith("lib/") and name.endswith(".dll")}
        if assemblies != {f"lib/net11.0/{assembly}.dll"}:
            raise RuntimeError(f"Unexpected assemblies in {package}: {assemblies}")
        nuspec = ET.fromstring(archive.read(f"{package_id}.nuspec"))
        ns = {"n": "http://schemas.microsoft.com/packaging/2013/05/nuspec.xsd"}
        metadata = nuspec.find("n:metadata", ns)
        if metadata is None or metadata.findtext("n:id", namespaces=ns) != package_id:
            raise RuntimeError(f"Unexpected package ID in {package}")
        if metadata.findtext("n:version", namespaces=ns) != version:
            raise RuntimeError(f"Unexpected package version in {package}")
        return {
            dependency.attrib["id"]: dependency.attrib["version"]
            for dependency in metadata.findall(".//n:dependency", ns)
        }


def build_consumer(directory, package_directory, version, name, references, source):
    project_dir = directory / name
    project_dir.mkdir()
    package_references = "\n".join(
        f'    <PackageReference Include="{reference}" Version="[{version}]" />'
        for reference in references
    )
    project = project_dir / f"{name}.csproj"
    project.write_text(
        '<Project Sdk="Microsoft.NET.Sdk">\n'
        "  <PropertyGroup><TargetFramework>net11.0</TargetFramework></PropertyGroup>\n"
        f"  <ItemGroup>\n{package_references}\n  </ItemGroup>\n"
        "</Project>\n"
    )
    (project_dir / "Consumer.cs").write_text(source)
    subprocess.run(
        [
            "dotnet", "restore", str(project), "--packages", str(directory / "cache"),
            "--source", str(package_directory), "--source", "https://api.nuget.org/v3/index.json",
        ],
        check=True,
    )
    subprocess.run(["dotnet", "build", str(project), "--no-restore"], check=True)
    return json.loads((project_dir / "obj" / "project.assets.json").read_text())["libraries"]


def main():
    package_directory = Path(sys.argv[1]).resolve()
    version = sys.argv[2]
    abstractions_dependencies = verify_package(package_directory, "Polyglot.Abstractions", version, "Polyglot")
    maui_dependencies = verify_package(package_directory, "Polyglot.Maui", version, "Polyglot.Maui")
    if any("maui" in dependency.lower() for dependency in abstractions_dependencies):
        raise RuntimeError(f"Abstractions must not depend on MAUI: {abstractions_dependencies}")
    if maui_dependencies.get("Polyglot.Abstractions") != version:
        raise RuntimeError(f"MAUI must depend on Abstractions {version}: {maui_dependencies}")

    abstractions_source = "public class Consumer { public Polyglot.ILocalizationManager Manager; }\n"
    maui_source = (
        "public class Consumer { public Polyglot.ILocalizationManager Manager; "
        "public Polyglot.Maui.TranslateExtension Translation; }\n"
    )
    with tempfile.TemporaryDirectory(prefix="polyglot-package-test-") as temp:
        directory = Path(temp)
        abstractions = build_consumer(
            directory, package_directory, version, "Abstractions",
            ["Polyglot.Abstractions"], abstractions_source,
        )
        if any("maui" in library.lower() for library in abstractions):
            raise RuntimeError(f"Abstractions consumer restored MAUI dependencies: {list(abstractions)}")
        maui = build_consumer(directory, package_directory, version, "Maui", ["Polyglot.Maui"], maui_source)
        if f"Polyglot.Abstractions/{version}" not in maui:
            raise RuntimeError("MAUI consumer did not restore Polyglot.Abstractions transitively")
        build_consumer(
            directory, package_directory, version, "Both",
            ["Polyglot.Abstractions", "Polyglot.Maui"], maui_source,
        )


if __name__ == "__main__":
    main()
