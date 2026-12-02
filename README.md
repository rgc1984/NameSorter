# NameSorter

NameSorter is a .NET 10 console application.

- Reads a list of names from a file.
- Sorts them by last name and then by given name.
- Writes the sorted names to an output file.

## Requirements

- Git
- .NET 10 SDK
- Windows

## Clone the Repository

```powershell
git clone https://github.com/rgc1984/NameSorter.git
cd NameSorter
```

## Generate the Executable

From the repository root, publish a self-contained Windows executable:

```powershell
dotnet publish .\NameSorter\NameSorter.csproj --configuration Release --runtime win-x64 --self-contained true -p:PublishSingleFile=true --output .\publish
```

The executable will be generated at:

```text
publish\NameSorter.exe
```

## Run the Executable

Run the executable from the repository root:

```powershell
.\publish\NameSorter.exe
```

Alternatively, open the `publish` directory and double-click `NameSorter.exe`.

The default input file is:

```text
publish\Files\Input\unsorted-names-list.txt
```

The sorted output is written to:

```text
publish\Files\WorkingDirectory\sorted-names-list.txt
```

## Use a Custom Input File

A custom input file can be supplied as a command-line argument:

```powershell
.\publish\NameSorter.exe C:\path\to\names.txt
```

Each line in the input file must contain at least one given name and one last name.

Example:

```text
Marin Alvarez 
Adonis Julius Archer
```

Names are sorted by:

1. Last name
2. Given name or names

## Configuration

Application settings are stored in:

```text
NameSorter\appsettings.json
```

Available settings include:

- `InputDirectory`
- `WorkingDirectory`
- `InputFileName`
- `OutputFileName`

## Run the Tests

Run the automated tests from the repository root:

```powershell
dotnet test
```

## Project Structure

```text
NameSorter/
├── NameSorter/
│   ├── Configuration/
│   ├── Files/
│   │   └── Input/
│   │   └── Working/
│   ├── Interfaces/
│   ├── Services/
│   ├── appsettings.json
│   ├── NameSorter.csproj
│   └── Main.cs
│   └── NameSorterApplication.cs
│   └── Program.cs
├── NameSorter.Tests/
│   └── NameSorter.Tests.csproj
│   └── FileHelperTests.cs
│   └── NameSorterApplicationTests.cs
│   └── SortHelperTests.cs
├── NameSorter.slnx
└── README.md
```