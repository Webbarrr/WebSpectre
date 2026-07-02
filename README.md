# WebSpectre CLI Boilerplate
A pre-configured .NET template for building CLI applications using `Spectre.Console`.

## Thanks
Special thanks to the developers at [SpectreConsole](https://spectreconsole.net/) for a great CLI framework.

## Usage
This project is structured as a custom .NET template. Once installed, you can use it to scaffold new CLI applications instantly. Supports DI out of the box.

### Installation
To install the template globally on your machine, navigate to the template's root directory and run:
```bash
dotnet new install .
```

### Creating a New Project
Once installed you can create a new project:
```bash
dotnet new webcli -n YourProjectName
```

## Developing and Applying Changes
When you or another contributor modifies the boilerplate source code, the local template registration must be updated for those changes to reflect in future `dotnet new` invocations.

However, if you add new files, modify the structural layout or change configuration options inside `template.json` you should force the SDK to reload the template cache:
```bash
dotnet new install .
```

## Building and Testing
To verify the template builds successfully prior to testing deployment:
```bash
dotnet build
```

To verify the CLI plumbing is working:
```bash
dotnet test
```