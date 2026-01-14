# Create a test project for an existing .NET project
param(
    [Parameter(Mandatory=$true)]
    [string]$ProjectName,           # e.g., "MyApp.Api"
    
    [Parameter(Mandatory=$false)]
    [string]$SourcePath,            # Where source projects live
    
    [Parameter(Mandatory=$false)]
    [string]$TestPath               # Where test projects should go
)

Write-Host "=== Creating test project... ==="
Write-Host ""

$testProjectName = "$ProjectName.UnitTests"
$testProjectPath = Join-Path $TestPath $testProjectName
$sourceProjectPath = Join-Path $SourcePath $ProjectName

# Check if test project already exists
if (Test-Path $testProjectPath) {
    Write-Host "Test project already exists at: $testProjectPath"
    exit 0
}

# Create the test project using xUnit template
dotnet new xunit -n $testProjectName -o $testProjectPath

# Add to solution
dotnet sln add $testProjectPath

# Add NuGet packages
dotnet add $testProjectPath package AwesomeAssertions
dotnet add $testProjectPath package NSubstitute
dotnet add $testProjectPath package AutoFixture

# Add project reference
dotnet add $testProjectPath reference $sourceProjectPath

# Delete the default UnitTest1.cs file created by the template
$unitTest1Path = Join-Path $testProjectPath "UnitTest1.cs"
if (Test-Path $unitTest1Path) {
    Remove-Item $unitTest1Path
}

# Rebuild
dotnet build --no-incremental

Write-Host "=== Test Project Created Successfully ==="
Write-Host "Location: $testProjectPath"